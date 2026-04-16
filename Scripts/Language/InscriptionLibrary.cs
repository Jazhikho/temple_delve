using Godot;
using Godot.Collections;

[GlobalClass]
public partial class InscriptionLibrary : Resource
{
    [Export] public Array<InscriptionData> Inscriptions { get; set; } = new();
}