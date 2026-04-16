using Godot;

public partial class MantlingState : PlayerState
{
    [Export] public float Duration = 1.0f;   // total lockout
    [Export] public float RiseEnd = 0.30f;  // 0 → RiseEnd : go up
    [Export] public float MoveEnd = 0.55f;  // RiseEnd → MoveEnd : go forward

    private float _t;
    private Vector3 _start, _end, _mid;

    public void Begin(Vector3 target)
    {
        _t = 0f;
        _start = P.GlobalPosition;
        _end = target;
        _mid = new Vector3(_start.X, _end.Y, _start.Z);
        P.Velocity = Vector3.Zero;
        // Keep current yaw — player stays facing the way they climbed.
        P.ChangeState("Mantling");
    }

    public override void Tick(float dt)
    {
        _t += dt;

        if (_t < RiseEnd)
            P.GlobalPosition = _start.Lerp(_mid, _t / RiseEnd);
        else if (_t < MoveEnd)
            P.GlobalPosition = _mid.Lerp(_end, (_t - RiseEnd) / (MoveEnd - RiseEnd));
        else
            P.GlobalPosition = _end;   // settle / dead time

        if (_t < Duration) return;

        P.Velocity = Vector3.Zero;
        P.ChangeState(P.IsOnNarrowSurface() ? "Balancing" : "Grounded");
    }
}