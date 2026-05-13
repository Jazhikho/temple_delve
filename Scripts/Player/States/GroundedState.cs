using Godot;

/// <summary>
/// Standard locomotion state: walk, sprint, jump, interact, and inventory access.
/// Also classifies sprinting obstacles and transitions into Parkour, Climbing, Balancing,
/// or Airborne as appropriate.
/// </summary>
public partial class GroundedState : PlayerState
{
	/// <summary>
	/// Advances grounded movement and checks for state transitions each physics frame.
	/// </summary>
	/// <param name="dt">Frame delta time in seconds.</param>
	public override void Tick(float dt)
	{
		Vector3 vel = P.Velocity;
		if (!P.IsOnFloor())
		{
			vel.Y -= P.Gravity * dt;
		}

		// ── Jump ──────────────────────────────────────────
		if (Input.IsActionJustPressed("jump") && P.IsOnFloor())
		{
			P.WallCheck.ForceRaycastUpdate();
			bool nearClimb = P.IsWallClimbable()
				&& P.WallCheck.GlobalPosition.DistanceTo(
					   P.WallCheck.GetCollisionPoint()) < P.MaxGrabDistance;

			if (nearClimb && Input.IsActionPressed("move_forward"))
			{
				Stam.SpendJump();
				P.GlobalPosition += Vector3.Up * 0.1f;
				P.GetState<ClimbingState>("Climbing").Begin(
					P.WallCheck.GetCollisionPoint(),
					P.WallCheck.GetCollisionNormal());
				return;
			}

			Stam.SpendJump();
			vel.Y = P.JumpVelocity;
			P.AirMomentum = new Vector3(vel.X, 0f, vel.Z);
			P.Velocity = vel;
			P.MoveAndSlide();
			P.ChangeState("Airborne");
			return;
		}

		// ── Inventory toggle ──────────────────────────────
		if (Input.IsActionJustPressed("inventory"))
		{
			P.ChangeState("Inventory");
			return;
		}

		// ── Input ─────────────────────────────────────────
		Vector2 inp = Input.GetVector(
			"move_left", "move_right", "move_forward", "move_back");
		Vector3 dir = (P.Transform.Basis * new Vector3(inp.X, 0f, inp.Y)).Normalized();
		bool moving = dir != Vector3.Zero;
		bool wantSprint = Input.IsActionPressed("sprint") && moving;

		// ── Parkour scan while sprinting forward ──────────
		if (wantSprint && inp.Y < -0.1f && TryParkour(dir))
		{
			return;
		}

		float speed;
		if (wantSprint)
		{
			if (Stam.HasStamina)
			{
				speed = P.SprintSpeed;
				Stam.Drain(Stam.SprintDrain * dt);
			}
			else
			{
				speed = P.ExhaustedSprint;
			}
		}
		else
		{
			speed = P.WalkSpeed;
			if (moving)
			{
				Stam.Regen(Stam.RegenMoving * dt);
			}
			else
			{
				Stam.Regen(Stam.RegenIdle * dt);
			}
		}

		if (moving)
		{
			vel.X = dir.X * speed;
			vel.Z = dir.Z * speed;
		}
		else
		{
			vel.X = Mathf.MoveToward(vel.X, 0f, speed);
			vel.Z = Mathf.MoveToward(vel.Z, 0f, speed);
		}

		// ── Interaction ───────────────────────────────────
		WorldObject target = P.Interaction.Focused;
		if (target != null && Input.IsActionJustPressed("interact"))
		{
			P.GetState<ExaminingState>("Examining").SetTarget(target);
			P.ChangeState("Examining");
			return;
		}

		P.Velocity = vel;
		P.MoveAndSlide();

		if (!P.IsOnFloor())
		{
			P.AirMomentum = new Vector3(P.Velocity.X, 0f, P.Velocity.Z);
			P.ChangeState("Airborne");
			return;
		}

		if (P.IsOnNarrowSurface())
		{
			P.ChangeState("Balancing");
		}
	}

	// ── Parkour classification ────────────────────────────

	private bool TryParkour(Vector3 fwd)
	{
		P.ParkourLow.ForceRaycastUpdate();
		P.ParkourMid.ForceRaycastUpdate();
		P.ParkourHigh.ForceRaycastUpdate();

		bool low = Hit(P.ParkourLow, out float dL, out Vector3 ptL);
		bool mid = Hit(P.ParkourMid, out float dM, out _);
		bool high = Hit(P.ParkourHigh, out _, out _);

		float trig = P.ParkourTriggerDist;
		ParkourState pk = P.GetState<ParkourState>("Parkour");

		if (low && !mid && dL < trig)
		{
			pk.Begin(ParkourState.Mode.Vault, fwd, ptL);
			return true;
		}

		if (!low && mid && dM < trig)
		{
			pk.Begin(ParkourState.Mode.Slide, fwd);
			return true;
		}

		if (!low && !mid && CeilingAhead(fwd, trig))
		{
			pk.Begin(ParkourState.Mode.Duck, fwd);
			return true;
		}

		if (low && mid && high && dL < trig)
		{
			return HandleFullWall(fwd);
		}

		return false;
	}

	private bool CeilingAhead(Vector3 fwd, float maxDist)
	{
		PhysicsDirectSpaceState3D sp = P.GetWorld3D().DirectSpaceState;
		Godot.Collections.Array<Rid> exclude = new Godot.Collections.Array<Rid> { P.GetRid() };

		float[] steps = { 0.2f, 0.4f, 0.55f, 0.7f };
		foreach (float step in steps)
		{
			if (step > maxDist)
			{
				continue;
			}
			if (ProbeUpAt(sp, exclude, fwd, step))
			{
				return true;
			}
		}

		return ProbeUpAt(sp, exclude, fwd, maxDist);
	}

	private bool ProbeUpAt(PhysicsDirectSpaceState3D sp,
		Godot.Collections.Array<Rid> exclude, Vector3 fwd, float along)
	{
		Vector3 origin = P.GlobalPosition + fwd * along + Vector3.Up * 0.95f;
		PhysicsRayQueryParameters3D q =
			PhysicsRayQueryParameters3D.Create(origin, origin + Vector3.Up * 0.9f);
		q.Exclude = exclude;
		return sp.IntersectRay(q).Count > 0;
	}

	private bool HandleFullWall(Vector3 fwd)
	{
		P.WallCheck.ForceRaycastUpdate();
		if (!P.WallCheck.IsColliding())
		{
			return false;
		}
		Vector3 pt = P.WallCheck.GetCollisionPoint();
		Vector3 n = P.WallCheck.GetCollisionNormal();

		if (P.IsWallClimbable())
		{
			P.GlobalPosition += Vector3.Up * 0.1f;
			P.GetState<ClimbingState>("Climbing").Begin(pt, n);
			return true;
		}

		float ly = P.FindLedgeY(pt, n, P.WallRunMaxLedge + 0.5f);
		if (ly < 0f || ly - P.GlobalPosition.Y > P.WallRunMaxLedge)
		{
			return false;
		}

		Stam.SpendJump();
		P.Velocity = fwd * 2f + Vector3.Up * P.WallRunBoost;
		P.AirMomentum = fwd * 2f;
		P.GrabCooldown = 0f;
		P.ChangeState("Airborne");
		return true;
	}

	private static bool Hit(RayCast3D r, out float dist, out Vector3 pt)
	{
		if (!r.IsColliding())
		{
			dist = 999f;
			pt = Vector3.Zero;
			return false;
		}
		pt = r.GetCollisionPoint();
		dist = r.GlobalPosition.DistanceTo(pt);
		return true;
	}
}