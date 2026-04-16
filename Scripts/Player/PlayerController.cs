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

		Node3D dropRoot = new Node3D();
		dropRoot.Name = "Dropped_" + data.Id;

		MeshInstance3D meshInstance = new MeshInstance3D();
		StandardMaterial3D material = new StandardMaterial3D();
		uint hash = (uint)data.Id.GetHashCode();
		float hue = (hash % 360) / 360f;
		material.AlbedoColor = Color.FromHsv(hue, 0.45f, 0.7f);

		float visualX = data.GridWidth * 0.1f;
		float visualY = Mathf.Max(data.GridHeight, data.GridWidth) * 0.05f;
		float visualZ = data.GridHeight * 0.1f;
		BoxMesh boxMesh = new BoxMesh();
		boxMesh.Size = new Vector3(visualX, visualY, visualZ);
		boxMesh.Material = material;
		meshInstance.Mesh = boxMesh;
		meshInstance.Position = new Vector3(0f, visualY * 0.5f, 0f);
		dropRoot.AddChild(meshInstance);

		PickupItem pickup = new PickupItem();
		pickup.Data = data;
		pickup.Quantity = quantity;
		pickup.RemoveParentOnPickup = true;

		CollisionShape3D interactShape = new CollisionShape3D();
		SphereShape3D sphere = new SphereShape3D();
		sphere.Radius = 0.8f;
		interactShape.Shape = sphere;
		pickup.AddChild(interactShape);
		dropRoot.AddChild(pickup);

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

		dropRoot.GlobalPosition = GlobalPosition + forward * 1.5f;
		currentScene.AddChild(dropRoot);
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
