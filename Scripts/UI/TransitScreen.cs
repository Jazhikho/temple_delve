using Godot;
using System.Threading.Tasks;

/// <summary>
/// Full-screen overlay that fades to black, displays authored travel text,
/// then fades back out after the destination scene has loaded.
/// Instantiated and driven by SiteManager during travel.
/// </summary>
public partial class TransitScreen : CanvasLayer
{
    [Export] public float FadeDuration { get; set; } = 0.8f;
    [Export] public float TextFadeDuration { get; set; } = 0.4f;
    [Export] public float HoldDuration { get; set; } = 2.0f;

    private ColorRect _fadeRect;
    private Label _travelLabel;

    public override void _Ready()
    {
        _fadeRect = GetNode<ColorRect>("FadeRect");
        _travelLabel = GetNode<Label>("TravelLabel");

        _fadeRect.Color = new Color(0, 0, 0, 0);
        _travelLabel.Modulate = new Color(1, 1, 1, 0);
    }

    /// <summary>
    /// Fades the screen to black and displays the travel text.
    /// Returns after the hold duration has elapsed.
    /// </summary>
    /// <param name="travelText">Authored transit beat text to display.</param>
    public async Task PlayTransitIn(string travelText)
    {
        _travelLabel.Text = travelText;

        Tween fadeTween = CreateTween();
        fadeTween.TweenProperty(_fadeRect, "color:a", 1.0f, FadeDuration);
        await ToSignal(fadeTween, Tween.SignalName.Finished);

        Tween textInTween = CreateTween();
        textInTween.TweenProperty(_travelLabel, "modulate:a", 1.0f, TextFadeDuration);
        await ToSignal(textInTween, Tween.SignalName.Finished);

        await ToSignal(GetTree().CreateTimer(HoldDuration), SceneTreeTimer.SignalName.Timeout);
    }

    /// <summary>
    /// Fades the travel text out, then fades the screen from black back to clear.
    /// </summary>
    public async Task PlayTransitOut()
    {
        Tween textOutTween = CreateTween();
        textOutTween.TweenProperty(_travelLabel, "modulate:a", 0.0f, TextFadeDuration);
        await ToSignal(textOutTween, Tween.SignalName.Finished);

        Tween fadeOutTween = CreateTween();
        fadeOutTween.TweenProperty(_fadeRect, "color:a", 0.0f, FadeDuration);
        await ToSignal(fadeOutTween, Tween.SignalName.Finished);
    }
}