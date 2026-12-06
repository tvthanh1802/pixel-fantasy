using Godot;
using PixelFantasy.Systems;

namespace PixelFantasy.World;

public partial class ResourcePickup : Node2D
{
    [Export] public string PickupId { get; set; } = string.Empty;
    [Export] public ItemDefinition Item { get; set; }
    [Export(PropertyHint.Range, "1,99,1")] public int Quantity { get; set; } = 1;

    public bool IsAvailable(SessionInventory inventory) =>
        !IsQueuedForDeletion() && !string.IsNullOrWhiteSpace(PickupId) &&
        Item is not null && Quantity > 0 && !inventory.IsCollected(PickupId);

    public bool TryCollect(SessionInventory inventory)
    {
        if (!IsAvailable(inventory) || !inventory.TryCollect(PickupId, Item, Quantity)) return false;
        if(GetParent() is Node2D parent)
        {
            var badge=new PickupBadge{Item=Item,Quantity=Quantity,Name="PickupBadge"};
            parent.AddChild(badge);badge.GlobalPosition=GlobalPosition;
        }
        Hide();
        QueueFree();
        return true;
    }
}
