using Godot;

namespace PixelFantasy.Systems;

// Lives across scene transitions. No real-time simulation or disk save in Week 04.
public partial class FarmingSession : Node
{
    public FarmingModel Farm { get; } = new();
    public ItemDefinition Seed { get; private set; }
    public ItemDefinition Crop { get; private set; }
    public bool StarterSuppliesClaimed { get; private set; }

    internal void RestoreStarterSupplies(bool claimed) => StarterSuppliesClaimed = claimed;

    public override void _Ready()
    {
        Seed = GD.Load<ItemDefinition>("res://resources/items/moonroot_seed.tres");
        Crop = GD.Load<ItemDefinition>("res://resources/items/moonroot.tres");
    }

    public bool EnsureStarterSupplies(SessionInventory session)
    {
        if (StarterSuppliesClaimed) return true;
        if (!session.Chest.TryAdd(Seed, FarmingModel.PlotCount)) return false;
        StarterSuppliesClaimed = true;
        return true;
    }
}
