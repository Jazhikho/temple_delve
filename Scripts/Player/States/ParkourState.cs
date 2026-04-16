using Godot;

public partial class ParkourState : PlayerState
{
    public enum Mode { Vault, Slide, Duck }

    [Export] public float VaultDuration = 0.40f;
    [Export] public float VaultArc = 1.0f;
    [Export] public float SlideDuration = 0.55f;
    [Export] public float SlideDistance = 2.5f;
    [Export] public float DuckSpeed = 3.0f;
    [Export] public float SlideHeight = 0.40f;  // collider height
    [Export] public float DuckHeight = 0.85f;

    private Mode _mode;
    private float _t;
    private Vector3 _fwd, _start, _end;
    private float _origH, _origY;

    public void Begin(Mode mode, Vector3 fwd, Vector3 obstaclePt = default)
    {
        _mode = mode; _fwd = fwd; _t = 0f;
        _start = P.GlobalPosition;

        switch (mode)
        {
            case Mode.Vault:
                _end = obstaclePt + fwd * 0.8f; _end.Y = _start.Y;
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

    public override void Exit() => Restore();

    public override void Tick(float dt)
    {
        _t += dt;
        switch (_mode)
        {
            case Mode.Vault: TickVault(); break;
            case Mode.Slide: TickSlide(); break;
            case Mode.Duck: TickDuck(dt); break;
        }
    }

    // ── Modes ─────────────────────────────────────────────
    private void TickVault()
    {
        float a = Mathf.Clamp(_t / VaultDuration, 0f, 1f);
        Vector3 p = _start.Lerp(_end, a);
        p.Y += Mathf.Sin(a * Mathf.Pi) * VaultArc;
        P.GlobalPosition = p;
        if (a >= 1f) Finish();
    }

    private void TickSlide()
    {
        float a = Mathf.Clamp(_t / SlideDuration, 0f, 1f);
        P.GlobalPosition = _start.Lerp(_end, a);
        if (a >= 1f && HeadClear()) Finish();
        else if (a >= 1f) { _mode = Mode.Duck; } // still under something → crawl out
    }

    private void TickDuck(float dt)
    {
        Vector2 inp = Input.GetVector(
            "move_left", "move_right", "move_forward", "move_back");
        Vector3 dir = (P.Transform.Basis * new Vector3(inp.X, 0f, inp.Y)).Normalized();
        P.Velocity = dir * DuckSpeed; P.MoveAndSlide();
        if (HeadClear()) Finish();
    }

    private void Finish()
    {
        Restore();
        P.Velocity = _fwd * P.SprintSpeed;
        P.ChangeState("Grounded");
    }

    // ── Helpers ───────────────────────────────────────────
    private bool HeadClear()
    {
        var sp = P.GetWorld3D().DirectSpaceState;
        Vector3 from = P.GlobalPosition + Vector3.Up * 0.4f;
        var q = PhysicsRayQueryParameters3D.Create(from, from + Vector3.Up * 1.5f);
        q.Exclude = new Godot.Collections.Array<Rid> { P.GetRid() };
        return sp.IntersectRay(q).Count == 0;
    }

    private void Shrink(float h)
    {
        var box = (BoxShape3D)P.Collider.Shape;
        _origH = box.Size.Y; _origY = P.Collider.Position.Y;
        box.Size = new Vector3(box.Size.X, h, box.Size.Z);
        P.Collider.Position = new Vector3(0f, h * 0.5f, 0f);
    }

    private void Restore()
    {
        if (_origH <= 0f) return;
        var box = (BoxShape3D)P.Collider.Shape;
        box.Size = new Vector3(box.Size.X, _origH, box.Size.Z);
        P.Collider.Position = new Vector3(0f, _origY, 0f);
        _origH = 0f;
    }
}