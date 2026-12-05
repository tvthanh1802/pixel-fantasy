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

public partial class Week38ApiaryTest : Node
{
    private int _failures;
    private readonly string _path="user://week38_"+Guid.NewGuid().ToString("N")+".json";
    private readonly string _prefs="user://week38_prefs_"+Guid.NewGuid().ToString("N")+".json";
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
        var farm=new FarmingModel();farm.Restore(1,new FarmPlotState[12],tier:LandTier.Cottage,irrigation:true,island:true);
        var m=new OrchardModel();var bag=new InventoryModel(8);var npc=new NpcModel();farm.DayAdvanced+=()=>m.Dawn(farm);
        bag.TryAdd(Item("wood"),1);bag.TryAdd(Item("wooden_plank"),3);bag.TryAdd(Item("stone_fitting"),1);
        Check("TC-1276",m.BuildHive(farm,bag)==CareResult.Unavailable&&bag.Count("wooden_plank")==3);
        m.Plant(0,farm,bag,npc);Check("TC-1277",m.BuildHive(farm,new InventoryModel(2))==CareResult.MissingMaterials&&!m.HiveBuilt);
        Check("TC-1278",m.BuildHive(farm,bag)==CareResult.Success&&m.HiveBuilt&&bag.Count("wooden_plank")==0&&bag.Count("stone_fitting")==0);
        Check("TC-1279",m.CollectHoney(farm,bag)==CareResult.NotReady);
        farm.AdvanceDay();farm.AdvanceDay();Check("TC-1280",m.HoneyCharge==0);
        farm.AdvanceDay();Check("TC-1281",m.HoneyCharge==1);m.Dawn(farm);Check("TC-1282",m.HoneyCharge==1);
        farm.AdvanceDay();Check("TC-1283",m.HoneyReady);
        var tiny=new InventoryModel(1);tiny.TryAdd(Item("wood"),1);Check("TC-1284",m.CollectHoney(farm,tiny)==CareResult.BackpackFull&&m.HoneyReady);
        Check("TC-1285",m.CollectHoney(farm,bag)==CareResult.Success&&bag.Count("sunhoney")==1&&!m.HoneyReady&&m.CollectHoney(farm,bag)==CareResult.NotReady);
        farm.AdvanceDay();m.Harvest(0,farm,bag);farm.AdvanceDay();Check("TC-1286",m.HoneyCharge==1);farm.AdvanceDay();Check("TC-1287",farm.Weather==WeatherKind.Rainy&&m.HoneyCharge==1);
        Check("TC-1288",!OrchardModel.Valid(m.Capture() with{HoneyCharge=3},farm.Day,true)&&!OrchardModel.Valid(m.Capture() with{HiveCheckedDay=99},farm.Day,true));
        var save=tree.Root.GetNode<SaveSession>("SaveSession");save.ActivePath=_path;var prefs=tree.Root.GetNode<PreferenceSession>("PreferenceSession");prefs.ActivePath=_prefs;prefs.TryCommit(PlayerPreferences.Defaults with{Language="vi"});
        var inv=tree.Root.GetNode<SessionInventory>("SessionInventory");var scenes=tree.Root.GetNode<SceneManager>("SceneManager");farm=tree.Root.GetNode<FarmingSession>("FarmingSession").Farm;var session=tree.Root.GetNode<NpcSession>("NpcSession");
        save.NewGame();tree.Root.GetNode<GameManager>("GameManager").StartGame();Week37OrchardTest.Unlock(farm,session,inv.Bag);m=session.Orchard;
        tree.ChangeSceneToFile(FarmIslandWorld.Path);await Wait(tree,scenes,FarmIslandWorld.Path);
        var island=(FarmIslandWorld)tree.CurrentScene;var player=island.Entities.GetNode<PlayerController>("Player");var hive=island.Entities.GetNode<Node2D>("Beehive");var treeSite=island.Entities.GetNode<Node2D>("OrchardTree0");
        inv.Bag.TryAdd(Item("wood"),1);player.GlobalPosition=treeSite.GlobalPosition;Check("TC-1289",island.TryInteract());
        player.GlobalPosition=hive.GlobalPosition;inv.Bag.TryAdd(Item("wooden_plank"),3);inv.Bag.TryAdd(Item("stone_fitting"),1);
        Check("TC-1290",island.TryInteract()&&hive.GetNode<Sprite2D>("Hive").Visible&&!hive.GetNode<Sprite2D>("Honey").Visible);
        for(int i=0;i<4;i++)farm.AdvanceDay();Check("TC-1291",m.HoneyReady&&hive.GetNode<Sprite2D>("Honey").Visible);
        Check("TC-1292",save.TrySave("farmisland",out _)&&save.TryRead(out var data,out _)&&data.Orchard.HoneyCharge==2);
        save.NewGame();Check("TC-1293",!m.HiveBuilt&&save.TryRead(out data,out _)&&save.TryRestore(data)&&m.HoneyReady&&hive.GetNode<Sprite2D>("Honey").Visible);
        Check("TC-1294",island.TryInteract()&&inv.Bag.Count("sunhoney")==1&&!hive.GetNode<Sprite2D>("Honey").Visible);
        player.GlobalPosition=island.Entities.GetNode<Node2D>("VillageExit").GlobalPosition;Check("TC-1295",island.TryInteract());await Wait(tree,scenes,GreenwoodWorld.VillagePath);
        var village=(GreenhavenWorld)tree.CurrentScene;player=village.Entities.GetNode<PlayerController>("Player");player.GlobalPosition=village.Entities.GetNode<Node2D>("Elara").GlobalPosition;
        var shop=village.GetNode<ElaraHud>("ElaraHud");Check("TC-1296",village.TryInteract());shop.ShowShop();var p=shop.GetNode<Panel>("Root/DialoguePanel");for(int i=0;i<4;i++)p.GetNode<Button>("ShopPage").EmitSignal(BaseButton.SignalName.Pressed);
        int coins=session.State.Coins;var sell=p.GetNode<Button>("SellSunhoney");Check("TC-1297",sell.Visible&&sell.Text.Contains("Mật"));sell.EmitSignal(BaseButton.SignalName.Pressed);
        Check("TC-1298",session.State.Coins==coins+24&&inv.Bag.Count("sunhoney")==0);shop.Close();
        Check("TC-1299",session.State.Quest==FirstFlowStage.NotStarted&&save.TrySave("greenhaven",out _));
    }
    private void Check(string id,bool pass){GD.Print(id+(pass?" PASS":" FAIL"));if(!pass)_failures++;}
}
