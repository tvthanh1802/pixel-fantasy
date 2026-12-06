using System;
using Godot;
using PixelFantasy.Systems;
namespace PixelFantasy.Tests;
public partial class ManagementUiTest : Node
{
    public override void _Ready()
    {
        try
        {
            var bag=new InventoryModel(16);var chest=new InventoryModel(16);
            var wood=GD.Load<ItemDefinition>("res://resources/items/wood.tres");
            Check(bag.TryAdd(wood,12),"add");Check(bag.TrySplit(0,bag,8,5),"split");
            Check(bag.GetSlot(0)?.Quantity==7&&bag.GetSlot(8)?.Quantity==5,"conserve");
            Check(!bag.TrySplit(8,chest,0,5)&&chest.Count(wood.Id)==0,"reject entire split");
            Check(bag.TrySplit(8,chest,0,2)&&bag.Count(wood.Id)+chest.Count(wood.Id)==12,"cross split");
            var m=new ManagementProgress();m.Toggle(wood.Id);m.Visit("greenwood");
            var copy=new ManagementProgress();copy.Restore(m.Favorites(),m.Visited("greenhaven"),"greenhaven");
            Check(copy.IsFavorite(wood.Id)&&Array.IndexOf(copy.Visited("greenhaven"),"greenwood")>=0,"metadata");
            Check(bag.TransferMatchingTo(chest,0,id=>!copy.IsFavorite(id))==0,"favorite protected");
            var npc=new NpcModel();npc.Credit(10);npc.Debit(3);Check(npc.Income==10&&npc.Expenses==3,"ledger");
            GD.Print("TC-MANAGEMENT PASS");GetTree().Quit();
        }catch(Exception e){GD.PushError(e.ToString());GetTree().Quit(1);}
    }
    private static void Check(bool pass,string label){if(!pass)throw new Exception(label);}
}
