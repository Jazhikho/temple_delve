using Godot;
using Godot.Collections;

[GlobalClass]
public partial class Lexicon : Resource
{
    [Export] public Array<LexiconEntry> Entries { get; set; } = new();
}