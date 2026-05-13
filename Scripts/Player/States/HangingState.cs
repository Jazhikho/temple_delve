using Godot;

/// <summary>
/// Player is hanging from a ledge. Handles stamina drain, lateral traversal,
/// dropping, jumping away, and transitioning into Mantle.
/// </summary>
public partial class HangingState : PlayerState
{
    private Vector3 _normal;
    private Vector3 _wallPt;
    private float _ledgeY;
    private float _inputDelay;

    // ── Entry points ──────────────────────────────────────

    /// <summary>
    /// Attaches the player to a ledge defined by wall normal, contact point, and ledge Y.
    /// </summary>
    /// <param name="normal">Outward wall normal.</param>
    /// <param name="wallPt">Wall contact point.</param>
    /// <param name="ledgeY">World-space Y of the top of the ledge.</param>
    public void Begin(Vector3 normal, Vector3 wallPt, float ledgeY)
    {
        _normal = normal;
        _wallPt = wallPt;
        _ledgeY = ledgeY;
        _inputDelay = 0.2f;

        Vector3 hangPos = wallPt + normal * 0.25f;
        hangPos.Y = ledgeY - 1.8f;
        P.GlobalPosition = hangPos;
        P.Velocity = Vector3.Zero;
        Cam.SetBodyYaw(Mathf.Atan2(normal.X, normal.Z));
        P.ChangeState("Hanging");
    }

    /// <summary>
    /// Checks whether an airborne player can grab the wall currently hit by WallCheck.
    /// Validates ledge clearance, height range, then calls Begin if valid.
    /// </summary>
    public void TryGrabFromAir()
    {
        Vector3 pt = P.WallCheck.GetCollisionPoint();
        Vector3 n = P.WallCheck.GetCollisionNormal();
        float wallDist = P.WallCheck.GlobalPosition.DistanceTo(pt);

        bool ledgeAbove = !P.LedgeCheck.IsColliding()
            || P.LedgeCheck.GlobalPosition.DistanceTo(
                   P.LedgeCheck.GetCollisionPoint()) > wallDist + 0.15f;
        if (!ledgeAbove)
        {
            return;
        }

        float ly = P.FindLedgeY(pt, n, P.LedgeGrabMaxHeight + 0.5f);
        if (ly < 0f)
        {
            return;
        }

        float heightAbove = ly - P.GlobalPosition.Y;
        if (heightAbove < P.LedgeGrabMinHeight || heightAbove > P.LedgeGrabMaxHeight)
        {
            return;
        }

        Begin(n, pt, ly);
    }

    // ── Per-frame ─────────────────────────────────────────

    /// <summary>
    /// Drains stamina, processes input (drop, jump, traverse, mantle), and handles fall.
    /// </summary>
    /// <param name="dt">Frame delta time in seconds.</param>
    public override void Tick(float dt)
    {
        Stam.Drain(Stam.HangDrain * dt);
        if (!Stam.HasStamina)
        {
            Drop();
            return;
        }

        if (_inputDelay > 0f)
        {
            _inputDelay -= dt;
        }

        bool ready = _inputDelay <= 0f;
        bool canMantle = ready && CanMantle();

        float lat = Input.GetAxis("move_left", "move_right");

        if (Input.IsActionJustPressed("move_back"))
        {
            Drop();
            return;
        }

        if (Input.IsActionJustPressed("jump"))
        {
            if (Mathf.Abs(lat) > 0.1f)
            {
                Vector3 dir = P.GlobalTransform.Basis.X * Mathf.Sign(lat);
                dir.Y = 0f;
                dir = dir.Normalized();
                TryLateralJump(dir);
                return;
            }

            if (canMantle)
            {
                Mantle();
                return;
            }

            JumpAway();
            return;
        }

        if (canMantle && Input.IsActionPressed("move_forward"))
        {
            Mantle();
            return;
        }

        if (Mathf.Abs(lat) > 0.1f)
        {
            Vector3 traverseDir = P.GlobalTransform.Basis.X * lat;
            traverseDir.Y = 0f;
            traverseDir = traverseDir.Normalized();

            if (WallContinues(traverseDir, 0.3f))
            {
                P.Velocity = traverseDir * P.HangTraverseSpeed;
                P.MoveAndSlide();
                SnapY();
                RefreshWall();
            }
            else
            {
                P.Velocity = Vector3.Zero;
            }
        }
        else
        {
            P.Velocity = Vector3.Zero;
        }
    }

    // ── Transitions ───────────────────────────────────────

    private void Mantle()
    {
        Vector3 target = _wallPt - FlatNormal() * 0.5f;
        target.Y = _ledgeY + 0.05f;
        P.GetState<MantlingState>("Mantling").Begin(target);
    }

    private void Drop()
    {
        P.GlobalPosition += _normal * 0.3f;
        P.Velocity = new Vector3(0f, -0.5f, 0f);
        P.AirMomentum = Vector3.Zero;
        P.GrabCooldown = 0.4f;
        P.ChangeState("Airborne");
    }

