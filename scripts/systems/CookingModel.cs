using Godot;

namespace PixelFantasy.Systems;

public enum FoodResult { Success, FullHealth, MissingFood, Unavailable }

public readonly record struct FoodSpec(string Id, int Healing);

public sealed class CookingModel
{
    public const int RecipeCount = 12;
    private readonly InventoryModel _bag;
    private readonly ItemStack[][] _costs;
    private readonly ItemStack[] _outputs;
    public static FoodSpec? Food(string id) => id switch
    {
        "mistleaf_tea" => new FoodSpec(id,3),
        "tide_elixir" => new FoodSpec(id,5),
        "moonroot_stew" => new FoodSpec(id,2),
        "sunberry_jam" => new FoodSpec(id,3),
        "frostbloom_tea" => new FoodSpec(id,4),
        "hearth_bread" => new FoodSpec(id,3),
        "jade_tea" => new FoodSpec(id,2),
        "golden_omelet" => new FoodSpec(id,4),
        "starleaf_tonic" => new FoodSpec(id,5),
        "sunpear_juice" => new FoodSpec(id,3),
        "mooncap_soup" => new FoodSpec(id,4),
        "duck_pastry" => new FoodSpec(id,5),
        "herb_fish" => new FoodSpec(id,4),
        "meadow_cheese" => new FoodSpec(id,3),
        _ => null
    };

    public CookingModel(InventoryModel bag)
    {
        _bag = bag;
        ItemDefinition Load(string id) => GD.Load<ItemDefinition>($"res://resources/items/{id}.tres");
        var moon = Load("moonroot");
        _costs = new[] {
            new[] { new ItemStack(moon,2) },
            new[] { new ItemStack(Load("sunberry"),1), new ItemStack(moon,1) },
            new[] { new ItemStack(Load("frostbloom"),1), new ItemStack(moon,1) },
            new[] { new ItemStack(Load("wheat_flour"),1), new ItemStack(Load("wood"),1) },
            new[] { new ItemStack(Load("farm_egg"),1), new ItemStack(moon,1) },
            new[] { new ItemStack(Load("meadow_milk"),2) },
            new[] { new ItemStack(Load("silverfin"),1),new ItemStack(moon,1) },
            new[] { new ItemStack(Load("duck_egg"),1),new ItemStack(Load("wheat_flour"),1) },
            new[] {new ItemStack(Load("starleaf"),2)},
            new[] {new ItemStack(Load("sunpear"),2)},
            new[] {new ItemStack(Load("mooncap"),1),new ItemStack(moon,1)},
            new[] {new ItemStack(Load("tideflower"),1),new ItemStack(Load("sunhoney"),1)}
        };
        _outputs = new[] {
            new ItemStack(Load("moonroot_stew"),1),
            new ItemStack(Load("sunberry_jam"),1),
            new ItemStack(Load("frostbloom_tea"),1),
            new ItemStack(Load("hearth_bread"),1),
            new ItemStack(Load("golden_omelet"),1),
            new ItemStack(Load("meadow_cheese"),1),
            new ItemStack(Load("herb_fish"),1),
            new ItemStack(Load("duck_pastry"),1),
            new ItemStack(Load("starleaf_tonic"),1),
            new ItemStack(Load("sunpear_juice"),1),
            new ItemStack(Load("mooncap_soup"),1),
            new ItemStack(Load("tide_elixir"),1)
        };
    }
    public ItemStack Output(int index) => _outputs[index];
    public ItemStack[] Costs(int index) => (ItemStack[])_costs[index].Clone();
    public CraftResult Preview(int index, int quantity = 1) => Execute(index,false,quantity);
    public CraftResult Cook(int index, int quantity = 1) => Execute(index,true,quantity);
    private CraftResult Execute(int index,bool commit,int quantity) => index<0 || index>=RecipeCount || quantity is < 1 or > 99 || _bag is null
        ? CraftResult.Unavailable : _bag.ExchangeBatch(_costs[index],_outputs[index],quantity,commit);

    public static FoodResult Eat(InventoryModel bag,CombatModel combat,string id,out int restored)
    {
        restored=0;
        if (bag is null || combat is null || combat.NeedsRetreat || Food(id) is not FoodSpec spec) return FoodResult.Unavailable;
        if (bag.Count(id)<1) return FoodResult.MissingFood;
        if (combat.Health==CombatModel.MaxHealth) return FoodResult.FullHealth;
        restored=combat.Heal(spec.Healing);
        // No concurrent game-thread mutation occurs between preflight and removal.
        bag.TryRemove(id,1);
        return FoodResult.Success;
    }
}
