using Godot;
using System.Collections.Generic;

/// <summary>
/// Autoload: cross-site gameplay flag store. Values survive travel, persist in
/// SaveData.Flags, and emit FlagChanged so systems can react without polling.
/// </summary>
public partial class WorldFlags : Node
{
    [Signal]
    public delegate void FlagChangedEventHandler(string flagName);

    private readonly Dictionary<string, Variant> _flags = new Dictionary<string, Variant>();

    /// <summary>
    /// Returns true when the named flag exists.
    /// </summary>
    /// <param name="flagName">Flag key.</param>
    /// <returns>True when present.</returns>
    public bool Has(string flagName)
    {
        return _flags.ContainsKey(flagName);
    }

    /// <summary>
    /// Reads a bool flag with optional default.
    /// </summary>
    /// <param name="flagName">Flag key.</param>
    /// <param name="defaultValue">Value when missing.</param>
    /// <returns>Stored bool or default.</returns>
    public bool GetBool(string flagName, bool defaultValue = false)
    {
        if (_flags.TryGetValue(flagName, out Variant value))
        {
            return value.AsBool();
        }

        return defaultValue;
    }

    /// <summary>
    /// Reads an int flag with optional default.
    /// </summary>
    /// <param name="flagName">Flag key.</param>
    /// <param name="defaultValue">Value when missing.</param>
    /// <returns>Stored int or default.</returns>
    public int GetInt(string flagName, int defaultValue = 0)
    {
        if (_flags.TryGetValue(flagName, out Variant value))
        {
            return value.AsInt32();
        }

        return defaultValue;
    }

    /// <summary>
    /// Reads a float flag with optional default.
    /// </summary>
    /// <param name="flagName">Flag key.</param>
    /// <param name="defaultValue">Value when missing.</param>
    /// <returns>Stored float or default.</returns>
    public float GetFloat(string flagName, float defaultValue = 0f)
    {
        if (_flags.TryGetValue(flagName, out Variant value))
        {
            return (float)value.AsDouble();
        }

        return defaultValue;
    }

    /// <summary>
    /// Reads a string flag with optional default.
    /// </summary>
    /// <param name="flagName">Flag key.</param>
    /// <param name="defaultValue">Value when missing.</param>
    /// <returns>Stored string or default.</returns>
    public string GetString(string flagName, string defaultValue = "")
    {
        if (_flags.TryGetValue(flagName, out Variant value))
        {
            return value.AsString();
        }

        return defaultValue;
    }

    /// <summary>
    /// Stores a bool flag.
    /// </summary>
    /// <param name="flagName">Flag key.</param>
    /// <param name="value">Value to store.</param>
    public void SetBool(string flagName, bool value)
    {
        SetVariant(flagName, value);
    }

    /// <summary>
    /// Stores an int flag.
    /// </summary>
    /// <param name="flagName">Flag key.</param>
    /// <param name="value">Value to store.</param>
    public void SetInt(string flagName, int value)
    {
        SetVariant(flagName, value);
    }

    /// <summary>
    /// Stores a float flag.
    /// </summary>
    /// <param name="flagName">Flag key.</param>
    /// <param name="value">Value to store.</param>
    public void SetFloat(string flagName, float value)
    {
        SetVariant(flagName, value);
    }

    /// <summary>
    /// Stores a string flag.
    /// </summary>
    /// <param name="flagName">Flag key.</param>
    /// <param name="value">Value to store.</param>
    public void SetString(string flagName, string value)
    {
        SetVariant(flagName, value);
    }

    /// <summary>
    /// Removes a single flag if present.
    /// </summary>
    /// <param name="flagName">Flag key.</param>
    public void Unset(string flagName)
    {
        if (_flags.Remove(flagName))
        {
            EmitSignal(SignalName.FlagChanged, flagName);
        }
    }

    /// <summary>
    /// Clears every flag without emitting per-key signals.
    /// </summary>
    public void ResetAll()
    {
        _flags.Clear();
    }

    /// <summary>
    /// Serializes all flags for SaveData.Flags.
    /// </summary>
    /// <returns>Typed property bag snapshot.</returns>
    public Dictionary<string, PropertyBagEntry> BuildSnapshot()
    {
        Dictionary<string, PropertyBagEntry> snapshot = new Dictionary<string, PropertyBagEntry>();
        foreach (KeyValuePair<string, Variant> pair in _flags)
        {
            snapshot[pair.Key] = PropertyBagEntry.FromVariant(pair.Value);
        }

        return snapshot;
    }

    /// <summary>
    /// Replaces all flags from a loaded save snapshot.
    /// </summary>
    /// <param name="snapshot">Flags deserialized from disk.</param>
    public void RestoreFromSnapshot(Dictionary<string, PropertyBagEntry> snapshot)
    {
        _flags.Clear();
        if (snapshot == null)
        {
            return;
        }

        foreach (KeyValuePair<string, PropertyBagEntry> pair in snapshot)
        {
            _flags[pair.Key] = pair.Value.ToVariant();
        }
    }

    private void SetVariant(string flagName, Variant value)
    {
        _flags[flagName] = value;
        EmitSignal(SignalName.FlagChanged, flagName);
    }
}
