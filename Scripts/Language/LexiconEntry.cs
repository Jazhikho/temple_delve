using Godot;

[GlobalClass]
public partial class LexiconEntry : Resource
{
    [Export] public string Word { get; set; } = "";
    [Export] public string[] Tags { get; set; } = System.Array.Empty<string>();
}