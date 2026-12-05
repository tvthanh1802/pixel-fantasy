using Godot;
namespace PixelFantasy.Systems;

public sealed class MillModel
{
    private readonly InventoryModel _bag;
    private readonly ItemStack[] _cost;
    private readonly ItemStack _flour;
    public MillModel(InventoryModel bag)
    {
        _bag=bag;
        _cost=new[]{new ItemStack(GD.Load<ItemDefinition>("res://resources/items/goldenwheat.tres"),2)};
        _flour=new ItemStack(GD.Load<ItemDefinition>("res://resources/items/wheat_flour.tres"),1);
    }
    public CraftResult Preview()=>_bag.Exchange(_cost,_flour,false);
    public CraftResult Grind()=>_bag.Exchange(_cost,_flour,true);
}
