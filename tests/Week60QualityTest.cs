using System;
using System.IO;
using System.Linq;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using Godot;
using PixelFantasy.Core;
using PixelFantasy.Player;
using PixelFantasy.Systems;
using PixelFantasy.UI;
using PixelFantasy.World;

namespace PixelFantasy.Tests;

public partial class Week60QualityTest : Node
{
    private int _failures;
    private readonly string _path="user://week60_quality_"+Guid.NewGuid().ToString("N")+".json";
    private readonly string _prefs="user://week60_quality_prefs_"+Guid.NewGuid().ToString("N")+".json";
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
        var music=new MusicCrossfade();
        Check("TC-V74-Q-01",music.Request("village",AudioManager.LicensedTrackPath("village")));
        foreach(string scene in new[]{"greenwood","ancient_mine","seed_study","mill_interior"})
        {
            var track=AudioManager.SelectTrack(scene+".tscn",720,false);
            Check("TC-V74-Q-"+scene,!music.Request(track,AudioManager.LicensedTrackPath(track)));
        }
        Check("TC-V74-Q-02",music.Advance(MusicCrossfade.FadeSeconds)&&!music.StartLatest()&&music.Track=="village");
        var tracks=CozyScore.Tracks.Append("caravan").Select(AudioManager.LicensedTrackPath).Distinct().ToArray();
        Check("TC-V74-Q-03",tracks.Length==6&&tracks.All(path=>ResourceLoader.Exists(path)&&path.EndsWith(".ogg")));

