using Godot;

/// <summary>
/// Handles gravity, air-momentum preservation, and opportunistic wall/ledge grabs
/// while the player is not on the floor.
/// </summary>
public partial class AirborneState : PlayerState
{
    /// <summary>
    /// Applies gravity, preserves horizontal momentum, and checks for landing or grab opportunities.
    /// </summary>
    /// <param name="dt">Frame delta time in seconds.</param>
    public override void Tick(float dt)
    {
        Vector3 vel = P.Velocity;
        vel.Y -= P.Gravity * dt;
        vel.X = P.AirMomentum.X;
        vel.Z = P.AirMomentum.Z;
        P.Velocity = vel;
        P.MoveAndSlide();

        if (P.IsOnFloor())
        {
            P.ChangeState("Grounded");
            return;
        }

        if (P.GrabCooldown > 0f)
        {
            return;
        }

        P.WallCheck.ForceRaycastUpdate();
        P.LedgeCheck.ForceRaycastUpdate();

        if (!P.WallCheck.IsColliding())
        {
            return;
        }

        float grabDist = P.WallCheck.GlobalPosition
            .DistanceTo(P.WallCheck.GetCollisionPoint());
        if (grabDist > P.MaxGrabDistance || !Stam.HasStamina)
        {
            return;
        }

        if (P.IsWallClimbable())
        {
            P.GetState<ClimbingState>("Climbing").Begin(
                P.WallCheck.GetCollisionPoint(),
                P.WallCheck.GetCollisionNormal());
            return;
        }

        P.GetState<HangingState>("Hanging").TryGrabFromAir();
    }
}
