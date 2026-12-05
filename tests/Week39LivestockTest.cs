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

public partial class Week39LivestockTest : Node
{
    private int _failures;
    private readonly string _path="user://week39_livestock_"+Guid.NewGuid().ToString("N")+".json";
    private readonly string _prefs="user://week39_livestock_prefs_"+Guid.NewGuid().ToString("N")+".json";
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
        var farm=new FarmingModel();var m=new LivestockModel();var bag=new InventoryModel(8);var npc=new NpcModel();var hen=LivestockKind.Hen;var cow=LivestockKind.Cow;
        bag.TryAdd(Item("wooden_plank"),8);bag.TryAdd(Item("stone_fitting"),3);
        Check("TC-1302",m.Build(hen,farm,bag)==CareResult.Unavailable&&bag.Count("wooden_plank")==8);
        farm.Restore(1,new FarmPlotState[12],tier:LandTier.Cottage,irrigation:true,island:true);
        Check("TC-1303",m.Build(hen,farm,new InventoryModel(1))==CareResult.MissingMaterials&&!m.Get(hen).Built);
        Check("TC-1304",m.Build(hen,farm,bag)==CareResult.Success&&bag.Count("wooden_plank")==5&&bag.Count("stone_fitting")==2);
        Check("TC-1305",m.Build(hen,farm,bag)==CareResult.Unavailable&&m.Adopt(hen,farm,npc)==TradeResult.InsufficientCoins);
        npc.Restore(100,FirstFlowStage.NotStarted,0,new[]{Rune.Water,Rune.Moon,Rune.Leaf});
        Check("TC-1306",m.Adopt(hen,farm,npc)==TradeResult.Success&&npc.Coins==82&&m.Adopt(hen,farm,npc)==TradeResult.Unavailable);
        Check("TC-1307",m.Pet(hen,farm)==CareResult.Success&&m.Pet(hen,farm)==CareResult.AlreadyDone&&m.Get(hen).Trust==1);
        Check("TC-1308",m.Feed(hen,farm,bag)==CareResult.MissingMaterials);
        bag.TryAdd(Item("goldenwheat"),3);bag.TryAdd(Item("moonroot"),2);
        Check("TC-1309",m.Feed(hen,farm,bag)==CareResult.Success&&m.Feed(hen,farm,bag)==CareResult.AlreadyDone&&bag.Count("goldenwheat")==2);
        Check("TC-1310",!m.Ready(hen,1)&&m.Collect(hen,farm,bag)==CareResult.NotReady);
        farm.AdvanceDay();var full=new InventoryModel(1);full.TryAdd(Item("wood"),1);
        Check("TC-1311",m.Ready(hen,2)&&m.Collect(hen,farm,full)==CareResult.BackpackFull&&m.Ready(hen,2));
        Check("TC-1312",m.Feed(hen,farm,bag)==CareResult.NotReady&&m.Collect(hen,farm,bag)==CareResult.Success&&bag.Count("farm_egg")==1);
        Check("TC-1313",m.Collect(hen,farm,bag)==CareResult.NotReady&&m.Pet(hen,farm)==CareResult.Success);
        farm.AdvanceDay();m.Pet(hen,farm);m.Feed(hen,farm,bag);farm.AdvanceDay();
        Check("TC-1314",m.Get(hen).Pending==2&&m.Collect(hen,farm,bag)==CareResult.Success&&bag.Count("farm_egg")==3);
        Check("TC-1315",m.Build(cow,farm,bag)==CareResult.Success&&m.Adopt(cow,farm,npc)==TradeResult.Success&&npc.Coins==50);
        Check("TC-1316",m.Feed(cow,farm,bag)==CareResult.Success&&bag.Count("moonroot")==1&&!m.Ready(cow,farm.Day));
        farm.AdvanceDay();Check("TC-1317",m.Collect(cow,farm,bag)==CareResult.Success&&bag.Count("meadow_milk")==1);
        Check("TC-1318",LivestockModel.Valid(m.Capture(),farm.Day,true)&&!LivestockModel.Valid(m.Capture(),farm.Day,false)&&!LivestockModel.Valid(m.Capture() with{Cow=m.Get(cow) with{Trust=6}},farm.Day,true));
        var save=tree.Root.GetNode<SaveSession>("SaveSession");save.ActivePath=_path;var prefs=tree.Root.GetNode<PreferenceSession>("PreferenceSession");prefs.ActivePath=_prefs;prefs.TryCommit(PlayerPreferences.Defaults with{Language="vi"});
        var inv=tree.Root.GetNode<SessionInventory>("SessionInventory");var scenes=tree.Root.GetNode<SceneManager>("SceneManager");farm=tree.Root.GetNode<FarmingSession>("FarmingSession").Farm;var session=tree.Root.GetNode<NpcSession>("NpcSession");m=session.Livestock;
        save.NewGame();tree.Root.GetNode<GameManager>("GameManager").StartGame();Week37OrchardTest.Unlock(farm,session,inv.Bag);session.State.Restore(100,FirstFlowStage.NotStarted,0,new[]{Rune.Water,Rune.Moon,Rune.Leaf});
        foreach(var x in new[]{("wooden_plank",8),("stone_fitting",3),("goldenwheat",2),("moonroot",2)})inv.Bag.TryAdd(Item(x.Item1),x.Item2);
        tree.ChangeSceneToFile(FarmIslandWorld.Path);await Wait(tree,scenes,FarmIslandWorld.Path);
        var island=(FarmIslandWorld)tree.CurrentScene;var player=island.Entities.GetNode<PlayerController>("Player");var coop=island.Entities.GetNode<Node2D>("ChickenCoop");var hud=island.GetNode<LivestockHud>("LivestockHud");
        Check("TC-1319",!hud.IsOpen&&hud.TryBuild()==CareResult.Unavailable&&coop.GetNode<Sprite2D>("Sign").Visible);
        player.GlobalPosition=coop.GlobalPosition;Check("TC-1320",island.TryInteract()&&hud.IsOpen&&player.InputLocked&&hud.GetNode<Label>("Root/Panel/Title").Text.Contains("Gà"));
        Check("TC-1321",hud.TryBuild()==CareResult.Success&&hud.TryAdopt()==TradeResult.Success&&coop.GetNode<Sprite2D>("Animal").Visible&&hud.TryFeed()==CareResult.Success);
        hud.Close();Check("TC-1322",!player.InputLocked&&!hud.IsOpen);farm.AdvanceDay();
        Check("TC-1323",coop.GetNode<Sprite2D>("Product").Visible&&save.TrySave("farmisland",out _));
        save.NewGame();Check("TC-1324",!m.Get(hen).Adopted&&save.TryRead(out var data,out _)&&save.TryRestore(data)&&m.Ready(hen,farm.Day));
        player.GlobalPosition=coop.GlobalPosition;island.TryInteract();Check("TC-1325",hud.TryCollect()==CareResult.Success&&inv.Bag.Count("farm_egg")==1&&!coop.GetNode<Sprite2D>("Product").Visible);hud.Close();
        var barn=island.Entities.GetNode<Node2D>("CowBarn");player.GlobalPosition=barn.GlobalPosition;Check("TC-1326",island.TryInteract()&&hud.TryBuild()==CareResult.Success&&hud.TryAdopt()==TradeResult.Success&&hud.TryFeed()==CareResult.Success);hud.Close();
        farm.AdvanceDay();player.GlobalPosition=barn.GlobalPosition;island.TryInteract();Check("TC-1327",hud.TryCollect()==CareResult.Success&&inv.Bag.Count("meadow_milk")==1);hud.Close();
        Check("TC-1328",session.State.Quest==FirstFlowStage.NotStarted&&save.TrySave("farmisland",out _));
    }
    private void Check(string id,bool pass){GD.Print(id+(pass?" PASS":" FAIL"));if(!pass)_failures++;}
}
