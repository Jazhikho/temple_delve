using Godot;

/// <summary>
/// Attaches the player to a tagged climbable wall. Supports directional movement,
/// dyno lunges (stamina-cost jumps along the wall plane), and ledge hand-offs.
/// Falls off automatically if stamina runs out.
/// </summary>
public partial class ClimbingState : PlayerState
{
    [Export] public float DynoDistance = 1.6f;
    [Export] public float DynoDuration = 0.25f;

    private Vector3 _normal;
    private Vector3 _lastWallPt;

    private float _dynoT = -1f;
    private Vector3 _dynoStart;
    private Vector3 _dynoEnd;

    /// <summary>
    /// Attaches the player to a climbable wall at the given contact point and outward normal.
    /// </summary>
    /// <param name="wallPt">World-space contact point on the wall.</param>
    /// <param name="normal">Outward surface normal at the contact point.</param>
    public void Begin(Vector3 wallPt, Vector3 normal)
    {
        _normal = normal;
        _lastWallPt = wallPt;
        _dynoT = -1f;
        Vector3 snapTarget = wallPt + normal * 0.25f;
        Vector3 pos = P.GlobalPosition;
        pos.X = snapTarget.X;
        pos.Z = snapTarget.Z;
        P.GlobalPosition = pos;
        P.Velocity = Vector3.Zero;
        Cam.SetBodyYaw(Mathf.Atan2(normal.X, normal.Z));
        P.ChangeState("Climbing");
    }

    /// <summary>
    /// Handles climb movement, stamina drain, dyno lunges, and transitions off the wall.
    /// </summary>
    /// <param name="dt">Frame delta time in seconds.</param>
    public override void Tick(float dt)
    {
        Stam.Drain(Stam.ClimbDrain * dt);
        if (!Stam.HasStamina)
        {
            _dynoT = -1f;
            FallOff();
            return;
        }

        if (_dynoT >= 0f)
        {
            TickDyno(dt);
            return;
        }

        if (Input.IsActionJustPressed("jump"))
        {
            if (Input.IsActionPressed("move_back"))
            {
                JumpOff();
                return;
            }
            StartDyno();
            return;
        }

        Vector2 inp = Input.GetVector(
            "move_left", "move_right", "move_forward", "move_back");
        Vector3 right = P.GlobalTransform.Basis.X;
        right.Y = 0f;
        right = right.Normalized();
        Vector3 move = right * inp.X + Vector3.Up * (-inp.Y);
        if (move.LengthSquared() > 1f)
        {
            move = move.Normalized();
        }

        Vector3 prevPos = P.GlobalPosition;
        P.GlobalPosition += move * P.ClimbSpeed * dt;

        if (P.GlobalPosition.Y < 0f)
        {
            Vector3 clamped = P.GlobalPosition;
            clamped.Y = 0f;
            P.GlobalPosition = clamped;
            P.Velocity = Vector3.Zero;
            P.ChangeState("Grounded");
            return;
        }

        P.WallCheck.ForceRaycastUpdate();
        if (P.WallCheck.IsColliding())
        {
            SnapToWall();
            return;
        }

        if (inp.Y < -0.1f && TryHandOffToLedge())
        {
            return;
        }

        P.GlobalPosition = prevPos;
    }

    /// <summary>
    /// Starts a stamina-cost dyno lunge along the wall plane from current input (biased upward).
    /// </summary>
    private void StartDyno()
    {
        Stam.SpendJump();

        Vector2 inp = Input.GetVector(
            "move_left", "move_right", "move_forward", "move_back");
        Vector3 right = P.GlobalTransform.Basis.X;
        right.Y = 0f;
        right = right.Normalized();

        Vector3 dir = right * inp.X + Vector3.Up * Mathf.Max(-inp.Y, 0.35f);
        if (dir.LengthSquared() < 0.01f)
        {
            dir = Vector3.Up;
        }
        dir = dir.Normalized();

        _dynoStart = P.GlobalPosition;
        _dynoEnd = _dynoStart + dir * DynoDistance;
        _dynoT = 0f;
    }

