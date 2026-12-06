using System.Collections.Generic;
using Godot;

namespace PixelFantasy.UI;

// Stable node IDs determine visual roles; never use translated text to identify actions.
public static class AetherButtonSkin
{
    public const string Primary = "AetherPrimary", Secondary = "AetherSecondary", Danger = "AetherDanger", Selected = "AetherSelected";
    private static Texture2D _iconAtlas;
    private static readonly Dictionary<int, AtlasTexture> Icons = new();

    public static string Role(string name) => name switch
    {
        "NewGame" or "Continue" or "Resume" or "Apply" or "Confirm" or "Save" or "Next" or "Reel" or "Claim" or "Collect" or "QuickInteract" or "QuickEat" or "QuickAttack" or "QuickPulse" or "QuickDodge" or "QuickWard" or "Strike" or "BuyDunemint" => Primary,
        "Quit" => Danger,
        "Settings" or "Close" or "Cancel" or "Back" or "Previous" or "ShopPrev" or "ShopBack" or "BagPrev" or "ChestPrev" or "Defaults" or "Menu" or "Recover" or "AutoRecovery" or "Atlas" => Secondary,
        _ => ""
    };

    private static int IconIndex(string name) => name switch
    {
        "Continue" or "Resume" or "Next" => 0,
        "NewGame" => 1,
        "Settings" or "HubMenu" => 2,
        "Quit" => 3,
        "Save" => 4,
        "QuickBag" or "Inventory" => 5,
        "Apply" or "Confirm" => 6,
        "Back" or "Cancel" or "Previous" or "ShopPrev" or "ShopBack" => 7,
        "Map" or "Atlas" => 8,
        "Memory" or "Journal" => 9,
        "QuickInteract" => 10,
        "QuickEat" => 11,
        "QuickPulse" => 12,
        "Close" => 13,
        "Home" => 14,
        _ => -1
    };

    public static void Apply(Button button)
    {
        if (button is OptionButton or CheckButton or CheckBox) return;
        string name = button.Name.ToString();
        string role = Role(name);
        if (role.Length > 0 && button.ThemeTypeVariation.ToString().Length == 0)
            button.ThemeTypeVariation = role;

        int index = IconIndex(name);
        // Small page buttons retain their full text space. The bag explicitly has a one-letter label.
        if (index < 0 || button.Icon != null ||
            (button.Size.X < 100 && name is not ("QuickBag" or "QuickInteract" or "Map" or "HubMenu"))) return;
        _iconAtlas ??= GD.Load<Texture2D>("res://assets/sprites/ui/aether/icon_atlas.png");
        if (!Icons.TryGetValue(index, out AtlasTexture icon))
        {
            icon = new AtlasTexture { Atlas = _iconAtlas, Region = new Rect2(index * 12, 0, 12, 12) };
            Icons.Add(index, icon);
        }
        button.Icon = icon;
        button.ExpandIcon = false;
        button.IconAlignment = HorizontalAlignment.Left;
    }
}
