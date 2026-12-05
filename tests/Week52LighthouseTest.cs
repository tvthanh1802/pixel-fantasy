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

public partial class Week52LighthouseTest : Node
{
    private int _failures;
    private readonly string _path="user://week52_lighthouse_"+Guid.NewGuid().ToString("N")+".json";
    private readonly string _prefs="user://week52_lighthouse_prefs_"+Guid.NewGuid().ToString("N")+".json";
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
        var farm=new FarmingModel();var bag=new InventoryModel(12);var gather=new GatheringModel(bag);var fish=new FishingModel();
        Check("TC-1413",gather.Gather("farmisland/mooncap",1,out _,farm)==GatherResult.Unavailable&&farm.SurveyLighthouse()==CareResult.Unavailable);
        farm.Restore(1,new FarmPlotState[12],tier:LandTier.Cottage,irrigation:true,island:true);
        Check("TC-1414",gather.Gather("farmisland/mooncap",1,out int n,farm)==GatherResult.Success&&n==2&&gather.Remaining("farmisland/mooncap",1)==2);
        Check("TC-1415",gather.Gather("farmisland/mooncap",1,out _,farm)==GatherResult.Recovering);
        Check("TC-1416",gather.Gather("farmisland/crystal",1,out n,farm)==GatherResult.Success&&n==1&&gather.Remaining("farmisland/crystal",1)==4);
        farm.AdvanceDay();farm.AdvanceDay();Check("TC-1417",gather.Remaining("farmisland/mooncap",farm.Day)==0&&gather.Remaining("farmisland/crystal",farm.Day)==2);
        bag.TryAdd(Item("moonroot"),1);Check("TC-1418",new CookingModel(bag).Cook(10)==CraftResult.Success&&bag.Count("mooncap_soup")==1);
        Check("TC-1419",farm.RestoreLighthouse(bag)==CareResult.Unavailable&&farm.SurveyLighthouse()==CareResult.Success&&farm.SurveyLighthouse()==CareResult.Unavailable);
        bag.TryAdd(Item("stone_fitting"),4);Check("TC-1420",farm.RestoreLighthouse(bag)==CareResult.MissingMaterials&&bag.Count("stone_fitting")==4);
        bag.TryAdd(Item("aether_crystal"),4);Check("TC-1421",farm.RestoreLighthouse(bag)==CareResult.Success&&bag.Count("aether_crystal")==2&&farm.RestoreLighthouse(bag)==CareResult.Unavailable);
        Check("TC-1422",farm.BuildGreenhouseIrrigation(bag)==CareResult.Unavailable);
        bag.TryAdd(Item("wooden_plank"),6);bag.TryAdd(Item("copper_ingot"),5);bag.TryAdd(Item("moonroot_seed"),3);
        farm.BuildGreenhouse(bag);farm.TryPlant(18,bag,Item("moonroot_seed"));farm.TryPlant(12,bag,Item("moonroot_seed"));
        Check("TC-1423",farm.BuildGreenhouseIrrigation(bag)==CareResult.Success&&farm.GetPlot(18).Watered&&!farm.GetPlot(12).Watered&&bag.Count("aether_crystal")==0);
        Check("TC-1424",farm.TryPlant(19,bag,Item("moonroot_seed"))&&farm.GetPlot(19).Watered&&farm.BuildGreenhouseIrrigation(bag)==CareResult.Unavailable);
        farm.AdvanceDay();Check("TC-1425",farm.GetPlot(18).Stage==CropStage.Young&&farm.GetPlot(18).Watered&&farm.GetPlot(12).Stage==CropStage.Sprout);
        farm.AdvanceDay();Check("TC-1426",farm.GetPlot(18).Stage==CropStage.Mature&&!farm.GetPlot(18).Watered);
        // Reentrant inventory notification must not allow a second catch.
        bag.TryAdd(Item("wooden_plank"),2);bag.TryAdd(Item("stone_fitting"),1);bag.TryAdd(Item("goldenwheat"),2);fish.Build(farm,bag,false);
        CareResult inner=CareResult.Unavailable;int hits=0;Action observer=()=>{if(hits++==0)inner=fish.Cast(farm,bag);};bag.Changed+=observer;
        Check("TC-1427",fish.Cast(farm,bag)==CareResult.Success&&inner==CareResult.AlreadyDone&&bag.Count("goldenwheat")==1&&hits==1);bag.Changed-=observer;
        var save=tree.Root.GetNode<SaveSession>("SaveSession");save.ActivePath=_path;var prefs=tree.Root.GetNode<PreferenceSession>("PreferenceSession");prefs.ActivePath=_prefs;prefs.TryCommit(PlayerPreferences.Defaults with{Language="vi"});
        var inv=tree.Root.GetNode<SessionInventory>("SessionInventory");var scenes=tree.Root.GetNode<SceneManager>("SceneManager");farm=tree.Root.GetNode<FarmingSession>("FarmingSession").Farm;var session=tree.Root.GetNode<NpcSession>("NpcSession");
        save.NewGame();tree.Root.GetNode<GameManager>("GameManager").StartGame();Week37OrchardTest.Unlock(farm,session,inv.Bag);
        foreach(var x in new[]{("wooden_plank",6),("stone_fitting",4),("copper_ingot",5),("aether_crystal",4),("moonroot_seed",1)})inv.Bag.TryAdd(Item(x.Item1),x.Item2);
        tree.ChangeSceneToFile(FarmIslandWorld.Path);await Wait(tree,scenes,FarmIslandWorld.Path);
        var island=(FarmIslandWorld)tree.CurrentScene;var player=island.Entities.GetNode<PlayerController>("Player");var crystal=island.Entities.GetNode<Node2D>("IslandCrystal");var moon=island.Entities.GetNode<Node2D>("MooncapPatch");var light=island.Entities.GetNode<Node2D>("Lighthouse");var gh=island.Entities.GetNode<Node2D>("Greenhouse");
        player.GlobalPosition=moon.GlobalPosition;Check("TC-1428",island.TryInteract()&&!island.TryInteract()&&inv.Bag.Count("mooncap")==2);
        player.GlobalPosition=crystal.GlobalPosition;Check("TC-1429",island.TryInteract()&&inv.Bag.Count("aether_crystal")==5);
        player.GlobalPosition=light.GlobalPosition;Check("TC-1430",island.TryInteract()&&farm.LighthouseSurveyed&&light.GetNode<Sprite2D>("Ruined").Visible);
        Check("TC-1431",island.TryInteract()&&light.GetNode<Sprite2D>("Restored").Visible&&!light.GetNode<Sprite2D>("Ruined").Visible);
        player.GlobalPosition=gh.GlobalPosition;Check("TC-1432",island.TryInteract()&&farm.BuildGreenhouseIrrigation(inv.Bag)==CareResult.Success&&gh.GetNode<Sprite2D>("Emitter").Visible);
        farm.TryPlant(18,inv.Bag,Item("moonroot_seed"));farm.AdvanceDay();
        Check("TC-1433",save.TrySave("farmisland",out _)&&save.TryRead(out var data,out _)&&data.GreenhouseIrrigation&&data.LighthouseRestored&&data.GreenhousePlots[0].Watered);
        save.NewGame();Check("TC-1434",!farm.LighthouseRestored&&save.TryRead(out data,out _)&&save.TryRestore(data)&&farm.LighthouseRestored&&farm.GreenhouseIrrigation&&inv.Gathering.Remaining("farmisland/crystal",farm.Day)==3);
        var json=JsonNode.Parse(File.ReadAllText(ProjectSettings.GlobalizePath(_path)));json["LighthouseSurveyed"]=false;File.WriteAllText(ProjectSettings.GlobalizePath(_path),json.ToJsonString());
        Check("TC-1435",!save.TryRead(out _,out _)&&farm.LighthouseRestored);
    }
    private void Check(string id,bool pass){GD.Print(id+(pass?" PASS":" FAIL"));if(!pass)_failures++;}
}
