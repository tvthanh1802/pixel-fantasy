using Godot;

namespace PixelFantasy.Systems;

public enum CraftResult { Success, MissingMaterials, BackpackFull, AlreadyOwned, Unavailable }

// Optional crafting prototype. Stable item IDs live in the existing save inventory.
public sealed class CraftingModel
{
    private sealed record Ingredient(string Id,int Count);
    private sealed record RecipeSpec(string Output,Ingredient[] Inputs);
    public const string WandId = "watering_wand";
    public const int RecipeCount = 8;
    private readonly ItemStack[][] _costs;
    private readonly ItemStack[] _outputs;
    private readonly InventoryModel _bag, _chest;
    private readonly MasteryModel _mastery;
    public CraftingModel(InventoryModel bag, InventoryModel chest,MasteryModel mastery=null)
    {
        _bag=bag;_chest=chest;_mastery=mastery;
        ItemDefinition Load(string id) => GD.Load<ItemDefinition>($"res://resources/items/{id}.tres");
        var specs=GameplayData.Read<RecipeSpec[]>("crafting.json");
        if(specs.Length!=RecipeCount)throw new System.InvalidOperationException("Recipe IDs changed");
        _costs=System.Array.ConvertAll(specs,s=>System.Array.ConvertAll(s.Inputs,i=>new ItemStack(Load(i.Id),i.Count)));
        _outputs=System.Array.ConvertAll(specs,s=>new ItemStack(Load(s.Output),1));
    }
    public ItemStack Output(int index) => _outputs[index];
    public bool EfficientRefining => _mastery?.Rank(MasteryKind.Gathering)>=2;
    public ItemStack[] Costs(int index) => index==6&&EfficientRefining ? new[]{_costs[index][0]} : (ItemStack[])_costs[index].Clone();
    public CraftResult Preview(int index, int quantity = 1) => Execute(index,false,quantity);
    public int MaximumCraftable(int index)
    {
        if(index<0||index>=RecipeCount)return 0;
        // Space may only become available once input stacks are consumed.
        int limit=index>=2&&index!=6?1:99;
        foreach(var cost in Costs(index))limit=System.Math.Min(limit,_bag.Count(cost.Item.Id)/cost.Quantity);
        for(int quantity=limit;quantity>0;quantity--)
            if(Preview(index,quantity)==CraftResult.Success)return quantity;
        return 0;
    }
    public CraftResult Craft(int index, int quantity = 1) => Execute(index,true,quantity);
    private CraftResult Execute(int index,bool commit,int quantity)
    {
        if(index<0||index>=RecipeCount||quantity is < 1 or > 99)return CraftResult.Unavailable;
        if(index>=2&&index!=6&&(quantity!=1||_bag.Count(_outputs[index].Item.Id)>0||_chest.Count(_outputs[index].Item.Id)>0))return CraftResult.AlreadyOwned;
        return _bag.ExchangeBatch(Costs(index),_outputs[index],quantity,commit);
    }
}
