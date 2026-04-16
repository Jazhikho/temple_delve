using Godot;

public partial class PlayerStamina : Node
{
    [ExportGroup("Stamina")]
    [Export] public float BaseMaxStamina = 100.0f;
    [Export] public float SprintDrain = 25.0f;
    [Export] public float RegenIdle = 20.0f;
    [Export] public float RegenMoving = 10.0f;
    [Export] public float JumpCostPct = 0.05f;
    [Export] public float HangDrain = 5.0f;
    [Export] public float ClimbDrain = 15.0f;

    [ExportGroup("Fatigue (max-stamina decay)")]
    [Export] public float FatiguePercentPerHour = 10.0f;
    [Export] public float MinimumMax = 10.0f;

    [Signal]
    public delegate void StaminaChangedEventHandler(
        float current, float currentMax, float baseMax);

    public float Current { get; private set; }
    public float CurrentMax { get; private set; }
    public bool HasStamina => Current > 0f;

    /// <summary>
    /// Multiplier applied to every <see cref="Drain"/> call.
    /// Inventory weight sets this to max(1, totalWeight / weightLimit).
    /// </summary>
    public float DrainMultiplier { get; set; } = 1.0f;

    public override void _Ready()
    {
        CurrentMax = BaseMaxStamina;
        Current = CurrentMax;
    }

    public override void _Process(double delta)
    {
        float dt = (float)delta;

        // Slow fatigue decay of the cap
        float perSec = BaseMaxStamina * (FatiguePercentPerHour / 100f) / 3600f;
        CurrentMax = Mathf.Max(CurrentMax - perSec * dt, MinimumMax);
        if (Current > CurrentMax)
        {
            Current = CurrentMax;
        }

        EmitSignal(SignalName.StaminaChanged, Current, CurrentMax, BaseMaxStamina);
    }

    /// <summary>
    /// Reduces current stamina. The amount is scaled by <see cref="DrainMultiplier"/>.
    /// </summary>
    /// <param name="amount">Base stamina cost before multiplier.</param>
    public void Drain(float amount)
    {
        Current = Mathf.Max(Current - amount * DrainMultiplier, 0f);
    }

    /// <summary>
    /// Restores current stamina. Not affected by <see cref="DrainMultiplier"/>.
    /// </summary>
    /// <param name="amount">Stamina to add, capped at <see cref="CurrentMax"/>.</param>
    public void Regen(float amount)
    {
        Current = Mathf.Min(Current + amount, CurrentMax);
    }

    public void SpendJump()
    {
        Drain(BaseMaxStamina * JumpCostPct);
    }

    public void Rest()
    {
        CurrentMax = BaseMaxStamina;
        Current = CurrentMax;
    }

    /// <summary>
    /// Applies restored stamina values from a save. Clamps to current bounds.
    /// </summary>
    /// <param name="savedCurrent">Saved current stamina.</param>
    /// <param name="savedCurrentMax">Saved fatigue-adjusted maximum.</param>
    public void ApplySaveState(float savedCurrent, float savedCurrentMax)
    {
        CurrentMax = Mathf.Clamp(savedCurrentMax, MinimumMax, BaseMaxStamina);
        Current = Mathf.Clamp(savedCurrent, 0f, CurrentMax);
        EmitSignal(SignalName.StaminaChanged, Current, CurrentMax, BaseMaxStamina);
    }
}
