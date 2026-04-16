using Godot;

/// <summary>
/// A self-contained 3D orbit viewer rendered into a SubViewport.
/// Left-drag orbits around the model; mouse wheel zooms.
/// </summary>
public partial class ObjectViewer3D : SubViewportContainer
{
    [Export] public float OrbitSensitivityDegrees = 0.4f;
    [Export] public float ZoomStepFactor = 0.12f;
    [Export] public float MinOrbitDistance = 0.5f;
    [Export] public float MaxOrbitDistance = 12.0f;
    [Export] public float MinPitchDegrees = -85.0f;
    [Export] public float MaxPitchDegrees = 85.0f;
    [Export] public float DefaultOrbitDistance = 2.5f;

    private SubViewport _subViewport;
    private Camera3D _camera;
    private DirectionalLight3D _directionalLight;
    private Node3D _modelRoot;

    private float _orbitYawDegrees = 30.0f;
    private float _orbitPitchDegrees = 20.0f;
    private float _orbitDistance = 2.5f;
    private Vector3 _orbitTarget = Vector3.Zero;
    private bool _isOrbitDragging;

    public override void _Ready()
    {
        _subViewport = GetNode<SubViewport>("SubViewport");
        _camera = GetNode<Camera3D>("SubViewport/Camera");
        _directionalLight = GetNode<DirectionalLight3D>("SubViewport/DirectionalLight");
        _modelRoot = GetNode<Node3D>("SubViewport/ModelRoot");

        // Skeleton lighting; replace with an editor-configured WorldEnvironment later.
        _directionalLight.RotationDegrees = new Vector3(-45.0f, -45.0f, 0.0f);

        _orbitDistance = DefaultOrbitDistance;
        UpdateCameraTransform();
    }

    /// <summary>
    /// Replaces the current model with a single MeshInstance3D using the given mesh.
    /// Passing null clears the viewer.
    /// </summary>
    public void LoadMesh(Mesh mesh)
    {
        ClearModel();

        if (mesh == null)
        {
            return;
        }

        MeshInstance3D meshInstance = new MeshInstance3D();
        meshInstance.Mesh = mesh;
        _modelRoot.AddChild(meshInstance);

        FrameOnMesh(mesh);
    }

    /// <summary>
    /// Replaces the current model with an instance of the given scene.
    /// </summary>
    public void LoadScene(PackedScene scene)
    {
        ClearModel();

        if (scene == null)
        {
            return;
        }

        Node instance = scene.Instantiate();
        _modelRoot.AddChild(instance);
        ResetView();
    }

    /// <summary>
    /// Removes any loaded model from the viewer.
    /// </summary>
    public void ClearModel()
    {
        foreach (Node child in _modelRoot.GetChildren())
        {
            child.QueueFree();
        }
    }

    /// <summary>
    /// Resets orbit angles and distance to defaults without changing the loaded model.
    /// </summary>
    public void ResetView()
    {
        _orbitYawDegrees = 30.0f;
        _orbitPitchDegrees = 20.0f;
        _orbitDistance = DefaultOrbitDistance;
        _orbitTarget = Vector3.Zero;
        UpdateCameraTransform();
    }

    public override void _GuiInput(InputEvent inputEvent)
    {
        if (inputEvent is InputEventMouseButton mouseButton)
        {
            HandleMouseButton(mouseButton);
        }
        else if (inputEvent is InputEventMouseMotion mouseMotion)
        {
            HandleMouseMotion(mouseMotion);
        }
    }

    private void HandleMouseButton(InputEventMouseButton mouseButton)
    {
        if (mouseButton.ButtonIndex == MouseButton.Left)
        {
            _isOrbitDragging = mouseButton.Pressed;
            AcceptEvent();
        }
        else if (mouseButton.ButtonIndex == MouseButton.WheelUp && mouseButton.Pressed)
        {
            ApplyZoom(-1);
            AcceptEvent();
        }
        else if (mouseButton.ButtonIndex == MouseButton.WheelDown && mouseButton.Pressed)
        {
            ApplyZoom(1);
            AcceptEvent();
        }
    }

    private void HandleMouseMotion(InputEventMouseMotion mouseMotion)
    {
        if (!_isOrbitDragging)
        {
            return;
        }

        _orbitYawDegrees -= mouseMotion.Relative.X * OrbitSensitivityDegrees;
        _orbitPitchDegrees += mouseMotion.Relative.Y * OrbitSensitivityDegrees;
        _orbitPitchDegrees = Mathf.Clamp(_orbitPitchDegrees, MinPitchDegrees, MaxPitchDegrees);

        UpdateCameraTransform();
        AcceptEvent();
    }

    private void ApplyZoom(int direction)
    {
        float step = _orbitDistance * ZoomStepFactor;
        _orbitDistance = Mathf.Clamp(_orbitDistance + step * direction, MinOrbitDistance, MaxOrbitDistance);
        UpdateCameraTransform();
    }

    private void FrameOnMesh(Mesh mesh)
    {
        Aabb bounds = mesh.GetAabb();
        _orbitTarget = bounds.GetCenter();

        float largestExtent = Mathf.Max(bounds.Size.X, Mathf.Max(bounds.Size.Y, bounds.Size.Z));
        if (largestExtent <= 0.0f)
        {
            _orbitDistance = DefaultOrbitDistance;
        }
        else
        {
            _orbitDistance = Mathf.Clamp(largestExtent * 2.0f, MinOrbitDistance, MaxOrbitDistance);
        }

        _orbitYawDegrees = 30.0f;
        _orbitPitchDegrees = 20.0f;
        UpdateCameraTransform();
    }

    private void UpdateCameraTransform()
    {
        float yawRad = Mathf.DegToRad(_orbitYawDegrees);
        float pitchRad = Mathf.DegToRad(_orbitPitchDegrees);

        float horizontal = Mathf.Cos(pitchRad);
        Vector3 offset = new Vector3(
            horizontal * Mathf.Sin(yawRad),
            Mathf.Sin(pitchRad),
            horizontal * Mathf.Cos(yawRad)
        ) * _orbitDistance;

        _camera.GlobalPosition = _orbitTarget + offset;
        _camera.LookAt(_orbitTarget, Vector3.Up);
    }
}