        ItemDefinition Item(string id)=>GD.Load<ItemDefinition>($"res://resources/items/{id}.tres");
        var save=tree.Root.GetNode<SaveSession>("SaveSession");save.ActivePath=_path;
        var inv=tree.Root.GetNode<SessionInventory>("SessionInventory");
        var scenes=tree.Root.GetNode<SceneManager>("SceneManager");var farm=tree.Root.GetNode<FarmingSession>("FarmingSession").Farm;
        var session=tree.Root.GetNode<NpcSession>("NpcSession");save.NewGame();
        var wood=Item("wood");var stone=Item("stone");
        Check("TC-1438",inv.Bag.Capacity==32&&inv.Chest.Capacity==48);
        Check("TC-1439",inv.Bag.TryAdd(wood,17*wood.MaxStack)&&inv.Bag.GetSlot(16)!=null);
        Check("TC-1440",inv.Chest.TryAdd(stone,33*stone.MaxStack)&&inv.Chest.GetSlot(32)!=null);
        Check("TC-1441",save.TrySave("greenhaven",out _)&&save.TryRead(out var data,out _)&&data.Bag.Length==32&&data.Chest.Length==48);
        save.NewGame();Check("TC-1442",save.TryRead(out data,out _)&&save.TryRestore(data)&&inv.Bag.Count("wood")==17*wood.MaxStack&&inv.Chest.Count("stone")==33*stone.MaxStack);
        save.NewGame();inv.Bag.TryAdd(wood,1);inv.Chest.TryAdd(stone,2);save.TrySave("greenhaven",out _);
        string path=ProjectSettings.GlobalizePath(_path);var json=JsonNode.Parse(File.ReadAllText(path));
        foreach(string key in new[]{"Bag","Chest"}){var a=json[key].AsArray();while(a.Count>16)a.RemoveAt(a.Count-1);}
        File.WriteAllText(path,json.ToJsonString());save.NewGame();
        Check("TC-1443",save.TryRead(out data,out _)&&save.TryRestore(data)&&inv.Bag.Count("wood")==1&&inv.Chest.Count("stone")==2&&inv.Bag.GetSlot(16)==null);
        json["Bag"].AsArray().RemoveAt(15);File.WriteAllText(path,json.ToJsonString());Check("TC-1444",!save.TryRead(out _,out _));
        var bag=new InventoryModel(32);bag.TryAdd(wood,10);bag.TryAdd(stone,4);bag.Swap(1,20);bag.TryAdd(Item("aether_crystal"),2);bag.Swap(1,19);
        Check("TC-1445",bag.Sort(8)&&bag.GetSlot(0)?.Item.Id=="wood"&&bag.GetSlot(8)?.Item.Id=="aether_crystal"&&bag.GetSlot(9)?.Item.Id=="stone");
        Check("TC-1446",bag.Count("wood")==10&&bag.Count("stone")==4&&bag.Count("aether_crystal")==2&&!bag.Sort(33));
        Check("TC-1447",bag.Swap(0,31)&&bag.GetSlot(31)?.Item.Id=="wood"&&!bag.Swap(-1,0));
        save.NewGame();tree.Root.GetNode<GameManager>("GameManager").StartGame();Week37OrchardTest.Unlock(farm,session,inv.Bag);
        foreach(var x in new[]{("wooden_plank",8),("stone_fitting",5),("copper_ingot",5),("aether_crystal",7),("sunhoney",2),("moonroot_seed",2),("goldenwheat",2)})inv.Bag.TryAdd(Item(x.Item1),x.Item2);
        Check("TC-1448",farm.RestoreTideShrine(inv.Bag)==CareResult.Unavailable&&inv.Gathering.Gather("farmisland/tideflower",farm.Day,out _,farm)==GatherResult.Unavailable);
        tree.ChangeSceneToFile(FarmIslandWorld.Path);await Wait(tree,scenes,FarmIslandWorld.Path);
        var island=(FarmIslandWorld)tree.CurrentScene;var player=island.Entities.GetNode<PlayerController>("Player");var hud=island.GetNode<InventoryHud>("InventoryHud");
        Check("TC-V74-ISLAND-FLOW",island.GetNodeOrNull<AudioStreamPlayer2D>("WorldAudio/FlowAmbience")==null && !island.GetNode<WorldAudio>("WorldAudio").FlowEnabled);
        inv.Bag.TryAdd(wood,3);int woodIndex=0;while(inv.Bag.GetSlot(woodIndex)?.Item.Id!="wood")woodIndex++;
        inv.Bag.Swap(woodIndex,16);hud.Open(false);
        Check("TC-1449",hud.TurnPage(false,1)&&hud.BagPage==1&&!hud.TurnPage(false,1));hud.Select(16);
        Check("TC-1450",hud.MoveSelectedToHotbar(0)&&hud.SelectedItem.Id=="wood"&&inv.Bag.GetSlot(0)?.Item.Id=="wood");hud.Close();
        hud.Open(true);Check("TC-1451",hud.TurnPage(true,1)&&hud.TurnPage(true,1)&&hud.ChestPage==2&&!hud.TurnPage(true,1));hud.Close();
        var light=island.Entities.GetNode<Node2D>("Lighthouse");player.GlobalPosition=light.GlobalPosition;
        Check("TC-1452",island.TryInteract()&&island.TryInteract()&&farm.LighthouseRestored);
        var shrine=island.Entities.GetNode<Node2D>("TideShrine");player.GlobalPosition=shrine.GlobalPosition;
        Check("TC-1453",island.TryInteract()&&farm.TideShrineRestored&&shrine.GetNode<Sprite2D>("Restored").Visible&&!island.TryInteract());
        var flower=island.Entities.GetNode<Node2D>("Tideflower");player.GlobalPosition=flower.GlobalPosition;
        Check("TC-1454",island.TryInteract()&&inv.Bag.Count("tideflower")==1&&!island.TryInteract());
        Check("TC-1455",FarmIslandWorld.IsLand(42,10)&&!FarmIslandWorld.IsLand(54,10)&&inv.Gathering.Remaining("farmisland/tideflower",farm.Day)==3);
        var map=island.GetNode<AdventureHud>("AdventureHud");Check("TC-1456",map.OpenJournal()&&map.GetNode<RegionMap>("Journal/RegionMap").LandmarkCount==19);map.Close();
        var dock=island.Entities.GetNode<Node2D>("FishingDock");player.GlobalPosition=dock.GlobalPosition;Check("TC-1457",island.TryInteract()&&session.Fishing.DockBuilt);
        Check("TC-1458",island.TryTimingFish());var fishing=island.GetNode<FishingHud>("FishingHud");fishing._Process(.6);
        Check("TC-1459",FishingHud.Good(fishing.Position01)&&fishing.TryReel()==CareResult.Success&&inv.Bag.Count("silverfin")==2&&inv.Bag.Count("goldenwheat")==1);
        fishing.Close();Check("TC-1460",!island.TryTimingFish()&&!player.InputLocked);
        farm.AdvanceDay();Check("TC-1461",island.TryTimingFish());fishing.Close();Check("TC-1462",inv.Bag.Count("goldenwheat")==1&&session.Fishing.LastCastDay==1);
        var gh=island.Entities.GetNode<Node2D>("Greenhouse");player.GlobalPosition=gh.GlobalPosition;
        Check("TC-1463",island.TryInteract()&&farm.GreenhouseBuilt&&island.Entities.GetNodeOrNull<FarmPlot>("FarmPlot18")==null);
        await ToSignal(tree,SceneTree.SignalName.ProcessFrame);
        Check("TC-1464",!gh.GetNode<CollisionShape2D>("Footprint/Shape").Disabled&&island.TryInteract());await Wait(tree,scenes,GreenhouseWorld.Path);
        var indoor=(GreenhouseWorld)tree.CurrentScene;player=indoor.Entities.GetNode<PlayerController>("Player");
        Check("TC-V74-GREENHOUSE-FLOW",indoor.GetNodeOrNull<AudioStreamPlayer2D>("WorldAudio/FlowAmbience")==null && !indoor.GetNode<WorldAudio>("WorldAudio").FlowEnabled && indoor.GetNode<WorldAudio>("WorldAudio").AmbiencePath.EndsWith("cottage_ambience.ogg"));
        Check("TC-1465",indoor.GetNodeOrNull<Node>("WeatherPresentation")==null&&indoor.Entities.GetNodeOrNull<StaticBody2D>("Bench/Footprint")!=null);
        var plot=indoor.Entities.GetNode<FarmPlot>("FarmPlot18");player.GlobalPosition=plot.GlobalPosition;
        Check("TC-1466",indoor.TryInteract()&&farm.GetPlot(18).Stage==CropStage.Sprout);
        Check("TC-1467",indoor.TryInteract()&&farm.GetPlot(18).Watered&&indoor.GetChildren().Any(n=>n is WaterSplash));
        int updates=plot.RenderUpdates;plot.Render(farm.GetPlot(18));Check("TC-1468",updates==plot.RenderUpdates&&FarmPlot.TextureLoadCount==1);
        player.GlobalPosition=indoor.Entities.GetNode<Node2D>("Emitter").GlobalPosition;Check("TC-1469",indoor.TryInteract()&&farm.GreenhouseIrrigation);
        map=indoor.GetNode<AdventureHud>("AdventureHud");Check("TC-1470",map.OpenJournal()&&map.GetNode<RegionMap>("Journal/RegionMap").LandmarkCount==4);map.Close();
        Check("TC-1471",save.TrySave("greenhouse",out _)&&save.TryRead(out data,out _)&&data.TideShrineRestored&&data.Region=="greenhouse"&&data.GreenhouseIrrigation);
        player.GlobalPosition=indoor.Entities.GetNode<Node2D>("IslandExit").GlobalPosition;Check("TC-1472",indoor.TryInteract());await Wait(tree,scenes,FarmIslandWorld.Path);
        save.NewGame();Check("TC-1473",save.TryRead(out data,out _)&&save.TryRestore(data)&&farm.TideShrineRestored&&inv.Gathering.Remaining("farmisland/tideflower",farm.Day)==2);
        farm.AdvanceDay();farm.AdvanceDay();Check("TC-1474",inv.Gathering.Gather("farmisland/tideflower",farm.Day,out int n,farm)==GatherResult.Success&&n==1);
        var orders=new IslandOrdersModel();var economy=new NpcModel();var stock=new InventoryModel(32);var clock=new FarmingModel();
        clock.Restore(1,new FarmPlotState[12],tier:LandTier.Cottage,irrigation:true,island:true);
        int expected=economy.Coins;bool valid=true;
        for(int day=1;day<=56;day++)
        {
            if((day-1)%7==0)for(int i=0;i<3;i++)
            {
                var order=orders.CurrentSpec(i,day);stock.TryAdd(Item(order.Item),order.Quantity);expected+=orders.Reward(i,day);
                valid &= orders.Deliver(i,clock,stock,economy)==RequestResult.Success&&orders.Deliver(i,clock,stock,economy)==RequestResult.Unavailable;
            }
            if(day<56)clock.AdvanceDay();
        }
        Check("TC-1475",valid&&orders.Completed==24&&orders.Rank==3&&economy.Coins==expected);
        Check("TC-1476",orders.CurrentSpec(0,56).Item=="silverfin"&&orders.CurrentSpec(0,57).Item=="starleaf");
        orders.Restore(new(2,1,4));Check("TC-1477",orders.CurrentSpec(1,8).Item=="duck_egg"&&orders.Delivered(0,8)&&IslandOrdersModel.Valid(orders.Capture(),8,true));
        Check("TC-1478",!IslandOrdersModel.Valid(new(1,1,1,1),1,true)&&!IslandOrdersModel.Valid(new(2,1,4,2),8,true));
        json=JsonNode.Parse(File.ReadAllText(path));json["TideShrineRestored"]=false;File.WriteAllText(path,json.ToJsonString());
        Check("TC-1479",!save.TryRead(out _,out _));
    }
    private void Check(string id,bool pass){GD.Print(id+(pass?" PASS":" FAIL"));if(!pass)_failures++;}
}
