/// <summary>
/// High-level audio contexts the game can request. The AudioManager maps each
/// value to an <see cref="AudioStateConfig"/> from the <see cref="AudioStateLibrary"/>.
/// </summary>
public enum AudioState
{
    Silence = 0,
    Explore = 1,
    Menu = 2
}
