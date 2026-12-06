using System.Collections.Generic;
using Godot;

namespace PixelFantasy.Systems;

// Autoload: scene transitions preserve inventory and collected identifiers, but not disk saves.
public partial class SessionInventory : Node
{
    public const int LegacyCapacity=16,BagCapacity=32,ChestCapacity=48;
    public InventoryModel Bag { get; } = new(BagCapacity);
    public InventoryModel Chest { get; } = new(ChestCapacity);
    public GatheringModel Gathering {get;}
    public SessionInventory()=>Gathering=new GatheringModel(Bag);
    public ManagementProgress Management { get; } = new();
    private readonly HashSet<string> _collected = new();

    internal string[] CaptureCollected() => new List<string>(_collected).ToArray();

    internal void RestoreCollected(string[] ids)
    {
        _collected.Clear();
        foreach (string id in ids) _collected.Add(id);
    }

    public bool IsCollected(string pickupId) => _collected.Contains(pickupId);

    public bool TryCollect(string pickupId, ItemDefinition item, int quantity)
    {
        if (string.IsNullOrWhiteSpace(pickupId) || !Bag.CanAdd(item, quantity) ||
            !_collected.Add(pickupId)) return false;
        if (Bag.TryAdd(item, quantity)) return true;
        _collected.Remove(pickupId);
        return false;
    }
}
