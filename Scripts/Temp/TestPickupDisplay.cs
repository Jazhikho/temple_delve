using Godot;

/// <summary>
/// Sets the child MeshInstance3D to a coloured box at runtime.
/// Used by the generic TestPickup scene for sandbox test items.
/// </summary>
public partial class TestPickupDisplay : Node3D
{
	[Export] public Color ItemColor = Colors.White;
	[Export] public Vector3 ItemSize = new Vector3(0.2f, 0.2f, 0.2f);

	public override void _Ready()
	{
		MeshInstance3D meshNode = GetNode<MeshInstance3D>("MeshInstance3D");

		StandardMaterial3D material = new StandardMaterial3D();
		material.AlbedoColor = ItemColor;

		BoxMesh box = new BoxMesh();
		box.Size = ItemSize;
		box.Material = material;

		meshNode.Mesh = box;
	}
}
