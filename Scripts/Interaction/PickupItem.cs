using Godot;

/// <summary>
/// An item the player can collect into their grid inventory.
/// Requires an <see cref="ItemData"/> resource assigned to <see cref="Data"/>.
/// </summary>
[GlobalClass]
public partial class PickupItem : WorldObject
{
	[Export] public ItemData Data;
	[Export] public int Quantity = 1;

	/// <summary>If true, QueueFree the parent node instead of just this Area3D.</summary>
	[Export] public bool RemoveParentOnPickup = true;

	public override string ActionVerb => "Pick up";
	public override bool HasAction => true;

	public override void _Ready()
	{
		base._Ready();
		if (Data != null)
		{
			DisplayName = Data.DisplayName;
			Description = Data.Description;
		}
	}

	public override void Act(PlayerController player)
	{
		if (Data == null)
		{
			GD.PushError("PickupItem.Act: No ItemData assigned to " + Name);
			return;
		}

		bool added = player.Inventory.TryAdd(Data, Quantity);
		if (!added)
		{
			return;
		}

		player.Interaction.Purge(this);

		PersistentObject persistentObject = FindPersistentObjectOnPickupRoot();
		if (persistentObject != null)
		{
			persistentObject.MarkRemoved();
		}

		if (RemoveParentOnPickup)
		{
			GetParent().QueueFree();
		}
		else
		{
			QueueFree();
		}
	}

	/// <summary>
	/// Finds a PersistentObject sibling under the same world root as this pickup.
	/// </summary>
	/// <returns>The component, or null when the scene has no persistence marker.</returns>
	private PersistentObject FindPersistentObjectOnPickupRoot()
	{
		Node parent = GetParent();
		if (parent == null)
		{
			return null;
		}

		foreach (Node child in parent.GetChildren())
		{
			if (child is PersistentObject persistentObject)
			{
				return persistentObject;
			}
		}

		return null;
	}
}