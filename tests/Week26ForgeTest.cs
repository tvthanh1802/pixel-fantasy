using System;
using System.IO;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using Godot;
using PixelFantasy.Core;
using PixelFantasy.Player;
using PixelFantasy.Systems;
using PixelFantasy.UI;
using PixelFantasy.World;

namespace PixelFantasy.Tests;

public partial class Week26ForgeTest : Node
{
    private int _failures;
    private readonly string _path="user://week26_"+Guid.NewGuid().ToString("N")+".json";
    private readonly string _prefs="user://week26_prefs_"+Guid.NewGuid().ToString("N")+".json";
    public override void _Ready(){ProcessMode=ProcessModeEnum.Always;CallDeferred(MethodName.Run);}
    private async void Run()
    {
        var tree=GetTree();
        try{if(tree.CurrentScene==this)tree.CurrentScene=null;await Cases(tree);}
        catch(Exception ex){_failures++;GD.PushError(ex.ToString());}
        finally
        {
            foreach(string suffix in new[]{"",".bak",".tmp",".bak.tmp"})File.Delete(ProjectSettings.GlobalizePath(_path+suffix));
            File.Delete(ProjectSettings.GlobalizePath(_prefs));tree.Quit(_failures==0?0:1);
        }
    }
    private async Task Wait(SceneTree tree,SceneManager scenes,string path)
    {
        for(int i=0;i<240;i++){await ToSignal(tree,SceneTree.SignalName.ProcessFrame);if(tree.CurrentScene?.SceneFilePath==path&&!scenes.IsTransitioning)return;}
        throw new Exception("Scene transition timed out: "+path);
    }
    private async Task Cases(SceneTree tree)
    {
        ItemDefinition Item(string id)=>GD.Load<ItemDefinition>($"res://resources/items/{id}.tres");
        var bag=new InventoryModel(2);var chest=new InventoryModel(4);var craft=new CraftingModel(bag,chest);
        Check("TC-1012",CraftingModel.RecipeCount==8&&craft.Output(6).Item.Id=="copper_ingot"&&craft.Output(7).Item.Id==GatheringModel.CopperPickaxeId);
        Check("TC-1013",craft.Preview(6)==CraftResult.MissingMaterials&&craft.Craft(7)==CraftResult.MissingMaterials);
        bag.TryAdd(Item("copper_ore"),3);bag.TryAdd(Item("wood"),2);
        Check("TC-1014",craft.Preview(6)==CraftResult.BackpackFull&&craft.Craft(6)==CraftResult.BackpackFull&&bag.Count("copper_ore")==3&&bag.Count("wood")==2);
        bag.TryRemove("copper_ore",1);
        Check("TC-1015",craft.Craft(6)==CraftResult.Success&&bag.Count("copper_ingot")==1&&bag.Count("wood")==1);
        bag=new InventoryModel(8);craft=new CraftingModel(bag,chest);bag.TryAdd(Item("copper_ore"),4);bag.TryAdd(Item("wood"),2);bag.TryAdd(Item("wooden_plank"),1);
        Check("TC-1016",craft.Craft(6)==CraftResult.Success&&craft.Craft(6)==CraftResult.Success&&bag.Count("copper_ingot")==2);
        var gather=new GatheringModel(bag);
        Check("TC-1017",gather.Yield(GatherKind.Copper)==1&&gather.Yield(GatherKind.Wood)==1);
        bag.TryAdd(Item("field_pickaxe"),1);Check("TC-1018",gather.Yield(GatherKind.Stone)==3);
        Check("TC-1019",craft.Craft(7)==CraftResult.Success&&bag.Count("copper_ingot")==0&&bag.Count("wooden_plank")==0);
        Check("TC-1020",gather.Yield(GatherKind.Copper)==4&&gather.Yield(GatherKind.Aether)==4&&gather.Yield(GatherKind.Stone)==4&&gather.Yield(GatherKind.Wood)==1);
        Check("TC-1021",craft.Craft(7)==CraftResult.AlreadyOwned);
        int slot=System.Linq.Enumerable.First(System.Linq.Enumerable.Range(0,bag.Capacity),i=>bag.GetSlot(i)?.Item.Id==GatheringModel.CopperPickaxeId);
        Check("TC-1022",bag.TryTransferTo(slot,chest,1)&&craft.Craft(7)==CraftResult.AlreadyOwned&&gather.Yield(GatherKind.Copper)==3);
        var save=tree.Root.GetNode<SaveSession>("SaveSession");save.ActivePath=_path;var prefs=tree.Root.GetNode<PreferenceSession>("PreferenceSession");prefs.ActivePath=_prefs;prefs.TryCommit(PlayerPreferences.Defaults with{Language="vi"});
        var inv=tree.Root.GetNode<SessionInventory>("SessionInventory");var scenes=tree.Root.GetNode<SceneManager>("SceneManager");save.NewGame();tree.Root.GetNode<GameManager>("GameManager").StartGame();
        inv.Bag.TryAdd(Item("copper_ore"),6);inv.Bag.TryAdd(Item("wood"),3);inv.Bag.TryAdd(Item("wooden_plank"),1);
        tree.ChangeSceneToFile(GreenwoodWorld.VillagePath);await Wait(tree,scenes,GreenwoodWorld.VillagePath);
        var village=(GreenhavenWorld)tree.CurrentScene;var player=village.Entities.GetNode<PlayerController>("Player");var forge=village.Entities.GetNode<StaticBody2D>("Forge");var hud=village.GetNode<CraftingHud>("CraftingHud");
        var water=village.GetNode<TileMapLayer>("Environment/Water");
        Check("TC-1023",forge.GetNode<Sprite2D>("Sprite2D").Texture!=null&&forge.GetNode<CollisionShape2D>("Collider").Shape!=null&&water.GetCellSourceId(water.LocalToMap(water.ToLocal(forge.GlobalPosition)))==-1);
        player.GlobalPosition=forge.GlobalPosition;
        Check("TC-1024",village.TryInteract()&&hud.IsOpen&&hud.Page==2&&player.InputLocked);
        Check("TC-1025",hud.TryCraft(0)==CraftResult.Unavailable&&hud.GetNode<Label>("Root/Panel/Recipe6").Visible);
        Check("TC-1026",hud.TryCraft(6)==CraftResult.Success&&hud.TryCraft(6)==CraftResult.Success&&hud.TryCraft(6)==CraftResult.Success);
        Check("TC-1027",hud.TryCraft(7)==CraftResult.Success&&inv.Bag.Count("copper_ingot")==1&&inv.Bag.Count(GatheringModel.CopperPickaxeId)==1);
        Check("TC-1028",hud.TryCraft(7)==CraftResult.AlreadyOwned);
        hud.SetPage(3);Check("TC-1029",hud.Page==2);hud.Close();
        Check("TC-1030",!hud.IsOpen&&!player.InputLocked&&save.TrySave("greenhaven",out _));
        save.NewGame();Check("TC-1031",inv.Bag.Count(GatheringModel.CopperPickaxeId)==0);
        Check("TC-1032",save.TryRead(out var snap,out _)&&save.TryRestore(snap)&&inv.Bag.Count("copper_ingot")==1&&inv.Bag.Count(GatheringModel.CopperPickaxeId)==1);
        tree.ChangeSceneToFile(AncientMineWorld.Path);await Wait(tree,scenes,AncientMineWorld.Path);
        Check("TC-1033",inv.Gathering.Gather("ancientmine/copper1",1,out int q)==GatherResult.Success&&q==4&&inv.Bag.Count("copper_ore")==4);
        Check("TC-1034",inv.Gathering.Gather("ancientmine/copper1",1,out _)==GatherResult.Recovering);
        Check("TC-1035",inv.Gathering.Gather("ancientmine/aether",1,out q)==GatherResult.Success&&q==4);
    }
    private void Check(string id,bool pass){GD.Print(id+(pass?" PASS":" FAIL"));if(!pass)_failures++;}
}
