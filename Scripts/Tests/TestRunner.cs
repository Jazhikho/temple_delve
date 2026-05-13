using Godot;
using System;
using System.Collections.Generic;

/// <summary>
/// Autorun test harness. Attach to a Node in Scenes/Tests/TestRunner.tscn and
/// open that scene to execute all registered test suites.
/// Results are printed to the Godot output panel; failures push errors.
/// </summary>
public partial class TestRunner : Node
{
    private delegate bool TestSuite(TestRunner runner);

    private int _passed;
    private int _failed;
    private readonly List<string> _failures = new List<string>();

    /// <summary>
    /// Godot lifecycle: runs all suites then prints a summary.
    /// </summary>
    public override void _Ready()
    {
        GD.Print("=== TestRunner: starting ===");

        RunSuite("PropertyBagEntryTests", PropertyBagEntryTests.Run);
        RunSuite("PlayerInventoryTests", PlayerInventoryTests.Run);

        GD.Print($"=== TestRunner: {_passed} passed, {_failed} failed ===");

        if (_failures.Count > 0)
        {
            foreach (string failure in _failures)
            {
                GD.PushError(failure);
            }
        }

        GetTree().Quit(_failed > 0 ? 1 : 0);
    }

    /// <summary>
    /// Asserts a boolean condition and records pass/fail with a descriptive label.
    /// </summary>
    /// <param name="label">Human-readable description of what is being tested.</param>
    /// <param name="condition">The assertion to evaluate.</param>
    public void Assert(string label, bool condition)
    {
        if (condition)
        {
            GD.Print($"  PASS  {label}");
            _passed++;
        }
        else
        {
            string message = $"  FAIL  {label}";
            GD.PrintErr(message);
            _failures.Add(message);
            _failed++;
        }
    }

    private void RunSuite(string suiteName, TestSuite suite)
    {
        GD.Print($"--- Suite: {suiteName} ---");

        int failedBefore = _failed;

        try
        {
            bool result = suite(this);
            if (!result)
            {
                RecordFailure($"  FAIL  {suiteName}: suite returned false.");
            }
        }
        catch (Exception exception)
        {
            RecordFailure(
                $"  FAIL  {suiteName}: threw {exception.GetType().Name}: {exception.Message}");
        }

        if (_failed == failedBefore)
        {
            GD.Print($"--- Suite passed: {suiteName} ---");
        }
        else
        {
            GD.PrintErr($"--- Suite failed: {suiteName} ---");
        }
    }

    private void RecordFailure(string message)
    {
        GD.PrintErr(message);
        _failures.Add(message);
        _failed++;
    }
}
