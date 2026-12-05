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

public partial class Week44DuckGreenhouseTest : Node
{
    private int _failures;
    private readonly string _path="user://week44_duck_greenhouse_"+Guid.NewGuid().ToString("N")+".json";
    private readonly string _prefs="user://week44_duck_greenhouse_prefs_"+Guid.NewGuid().ToString("N")+".json";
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
        var farm=new FarmingModel();var bag=new InventoryModel(12);var m=new LivestockModel();var fish=new FishingModel();var npc=new NpcModel();var duck=LivestockKind.Duck;
        foreach(var x in new[]{("wooden_plank",16),("stone_fitting",6),("copper_ingot",3),("goldenwheat",3)})bag.TryAdd(Item(x.Item1),x.Item2);
        Check("TC-1362",farm.BuildGreenhouse(bag)==CareResult.Unavailable&&m.Build(duck,farm,bag,fish)==CareResult.Unavailable);
        farm.Restore(15,new FarmPlotState[12],tier:LandTier.Cottage,irrigation:true,island:true);
        Check("TC-1363",m.Build(duck,farm,bag,fish)==CareResult.Unavailable&&bag.Count("wooden_plank")==16);
        Check("TC-1364",fish.Build(farm,bag,false)==CareResult.Success&&fish.Build(farm,bag,true)==CareResult.Success);
        Check("TC-1365",m.Build(duck,farm,bag,fish)==CareResult.Success&&bag.Count("wooden_plank")==6&&m.Adopt(duck,farm,npc)==TradeResult.InsufficientCoins);
        npc.Restore(100,FirstFlowStage.NotStarted,0,new[]{Rune.Water,Rune.Moon,Rune.Leaf});
        Check("TC-1366",m.Adopt(duck,farm,npc)==TradeResult.Success&&npc.Coins==76&&m.Pet(duck,farm)==CareResult.Success&&m.Get(duck).Trust==1);
        Check("TC-1367",m.Feed(duck,farm,bag)==CareResult.Success&&m.Feed(duck,farm,bag)==CareResult.AlreadyDone&&!m.Ready(duck,farm.Day));
        farm.AdvanceDay();Check("TC-1368",m.Ready(duck,farm.Day)&&m.Collect(duck,farm,bag)==CareResult.Success&&bag.Count("duck_egg")==1);
        Check("TC-1369",LivestockModel.Valid(m.Capture(),farm.Day,true,true)&&!LivestockModel.Valid(m.Capture(),farm.Day,true,false)&&!m.Get(LivestockKind.Hen).Built);
        Check("TC-1370",farm.BuildGreenhouse(new InventoryModel(1))==CareResult.MissingMaterials&&farm.TotalPlotCount==18);
        Check("TC-1371",farm.BuildGreenhouse(bag)==CareResult.Success&&farm.TotalPlotCount==21&&farm.CaptureIslandPlots().Length==6&&farm.CaptureGreenhousePlots().Length==3);
        Check("TC-1372",farm.BuildGreenhouse(bag)==CareResult.Unavailable&&!farm.IsValid(21)&&farm.IsGreenhouse(18)&&!farm.IsGreenhouse(17));
        bag.TryAdd(Item("frostbloom_seed"),3);bag.TryAdd(Item("moonroot_seed"),2);bag.TryAdd(Item(CraftingModel.WandId),1);
        Check("TC-1373",!farm.TryPlant(12,bag,Item("frostbloom_seed"))&&farm.TryPlant(18,bag,Item("frostbloom_seed"))&&farm.TryPlant(19,bag,Item("frostbloom_seed")));
        farm.TryPlant(15,bag,Item("moonroot_seed"));farm.TryPlant(20,bag,Item("moonroot_seed"));
        Check("TC-1374",farm.TryWaterWithWand(18,bag)==2&&!farm.GetPlot(15).Watered&&!farm.GetPlot(20).Watered);
        farm.AdvanceDay();Check("TC-1375",farm.GetPlot(18).Growth==1&&!farm.GetPlot(18).Watered);
        farm.AdvanceDay();Check("TC-1376",farm.Weather==WeatherKind.Rainy&&!farm.GetPlot(18).Watered&&farm.GetPlot(15).Watered);
        for(int i=0;i<3;i++){farm.TryWater(18);farm.AdvanceDay();}
        Check("TC-1377",farm.GetPlot(18).Stage==CropStage.Mature&&farm.TryHarvest(18,bag,Item("frostbloom"),Item("frostbloom_seed"))&&bag.Count("frostbloom")==1);
        bag.TryAdd(Item("wheat_flour"),1);Check("TC-1378",new CookingModel(bag).Cook(7)==CraftResult.Success&&bag.Count("duck_pastry")==1&&CookingModel.Food("duck_pastry").Value.Healing==5);
        int coins=npc.Coins;Check("TC-1379",npc.Sell(bag,"duck_pastry")==TradeResult.Success&&npc.Coins==coins+46);
        var save=tree.Root.GetNode<SaveSession>("SaveSession");save.ActivePath=_path;var prefs=tree.Root.GetNode<PreferenceSession>("PreferenceSession");prefs.ActivePath=_prefs;prefs.TryCommit(PlayerPreferences.Defaults with{Language="vi"});
        var inv=tree.Root.GetNode<SessionInventory>("SessionInventory");var scenes=tree.Root.GetNode<SceneManager>("SceneManager");farm=tree.Root.GetNode<FarmingSession>("FarmingSession").Farm;var session=tree.Root.GetNode<NpcSession>("NpcSession");
        save.NewGame();tree.Root.GetNode<GameManager>("GameManager").StartGame();Week37OrchardTest.Unlock(farm,session,inv.Bag);session.State.Restore(100,FirstFlowStage.NotStarted,0,new[]{Rune.Water,Rune.Moon,Rune.Leaf});
        foreach(var x in new[]{("wooden_plank",16),("stone_fitting",6),("copper_ingot",3),("goldenwheat",3)})inv.Bag.TryAdd(Item(x.Item1),x.Item2);
        tree.ChangeSceneToFile(FarmIslandWorld.Path);await Wait(tree,scenes,FarmIslandWorld.Path);
        var island=(FarmIslandWorld)tree.CurrentScene;var player=island.Entities.GetNode<PlayerController>("Player");var site=island.Entities.GetNode<Node2D>("DuckShelter");var hud=island.GetNode<LivestockHud>("LivestockHud");
        player.GlobalPosition=site.GlobalPosition;Check("TC-1380",island.TryInteract()&&hud.IsOpen&&hud.GetNode<Button>("Root/Panel/Build").Disabled);hud.Close();
        fish=session.Fishing;fish.Build(farm,inv.Bag,false);fish.Build(farm,inv.Bag,true);
        player.GlobalPosition=site.GlobalPosition;Check("TC-1381",island.TryInteract()&&hud.TryBuild()==CareResult.Success&&hud.TryAdopt()==TradeResult.Success&&hud.TryFeed()==CareResult.Success&&site.GetNode<Sprite2D>("Animal").Visible);hud.Close();
        var greenhouse=island.Entities.GetNode<Node2D>("Greenhouse");Check("TC-1382",!farm.IsValid(18)&&island.Entities.GetNodeOrNull<FarmPlot>("FarmPlot18")==null);
        player.GlobalPosition=greenhouse.GlobalPosition;Check("TC-1383",island.TryInteract()&&farm.IsValid(18)&&greenhouse.GetNode<Sprite2D>("Structure").Visible);
        inv.Bag.TryAdd(Item("sunberry_seed"),1);farm.TryPlant(18,inv.Bag,Item("sunberry_seed"));farm.TryWater(18);farm.AdvanceDay();
        Check("TC-1384",save.TrySave("farmisland",out _)&&save.TryRead(out var data,out _)&&data.GreenhouseBuilt&&data.GreenhousePlots[0].Growth==1&&data.Livestock.Duck.Pending==1);
        save.NewGame();Check("TC-1385",!farm.GreenhouseBuilt&&save.TryRead(out data,out _)&&save.TryRestore(data)&&farm.GreenhouseBuilt&&farm.GetPlot(18).Growth==1&&session.Livestock.Ready(duck,farm.Day));
        var json=JsonNode.Parse(File.ReadAllText(ProjectSettings.GlobalizePath(_path)));json["GreenhousePlots"]=new JsonArray();File.WriteAllText(ProjectSettings.GlobalizePath(_path),json.ToJsonString());
        Check("TC-1386",!save.TryRead(out _,out _)&&farm.GreenhouseBuilt);
    }
    private void Check(string id,bool pass){GD.Print(id+(pass?" PASS":" FAIL"));if(!pass)_failures++;}
}
