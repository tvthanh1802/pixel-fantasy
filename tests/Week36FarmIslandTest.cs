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

public partial class Week36FarmIslandTest : Node
{
    private int _failures;
    private readonly string _path="user://week36_"+Guid.NewGuid().ToString("N")+".json";
    private readonly string _prefs="user://week36_prefs_"+Guid.NewGuid().ToString("N")+".json";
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
        var save=tree.Root.GetNode<SaveSession>("SaveSession");save.ActivePath=_path;var prefs=tree.Root.GetNode<PreferenceSession>("PreferenceSession");prefs.ActivePath=_prefs;prefs.TryCommit(PlayerPreferences.Defaults with{Language="vi"});
        var inv=tree.Root.GetNode<SessionInventory>("SessionInventory");var scenes=tree.Root.GetNode<SceneManager>("SceneManager");var farm=tree.Root.GetNode<FarmingSession>("FarmingSession").Farm;var npc=tree.Root.GetNode<NpcSession>("NpcSession");var h=npc.FarmHelper;
        save.NewGame();tree.Root.GetNode<GameManager>("GameManager").StartGame();
        Check("TC-1234",farm.TotalPlotCount==6&&!farm.IsValid(12)&&farm.UnlockIsland(inv.Bag,h)==CareResult.Unavailable);
        farm.UpgradeLand();inv.Bag.TryAdd(Item("copper_ingot"),2);inv.Bag.TryAdd(Item("stone_fitting"),2);farm.BuildIrrigation(inv.Bag);
        Check("TC-1235",h.Schedule(1,inv.Bag,true,farm)==CareResult.Unavailable&&farm.UnlockIsland(inv.Bag,h)==CareResult.Unavailable);
        foreach(var id in new[]{MemoryClue.ForestInscription,MemoryClue.MineRecord}){npc.Memory.Discover(id);npc.Memory.Interpret(id);}
        npc.Cartography.Calibrate(npc.Memory);npc.Cartography.Survey(SurveySite.Greenwood);npc.Cartography.Survey(SurveySite.AncientMine);npc.Cartography.Chart();
        npc.Expeditions.Restore(new(ExpeditionRoute.None,0,1));
        inv.Bag.TryAdd(Item("wooden_plank"),5);inv.Bag.TryAdd(Item("waystone_shard"),2);h.Build(inv.Bag,npc.Expeditions);
        tree.ChangeSceneToFile(GreenwoodWorld.VillagePath);await Wait(tree,scenes,GreenwoodWorld.VillagePath);
        var v=(GreenhavenWorld)tree.CurrentScene;var player=v.Entities.GetNode<PlayerController>("Player");var dock=v.Entities.GetNode<Node2D>("IslandDock");var hud=v.GetNode<FarmExpansionHud>("FarmExpansionHud");
        var water=v.GetNode<TileMapLayer>("Environment/Water");Check("TC-1236",water.GetCellSourceId(water.LocalToMap(water.ToLocal(dock.GlobalPosition)))==-1);
        player.GlobalPosition=dock.GlobalPosition;Check("TC-1237",v.TryInteract()&&hud.IsOpen&&hud.TryUnlockIsland()==CareResult.Success&&farm.TotalPlotCount==18&&farm.ActivePlotCount==12);
        Check("TC-1238",inv.Bag.Count("wooden_plank")==0&&inv.Bag.Count("waystone_shard")==0&&hud.TryUnlockIsland()==CareResult.Unavailable);hud.Close();
        Check("TC-1239",v.TryInteract());await Wait(tree,scenes,FarmIslandWorld.Path);
        var island=(FarmIslandWorld)tree.CurrentScene;player=island.Entities.GetNode<PlayerController>("Player");var map=island.GetNode<AdventureHud>("AdventureHud");var ih=island.GetNode<InventoryHud>("InventoryHud");
        Check("TC-1240",island.GetNode<TileMapLayer>("Water").GetCellSourceId(new Vector2I(0,0))>=0&&island.GetNode<TileMapLayer>("Water").GetCellSourceId(new Vector2I(13,10))==-1);
        Check("TC-1241",map.OpenJournal()&&map.GetNode<RegionMap>("Journal/RegionMap").LandmarkCount==19);map.Close();
        inv.Bag.TryAdd(Item("moonroot_seed"),6);for(int i=12;i<18;i++){player.GlobalPosition=island.Entities.GetNode<Node2D>("FarmPlot"+i).GlobalPosition;Check("TC-"+(1242+i-12),island.TryInteract()&&farm.GetPlot(i).Stage==CropStage.Sprout);}
        Check("TC-1248",farm.GetPlot(0).Stage==CropStage.Empty);
        inv.Bag.TryAdd(Item("goldenwheat"),1);player.GlobalPosition=island.Entities.GetNode<Node2D>("IslandHelper").GlobalPosition;
        Check("TC-1249",island.TryInteract()&&h.Capture().IslandTask&&!island.TryInteract());
        Check("TC-1250",save.TrySave("farmisland",out _)&&save.TryRead(out var data,out _)&&data.IslandPlots.Length==6&&data.FarmHelper.IslandTask&&SaveSession.RegionPath(data.Region)==FarmIslandWorld.Path);
        save.NewGame();Check("TC-1251",!farm.IslandUnlocked&&save.TryRead(out data,out _)&&save.TryRestore(data)&&farm.IslandUnlocked&&farm.GetPlot(17).Stage==CropStage.Sprout);
        player.GlobalPosition=island.Entities.GetNode<Node2D>("VillageExit").GlobalPosition;Check("TC-1252",island.TryInteract());await Wait(tree,scenes,GreenwoodWorld.VillagePath);
        farm.AdvanceDay();Check("TC-1253",h.Capture().LastIslandTask&&h.Capture().LastWatered==5&&!h.Capture().IslandTask&&farm.GetPlot(12).Watered&&!farm.GetPlot(17).Watered&&!farm.GetPlot(0).Watered);
        farm.AdvanceDay();Check("TC-1254",farm.GetPlot(12).Stage==CropStage.Young&&!farm.GetPlot(12).Watered&&h.Capture().LastWorkedDay==2);
        Check("TC-1255",save.TrySave("greenhaven",out _)&&save.TryRead(out data,out _)&&data.FarmHelper.LastWatered==5&&npc.State.Quest==FirstFlowStage.NotStarted);
    }
    private void Check(string id,bool pass){GD.Print(id+(pass?" PASS":" FAIL"));if(!pass)_failures++;}
}
