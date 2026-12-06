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
        Check(InventoryHud.MatchesSearch(seed,"MOONROOT"), "Search case insensitive");
        Check(!InventoryHud.MatchesSearch(wood,"moonroot"), "Search excludes unrelated item");
        Check(InventoryHud.MatchesSearch(null,"moonroot"), "Search preserves empty targets");
        var bag = new InventoryModel(4);
        var chest = new InventoryModel(1);
        var material = new ItemDefinition {Id="test_wood",DisplayName="Test wood",MaxStack=10};
        bag.TryAdd(material,10);
        bag.TryAdd(material,6);
        bag.TryAdd(seed.Item,2);
        chest.TryAdd(material,7);
        int changes=0;
        bag.Changed+=()=>changes++;
        chest.Changed+=()=>changes++;
        Check(bag.TransferMatchingTo(chest,1)==3, "Quick store fits partial stack");
        Check(bag.GetSlot(0)?.Quantity==10 && bag.Count(material.Id)==13 && chest.Count(material.Id)==10, "Hotbar and total conserved");
        Check(bag.Count(seed.Item.Id)==2 && changes==2, "Unmatched items stay and notifications are committed once");
        Check(bag.TransferMatchingTo(chest,1)==0 && changes==2, "Full chest no mutation");
        Check(bag.TransferMatchingTo(bag)==0, "Cannot transfer to self");
        var before = LocaleText.Language;
        LocaleText.SetLanguage("vi");
        Check(LocaleText.T("All items") == "Tất cả", "Vietnamese filter");
        LocaleText.SetLanguage(before);
        GetTree().Quit(failures == 0 ? 0 : 1);
    }
}
