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

public partial class Week30CareTest : Node
{
    private int _failures;
    private readonly string _path="user://week30_"+Guid.NewGuid().ToString("N")+".json";
    private readonly string _prefs="user://week30_prefs_"+Guid.NewGuid().ToString("N")+".json";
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
        const SanctuaryKind h=SanctuaryKind.Moonhare,f=SanctuaryKind.Fernfinch;
        ItemDefinition Item(string id)=>GD.Load<ItemDefinition>($"res://resources/items/{id}.tres");
        var model=new SanctuaryModel();var bag=new InventoryModel(8);
        Check("TC-1115",model.Pet(h,1)==CareResult.Unavailable&&model.Feed(h,1,bag)==CareResult.Unavailable&&model.Weave(bag)==CraftResult.Unavailable);
        bag.TryAdd(Item("wooden_plank"),4);bag.TryAdd(Item("stone_fitting"),2);model.Build(bag);model.Observe(h);model.Observe(f);model.Invite(h);model.Invite(f);
        Check("TC-1116",model.Feed(h,1,bag)==CareResult.MissingMaterials&&model.Get(h).LastFeedDay==0);
        bag.TryAdd(Item("moonroot"),4);bag.TryAdd(Item("goldenwheat"),4);
        Check("TC-1117",model.Pet(h,1)==CareResult.Success&&model.Pet(h,1)==CareResult.AlreadyDone&&model.Get(h).Trust==1);
        Check("TC-1118",model.Feed(h,1,bag)==CareResult.Success&&model.Feed(h,1,bag)==CareResult.AlreadyDone&&bag.Count("moonroot")==3&&!model.Ready(h,2));
        Check("TC-1119",model.Feed(h,2,bag)==CareResult.Success&&model.Pet(h,2)==CareResult.Success&&model.Get(h).PendingDay==2&&!model.Ready(h,2));
        Check("TC-1120",model.Collect(h,2,bag)==CareResult.NotReady&&model.Ready(h,3)&&model.Ready(h,99));
        var tiny=new InventoryModel(1);tiny.TryAdd(Item("wood"),1);
        Check("TC-1121",model.Collect(h,3,tiny)==CareResult.BackpackFull&&model.Ready(h,3));
        Check("TC-1122",model.Collect(h,3,bag)==CareResult.Success&&bag.Count("moon_fluff")==1&&model.Collect(h,3,bag)==CareResult.NotReady);
        Check("TC-1123",model.Pet(h,1)==CareResult.Unavailable&&model.Feed(h,1,bag)==CareResult.Unavailable&&model.Get(h).Trust==2);
        for(int day=1;day<=2;day++){model.Pet(f,day);model.Feed(f,day,bag);}
        Check("TC-1124",model.Ready(f,3)&&model.Collect(f,3,bag)==CareResult.Success&&bag.Count("fern_feather")==1);
        Check("TC-1125",model.Weave(bag,false)==CraftResult.Success&&bag.Count("moon_fluff")==1&&model.Weave(bag)==CraftResult.Success&&bag.Count("aether_thread")==1);
        Check("TC-1126",model.Weave(bag)==CraftResult.MissingMaterials&&new NpcModel().Sell(bag,"aether_thread")==TradeResult.Success);
        for(int day=3;day<=20;day++)model.Pet(h,day);
        Check("TC-1127",model.Get(h).Trust==10&&SanctuaryModel.Valid(model.Capture(),20)&&!SanctuaryModel.Valid(model.Capture(),19));
        Check("TC-1128",!SanctuaryModel.Valid(new(true,new(true,true,1,1,1,1),default),1)&&!SanctuaryModel.Valid(new(true,new(true,true,2,1,2,1),default),2));
        var save=tree.Root.GetNode<SaveSession>("SaveSession");save.ActivePath=_path;var prefs=tree.Root.GetNode<PreferenceSession>("PreferenceSession");prefs.ActivePath=_prefs;prefs.TryCommit(PlayerPreferences.Defaults with{Language="en"});
        var npc=tree.Root.GetNode<NpcSession>("NpcSession");var inv=tree.Root.GetNode<SessionInventory>("SessionInventory");var scenes=tree.Root.GetNode<SceneManager>("SceneManager");var farm=tree.Root.GetNode<FarmingSession>("FarmingSession").Farm;save.NewGame();tree.Root.GetNode<GameManager>("GameManager").StartGame();model=npc.Sanctuary;
        inv.Bag.TryAdd(Item("wooden_plank"),4);inv.Bag.TryAdd(Item("stone_fitting"),2);inv.Bag.TryAdd(Item("moonroot"),2);inv.Bag.TryAdd(Item("goldenwheat"),2);model.Build(inv.Bag);model.Observe(h);model.Observe(f);model.Invite(h);model.Invite(f);
        tree.ChangeSceneToFile(GreenwoodWorld.VillagePath);await Wait(tree,scenes,GreenwoodWorld.VillagePath);
        var village=(GreenhavenWorld)tree.CurrentScene;var player=village.Entities.GetNode<PlayerController>("Player");player.GlobalPosition=village.Entities.GetNode<Node2D>("SanctuarySite").GlobalPosition;var hud=village.GetNode<SanctuaryHud>("SanctuaryHud");Check("TC-1129",village.TryInteract()&&hud.IsOpen);
        for(int day=1;day<=2;day++){foreach(var k in new[]{h,f}){hud.TryCare(k,1);hud.TryCare(k,2);}if(day==1)farm.AdvanceDay();}
        Check("TC-1130",hud.GetNode<Label>("Root/Panel/Info0").Text.Contains("Gift tomorrow")&&hud.TryCare(h,3)==CareResult.NotReady);
        hud.Close();farm.AdvanceDay();
        Check("TC-1131",save.TrySave("greenhaven",out _)&&save.TryRead(out var snap,out _)&&snap.Sanctuary.Moonhare.PendingDay==2);
        save.NewGame();Check("TC-1132",save.TryRead(out snap,out _)&&save.TryRestore(snap)&&model.Ready(h,farm.Day)&&model.Ready(f,farm.Day));
        Check("TC-1133",village.TryInteract()&&hud.GetNode<Label>("Root/Panel/Info1").Text.Contains("Gift ready")&&hud.TryCare(h,3)==CareResult.Success&&hud.TryCare(f,3)==CareResult.Success);
        Check("TC-1134",hud.TryWeave()==CraftResult.Success&&inv.Bag.Count("aether_thread")==1&&!model.Ready(h,farm.Day));
        prefs.TryCommit(prefs.Current with{Language="vi"});Check("TC-1135",hud.GetNode<Button>("Root/Panel/Weave").Text.Contains("Dệt sợi"));hud.Close();
        Check("TC-1136",save.TrySave("greenhaven",out _)&&save.TryRead(out snap,out _)&&snap.Sanctuary.Moonhare.PendingDay==0);
        save.NewGame();Check("TC-1137",save.TryRead(out snap,out _)&&save.TryRestore(snap)&&inv.Bag.Count("aether_thread")==1&&!model.Ready(h,farm.Day)&&model.Get(h).Trust==2);
        var path=ProjectSettings.GlobalizePath(_path);string original=File.ReadAllText(path);var json=JsonNode.Parse(original).AsObject();json["Sanctuary"]["Moonhare"]["LastPetDay"]=999;File.WriteAllText(path,json.ToJsonString());Check("TC-1138",!save.TryRead(out _,out _));File.WriteAllText(path,original);
    }
    private void Check(string id,bool pass){GD.Print(id+(pass?" PASS":" FAIL"));if(!pass)_failures++;}
}
