using Godot;

/// <summary>
/// Locks the player in place while they examine a WorldObject.
/// The interact action performs the object's action (pick up / use) and the
/// ui_cancel action closes examination and returns to Grounded.
/// </summary>
public partial class ExaminingState : PlayerState
{
    private WorldObject _target;

    /// <summary>
    /// Emitted on enter. UI should display the examine panel.
    /// </summary>
    [Signal]
    public delegate void StartedEventHandler(
        string displayName, string description,
        string actionVerb, bool hasAction);

    /// <summary>Emitted on exit. UI should hide the examine panel.</summary>
    [Signal]
    public delegate void StoppedEventHandler();

    /// <summary>
    /// Sets the world object currently being examined.
    /// </summary>
    /// <param name="obj">World object to display and potentially act on.</param>
    public void SetTarget(WorldObject obj) => _target = obj;

    /// <summary>
    /// Freezes player movement and notifies UI to open the examine panel.
    /// </summary>
    public override void Enter()
    {
        P.Velocity = Vector3.Zero;

        EmitSignal(SignalName.Started,
            _target.DisplayName,
            _target.Description,
            _target.HasAction ? _target.ActionVerb : "",
            _target.HasAction);
    }

    /// <summary>
    /// Keeps the player stationary while listening for interact/cancel input.
    /// </summary>
    /// <param name="dt">Frame delta time in seconds.</param>
    public override void Tick(float dt)
    {
        P.Velocity = Vector3.Zero;
        P.MoveAndSlide();

        if (!IsInstanceValid(_target))
        {
            Close();
            return;
        }

        if (_target.HasAction
            && _target.CanAct(P)
            && Input.IsActionJustPressed("interact"))
        {
            _target.Act(P);
            Close();
            return;
        }

        if (Input.IsActionJustPressed("ui_cancel"))
        {
            Close();
        }
    }

    /// <summary>
    /// Emits close signal and clears current target reference.
    /// </summary>
    public override void Exit()
    {
        EmitSignal(SignalName.Stopped);
        _target = null;
    }

    /// <summary>
    /// Returns control to grounded movement state.
    /// </summary>
    private void Close() => P.ChangeState("Grounded");
}