    private void JumpAway()
    {
        Stam.SpendJump();
        Vector3 away = FlatNormal();
        P.Velocity = away * 3f + Vector3.Up * P.JumpVelocity * 0.8f;
        P.AirMomentum = away * 3f;
        P.GrabCooldown = 0.4f;
        Cam.SetBodyYaw(Mathf.Atan2(-_normal.X, -_normal.Z));
        P.ChangeState("Airborne");
    }

    /// <summary>
    /// Attempts a lateral jump to a nearby ledge in the given direction.
    /// Does nothing if no reachable ledge exists within LedgeJumpSearchMax.
    /// </summary>
    /// <param name="dir">Normalized horizontal direction of the jump.</param>
    private void TryLateralJump(Vector3 dir)
    {
        PhysicsDirectSpaceState3D sp = P.GetWorld3D().DirectSpaceState;
        Vector3 wallDir = -FlatNormal();

        for (float d = 1.5f; d <= P.LedgeJumpSearchMax; d += 0.5f)
        {
            Vector3 probeFrom = P.GlobalPosition + dir * d + Vector3.Up;
            PhysicsRayQueryParameters3D q =
                PhysicsRayQueryParameters3D.Create(probeFrom, probeFrom + wallDir * 0.8f);
            q.Exclude = new Godot.Collections.Array<Rid> { P.GetRid() };
            if (sp.IntersectRay(q).Count == 0)
            {
                continue;
            }

            Stam.SpendJump();
            float spd = Mathf.Max(d * 2.5f, 4f);
            P.Velocity = dir * spd + Vector3.Up * 2.5f + _normal * 0.5f;
            P.AirMomentum = new Vector3(P.Velocity.X, 0f, P.Velocity.Z);
            P.GrabCooldown = 0.1f;
            P.ChangeState("Airborne");
            return;
        }
    }

    // ── Queries ───────────────────────────────────────────

    /// <summary>Returns the flat (XZ-only) wall normal.</summary>
    private Vector3 FlatNormal()
    {
        return new Vector3(_normal.X, 0f, _normal.Z);
    }

    private void SnapY()
    {
        Vector3 snappedPos = P.GlobalPosition;
        snappedPos.Y = _ledgeY - 1.8f;
        P.GlobalPosition = snappedPos;
    }

    private void RefreshWall()
    {
        P.WallCheck.ForceRaycastUpdate();
        if (P.WallCheck.IsColliding())
        {
            _wallPt = P.WallCheck.GetCollisionPoint();
            _normal = P.WallCheck.GetCollisionNormal();
        }
    }

    /// <summary>
    /// Returns true when the wall continues in the given direction at the given distance.
    /// </summary>
    private bool WallContinues(Vector3 dir, float dist)
    {
        PhysicsDirectSpaceState3D sp = P.GetWorld3D().DirectSpaceState;
        Vector3 future = P.GlobalPosition + dir * dist + Vector3.Up;
        PhysicsRayQueryParameters3D q =
            PhysicsRayQueryParameters3D.Create(future, future - FlatNormal() * 0.8f);
        q.Exclude = new Godot.Collections.Array<Rid> { P.GetRid() };
        return sp.IntersectRay(q).Count > 0;
    }

    /// <summary>
    /// Returns true when the space above the ledge is clear enough to mantle into.
    /// </summary>
    private bool CanMantle()
    {
        PhysicsDirectSpaceState3D sp = P.GetWorld3D().DirectSpaceState;
        Vector3 tgt = _wallPt - FlatNormal() * 0.35f;
        tgt.Y = _ledgeY + 0.9f;
        PhysicsShapeQueryParameters3D q = new PhysicsShapeQueryParameters3D
        {
            Shape = P.ClimbProbe,
            Transform = new Transform3D(Basis.Identity, tgt),
            CollisionMask = 1,
            Exclude = new Godot.Collections.Array<Rid> { P.GetRid() }
        };
        return sp.IntersectShape(q, 1).Count == 0;
    }

    /// <summary>
    /// Fires a downward ray to locate the ledge Y above the current hang position.
    /// </summary>
    /// <returns>Ledge Y in world space, or -1 when none is found.</returns>
    private float FindLocalLedgeY()
    {
        PhysicsDirectSpaceState3D sp = P.GetWorld3D().DirectSpaceState;
        Vector3 nudge = new Vector3(_normal.X, 0f, _normal.Z) * 0.05f;
        Vector3 from = _wallPt - nudge;
        from.Y = P.GlobalPosition.Y + P.LedgeGrabMaxHeight + 0.5f;
        Vector3 to = _wallPt - nudge;
        to.Y = P.GlobalPosition.Y;
        PhysicsRayQueryParameters3D q = PhysicsRayQueryParameters3D.Create(from, to);
        q.Exclude = new Godot.Collections.Array<Rid> { P.GetRid() };
        Godot.Collections.Dictionary hit = sp.IntersectRay(q);
        if (hit.Count > 0)
        {
            return ((Vector3)hit["position"]).Y;
        }
        return -1f;
    }
}
