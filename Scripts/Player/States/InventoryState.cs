using Godot;

/// <summary>
/// Freezes horizontal movement while the inventory screen is open.
/// Applies gravity so the player still lands naturally; closes on inventory
/// or ui_cancel input. Falls to Airborne if the floor disappears.
/// </summary>
public partial class InventoryState : PlayerState
{
    [Signal]
    public delegate void OpenedEventHandler();

    [Signal]
    public delegate void ClosedEventHandler();

    public override void Enter()
    {
        P.Velocity = Vector3.Zero;
        EmitSignal(SignalName.Opened);
    }

    public override void Tick(float dt)
    {
        Vector3 velocity = P.Velocity;
        velocity.X = 0f;
        velocity.Z = 0f;

        if (!P.IsOnFloor())
        {
            velocity.Y -= P.Gravity * dt;
        }

        P.Velocity = velocity;
        P.MoveAndSlide();

        // Fall safety — close inventory if ground disappears
        if (!P.IsOnFloor())
        {
            P.AirMomentum = Vector3.Zero;
            P.ChangeState("Airborne");
            return;
        }

        if (Input.IsActionJustPressed("inventory")
            || Input.IsActionJustPressed("ui_cancel"))
        {
            P.ChangeState("Grounded");
        }
    }

    public override void Exit()
    {
        EmitSignal(SignalName.Closed);
    }
}