    /// <summary>
    /// Advances the dyno; on losing the wall, hands off to ledge hang or falls airborne.
    /// </summary>
    /// <param name="dt">Frame delta time in seconds.</param>
    private void TickDyno(float dt)
    {
        _dynoT += dt;
        float a = Mathf.Clamp(_dynoT / DynoDuration, 0f, 1f);
        float eased = 1f - (1f - a) * (1f - a);
        P.GlobalPosition = _dynoStart.Lerp(_dynoEnd, eased);

        P.WallCheck.ForceRaycastUpdate();
        if (!P.WallCheck.IsColliding())
        {
            _dynoT = -1f;
            if (TryHandOffToLedge())
            {
                return;
            }
            FallOff();
            return;
        }

        SnapToWall();
        if (a >= 1f)
        {
            _dynoT = -1f;
        }
    }

    /// <summary>
    /// Snaps XZ to the wall from the wall ray and aligns body yaw to the wall normal.
    /// </summary>
    private void SnapToWall()
    {
        _lastWallPt = P.WallCheck.GetCollisionPoint();
        _normal = P.WallCheck.GetCollisionNormal();
        Vector3 snapTarget = _lastWallPt + _normal * 0.25f;
        Vector3 pos = P.GlobalPosition;
        pos.X = snapTarget.X;
        pos.Z = snapTarget.Z;
        P.GlobalPosition = pos;
        P.Rotation = new Vector3(0f, Mathf.Atan2(_normal.X, _normal.Z), 0f);
    }

    /// <summary>
    /// If a horizontal ledge exists above the last wall contact, transitions to hanging on it.
    /// </summary>
    /// <returns>True when a ledge hand-off was initiated.</returns>
    private bool TryHandOffToLedge()
    {
        PhysicsDirectSpaceState3D sp = P.GetWorld3D().DirectSpaceState;
        Vector3 flatNormal = new Vector3(_normal.X, 0f, _normal.Z);
        Vector3 probe = _lastWallPt - flatNormal * 0.05f;
        Vector3 from = probe;
        from.Y = P.GlobalPosition.Y + 1.5f;
        Vector3 to = probe;
        to.Y = P.GlobalPosition.Y - 1.5f;

        PhysicsRayQueryParameters3D q = PhysicsRayQueryParameters3D.Create(from, to);
        q.Exclude = new Godot.Collections.Array<Rid> { P.GetRid() };
        Godot.Collections.Dictionary hit = sp.IntersectRay(q);
        if (hit.Count == 0)
        {
            return false;
        }

        float ledgeY = ((Vector3)hit["position"]).Y;
        P.GetState<HangingState>("Hanging").Begin(_normal, _lastWallPt, ledgeY);
        return true;
    }

    /// <summary>
    /// Pushes off the wall slightly and enters airborne with downward initial velocity.
    /// </summary>
    private void FallOff()
    {
        P.GlobalPosition += _normal * 0.3f;
        P.Velocity = new Vector3(0f, -0.5f, 0f);
        P.AirMomentum = Vector3.Zero;
        P.GrabCooldown = 0.3f;
        P.ChangeState("Airborne");
    }

    /// <summary>
    /// Jump + back input: launches away from the wall into the air.
    /// </summary>
    private void JumpOff()
    {
        Stam.SpendJump();
        Vector3 away = new Vector3(_normal.X, 0f, _normal.Z);
        P.Velocity = away * 3f + Vector3.Up * P.JumpVelocity * 0.8f;
        P.AirMomentum = away * 3f;
        P.GrabCooldown = 0.3f;
        Cam.SetBodyYaw(Mathf.Atan2(-_normal.X, -_normal.Z));
        P.ChangeState("Airborne");
    }
}
