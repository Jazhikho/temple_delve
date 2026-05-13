using Godot;

/// <summary>
/// Unit tests for <see cref="PropertyBagEntry"/> round-trip serialization.
/// Covers every supported Variant type and invalid-input guards.
/// </summary>
public static class PropertyBagEntryTests
{
    /// <summary>
    /// Runs all tests against the provided runner and returns true when all pass.
    /// </summary>
    /// <param name="runner">Test runner that records pass/fail results.</param>
    /// <returns>True when every assertion passes.</returns>
    public static bool Run(TestRunner runner)
    {
        TestBoolRoundTrip(runner);
        TestIntRoundTrip(runner);
        TestInt64RoundTrip(runner);
        TestFloatRoundTrip(runner);
        TestStringRoundTrip(runner);
        TestVector3RoundTrip(runner);
        TestBoolFalseRoundTrip(runner);
        TestUnknownTypeDefaultsToString(runner);
        TestVector3WrongPartCountReturnsZero(runner);
        return true;
    }

    private static void TestBoolRoundTrip(TestRunner runner)
    {
        PropertyBagEntry entry = PropertyBagEntry.FromVariant(true);
        runner.Assert("Bool true: Type is 'bool'", entry.Type == PropertyBagEntry.TypeBool);
        runner.Assert("Bool true: Value is 'true'", entry.Value == "true");
        Variant back = entry.ToVariant();
        runner.Assert("Bool true: round-trip value", back.AsBool() == true);
    }

    private static void TestBoolFalseRoundTrip(TestRunner runner)
    {
        PropertyBagEntry entry = PropertyBagEntry.FromVariant(false);
        runner.Assert("Bool false: Value is 'false'", entry.Value == "false");
        runner.Assert("Bool false: round-trip value", entry.ToVariant().AsBool() == false);
    }

    private static void TestIntRoundTrip(TestRunner runner)
    {
        int original = 42;
        PropertyBagEntry entry = PropertyBagEntry.FromVariant(original);
        runner.Assert("Int: Type is 'int'", entry.Type == PropertyBagEntry.TypeInt);
        Variant back = entry.ToVariant();
        runner.Assert("Int: round-trip value", back.AsInt32() == original);
    }

    private static void TestInt64RoundTrip(TestRunner runner)
    {
        long original = (long)int.MaxValue + 5L;
        PropertyBagEntry entry = PropertyBagEntry.FromVariant(original);
        runner.Assert("Int64: Type is 'int'", entry.Type == PropertyBagEntry.TypeInt);
        Variant back = entry.ToVariant();
        runner.Assert("Int64: round-trip value", back.AsInt64() == original);
    }

    private static void TestFloatRoundTrip(TestRunner runner)
    {
        float original = 3.14f;
        PropertyBagEntry entry = PropertyBagEntry.FromVariant(original);
        runner.Assert("Float: Type is 'float'", entry.Type == PropertyBagEntry.TypeFloat);
        Variant back = entry.ToVariant();
        runner.Assert("Float: round-trip within epsilon",
            Mathf.Abs(back.AsSingle() - original) < 0.0001f);
    }

    private static void TestStringRoundTrip(TestRunner runner)
    {
        string original = "hello_world";
        PropertyBagEntry entry = PropertyBagEntry.FromVariant(original);
        runner.Assert("String: Type is 'string'", entry.Type == PropertyBagEntry.TypeString);
        runner.Assert("String: round-trip value", entry.ToVariant().AsString() == original);
    }

    private static void TestVector3RoundTrip(TestRunner runner)
    {
        Vector3 original = new Vector3(1.5f, -2.0f, 3.75f);
        PropertyBagEntry entry = PropertyBagEntry.FromVariant(original);
        runner.Assert("Vector3: Type is 'vector3'", entry.Type == PropertyBagEntry.TypeVector3);
        Vector3 back = entry.ToVariant().AsVector3();
        runner.Assert("Vector3: X round-trip", Mathf.Abs(back.X - original.X) < 0.0001f);
        runner.Assert("Vector3: Y round-trip", Mathf.Abs(back.Y - original.Y) < 0.0001f);
        runner.Assert("Vector3: Z round-trip", Mathf.Abs(back.Z - original.Z) < 0.0001f);
    }

    private static void TestUnknownTypeDefaultsToString(TestRunner runner)
    {
        PropertyBagEntry entry = new PropertyBagEntry();
        entry.Type = "unknown_type";
        entry.Value = "fallback";
        Variant back = entry.ToVariant();
        runner.Assert("Unknown type: falls back to string value",
            back.AsString() == "fallback");
    }

    private static void TestVector3WrongPartCountReturnsZero(TestRunner runner)
    {
        PropertyBagEntry entry = new PropertyBagEntry();
        entry.Type = PropertyBagEntry.TypeVector3;
        entry.Value = "1.0,2.0";
        Variant back = entry.ToVariant();
        runner.Assert("Vector3 bad format: returns Vector3.Zero",
            back.AsVector3() == Vector3.Zero);
    }
}
