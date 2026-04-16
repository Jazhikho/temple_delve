using Godot;

/// <summary>
/// Displays inscription discovery entries and emits selection/discovery changes for parent UI flows.
/// </summary>
public partial class LibraryPanel : PanelContainer
{
	[Export] public InscriptionLibrary Library { get; set; }
	[Export] public PlayerKnowledge Knowledge { get; set; }

	[Signal] public delegate void InscriptionChosenEventHandler(InscriptionData data);
	[Signal] public delegate void DiscoveryChangedEventHandler();

	private VBoxContainer _entries;
	private ButtonGroup _viewGroup;

	/// <summary>
	/// Builds entry rows from the configured inscription library.
	/// </summary>
	public override void _Ready()
	{
		_entries = GetNode<VBoxContainer>("%Entries");
		_viewGroup = new ButtonGroup();

		if (Library == null) return;

		foreach (var insc in Library.Inscriptions)
			_entries.AddChild(BuildRow(insc));
	}

	/// <summary>
	/// Creates one row with a discovery toggle and a selection button for an inscription.
	/// </summary>
	/// <param name="insc">Inscription data represented by the row.</param>
	/// <returns>Configured row control.</returns>
	private Control BuildRow(InscriptionData insc)
	{
		var row = new HBoxContainer();

		var found = new CheckBox
		{
			ButtonPressed = Knowledge?.IsFound(insc.Id) ?? false,
			TooltipText = "Discovered"
		};
		found.Toggled += on =>
		{
			Knowledge?.SetFound(insc.Id, on);
			EmitSignal(SignalName.DiscoveryChanged);
		};

		var open = new Button
		{
			Text = insc.Title,
			ToggleMode = true,
			ButtonGroup = _viewGroup,
			SizeFlagsHorizontal = SizeFlags.ExpandFill
		};
		open.Pressed += () => EmitSignal(SignalName.InscriptionChosen, insc);

		row.AddChild(found);
		row.AddChild(open);
		return row;
	}
}
