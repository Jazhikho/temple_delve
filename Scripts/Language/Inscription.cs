using Godot;

public partial class Inscription : HBoxContainer
{
	[Export] public PackedScene TokenScene { get; set; }
	[Export] public PlayerKnowledge Knowledge { get; set; }

	[Signal] public delegate void SelectionChangedEventHandler(int tokenIndex, string glyph);

	private ButtonGroup _group;
	private Token _selected;

	public override void _Ready()
	{
		_group = new ButtonGroup { AllowUnpress = true };
	}

	// Connected from LibraryPanel.InscriptionChosen in Main.tscn
	public void LoadInscription(InscriptionData data)
	{
		foreach (var c in GetChildren()) c.QueueFree();
		_selected = null;

		if (data == null || TokenScene == null) return;

		for (int i = 0; i < data.Glyphs.Length; i++)
		{
			var glyph = data.Glyphs[i];
			var token = TokenScene.Instantiate<Token>();
			token.Index = i;
			token.Glyph = glyph;
			AddChild(token);

			token.GlyphButton.ButtonGroup = _group;
			token.SetGuess(Knowledge?.GetGuess(glyph));
			token.TokenSelected += OnTokenSelected;
		}
	}

	private void OnTokenSelected(Token t)
	{
		_selected = t;
		EmitSignal(SignalName.SelectionChanged, t.Index, t.Glyph);
	}

	// Connected from CandidatePanel.CandidateChosen in Main.tscn
	public void CommitGuess(string word)
	{
		if (_selected == null) return;
		_selected.SetGuess(word);
		Knowledge?.SetGuess(_selected.Glyph, word);
	}
}
