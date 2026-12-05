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

public partial class Week33ExpeditionTest : Node
{
    private int _failures;
    private readonly string _path="user://week33_"+Guid.NewGuid().ToString("N")+".json";
    private readonly string _prefs="user://week33_prefs_"+Guid.NewGuid().ToString("N")+".json";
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
    private static void Chart(MemoryJournal m,CartographyModel c)
    {
        foreach(var id in new[]{MemoryClue.ForestInscription,MemoryClue.MineRecord}){m.Discover(id);m.Interpret(id);}
        c.Calibrate(m);c.Survey(SurveySite.Greenwood);c.Survey(SurveySite.AncientMine);c.Chart();
    }
    private async Task Cases(SceneTree tree)
    {
        ItemDefinition Item(string id)=>GD.Load<ItemDefinition>($"res://resources/items/{id}.tres");
        var ex=new ExpeditionModel();var c=new CartographyModel();var m=new MemoryJournal();var bag=new InventoryModel(8);
        bag.TryAdd(Item("hearth_bread"),2);bag.TryAdd(Item("wooden_plank"),2);
        Check("TC-1180",ex.Launch(ExpeditionRoute.Greenwood,1,bag,c)==CareResult.Unavailable&&bag.Count("hearth_bread")==2);
        Chart(m,c);Check("TC-1181",c.Charted&&ex.Launch(ExpeditionRoute.None,1,bag,c)==CareResult.Unavailable);
        Check("TC-1182",ex.Launch(ExpeditionRoute.AncientMine,1,bag,c)==CareResult.MissingMaterials&&!ex.Busy);
        Check("TC-1183",ex.Launch(ExpeditionRoute.Greenwood,1,bag,c)==CareResult.Success&&bag.Count("hearth_bread")==1&&bag.Count("wooden_plank")==1);
        Check("TC-1184",ex.Busy&&ex.Remaining(1)==2&&ex.Remaining(2)==1&&ex.Launch(ExpeditionRoute.Greenwood,1,bag,c)==CareResult.Unavailable);
        Check("TC-1185",ex.Collect(2,bag)==CareResult.NotReady&&ex.Ready(3));
        var tiny=new InventoryModel(1);Check("TC-1186",ex.Collect(3,tiny)==CareResult.BackpackFull&&ex.Busy&&tiny.Count("waystone_shard")==0);
        Check("TC-1187",ex.Collect(3,bag)==CareResult.Success&&ex.Completed==1&&bag.Count("wood")==3&&bag.Count("waystone_shard")==1&&!ex.Busy);
        Check("TC-1188",ex.Collect(3,bag)==CareResult.Unavailable&&ex.Completed==1);
        Check("TC-1189",!ExpeditionModel.Valid(new(ExpeditionRoute.Greenwood,4,0),3,c.Capture())&&!ExpeditionModel.Valid(new(ExpeditionRoute.None,0,1),3,default));
        var save=tree.Root.GetNode<SaveSession>("SaveSession");save.ActivePath=_path;var prefs=tree.Root.GetNode<PreferenceSession>("PreferenceSession");prefs.ActivePath=_prefs;prefs.TryCommit(PlayerPreferences.Defaults with{Language="vi"});
        var npc=tree.Root.GetNode<NpcSession>("NpcSession");var inv=tree.Root.GetNode<SessionInventory>("SessionInventory");var scenes=tree.Root.GetNode<SceneManager>("SceneManager");var farm=tree.Root.GetNode<FarmingSession>("FarmingSession").Farm;
        save.NewGame();tree.Root.GetNode<GameManager>("GameManager").StartGame();Chart(npc.Memory,npc.Cartography);
        tree.ChangeSceneToFile(GreenwoodWorld.VillagePath);await Wait(tree,scenes,GreenwoodWorld.VillagePath);
        var v=(GreenhavenWorld)tree.CurrentScene;var player=v.Entities.GetNode<PlayerController>("Player");var site=v.Entities.GetNode<Node2D>("ExpeditionBoard");var water=v.GetNode<TileMapLayer>("Environment/Water");
        Check("TC-1190",water.GetCellSourceId(water.LocalToMap(water.ToLocal(site.GlobalPosition)))==-1);
        player.GlobalPosition=site.GlobalPosition;var hud=v.GetNode<ExpeditionHud>("ExpeditionHud");Check("TC-1191",v.TryInteract()&&hud.IsOpen&&!hud.HelperMode&&player.InputLocked);
        Check("TC-1192",hud.GetNode<Label>("Root/Panel/Title").Text.Contains("THÁM HIỂM")&&hud.TryBuild()==CareResult.Unavailable);
        inv.Bag.TryAdd(Item("hearth_bread"),1);inv.Bag.TryAdd(Item("wooden_plank"),1);
        Check("TC-1193",hud.TryLaunch(ExpeditionRoute.Greenwood)==CareResult.Success&&hud.TryCollect()==CareResult.NotReady);
        hud.Close();farm.AdvanceDay();
        Check("TC-1194",!player.InputLocked&&save.TrySave("greenhaven",out _)&&save.TryRead(out var d,out _)&&d.Expeditions.Route==ExpeditionRoute.Greenwood);
        save.NewGame();Check("TC-1195",!npc.Expeditions.Busy&&save.TryRead(out var data,out _)&&save.TryRestore(data)&&npc.Expeditions.Remaining(farm.Day)==1);
        farm.AdvanceDay();player.GlobalPosition=site.GlobalPosition;Check("TC-1196",v.TryInteract()&&hud.TryCollect()==CareResult.Success&&inv.Bag.Count("waystone_shard")==1);
        inv.Bag.TryAdd(Item("jade_tea"),1);inv.Bag.TryAdd(Item("copper_ingot"),1);
        Check("TC-1197",hud.TryLaunch(ExpeditionRoute.AncientMine)==CareResult.Success&&npc.Expeditions.Remaining(farm.Day)==3);hud.Close();
        for(int i=0;i<3;i++)farm.AdvanceDay();player.GlobalPosition=site.GlobalPosition;
        Check("TC-1198",v.TryInteract()&&hud.TryCollect()==CareResult.Success&&inv.Bag.Count("copper_ore")==3&&npc.Expeditions.Completed==2);hud.Close();
        Check("TC-1199",npc.State.Quest==FirstFlowStage.NotStarted&&save.TrySave("greenhaven",out _)&&save.TryRead(out data,out _)&&data.Expeditions.Completed==2);
    }
    private void Check(string id,bool pass){GD.Print(id+(pass?" PASS":" FAIL"));if(!pass)_failures++;}
}
