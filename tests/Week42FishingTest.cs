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

public partial class Week42FishingTest : Node
{
    private int _failures;
    private readonly string _path="user://week42_fishing_"+Guid.NewGuid().ToString("N")+".json";
    private readonly string _prefs="user://week42_fishing_prefs_"+Guid.NewGuid().ToString("N")+".json";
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
        var farm=new FarmingModel();var bag=new InventoryModel(8);var m=new FishingModel();
        bag.TryAdd(Item("wooden_plank"),6);bag.TryAdd(Item("stone_fitting"),4);bag.TryAdd(Item("goldenwheat"),5);
        Check("TC-1329",m.Build(farm,bag,false)==CareResult.Unavailable);
        farm.Restore(1,new FarmPlotState[12],tier:LandTier.Cottage,irrigation:true,island:true);
        Check("TC-1330",m.Build(farm,bag,true)==CareResult.Unavailable&&m.Cast(farm,bag)==CareResult.Unavailable);
        Check("TC-1331",m.Build(farm,bag,false)==CareResult.Success&&bag.Count("wooden_plank")==4&&bag.Count("stone_fitting")==3);
        Check("TC-1332",m.Cast(farm,bag)==CareResult.Success&&bag.Count("silverfin")==1&&bag.Count("goldenwheat")==4);
        Check("TC-1333",m.Cast(farm,bag)==CareResult.AlreadyDone&&bag.Count("goldenwheat")==4);
        farm.AdvanceDay();var tiny=new InventoryModel(1);tiny.TryAdd(Item("goldenwheat"),2);
        Check("TC-1334",m.Cast(farm,tiny)==CareResult.BackpackFull&&tiny.Count("goldenwheat")==2&&m.LastCastDay==1);
        farm.AdvanceDay();Check("TC-1335",m.Cast(farm,bag)==CareResult.Success&&bag.Count("amberfin")==1);
        Check("TC-1336",m.Build(farm,bag,true)==CareResult.Success&&m.Stock(farm,bag)==CareResult.Success&&bag.Count("silverfin")==0);
        Check("TC-1337",m.Stock(farm,bag)==CareResult.Unavailable&&m.Feed(farm,bag)==CareResult.Success&&m.Feed(farm,bag)==CareResult.NotReady);
        farm.AdvanceDay();farm.AdvanceDay();Check("TC-1338",!m.Ready(farm.Day)&&m.Harvest(farm,bag)==CareResult.NotReady);
        farm.AdvanceDay();Check("TC-1339",m.Ready(farm.Day)&&m.Harvest(farm,tiny)==CareResult.BackpackFull&&m.Ready(farm.Day));
        Check("TC-1340",m.Harvest(farm,bag)==CareResult.Success&&bag.Count("silverfin")==2&&m.Harvest(farm,bag)==CareResult.NotReady);
        Check("TC-1341",FishingModel.Valid(m.Capture(),farm.Day,true)&&!FishingModel.Valid(m.Capture(),farm.Day,false)&&!FishingModel.Valid(new(true,false,true,0,1),farm.Day,true));
        bag.TryAdd(Item("moonroot"),2);bag.TryAdd(Item("farm_egg"),1);bag.TryAdd(Item("meadow_milk"),2);var cook=new CookingModel(bag);
        Check("TC-1342",cook.Cook(4)==CraftResult.Success&&bag.Count("golden_omelet")==1&&CookingModel.Food("golden_omelet").Value.Healing==4);
        Check("TC-1343",cook.Cook(5)==CraftResult.Success&&bag.Count("meadow_cheese")==1&&CookingModel.Food("meadow_cheese").Value.Healing==3);
        Check("TC-1344",cook.Cook(6)==CraftResult.Success&&bag.Count("herb_fish")==1&&CookingModel.Food("herb_fish").Value.Healing==4);
        var save=tree.Root.GetNode<SaveSession>("SaveSession");save.ActivePath=_path;var prefs=tree.Root.GetNode<PreferenceSession>("PreferenceSession");prefs.ActivePath=_prefs;prefs.TryCommit(PlayerPreferences.Defaults with{Language="vi"});
        var inv=tree.Root.GetNode<SessionInventory>("SessionInventory");var scenes=tree.Root.GetNode<SceneManager>("SceneManager");farm=tree.Root.GetNode<FarmingSession>("FarmingSession").Farm;var session=tree.Root.GetNode<NpcSession>("NpcSession");m=session.Fishing;
        save.NewGame();tree.Root.GetNode<GameManager>("GameManager").StartGame();Week37OrchardTest.Unlock(farm,session,inv.Bag);
        foreach(var x in new[]{("wooden_plank",6),("stone_fitting",4),("goldenwheat",3),("moonroot",1)})inv.Bag.TryAdd(Item(x.Item1),x.Item2);
        tree.ChangeSceneToFile(FarmIslandWorld.Path);await Wait(tree,scenes,FarmIslandWorld.Path);
        var island=(FarmIslandWorld)tree.CurrentScene;var player=island.Entities.GetNode<PlayerController>("Player");var dock=island.Entities.GetNode<Node2D>("FishingDock");var pond=island.Entities.GetNode<Node2D>("FishPond");
        player.GlobalPosition=dock.GlobalPosition;Check("TC-1345",island.TryInteract()&&dock.GetNode<Sprite2D>("Structure").Visible&&island.TryInteract()&&!island.TryInteract());
        player.GlobalPosition=pond.GlobalPosition;Check("TC-1346",island.TryInteract()&&island.TryInteract()&&pond.GetNode<Sprite2D>("Fish").Visible&&island.TryInteract());
        Check("TC-1347",save.TrySave("farmisland",out _)&&save.TryRead(out var data,out _)&&data.Fishing.Stocked&&data.Fishing.FeedDay==1);
        save.NewGame();Check("TC-1348",!m.PondBuilt&&save.TryRead(out data,out _)&&save.TryRestore(data)&&m.Stocked);
        for(int i=0;i<3;i++)farm.AdvanceDay();Check("TC-1349",pond.GetNode<Sprite2D>("Reward").Visible);
        player.GlobalPosition=pond.GlobalPosition;Check("TC-1350",island.TryInteract()&&inv.Bag.Count("silverfin")==2&&!pond.GetNode<Sprite2D>("Reward").Visible);
        player.GlobalPosition=island.Entities.GetNode<Node2D>("VillageExit").GlobalPosition;Check("TC-1351",island.TryInteract());await Wait(tree,scenes,GreenwoodWorld.VillagePath);
        var village=(GreenhavenWorld)tree.CurrentScene;player=village.Entities.GetNode<PlayerController>("Player");
        var cooking=village.GetNode<CookingHud>("CookingHud");cooking.Open();Check("TC-1352",cooking.TryCook(6)==CraftResult.Unavailable);cooking.GetNode<Button>("Root/Panel/Page").EmitSignal(BaseButton.SignalName.Pressed);Check("TC-1353",cooking.GetNode<Button>("Root/Panel/Cook6").Visible&&cooking.TryCook(6)==CraftResult.Success&&inv.Bag.Count("herb_fish")==1);cooking.Close();
        player.GlobalPosition=village.Entities.GetNode<Node2D>("Elara").GlobalPosition;var shop=village.GetNode<ElaraHud>("ElaraHud");Check("TC-1354",village.TryInteract());shop.ShowShop();var p=shop.GetNode<Panel>("Root/DialoguePanel");for(int i=0;i<6;i++)p.GetNode<Button>("ShopPage").EmitSignal(BaseButton.SignalName.Pressed);
        int coins=session.State.Coins;var sell=p.GetNode<Button>("SellHerbFish");Check("TC-1355",sell.Visible&&sell.Text.Contains("cá"));sell.EmitSignal(BaseButton.SignalName.Pressed);Check("TC-1356",session.State.Coins==coins+32&&inv.Bag.Count("herb_fish")==0);shop.Close();
        Check("TC-1357",session.State.Quest==FirstFlowStage.NotStarted&&save.TrySave("greenhaven",out _));
    }
    private void Check(string id,bool pass){GD.Print(id+(pass?" PASS":" FAIL"));if(!pass)_failures++;}
}
