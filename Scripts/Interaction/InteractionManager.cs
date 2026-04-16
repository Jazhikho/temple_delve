using Godot;
using System.Collections.Generic;

/// <summary>
/// Detects nearby <see cref="WorldObject"/>s and keeps track of
/// the best candidate the player is facing. Lives as a child of the player.
/// Configure a <see cref="CollisionShape3D"/> child, collision mask, and monitoring in the scene.
/// </summary>
public partial class InteractionManager : Area3D
{
	/// <summary>Half-angle of the forward cone used to score interaction targets (degrees).</summary>
	[Export] public float MaxAngleDeg = 60f;

	/// <summary>Emitted whenever the focused target changes (including to null).</summary>
	[Signal]
	public delegate void FocusChangedEventHandler();

	private readonly List<WorldObject> _nearby = new();
	private PlayerController _player;

	public WorldObject Focused { get; private set; }

	/// <summary>
	/// Caches the parent player and subscribes to overlap events when a detection shape is present.
	/// </summary>
	public override void _Ready()
	{
		_player = GetParent<PlayerController>();

		if (!HasDetectionShape())
		{
			GD.PushError(
                "InteractionManager requires at least one CollisionShape3D child. "
				+ "Configure the shape, collision mask (layer 5 for WorldObject areas), "
				+ "and monitoring in the editor.");
			return;
		}

		AreaEntered += OnEntered;
		AreaExited += OnExited;
	}

	/// <summary>
	/// Returns true when a child <see cref="CollisionShape3D"/> defines interaction reach.
	/// </summary>
	private bool HasDetectionShape()
	{
		foreach (Node child in GetChildren())
		{
			if (child is CollisionShape3D)
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>
	/// Re-evaluates which nearby world object should have focus.
	/// </summary>
	/// <param name="delta">Physics frame length in seconds (unused).</param>
	public override void _PhysicsProcess(double delta)
	{
		Refresh();
	}

	// ── Public API ────────────────────────────────────────

	/// <summary>
	/// Force-removes an object from tracking (e.g. after pickup or destruction).
	/// </summary>
	/// <param name="wo">The world object to drop from the nearby list and focus.</param>
	public void Purge(WorldObject wo)
	{
		_nearby.Remove(wo);
		if (Focused == wo)
		{
			Focused = null;
			EmitSignal(SignalName.FocusChanged);
		}
	}

	// ── Internals ─────────────────────────────────────────

	/// <summary>
	/// Picks the closest forward-facing <see cref="WorldObject"/> from the overlap list.
	/// </summary>
	private void Refresh()
	{
		WorldObject best = null;
		float bestScore = float.MaxValue;

		Vector3 origin = _player.GlobalPosition + Vector3.Up;
		Vector3 fwd = -_player.GlobalTransform.Basis.Z;
		fwd.Y = 0f;
		if (fwd.LengthSquared() < 0.0001f) fwd = Vector3.Forward;
		fwd = fwd.Normalized();

		float maxRad = Mathf.DegToRad(MaxAngleDeg);

		for (int i = _nearby.Count - 1; i >= 0; i--)
		{
			WorldObject wo = _nearby[i];
			if (!IsInstanceValid(wo)) { _nearby.RemoveAt(i); continue; }

			Vector3 toObj = wo.GlobalPosition - origin;
			toObj.Y = 0f;
			float dist = toObj.Length();
			if (dist < 0.01f) { best = wo; break; }

			float angle = fwd.AngleTo(toObj / dist);
			if (angle > maxRad) continue;

			float score = dist + angle * 0.5f;
			if (score < bestScore) { bestScore = score; best = wo; }
		}

		if (best != Focused)
		{
			Focused = best;
			EmitSignal(SignalName.FocusChanged);
		}
	}

	/// <summary>
	/// Tracks a world object that entered this manager's detection volume.
	/// </summary>
	/// <param name="area">The overlapping area (expected to be a <see cref="WorldObject"/>).</param>
	private void OnEntered(Area3D area)
	{
		if (area is WorldObject wo) _nearby.Add(wo);
	}

	/// <summary>
	/// Removes a world object that left the detection volume and clears focus if needed.
	/// </summary>
	/// <param name="area">The overlapping area that exited.</param>
	private void OnExited(Area3D area)
	{
		if (area is WorldObject wo)
		{
			_nearby.Remove(wo);
			if (Focused == wo)
			{
				Focused = null;
				EmitSignal(SignalName.FocusChanged);
			}
		}
	}
}
