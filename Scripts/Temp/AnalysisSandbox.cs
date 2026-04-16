using Godot;

/// <summary>
/// Test harness that populates dummy inventory items and scans (with primitive
/// stand-in meshes and location tags), then initializes the workstation.
/// </summary>
public partial class AnalysisSandbox : Control
{
	private PlayerInventory _inventory;
	private PlayerScanLibrary _scanLibrary;
	private AnalysisWorkstation _workstation;

	public override void _Ready()
	{
		_inventory = GetNode<PlayerInventory>("PlayerInventory");
		_scanLibrary = GetNode<PlayerScanLibrary>("PlayerScanLibrary");
		_workstation = GetNode<AnalysisWorkstation>("AnalysisWorkstation");

		PopulateTestData();
		_workstation.Initialize(_inventory, _scanLibrary);
	}

	private void PopulateTestData()
	{
		ImageTexture redIcon = CreateSolidColorTexture(new Color(0.80f, 0.25f, 0.20f));
		ImageTexture blueIcon = CreateSolidColorTexture(new Color(0.25f, 0.45f, 0.85f));
		ImageTexture greenIcon = CreateSolidColorTexture(new Color(0.20f, 0.65f, 0.30f));
		ImageTexture yellowIcon = CreateSolidColorTexture(new Color(0.90f, 0.80f, 0.20f));
		ImageTexture purpleIcon = CreateSolidColorTexture(new Color(0.60f, 0.30f, 0.75f));
		ImageTexture tealIcon = CreateSolidColorTexture(new Color(0.20f, 0.70f, 0.70f));

		_inventory.TryAdd(new ItemData { Id = "artifact_clay_tablet", DisplayName = "Clay Tablet", Description = "An ancient clay tablet with cuneiform writing.", Icon = redIcon, GridWidth = 1, GridHeight = 1, Weight = 0.1f, Stackable = false, MaxStack = 1 });
		_inventory.TryAdd(new ItemData { Id = "artifact_bronze_ring", DisplayName = "Bronze Ring", Description = "A corroded bronze ring with unknown engravings.", Icon = blueIcon, GridWidth = 1, GridHeight = 1, Weight = 0.1f, Stackable = false, MaxStack = 1 });
		_inventory.TryAdd(new ItemData { Id = "artifact_obsidian_shard", DisplayName = "Obsidian Shard", Description = "A razor-sharp shard of volcanic glass.", Icon = greenIcon, GridWidth = 1, GridHeight = 1, Weight = 0.1f, Stackable = false, MaxStack = 1 });

		_scanLibrary.Add(
			"scan_wall_relief",
			"Wall Relief Scan",
			"3D scan of the northern wall relief.",
			yellowIcon,
			CreateColoredMesh(new BoxMesh { Size = new Vector3(1.0f, 1.4f, 0.2f) }, new Color(0.90f, 0.80f, 0.20f)),
			"Hall of Pillars – North Wall");

		_scanLibrary.Add(
			"scan_floor_mosaic",
			"Floor Mosaic Scan",
			"3D scan of the entrance mosaic.",
			purpleIcon,
			CreateColoredMesh(new CylinderMesh { TopRadius = 0.8f, BottomRadius = 0.8f, Height = 0.1f }, new Color(0.60f, 0.30f, 0.75f)),
			"Antechamber – Floor");

		_scanLibrary.Add(
			"scan_pillar_glyphs",
			"Pillar Glyph Scan",
			"3D scan of glyphs on the central pillar.",
			tealIcon,
			CreateColoredMesh(new PrismMesh { Size = new Vector3(0.8f, 1.6f, 0.8f) }, new Color(0.20f, 0.70f, 0.70f)),
			"Hall of Pillars – Central Column");

		_scanLibrary.Add(
			"scan_burial_urn",
			"Burial Urn Scan",
			"3D scan of a sealed ceramic urn.",
			redIcon,
			CreateColoredMesh(new SphereMesh { Radius = 0.5f, Height = 1.0f }, new Color(0.80f, 0.25f, 0.20f)),
			"Lower Crypt – Niche 3");
	}

	/// <summary>
	/// Wraps a primitive mesh with a simple albedo material so stand-ins are visually distinct.
	/// </summary>
	private Mesh CreateColoredMesh(PrimitiveMesh primitiveMesh, Color albedo)
	{
		StandardMaterial3D material = new StandardMaterial3D();
		material.AlbedoColor = albedo;
		primitiveMesh.Material = material;
		return primitiveMesh;
	}

	private ImageTexture CreateSolidColorTexture(Color color)
	{
		Image image = Image.CreateEmpty(64, 64, false, Image.Format.Rgba8);
		image.Fill(color);
		return ImageTexture.CreateFromImage(image);
	}
}
