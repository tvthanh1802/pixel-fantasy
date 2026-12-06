using Godot;

namespace PixelFantasy.Systems;

public enum CraftResult { Success, MissingMaterials, BackpackFull, AlreadyOwned, Unavailable }

// Optional crafting prototype. Stable item IDs live in the existing save inventory.
public sealed class CraftingModel
{
    public const string WandId = "watering_wand";
    public const int RecipeCount = 8;
    private readonly ItemStack[][] _costs;
    private readonly ItemStack[] _outputs;
    private readonly InventoryModel _bag, _chest;
    public CraftingModel(InventoryModel bag, InventoryModel chest)
    {
        _bag=bag;_chest=chest;
        ItemDefinition Load(string id) => GD.Load<ItemDefinition>($"res://resources/items/{id}.tres");
        var wood=Load("wood");var stone=Load("stone");var plank=Load("wooden_plank");
        var fitting=Load("stone_fitting");var wand=Load(WandId);var axe=Load(GatheringModel.AxeId);var pick=Load(GatheringModel.PickaxeId);var copper=Load("copper_ore");var crystal=Load("aether_crystal");var lantern=Load("aether_lantern");var ingot=Load("copper_ingot");var reinforced=Load(GatheringModel.CopperPickaxeId);
        _costs=new[]{new[]{new ItemStack(wood,2)},new[]{new ItemStack(stone,2)},new[]{new ItemStack(plank,1),new ItemStack(fitting,1)},new[]{new ItemStack(plank,1),new ItemStack(fitting,1)},new[]{new ItemStack(plank,1),new ItemStack(fitting,1)},new[]{new ItemStack(copper,2),new ItemStack(crystal,1)},new[]{new ItemStack(copper,2),new ItemStack(wood,1)},new[]{new ItemStack(ingot,2),new ItemStack(plank,1)}};
        _outputs=new[]{new ItemStack(plank,1),new ItemStack(fitting,1),new ItemStack(wand,1),new ItemStack(axe,1),new ItemStack(pick,1),new ItemStack(lantern,1),new ItemStack(ingot,1),new ItemStack(reinforced,1)};
    }
    public ItemStack Output(int index) => _outputs[index];
    public ItemStack[] Costs(int index) => (ItemStack[])_costs[index].Clone();
    public CraftResult Preview(int index, int quantity = 1) => Execute(index,false,quantity);
    public int MaximumCraftable(int index)
    {
        if(index<0||index>=RecipeCount)return 0;
        // Space may only become available once input stacks are consumed.
        int limit=index>=2&&index!=6?1:99;
        foreach(var cost in _costs[index])limit=System.Math.Min(limit,_bag.Count(cost.Item.Id)/cost.Quantity);
        for(int quantity=limit;quantity>0;quantity--)
            if(Preview(index,quantity)==CraftResult.Success)return quantity;
        return 0;
    }
    public CraftResult Craft(int index, int quantity = 1) => Execute(index,true,quantity);
    private CraftResult Execute(int index,bool commit,int quantity)
    {
        if(index<0||index>=RecipeCount||quantity is < 1 or > 99)return CraftResult.Unavailable;
        if(index>=2&&index!=6&&(quantity!=1||_bag.Count(_outputs[index].Item.Id)>0||_chest.Count(_outputs[index].Item.Id)>0))return CraftResult.AlreadyOwned;
        return _bag.ExchangeBatch(_costs[index],_outputs[index],quantity,commit);
    }
}
