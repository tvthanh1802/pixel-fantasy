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

    private static string SearchKey(string value)
    {
        var result=new System.Text.StringBuilder();
        foreach(char c in value.ToLowerInvariant().Normalize(System.Text.NormalizationForm.FormD))
            if(System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c)!=System.Globalization.UnicodeCategory.NonSpacingMark)
                result.Append(c=='đ'?'d':c);
        return result.ToString();
    }
    public static bool SearchMatches(ItemDefinition item,string query)
    {
        string key=SearchKey(query.Trim());
        return SearchKey(item.Id).Contains(key)||SearchKey(item.DisplayName).Contains(key)||SearchKey(L.T(item.DisplayName)).Contains(key);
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
        if (CropCatalog.BySeed(stack.Item.Id) is CropSpec seed) text += "\n" + L.F("Watered days: {0}",seed.Days)+" · "+FieldCatalog.CropSeasons(seed);
        if (EquipmentComparison.Effect(stack.Item.Id) is string effect) text += "\n" + L.T(effect);
        return text;
    }

    public static int UnitSellValue(string id) => NpcModel.SellPrice(id);

    public static string ValueLine(ItemStack stack)
    {
        int price = UnitSellValue(stack.Item.Id);
        return price > 0
            ? L.F("Sell value: {0}c each / {1}c stack", price, (long)price * stack.Quantity)
            : L.T("No shop sell price");
    }

    public static Texture2D Icon(ItemDefinition item) => item.Icon ?? PFTheme.Icon(Category(item.Id) switch
    {
        ItemCategory.Seed or ItemCategory.Produce => PFIcon.Leaf,
        ItemCategory.Food => PFIcon.Pot,
        ItemCategory.Equipment => PFIcon.Hammer,
        ItemCategory.Collectible => PFIcon.Star,
        _ => PFIcon.Chest
    });

    public static Control TooltipCard(ItemStack item)
    {
        var panel = new PanelContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        PFTheme.Apply(panel);
        panel.TextureFilter=CanvasItem.TextureFilterEnum.Nearest;
        panel.AddThemeStyleboxOverride("panel",ManagementSkin.Frame("tooltip_frame"));
        var content = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        panel.AddChild(content);
        var header = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        content.AddChild(header);
        header.AddChild(new TextureRect { Texture = Icon(item.Item), CustomMinimumSize = new Vector2(32,32), ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered, MouseFilter = Control.MouseFilterEnum.Ignore });
        var name = new Label { Text = L.T(item.Item.DisplayName), CustomMinimumSize=new Vector2(140,0), SizeFlagsHorizontal=Control.SizeFlags.ExpandFill, AutowrapMode=TextServer.AutowrapMode.WordSmart, MouseFilter = Control.MouseFilterEnum.Ignore };
        name.AddThemeColorOverride("font_color", ColorFor(Rarity(item.Item.Id)));
        header.AddChild(name);
        foreach (string line in new[] { Summary(item), Detail(item), ValueLine(item) })
            content.AddChild(new Label { Text = line, CustomMinimumSize=new Vector2(188,0), AutowrapMode=TextServer.AutowrapMode.WordSmart, MouseFilter = Control.MouseFilterEnum.Ignore });
        return panel;
    }

    public static string Tooltip(ItemStack? stack) => stack is ItemStack item
        ? L.T(item.Item.DisplayName) + "\n" + Summary(item) + "\n" + Detail(item) + "\n" + ValueLine(item)
        : L.T("Empty slot");
}
