using Godot;
using PixelFantasy.Systems;
using PixelFantasy.UI;

namespace PixelFantasy.Tests;

public partial class GameplaySystemUiTest : Node
{
    public override void _Ready()
    {
        int failures = 0;
        void Check(bool condition, string name)
        {
            if (!condition) { failures++; GD.PushError(name); }
            else GD.Print("PASS: " + name);
        }

        var seed = new ItemStack(GD.Load<ItemDefinition>("res://resources/items/moonroot_seed.tres"), 2);
        var wood = new ItemStack(GD.Load<ItemDefinition>("res://resources/items/wood.tres"), 3);
        Check(InventoryHud.MatchesCategory(seed, 0), "All items");
        Check(InventoryHud.MatchesCategory(seed, (int)ItemCategory.Seed + 1), "Seed category");
        Check(!InventoryHud.MatchesCategory(wood, (int)ItemCategory.Seed + 1), "Other categories dimmed");
        Check(InventoryHud.MatchesCategory(null, (int)ItemCategory.Seed + 1), "Empty slot remains available");
        Check(ItemPresentation.Tooltip(seed).Contains("2/"), "Tooltip includes stack size");
        var before = LocaleText.Language;
        LocaleText.SetLanguage("vi");
        Check(LocaleText.T("All items") == "Tất cả", "Vietnamese filter");
        LocaleText.SetLanguage(before);
        GetTree().Quit(failures == 0 ? 0 : 1);
    }
}
