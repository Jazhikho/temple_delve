using Godot;
using Godot.Collections;

[GlobalClass]
public partial class PlayerKnowledge : Resource
{
    // glyph -> guessed word
    [Export] public Dictionary Guesses { get; set; } = new();
    // InscriptionData.Id values the player has discovered
    [Export] public Array<string> Found { get; set; } = new();

    [Signal] public delegate void KnowledgeChangedEventHandler();

    public string GetGuess(string glyph) =>
        Guesses.TryGetValue(glyph, out var v) ? (string)v : null;

    public void SetGuess(string glyph, string word)
    {
        Guesses[glyph] = word;
        EmitSignal(SignalName.KnowledgeChanged);
    }

    public bool IsFound(string id) => Found.Contains(id);

    public void SetFound(string id, bool found)
    {
        if (found && !Found.Contains(id)) Found.Add(id);
        if (!found) Found.Remove(id);
        EmitSignal(SignalName.KnowledgeChanged);
    }
}