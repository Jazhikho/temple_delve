using Godot;
using Godot.Collections;

/// <summary>
/// Shared resource holding everything the player has learned during a session:
/// glyph-to-word guesses and inscription discovery records.
/// Loaded as a singleton .tres so all systems read the same live state.
/// Emits KnowledgeChanged whenever guesses or found entries are mutated.
/// </summary>
[GlobalClass]
public partial class PlayerKnowledge : Resource
{
    /// <summary>Maps glyph identifier strings to the player's current word guesses.</summary>
    [Export] public Dictionary Guesses { get; set; } = new();

    /// <summary>InscriptionData.Id values the player has discovered.</summary>
    [Export] public Array<string> Found { get; set; } = new();

    [Signal] public delegate void KnowledgeChangedEventHandler();

    /// <summary>
    /// Returns the player's current guess for a glyph, or null when none has been made.
    /// </summary>
    /// <param name="glyph">Glyph identifier key.</param>
    /// <returns>Guessed word string, or null.</returns>
    public string GetGuess(string glyph)
    {
        if (Guesses.TryGetValue(glyph, out Variant v))
        {
            return (string)v;
        }
        return null;
    }

    /// <summary>
    /// Stores or replaces the player's guess for a glyph and emits KnowledgeChanged.
    /// </summary>
    /// <param name="glyph">Glyph identifier key.</param>
    /// <param name="word">Guessed translation.</param>
    public void SetGuess(string glyph, string word)
    {
        Guesses[glyph] = word;
        EmitSignal(SignalName.KnowledgeChanged);
    }

    /// <summary>
    /// Returns true when the given inscription ID has been discovered.
    /// </summary>
    /// <param name="id">InscriptionData.Id to check.</param>
    /// <returns>True when the inscription is in the Found list.</returns>
    public bool IsFound(string id)
    {
        return Found.Contains(id);
    }

    /// <summary>
    /// Adds or removes an inscription ID from the Found list and emits KnowledgeChanged.
    /// </summary>
    /// <param name="id">InscriptionData.Id to update.</param>
    /// <param name="found">True to add, false to remove.</param>
    public void SetFound(string id, bool found)
    {
        if (found && !Found.Contains(id))
        {
            Found.Add(id);
        }

        if (!found)
        {
            Found.Remove(id);
        }

        EmitSignal(SignalName.KnowledgeChanged);
    }
}
