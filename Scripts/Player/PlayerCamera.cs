using Godot;

public partial class PlayerCamera : Node3D
{
	[Export] public float MouseSensitivity = 0.003f;
	[Export] public float PitchMin = -60.0f;
	[Export] public float PitchMax = 60.0f;
	[Export] public float DragSpeed = 8.0f;

	/// Set by the controller while hanging/climbing.
	public bool LockBodyYaw = false;

	private Node3D _body;
	private Node3D _pivot;
	private float _yawOffset;

	public override void _Ready()
	{
		_body = GetParent<Node3D>();
		_pivot = GetNode<Node3D>("CameraPivot");
		Input.MouseMode = Input.MouseModeEnum.Captured;
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (@event is InputEventMouseMotion mm
			&& Input.MouseMode == Input.MouseModeEnum.Captured)
		{
			if (!LockBodyYaw)
				_body.RotateY(-mm.Relative.X * MouseSensitivity);

			_pivot.RotateX(-mm.Relative.Y * MouseSensitivity);
			Vector3 r = _pivot.Rotation;
			r.X = Mathf.Clamp(r.X, Mathf.DegToRad(PitchMin), Mathf.DegToRad(PitchMax));
			_pivot.Rotation = r;
		}

		if (@event.IsActionPressed("ui_cancel"))
			Input.MouseMode = Input.MouseModeEnum.Visible;
		else if (@event is InputEventMouseButton mb && mb.Pressed
				 && Input.MouseMode != Input.MouseModeEnum.Captured)
			Input.MouseMode = Input.MouseModeEnum.Captured;
	}

	public override void _Process(double delta)
	{
		if (Mathf.Abs(_yawOffset) > 0.001f)
		{
			_yawOffset = Mathf.Lerp(
				_yawOffset, 0f, 1f - Mathf.Exp(-DragSpeed * (float)delta));
			if (Mathf.Abs(_yawOffset) < 0.001f) _yawOffset = 0f;
		}
		Rotation = new Vector3(0f, _yawOffset, 0f);
	}

	/// Snap body yaw but let the camera catch up smoothly.
	public void SetBodyYaw(float newYaw)
	{
		float d = Mathf.Wrap(newYaw - _body.Rotation.Y + Mathf.Pi, 0f, Mathf.Tau) - Mathf.Pi;
		_yawOffset -= d;
		_body.Rotation = new Vector3(0f, newYaw, 0f);
	}
}
