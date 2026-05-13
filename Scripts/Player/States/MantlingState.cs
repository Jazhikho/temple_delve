using Godot;

/// <summary>
/// Locks the player into a scripted climb-over animation from a hanging position.
/// Moves the player from their current position upward to the mid-point, then forward to
/// the target, then holds briefly before releasing to Grounded or Balancing.
/// </summary>
public partial class MantlingState : PlayerState
{
    [Export] public float Duration = 1.0f;
    [Export] public float RiseEnd = 0.30f;
    [Export] public float MoveEnd = 0.55f;

    private float _t;
    private Vector3 _start;
    private Vector3 _end;
    private Vector3 _mid;

    /// <summary>
    /// Begins a mantle toward the given world-space target position.
    /// </summary>
    /// <param name="target">Target position above and forward of the ledge.</param>
    public void Begin(Vector3 target)
    {
        _t = 0f;
        _start = P.GlobalPosition;
        _end = target;
        _mid = new Vector3(_start.X, _end.Y, _start.Z);
        P.Velocity = Vector3.Zero;
        P.ChangeState("Mantling");
    }

    /// <summary>
    /// Advances the mantle animation and releases back to movement when complete.
    /// </summary>
    /// <param name="dt">Frame delta time in seconds.</param>
    public override void Tick(float dt)
    {
        _t += dt;

        if (_t < RiseEnd)
        {
            P.GlobalPosition = _start.Lerp(_mid, _t / RiseEnd);
        }
        else if (_t < MoveEnd)
        {
            P.GlobalPosition = _mid.Lerp(_end, (_t - RiseEnd) / (MoveEnd - RiseEnd));
        }
        else
        {
            P.GlobalPosition = _end;
        }

        if (_t < Duration)
        {
            return;
        }

        P.Velocity = Vector3.Zero;
        if (P.IsOnNarrowSurface())
        {
            P.ChangeState("Balancing");
        }
        else
        {
            P.ChangeState("Grounded");
        }
    }
}
