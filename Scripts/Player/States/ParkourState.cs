using Godot;

/// <summary>
/// Handles three automated movement modes triggered by sprint obstacle classification:
/// Vault (low obstacle), Slide (mid-height gap), and Duck (ceiling).
/// The state releases to Grounded once the obstacle is cleared or the head is clear.
/// </summary>
public partial class ParkourState : PlayerState
{
    public enum Mode { Vault, Slide, Duck }

    [Export] public float VaultDuration = 0.40f;
    [Export] public float VaultArc = 1.0f;
    [Export] public float SlideDuration = 0.55f;
    [Export] public float SlideDistance = 2.5f;
    [Export] public float DuckSpeed = 3.0f;
    [Export] public float SlideHeight = 0.40f;
    [Export] public float DuckHeight = 0.85f;

    private Mode _mode;
    private float _t;
    private Vector3 _fwd;
    private Vector3 _start;
    private Vector3 _end;
    private float _origColliderHeight;
    private float _origColliderOffsetY;

    /// <summary>
    /// Initiates a parkour move in the given mode toward the optional obstacle point.
    /// </summary>
    /// <param name="mode">Parkour variant to execute.</param>
    /// <param name="fwd">Sprint direction used to restore velocity on exit.</param>
    /// <param name="obstaclePt">World-space obstacle contact used for Vault targeting.</param>
    public void Begin(Mode mode, Vector3 fwd, Vector3 obstaclePt = default)
    {
        _mode = mode;
        _fwd = fwd;
        _t = 0f;
        _start = P.GlobalPosition;

        switch (mode)
        {
            case Mode.Vault:
                _end = obstaclePt + fwd * 0.8f;
                _end.Y = _start.Y;
                break;
            case Mode.Slide:
                _end = _start + fwd * SlideDistance;
                Shrink(SlideHeight);
                break;
            case Mode.Duck:
                Shrink(DuckHeight);
                break;
        }

        P.ChangeState("Parkour");
    }

    /// <summary>
    /// Restores collider size when exiting the state.
    /// </summary>
    public override void Exit()
    {
        Restore();
    }

    /// <summary>
    /// Advances the active parkour mode each physics frame.
    /// </summary>
    /// <param name="dt">Frame delta time in seconds.</param>
    public override void Tick(float dt)
    {
        _t += dt;
        switch (_mode)
        {
            case Mode.Vault:
                TickVault();
                break;
            case Mode.Slide:
                TickSlide();
                break;
            case Mode.Duck:
                TickDuck(dt);
                break;
        }
    }

    // ── Modes ─────────────────────────────────────────────

    private void TickVault()
    {
        float a = Mathf.Clamp(_t / VaultDuration, 0f, 1f);
        Vector3 p = _start.Lerp(_end, a);
        p.Y += Mathf.Sin(a * Mathf.Pi) * VaultArc;
        P.GlobalPosition = p;
        if (a >= 1f)
        {
            Finish();
        }
    }

    private void TickSlide()
    {
        float a = Mathf.Clamp(_t / SlideDuration, 0f, 1f);
        P.GlobalPosition = _start.Lerp(_end, a);
        if (a >= 1f && HeadClear())
        {
            Finish();
        }
        else if (a >= 1f)
        {
            _mode = Mode.Duck;
        }
    }

    private void TickDuck(float dt)
    {
        Vector2 inp = Input.GetVector(
            "move_left", "move_right", "move_forward", "move_back");
        Vector3 dir = (P.Transform.Basis * new Vector3(inp.X, 0f, inp.Y)).Normalized();
        P.Velocity = dir * DuckSpeed;
        P.MoveAndSlide();
        if (HeadClear())
        {
            Finish();
        }
    }

    private void Finish()
    {
        Restore();
        P.Velocity = _fwd * P.SprintSpeed;
        P.ChangeState("Grounded");
    }

    // ── Helpers ───────────────────────────────────────────

    /// <summary>
    /// Returns true when a standing-height probe above the player finds no geometry.
    /// </summary>
    private bool HeadClear()
    {
        PhysicsDirectSpaceState3D sp = P.GetWorld3D().DirectSpaceState;
        Vector3 from = P.GlobalPosition + Vector3.Up * 0.4f;
        PhysicsRayQueryParameters3D q =
            PhysicsRayQueryParameters3D.Create(from, from + Vector3.Up * 1.5f);
        q.Exclude = new Godot.Collections.Array<Rid> { P.GetRid() };
        return sp.IntersectRay(q).Count == 0;
    }

    /// <summary>
    /// Shrinks the player collider to the given height for slide or duck clearance.
    /// Stores original values for restoration in Restore().
    /// </summary>
    /// <param name="height">Target collider height.</param>
    private void Shrink(float height)
    {
        BoxShape3D box = (BoxShape3D)P.Collider.Shape;
        _origColliderHeight = box.Size.Y;
        _origColliderOffsetY = P.Collider.Position.Y;
        box.Size = new Vector3(box.Size.X, height, box.Size.Z);
        P.Collider.Position = new Vector3(0f, height * 0.5f, 0f);
    }

    /// <summary>
    /// Restores collider to its original dimensions after shrink.
    /// </summary>
    private void Restore()
    {
        if (_origColliderHeight <= 0f)
        {
            return;
        }

        BoxShape3D box = (BoxShape3D)P.Collider.Shape;
        box.Size = new Vector3(box.Size.X, _origColliderHeight, box.Size.Z);
        P.Collider.Position = new Vector3(0f, _origColliderOffsetY, 0f);
        _origColliderHeight = 0f;
    }
}
