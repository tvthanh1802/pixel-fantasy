using System;
using Godot;
using PixelFantasy.Systems;
using PixelFantasy.UI;
namespace PixelFantasy.Tests;
public partial class AdvancedInventoryTest : Node
{
    public override void _Ready()
    {
        try
        {
            var bag=new InventoryModel(16);
            var wood=GD.Load<ItemDefinition>("res://resources/items/wood.tres");
            var pick=GD.Load<ItemDefinition>("res://resources/items/field_pickaxe.tres");
            var copper=GD.Load<ItemDefinition>("res://resources/items/copper_pickaxe.tres");
            Check(EquipmentComparison.Compare(copper.Id,bag).Contains("1 → 4"),"base comparison");
            Check(bag.TryAdd(pick,1)&&bag.TryAdd(wood,12),"seed inventory");
            Check(EquipmentComparison.Compare(copper.Id,bag).Contains("3 → 4"),"upgrade comparison");
            Check(bag.TryAdd(copper,1)&&EquipmentComparison.Compare(pick.Id,bag).Contains("4 → 4"),"no false downgrade");
            Check(bag.Swap(1,10),"move stack");
            var hotbar=bag.GetSlot(0);
            Check(bag.Sort(8)&&bag.GetSlot(0)==hotbar&&bag.Count(wood.Id)==12,"sort preserves hotbar and quantity");
            LocaleText.SetLanguage("vi");
            Check(EquipmentComparison.Compare(copper.Id,bag).StartsWith("Sản lượng")&&ItemPresentation.Tooltip(new ItemStack(copper,1)).Contains(LocaleText.T(EquipmentComparison.Effect(copper.Id))),"localized comparison and tooltip");
            LocaleText.SetLanguage("en");
            GD.Print("TC-ADVANCED-INVENTORY PASS");GetTree().Quit();
        }
        catch(Exception e){GD.PushError(e.ToString());GetTree().Quit(1);}
    }
    private static void Check(bool pass,string message){if(!pass)throw new Exception(message);}
}
