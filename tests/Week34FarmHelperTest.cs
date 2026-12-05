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

public partial class Week34FarmHelperTest : Node
{
    private int _failures;
    private readonly string _path="user://week34_"+Guid.NewGuid().ToString("N")+".json";
    private readonly string _prefs="user://week34_prefs_"+Guid.NewGuid().ToString("N")+".json";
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
        var ex=new ExpeditionModel();var h=new FarmHelperModel();var bag=new InventoryModel(8);var farm=new FarmingModel();
        bag.TryAdd(Item("wooden_plank"),2);bag.TryAdd(Item("waystone_shard"),1);bag.TryAdd(Item("goldenwheat"),3);
        Check("TC-1200",h.Build(bag,ex)==CareResult.Unavailable&&h.Schedule(1,bag)==CareResult.Unavailable);
        ex.Restore(new(ExpeditionRoute.None,0,1));Check("TC-1201",h.Build(bag,ex)==CareResult.Success&&h.Built&&bag.Count("waystone_shard")==0&&bag.Count("wooden_plank")==0);
        var plots=new FarmPlotState[6];for(int i=0;i<5;i++)plots[i]=new(CropStage.Sprout,false);
        farm.Restore(3,plots);farm.DayAdvanced+=()=>h.Dawn(farm);
        Check("TC-1202",h.Schedule(3,bag)==CareResult.Success&&bag.Count("goldenwheat")==2&&h.Schedule(3,bag)==CareResult.AlreadyDone);
        farm.AdvanceDay();Check("TC-1203",h.Capture()==new HelperProgress(true,0,4,3)&&farm.GetPlot(0).Watered&&farm.GetPlot(2).Watered&&!farm.GetPlot(3).Watered&&!farm.GetPlot(5).Watered);
        farm.AdvanceDay();Check("TC-1204",h.Capture().LastWorkedDay==4&&!farm.GetPlot(0).Watered);
        Check("TC-1205",h.Schedule(5,bag)==CareResult.Success);farm.AdvanceDay();Check("TC-1206",farm.Weather==WeatherKind.Rainy&&h.Capture().LastWatered==0&&h.Capture().LastWorkedDay==6);
        Check("TC-1207",!FarmHelperModel.Valid(new(true,9,6,0),6,ex.Capture())&&!FarmHelperModel.Valid(new(true,0,6,4),6,ex.Capture())&&!FarmHelperModel.Valid(new(true,0,0,0),6,default));
        var save=tree.Root.GetNode<SaveSession>("SaveSession");save.ActivePath=_path;var prefs=tree.Root.GetNode<PreferenceSession>("PreferenceSession");prefs.ActivePath=_prefs;prefs.TryCommit(PlayerPreferences.Defaults with{Language="vi"});
        var npc=tree.Root.GetNode<NpcSession>("NpcSession");var inv=tree.Root.GetNode<SessionInventory>("SessionInventory");var scenes=tree.Root.GetNode<SceneManager>("SceneManager");farm=tree.Root.GetNode<FarmingSession>("FarmingSession").Farm;
        save.NewGame();tree.Root.GetNode<GameManager>("GameManager").StartGame();
        foreach(var id in new[]{MemoryClue.ForestInscription,MemoryClue.MineRecord}){npc.Memory.Discover(id);npc.Memory.Interpret(id);}
        npc.Cartography.Calibrate(npc.Memory);npc.Cartography.Survey(SurveySite.Greenwood);npc.Cartography.Survey(SurveySite.AncientMine);npc.Cartography.Chart();
        npc.Expeditions.Restore(new(ExpeditionRoute.None,0,1));h=npc.FarmHelper;farm.Restore(3,plots);
        tree.ChangeSceneToFile(GreenwoodWorld.VillagePath);await Wait(tree,scenes,GreenwoodWorld.VillagePath);
        var v=(GreenhavenWorld)tree.CurrentScene;var player=v.Entities.GetNode<PlayerController>("Player");var site=v.Entities.GetNode<Node2D>("HelperSite");var water=v.GetNode<TileMapLayer>("Environment/Water");
        Check("TC-1208",water.GetCellSourceId(water.LocalToMap(water.ToLocal(site.GlobalPosition)))==-1&&!site.GetNode<Sprite2D>("Station").Visible);
        var hud=v.GetNode<ExpeditionHud>("ExpeditionHud");player.GlobalPosition=site.GlobalPosition;
        Check("TC-1209",v.TryInteract()&&hud.IsOpen&&hud.HelperMode&&hud.GetNode<Label>("Root/Panel/Title").Text.Contains("MẦM XANH")&&hud.TryCollect()==CareResult.Unavailable);
        inv.Bag.TryAdd(Item("wooden_plank"),2);inv.Bag.TryAdd(Item("waystone_shard"),1);inv.Bag.TryAdd(Item("goldenwheat"),1);
        Check("TC-1210",hud.TryBuild()==CareResult.Success&&site.GetNode<Sprite2D>("Station").Visible&&site.GetNode<Sprite2D>("Spirit").Visible);
        Check("TC-1211",hud.TrySchedule()==CareResult.Success&&hud.TrySchedule()==CareResult.AlreadyDone);hud.Close();
        Check("TC-1212",save.TrySave("greenhaven",out _)&&save.TryRead(out var data,out _)&&data.FarmHelper.ScheduledDay==4);
        save.NewGame();Check("TC-1213",!h.Built&&save.TryRead(out data,out _)&&save.TryRestore(data)&&h.Built&&h.Capture().ScheduledDay==4);
        tree.ChangeSceneToFile("res://scenes/world/greenwood.tscn");await Wait(tree,scenes,"res://scenes/world/greenwood.tscn");
        farm.AdvanceDay();Check("TC-1214",h.Capture().LastWatered==3&&h.Capture().ScheduledDay==0&&farm.GetPlot(0).Watered&&!farm.GetPlot(4).Watered);
        tree.ChangeSceneToFile(GreenwoodWorld.VillagePath);await Wait(tree,scenes,GreenwoodWorld.VillagePath);
        v=(GreenhavenWorld)tree.CurrentScene;site=v.Entities.GetNode<Node2D>("HelperSite");farm.Restore(farm.Day,farm.CapturePlots(),1200);
        Check("TC-1215",site.GetNode<Sprite2D>("Spirit").Texture.ResourcePath.Contains("sproutling_sleep")&&site.GetNode<Sprite2D>("Station").Visible);
        Check("TC-1216",save.TrySave("greenhaven",out _)&&save.TryRead(out data,out _)&&data.FarmHelper.LastWorkedDay==4&&data.FarmHelper.LastWatered==3);
        farm.AdvanceDay();Check("TC-1217",h.Capture().LastWorkedDay==4&&npc.State.Quest==FirstFlowStage.NotStarted);
    }
    private void Check(string id,bool pass){GD.Print(id+(pass?" PASS":" FAIL"));if(!pass)_failures++;}
}
