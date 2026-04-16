using Godot;

public partial class HangingState : PlayerState
{
    private Vector3 _normal, _wallPt;
    private float _ledgeY, _inputDelay;

    // ── Entry points ──────────────────────────────────────
    public void Begin(Vector3 normal, Vector3 wallPt, float ledgeY)
    {
        _normal = normal; _wallPt = wallPt; _ledgeY = ledgeY;
        _inputDelay = 0.2f;

        Vector3 hp = wallPt + normal * 0.25f; hp.Y = ledgeY - 1.8f;
        P.GlobalPosition = hp; P.Velocity = Vector3.Zero;
        Cam.SetBodyYaw(Mathf.Atan2(normal.X, normal.Z));
        P.ChangeState("Hanging");
    }

    public void TryGrabFromAir()
    {
        Vector3 pt = P.WallCheck.GetCollisionPoint();
        Vector3 n = P.WallCheck.GetCollisionNormal();
        float wd = P.WallCheck.GlobalPosition.DistanceTo(pt);

        bool ledgeAbove = !P.LedgeCheck.IsColliding()
            || P.LedgeCheck.GlobalPosition.DistanceTo(
                   P.LedgeCheck.GetCollisionPoint()) > wd + 0.15f;
        if (!ledgeAbove) return;

        float ly = P.FindLedgeY(pt, n, P.LedgeGrabMaxHeight + 0.5f);
        if (ly < 0f) return;
        float above = ly - P.GlobalPosition.Y;
        if (above < P.LedgeGrabMinHeight || above > P.LedgeGrabMaxHeight) return;

        Begin(n, pt, ly);
    }

    // ── Per‑frame ─────────────────────────────────────────
    public override void Tick(float dt)
    {
        Stam.Drain(Stam.HangDrain * dt);
        if (!Stam.HasStamina) { Drop(); return; }

        if (_inputDelay > 0f) _inputDelay -= dt;
        bool ready = _inputDelay <= 0f;
        bool canMantle = ready && CanMantle();

        float lat = Input.GetAxis("move_left", "move_right");

        // S → drop
        if (Input.IsActionJustPressed("move_back")) { Drop(); return; }

        // Jump handling — the ONLY thing that launches you.
        if (Input.IsActionJustPressed("jump"))
        {
            if (Mathf.Abs(lat) > 0.1f)
            {
                Vector3 dir = P.GlobalTransform.Basis.X * Mathf.Sign(lat);
                dir.Y = 0f; dir = dir.Normalized();
                TryLateralJump(dir);   // does nothing if no target ledge
                return;
            }
            if (canMantle) { Mantle(); return; }
            JumpAway();
            return;
        }

        // W held → mantle
        if (canMantle && Input.IsActionPressed("move_forward"))
        { Mantle(); return; }

        // A/D → traverse, stop at edge (no auto‑jump)
        if (Mathf.Abs(lat) > 0.1f)
        {
            Vector3 dir = P.GlobalTransform.Basis.X * lat;
            dir.Y = 0f; dir = dir.Normalized();

            if (WallContinues(dir, 0.3f))
            {
                P.Velocity = dir * P.HangTraverseSpeed;
                P.MoveAndSlide();
                SnapY(); RefreshWall();
            }
            else P.Velocity = Vector3.Zero;   // edge reached → just stop
        }
        else P.Velocity = Vector3.Zero;
    }

    // ── Transitions ───────────────────────────────────────
    private void Mantle()
    {
        Vector3 target = _wallPt - FlatN() * 0.5f;
        target.Y = _ledgeY + 0.05f;
        // Do NOT flip yaw — keep facing the way we were climbing.
        P.GetState<MantlingState>("Mantling").Begin(target);
    }

    private void Drop()
    {
        P.GlobalPosition += _normal * 0.3f;
        P.Velocity = new Vector3(0f, -0.5f, 0f);
        P.AirMomentum = Vector3.Zero; P.GrabCooldown = 0.4f;
        P.ChangeState("Airborne");
    }

    private void JumpAway()
    {
        Stam.SpendJump();
        Vector3 away = FlatN();
        P.Velocity = away * 3f + Vector3.Up * P.JumpVelocity * 0.8f;
        P.AirMomentum = away * 3f; P.GrabCooldown = 0.4f;
        Cam.SetBodyYaw(Mathf.Atan2(-_normal.X, -_normal.Z));
        P.ChangeState("Airborne");
    }

    private bool TryLateralJump(Vector3 dir)
    {
        var sp = P.GetWorld3D().DirectSpaceState;
        Vector3 wallDir = -FlatN();

        for (float d = 1.5f; d <= P.LedgeJumpSearchMax; d += 0.5f)
        {
            Vector3 from = P.GlobalPosition + dir * d + Vector3.Up;
            var q = PhysicsRayQueryParameters3D.Create(from, from + wallDir * 0.8f);
            q.Exclude = new Godot.Collections.Array<Rid> { P.GetRid() };
            if (sp.IntersectRay(q).Count == 0) continue;

            Stam.SpendJump();
            float spd = Mathf.Max(d * 2.5f, 4f);
            P.Velocity = dir * spd + Vector3.Up * 2.5f + _normal * 0.5f;
            P.AirMomentum = new Vector3(P.Velocity.X, 0f, P.Velocity.Z);
            P.GrabCooldown = 0.1f;
            P.ChangeState("Airborne");
            return true;
        }
        return false; // nothing in range → stay put
    }

    // ── Queries ───────────────────────────────────────────
    private Vector3 FlatN() => new Vector3(_normal.X, 0f, _normal.Z);

    private void SnapY()
    {
        Vector3 p = P.GlobalPosition; p.Y = _ledgeY - 1.8f; P.GlobalPosition = p;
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

    private bool WallContinues(Vector3 dir, float dist)
    {
        var sp = P.GetWorld3D().DirectSpaceState;
        Vector3 future = P.GlobalPosition + dir * dist + Vector3.Up;
        var q = PhysicsRayQueryParameters3D.Create(future, future - FlatN() * 0.8f);
        q.Exclude = new Godot.Collections.Array<Rid> { P.GetRid() };
        return sp.IntersectRay(q).Count > 0;
    }

    private bool CanMantle()
    {
        var sp = P.GetWorld3D().DirectSpaceState;
        Vector3 tgt = _wallPt - FlatN() * 0.35f;
        tgt.Y = _ledgeY + 0.9f;
        var q = new PhysicsShapeQueryParameters3D
        {
            Shape = P.ClimbProbe,
            Transform = new Transform3D(Basis.Identity, tgt),
            CollisionMask = 1,
            Exclude = new Godot.Collections.Array<Rid> { P.GetRid() }
        };
        return sp.IntersectShape(q, 1).Count == 0;
    }

    private float FindLedgeY(Vector3 wallPt, Vector3 wallN)
    {
        var sp = P.GetWorld3D().DirectSpaceState;
        Vector3 nudge = new Vector3(wallN.X, 0f, wallN.Z) * 0.05f;
        Vector3 from = wallPt - nudge; from.Y = P.GlobalPosition.Y + P.LedgeGrabMaxHeight + 0.5f;
        Vector3 to = wallPt - nudge; to.Y = P.GlobalPosition.Y;
        var q = PhysicsRayQueryParameters3D.Create(from, to);
        q.Exclude = new Godot.Collections.Array<Rid> { P.GetRid() };
        var hit = sp.IntersectRay(q);
        return hit.Count > 0 ? ((Vector3)hit["position"]).Y : -1f;
    }
}