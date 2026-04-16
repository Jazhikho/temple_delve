using Godot;

[GlobalClass]
public partial class InscriptionData : Resource
{
    [Export] public string Id { get; set; } = "";   // stable key for PlayerKnowledge
    [Export] public string Title { get; set; } = "";
    [Export] public string[] Glyphs { get; set; } = System.Array.Empty<string>();
    [Export] public string[] ContextTags { get; set; } = System.Array.Empty<string>();
}