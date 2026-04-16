using Godot;
using System.Collections.Generic;

public partial class PlayerController : CharacterBody3D
{
	[ExportGroup("Movement")]
	[Export] public float WalkSpeed = 5.0f;
	[Export] public float SprintSpeed = 9.0f;
	[Export] public float ExhaustedSprint = 7.0f;
	[Export] public float JumpVelocity = 4.5f;

	[ExportGroup("Ledge / Climb")]
	[Export] public float MaxGrabDistance = 0.6f;
	[Export] public float LedgeGrabMinHeight = 1.2f;
	[Export] public float LedgeGrabMaxHeight = 2.4f;
	[Export] public float HangTraverseSpeed = 2.0f;
	[Export] public float LedgeJumpSearchMax = 3.0f;
	[Export] public float ClimbSpeed = 2.0f;

	[ExportGroup("Parkour")]
	[Export] public float ParkourTriggerDist = 0.8f;
	[Export] public float WallRunBoost = 6.0f;
	[Export] public float WallRunMaxLedge = 3.5f;

	// ── Shared resources ──────────────────────────────────
	public PlayerStamina Stamina { get; private set; }
	public PlayerCamera Camera { get; private set; }
	public RayCast3D WallCheck { get; private set; }
	public RayCast3D LedgeCheck { get; private set; }
	public RayCast3D ParkourLow { get; private set; }
	public RayCast3D ParkourMid { get; private set; }
	public RayCast3D ParkourHigh { get; private set; }
	public CollisionShape3D Collider { get; private set; }
	public SphereShape3D ClimbProbe { get; private set; }
	public float Gravity { get; private set; }

	public PlayerInventory Inventory { get; private set; }

	public PlayerScanLibrary ScanLibrary { get; private set; }

	public InteractionManager Interaction { get; private set; }

	public Vector3 AirMomentum;
	public float GrabCooldown;

	private readonly Dictionary<string, PlayerState> _states = new();
	private PlayerState _current;

	public override void _Ready()
	{
		Gravity = (float)ProjectSettings.GetSetting("physics/3d/default_gravity");
		Stamina = GetNode<PlayerStamina>("Stamina");
		Camera = GetNode<PlayerCamera>("CameraRoot");
		Inventory = GetNode<PlayerInventory>("Inventory");
		ScanLibrary = GetNodeOrNull<PlayerScanLibrary>("ScanLibrary");
		Interaction = GetNode<InteractionManager>("InteractionManager");
		WallCheck = GetNode<RayCast3D>("WallCheck");
		LedgeCheck = GetNode<RayCast3D>("LedgeCheck");
		ParkourLow = GetNode<RayCast3D>("ParkourLow");
		ParkourMid = GetNode<RayCast3D>("ParkourMid");
		ParkourHigh = GetNode<RayCast3D>("ParkourHigh");
		Collider = GetNode<CollisionShape3D>("CollisionShape3D");
		ClimbProbe = new SphereShape3D { Radius = 0.25f };
		AddToGroup("Player");

		Inventory.WeightChanged += OnWeightChanged;

		foreach (Node child in GetNode("States").GetChildren())
		{
			if (child is PlayerState state)
			{
				state.Init(this);
				_states[child.Name] = state;
			}
		}

		ChangeState("Grounded");
	}

	public override void _PhysicsProcess(double delta)
	{
		float dt = (float)delta;
		if (GrabCooldown > 0f)
		{
			GrabCooldown -= dt;
		}
		_current?.Tick(dt);
	}

	public void ChangeState(string name)
	{
		_current?.Exit();
		_current = _states[name];
		Camera.LockBodyYaw =
			name is "Hanging" or "Climbing" or "Mantling"
				 or "Parkour" or "Examining" or "Inventory";
		_current.Enter();
	}

	public T GetState<T>(string name) where T : PlayerState
	{
		return _states[name] as T;
	}

	/// <summary>
	/// Captures a full player snapshot for persistence.
	/// </summary>
	/// <returns>Serializable player state.</returns>
	public PlayerSaveData CaptureSaveState()
	{
		PlayerSaveData data = new PlayerSaveData();
		data.Position = new Vec3Save(GlobalPosition);
		data.RotationDegrees = new Vec3Save(RotationDegrees);
		data.StaminaCurrent = Stamina.Current;
		data.StaminaCurrentMax = Stamina.CurrentMax;
		data.Inventory = Inventory.CaptureSaveState();

		if (ScanLibrary != null)
		{
			data.Scans = ScanLibrary.CaptureSaveState();
		}

		return data;
	}

	/// <summary>
	/// Applies a saved snapshot and resets motion to a safe grounded state.
	/// </summary>
	/// <param name="data">Player snapshot from disk.</param>
	public void ApplySaveState(PlayerSaveData data)
	{
		if (data == null)
		{
			return;
		}

		Stamina.ApplySaveState(data.StaminaCurrent, data.StaminaCurrentMax);
		Inventory.ApplySaveState(data.Inventory);

		if (ScanLibrary != null)
		{
			ScanLibrary.ApplySaveState(data.Scans);
		}

		Velocity = Vector3.Zero;
		AirMomentum = Vector3.Zero;

		GlobalPosition = data.Position.ToVector3();
		Vector3 savedEuler = data.RotationDegrees.ToVector3();
		RotationDegrees = new Vector3(0f, savedEuler.Y, 0f);

		ChangeState("Grounded");
	}

