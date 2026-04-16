using Godot;

public partial class Token : VBoxContainer
{
	public int Index { get; set; } = -1;
	public string Glyph { get; set; } = "";

	[Signal] public delegate void TokenSelectedEventHandler(Token token);

	private Button _btn;
	private Label _guess;

	public Button GlyphButton => _btn;

	public override void _Ready()
	{
		_btn = GetNode<Button>("%GlyphButton");
		_guess = GetNode<Label>("%GuessLabel");

		_btn.Text = Glyph;
		_btn.Toggled += pressed =>
		{
			if (pressed) EmitSignal(SignalName.TokenSelected, this);
		};
	}

	public void SetGuess(string word) =>
		_guess.Text = string.IsNullOrEmpty(word) ? "—" : word;
}
