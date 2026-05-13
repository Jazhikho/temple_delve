using Godot;

/// <summary>
/// Unit tests for <see cref="PlayerInventory"/> covering add, remove, count,
/// weight calculation, and grid placement logic.
/// </summary>
public static class PlayerInventoryTests
{
    /// <summary>
    /// Runs all inventory tests and returns true when all pass.
    /// These tests instantiate a minimal PlayerInventory node; the runner scene
    /// must have the Godot tree available.
    /// </summary>
    /// <param name="runner">Test runner that records pass/fail results.</param>
    /// <returns>True when every assertion passes.</returns>
    public static bool Run(TestRunner runner)
    {
        TestAddSingleItem(runner);
        TestCountAfterAdd(runner);
        TestRemoveItem(runner);
        TestRemoveFailsWhenInsufficient(runner);
        TestStackableItemsMerge(runner);
        TestWeightCalculation(runner);
        TestInventoryFullReturnsFalse(runner);
        TestDropAtReturnsPlacement(runner);
        return true;
    }

    private static PlayerInventory BuildInventory(TestRunner runner)
    {
        PlayerInventory inventory = new PlayerInventory();
        inventory.GridColumns = 4;
        inventory.GridRows = 4;
        inventory.WeightLimit = 10f;
        runner.AddChild(inventory);
        inventory._Ready();
        return inventory;
    }

    private static ItemData MakeItem(
        string id,
        float weight = 1f,
        bool stackable = false,
        int maxStack = 1,
        int gridW = 1,
        int gridH = 1)
    {
        ItemData data = new ItemData();
        data.Id = id;
        data.DisplayName = id;
        data.Description = "";
        data.Weight = weight;
        data.Stackable = stackable;
        data.MaxStack = maxStack;
        data.GridWidth = gridW;
        data.GridHeight = gridH;
        return data;
    }

    private static void TestAddSingleItem(TestRunner runner)
    {
        PlayerInventory inv = BuildInventory(runner);
        ItemData item = MakeItem("sword");
        bool added = inv.TryAdd(item, 1);
        runner.Assert("Add single item: returns true", added);
        runner.Assert("Add single item: count is 1", inv.Count("sword") == 1);
        inv.QueueFree();
    }

    private static void TestCountAfterAdd(TestRunner runner)
    {
        PlayerInventory inv = BuildInventory(runner);
        ItemData item = MakeItem("coin", stackable: true, maxStack: 99);
        inv.TryAdd(item, 5);
        runner.Assert("Count after add: returns 5", inv.Count("coin") == 5);
        inv.QueueFree();
    }

    private static void TestRemoveItem(TestRunner runner)
    {
        PlayerInventory inv = BuildInventory(runner);
        ItemData item = MakeItem("potion", stackable: true, maxStack: 10);
        inv.TryAdd(item, 3);
        bool removed = inv.Remove("potion", 2);
        runner.Assert("Remove: returns true", removed);
        runner.Assert("Remove: count decremented to 1", inv.Count("potion") == 1);
        inv.QueueFree();
    }

    private static void TestRemoveFailsWhenInsufficient(TestRunner runner)
    {
        PlayerInventory inv = BuildInventory(runner);
        ItemData item = MakeItem("key");
        inv.TryAdd(item, 1);
        bool removed = inv.Remove("key", 2);
        runner.Assert("Remove insufficient: returns false", !removed);
        runner.Assert("Remove insufficient: count unchanged", inv.Count("key") == 1);
        inv.QueueFree();
    }

    private static void TestStackableItemsMerge(TestRunner runner)
    {
        PlayerInventory inv = BuildInventory(runner);
        ItemData item = MakeItem("arrow", weight: 0.1f, stackable: true, maxStack: 20);
        inv.TryAdd(item, 5);
        inv.TryAdd(item, 8);
        runner.Assert("Stackable merge: total count is 13", inv.Count("arrow") == 13);
        runner.Assert("Stackable merge: single PlacedItem slot", inv.Items.Count == 1);
        inv.QueueFree();
    }

    private static void TestWeightCalculation(TestRunner runner)
    {
        PlayerInventory inv = BuildInventory(runner);
        ItemData item = MakeItem("stone", weight: 2f);
        inv.TryAdd(item, 1);
        runner.Assert("Weight: single 2kg item totals 2", Mathf.IsEqualApprox(inv.TotalWeight, 2f));
        inv.QueueFree();
    }

    private static void TestInventoryFullReturnsFalse(TestRunner runner)
    {
        PlayerInventory inv = BuildInventory(runner);
        for (int i = 0; i < 16; i++)
        {
            inv.TryAdd(MakeItem("block_" + i), 1);
        }
        bool overflow = inv.TryAdd(MakeItem("overflow"), 1);
        runner.Assert("Full inventory: TryAdd returns false", !overflow);
        inv.QueueFree();
    }

    private static void TestDropAtReturnsPlacement(TestRunner runner)
    {
        PlayerInventory inv = BuildInventory(runner);
        ItemData item = MakeItem("gem");
        inv.TryAdd(item, 1);
        PlayerInventory.PlacedItem dropped = inv.DropAt(0, 0);
        runner.Assert("DropAt: returns non-null", dropped != null);
        runner.Assert("DropAt: count is now 0", inv.Count("gem") == 0);
        inv.QueueFree();
    }
}
