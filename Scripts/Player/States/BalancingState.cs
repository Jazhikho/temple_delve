using Godot;

public partial class BalancingState : PlayerState
{
    [Export] public float BalanceSpeed = 2.5f;

    public override void Tick(float dt)
    {
        // NOTE: no stamina regen while balancing.
        Vector3 vel = P.Velocity;
        if (!P.IsOnFloor()) vel.Y -= P.Gravity * dt;

        if (Input.IsActionJustPressed("jump") && P.IsOnFloor())
        {
            Stam.SpendJump();
            vel.Y = P.JumpVelocity;
            P.AirMomentum = new Vector3(vel.X, 0f, vel.Z);
            P.Velocity = vel; P.MoveAndSlide();
            P.ChangeState("Airborne");
            return;
        }

        Vector2 inp = Input.GetVector(
            "move_left", "move_right", "move_forward", "move_back");
        Vector3 dir = (P.Transform.Basis * new Vector3(inp.X, 0f, inp.Y)).Normalized();

        if (dir != Vector3.Zero)
        { vel.X = dir.X * BalanceSpeed; vel.Z = dir.Z * BalanceSpeed; }
        else
        {
            vel.X = Mathf.MoveToward(vel.X, 0f, BalanceSpeed);
            vel.Z = Mathf.MoveToward(vel.Z, 0f, BalanceSpeed);
        }

        P.Velocity = vel; P.MoveAndSlide();

        if (!P.IsOnFloor())
        {
            P.AirMomentum = new Vector3(P.Velocity.X, 0f, P.Velocity.Z);
            P.ChangeState("Airborne");
            return;
        }

        if (!P.IsOnNarrowSurface())
            P.ChangeState("Grounded");
    }
}