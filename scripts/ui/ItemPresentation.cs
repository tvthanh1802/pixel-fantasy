using Godot;
using PixelFantasy.Systems;
using L = PixelFantasy.Systems.LocaleText;

namespace PixelFantasy.UI;

public enum ItemRarity { Common, Uncommon, Rare }
public enum ItemCategory { Material, Seed, Produce, Food, Equipment, Collectible }

public static class ItemPresentation
{
    // Presentation tiers only; no drop probabilities, prices or save data depend on these.
    public static ItemRarity Rarity(string id) => id switch
    {
        "ancient_core" or "aether_crystal" or "waystone_shard" or "tideflower" or "tide_elixir" or "garden_charm" or "starleaf_tonic" => ItemRarity.Rare,
        "aether_lantern" or "copper_pickaxe" or "watering_wand" or "aether_thread" or "amberfin" or "sunhoney" or "mistleaf" or "mistleaf_tea" or "mooncap" or "starleaf" or "starleaf_seed" or "frostbloom" or "frostbloom_seed" or "fern_feather" or "moon_fluff" => ItemRarity.Uncommon,
        _ => ItemRarity.Common
    };

    public static ItemCategory Category(string id)
    {
        if (CropCatalog.BySeed(id).HasValue) return ItemCategory.Seed;
        if (CookingModel.Food(id).HasValue) return ItemCategory.Food;
        return id switch
        {
            "field_axe" or "field_pickaxe" or "copper_pickaxe" or "watering_wand" or "aether_lantern" or "garden_charm" => ItemCategory.Equipment,
            "moonroot" or "sunberry" or "frostbloom" or "goldenwheat" or "jadeleaf" or "starleaf" or "sunpear" or "sunhoney" or "farm_egg" or "meadow_milk" or "duck_egg" or "silverfin" or "amberfin" or "mooncap" or "tideflower" or "mistleaf" or "dunemint" => ItemCategory.Produce,
            "ancient_core" or "waystone_shard" or "fern_feather" or "moon_fluff" => ItemCategory.Collectible,
            _ => ItemCategory.Material
        };
    }

    public static Color ColorFor(ItemRarity rarity) => rarity switch
    {
        ItemRarity.Rare => new Color("d7a6ff"),
        ItemRarity.Uncommon => new Color("80e5c1"),
        _ => new Color("e8d9b8")
    };

    public static string Summary(ItemStack stack) =>
        L.T(Category(stack.Item.Id).ToString()) + " / " + L.T(Rarity(stack.Item.Id).ToString());

    public static string Detail(ItemStack stack)
    {
        string text = L.F("Stack: {0}/{1}",stack.Quantity,stack.Item.MaxStack);
        if (CookingModel.Food(stack.Item.Id) is FoodSpec food) text += "\n" + L.F("+{0} HP (F)",food.Healing);
        if (CropCatalog.BySeed(stack.Item.Id) is CropSpec seed) text += "\n" + L.F("Watered days: {0}",seed.Days);
        return text;
    }

    public static string Tooltip(ItemStack? stack) => stack is ItemStack item
        ? L.T(item.Item.DisplayName) + "\n" + Summary(item) + "\n" + Detail(item)
        : L.T("Empty slot");
}