	/// <summary>
	/// Spawns a pickup in the world in front of the player (e.g. after dropping from inventory UI).
	/// </summary>
	/// <param name="data">Item definition for the world pickup.</param>
	/// <param name="quantity">Stack size for the pickup.</param>
	public void DropItem(ItemData data, int quantity)
	{
		if (data == null)
		{
			GD.PushError("PlayerController.DropItem: ItemData is null.");
			return;
		}

		Node currentScene = GetTree().CurrentScene;
		if (currentScene == null)
		{
			GD.PushError("PlayerController.DropItem: CurrentScene is null; cannot spawn pickup.");
			return;
		}

		WorldState worldState = GetNodeOrNull<WorldState>("/root/WorldState");
		SiteManager siteManager = GetNodeOrNull<SiteManager>("/root/SiteManager");
		if (worldState == null || siteManager == null)
		{
			GD.PushError("PlayerController.DropItem: WorldState or SiteManager autoload is missing.");
			return;
		}

		string siteId = siteManager.CurrentSiteId;
		if (string.IsNullOrEmpty(siteId))
		{
			GD.PushError(
				"PlayerController.DropItem: CurrentSiteId is empty. "
				+ "Add a SiteIdentifier to this scene or travel from a mapped site.");
			return;
		}

		Vector3 forward = -GlobalTransform.Basis.Z;
		forward.Y = 0f;
		if (forward.LengthSquared() > 0.001f)
		{
			forward = forward.Normalized();
		}
		else
		{
			forward = Vector3.Forward;
		}

		Vector3 dropPosition = GlobalPosition + forward * 1.5f;
		Vector3 rotationDegrees = new Vector3(0f, RotationDegrees.Y, 0f);
		Node3D spawned = worldState.SpawnDroppedItemLive(
			siteId,
			data,
			quantity,
			dropPosition,
			rotationDegrees,
			currentScene);
		if (spawned == null)
		{
			GD.PushError("PlayerController.DropItem: WorldState failed to spawn dropped pickup.");
		}
	}

	// ── Shared queries ────────────────────────────────────

	public bool IsWallClimbable()
	{
		return WallCheck.IsColliding()
			   && WallCheck.GetCollider() is Node n
			   && n.IsInGroup("Climbable");
	}

	public float FindLedgeY(Vector3 wallPt, Vector3 wallN, float searchUp)
	{
		PhysicsDirectSpaceState3D sp = GetWorld3D().DirectSpaceState;
		Vector3 inwards = new Vector3(wallN.X, 0f, wallN.Z) * 0.05f;
		Vector3 from = wallPt - inwards;
		from.Y = GlobalPosition.Y + searchUp;
		Vector3 to = wallPt - inwards;
		to.Y = GlobalPosition.Y;
		PhysicsRayQueryParameters3D q = PhysicsRayQueryParameters3D.Create(from, to);
		q.Exclude = new Godot.Collections.Array<Rid> { GetRid() };
		Godot.Collections.Dictionary hit = sp.IntersectRay(q);
		if (hit.Count > 0)
		{
			return ((Vector3)hit["position"]).Y;
		}
		return -1f;
	}

	/// <summary>
	/// Probes the four footprint corners of the hitbox.
	/// Returns true if any corner has no ground beneath it.
	/// </summary>
	public bool IsOnNarrowSurface()
	{
		Vector3 right = GlobalTransform.Basis.X;
		right.Y = 0f;
		right = right.Normalized();
		Vector3 fwd = -GlobalTransform.Basis.Z;
		fwd.Y = 0f;
		fwd = fwd.Normalized();

		const float hx = 0.35f;
		const float hz = 0.25f;

		Vector3 center = GlobalPosition;
		Vector3[] corners =
		{
			center + right * hx + fwd * hz,
			center + right * hx - fwd * hz,
			center - right * hx + fwd * hz,
			center - right * hx - fwd * hz,
		};

		foreach (Vector3 point in corners)
		{
			if (!ProbeDown(point))
			{
				return true;
			}
		}
		return false;
	}

	// ── Private helpers ───────────────────────────────────

	private bool ProbeDown(Vector3 from)
	{
		PhysicsDirectSpaceState3D sp = GetWorld3D().DirectSpaceState;
		from.Y += 0.1f;
		PhysicsRayQueryParameters3D q =
			PhysicsRayQueryParameters3D.Create(from, from + Vector3.Down * 0.5f);
		q.Exclude = new Godot.Collections.Array<Rid> { GetRid() };
		return sp.IntersectRay(q).Count > 0;
	}

	private void OnWeightChanged(float totalWeight, float limit)
	{
		if (limit > 0f)
		{
			Stamina.DrainMultiplier = Mathf.Max(1.0f, totalWeight / limit);
		}
		else
		{
			Stamina.DrainMultiplier = 1.0f;
		}
	}
}
