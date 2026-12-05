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

public partial class Week48ArtisanOrdersTest : Node
{
    private int _failures;
    private readonly string _path="user://week48_artisan_orders_"+Guid.NewGuid().ToString("N")+".json";
    private readonly string _prefs="user://week48_artisan_orders_prefs_"+Guid.NewGuid().ToString("N")+".json";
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
        var farm=new FarmingModel();var bag=new InventoryModel(12);var m=new IslandOrdersModel();var npc=new NpcModel();
        var star=CropCatalog.Get(CropKind.Starleaf);Check("TC-1387",star.Suitable(0)&&star.Suitable(3)&&!star.Suitable(1)&&!star.Suitable(2)&&star.Days==4);
        bag.TryAdd(Item("starleaf_seed"),3);Check("TC-1388",farm.TryPlant(0,bag,Item("starleaf_seed")));
        for(int i=0;i<4;i++){farm.TryWater(0);farm.AdvanceDay();}
        Check("TC-1389",farm.GetPlot(0).Stage==CropStage.Mature&&farm.TryHarvest(0,bag,Item("starleaf"),Item("starleaf_seed")));
        Check("TC-1390",m.Deliver(0,farm,bag,npc)==RequestResult.Unavailable);
        farm.Restore(1,new FarmPlotState[12],tier:LandTier.Cottage,irrigation:true,island:true);
        bag.TryAdd(Item("starleaf"),5);bag.TryAdd(Item("sunpear"),2);bag.TryAdd(Item("duck_egg"),4);var cook=new CookingModel(bag);
        Check("TC-1391",cook.Cook(8)==CraftResult.Success&&bag.Count("starleaf_tonic")==1&&bag.Count("starleaf")==4);
        Check("TC-1392",cook.Cook(9)==CraftResult.Success&&bag.Count("sunpear_juice")==1&&bag.Count("sunpear")==0);
        Check("TC-1393",m.Deliver(0,farm,bag,npc)==RequestResult.Success&&npc.Coins==52&&bag.Count("starleaf")==2);
        Check("TC-1394",m.Deliver(0,farm,bag,npc)==RequestResult.Unavailable&&m.Completed==1&&bag.Count("starleaf")==2);
        Check("TC-1395",m.Deliver(1,farm,bag,npc)==RequestResult.Success&&m.Deliver(2,farm,bag,npc)==RequestResult.Success&&m.Rank==1&&m.Completed==3);
        Check("TC-1396",IslandOrdersModel.Valid(m.Capture(),farm.Day,true)&&!IslandOrdersModel.Valid(new(1,7,4),farm.Day,true)&&!IslandOrdersModel.Valid(m.Capture(),farm.Day,false));
        for(int i=0;i<7;i++)farm.AdvanceDay();Check("TC-1397",!m.Delivered(0,farm.Day)&&m.Reward(0,farm.Day)==41&&m.Rank==1);
        bag.TryAdd(Item("silverfin"),2);npc.Restore(int.MaxValue,FirstFlowStage.NotStarted,0,new[]{Rune.Water,Rune.Moon,Rune.Leaf});Check("TC-1398",m.Deliver(0,farm,bag,npc)==RequestResult.CoinLimit&&bag.Count("silverfin")==2);
        npc.Restore(0,FirstFlowStage.NotStarted,0,new[]{Rune.Water,Rune.Moon,Rune.Leaf});Check("TC-1399",m.Deliver(0,farm,bag,npc)==RequestResult.Success&&npc.Coins==41&&m.Completed==4);
        Check("TC-1400",m.Deliver(2,farm,bag,npc)==RequestResult.MissingItems&&!m.Delivered(2,farm.Day));
        var save=tree.Root.GetNode<SaveSession>("SaveSession");save.ActivePath=_path;var prefs=tree.Root.GetNode<PreferenceSession>("PreferenceSession");prefs.ActivePath=_prefs;prefs.TryCommit(PlayerPreferences.Defaults with{Language="vi"});
        var inv=tree.Root.GetNode<SessionInventory>("SessionInventory");var scenes=tree.Root.GetNode<SceneManager>("SceneManager");farm=tree.Root.GetNode<FarmingSession>("FarmingSession").Farm;var session=tree.Root.GetNode<NpcSession>("NpcSession");m=session.IslandOrders;
        save.NewGame();tree.Root.GetNode<GameManager>("GameManager").StartGame();Week37OrchardTest.Unlock(farm,session,inv.Bag);
        inv.Bag.TryAdd(Item("starleaf"),4);inv.Bag.TryAdd(Item("sunpear"),2);inv.Bag.TryAdd(Item("duck_egg"),2);
        tree.ChangeSceneToFile(FarmIslandWorld.Path);await Wait(tree,scenes,FarmIslandWorld.Path);
        var island=(FarmIslandWorld)tree.CurrentScene;var player=island.Entities.GetNode<PlayerController>("Player");var board=island.Entities.GetNode<Node2D>("IslandOrders");var hud=island.GetNode<IslandOrdersHud>("IslandOrdersHud");
        Check("TC-1401",hud.TryDeliver(0)==RequestResult.Unavailable);
        player.GlobalPosition=board.GlobalPosition;Check("TC-1402",island.TryInteract()&&hud.IsOpen&&player.InputLocked&&hud.GetNode<Label>("Root/Panel/Title").Text.Contains("Đơn"));
        Check("TC-1403",hud.TryDeliver(0)==RequestResult.Success&&hud.GetNode<Button>("Root/Panel/Deliver0").Disabled&&hud.TryDeliver(1)==RequestResult.Success);
        hud.Close();Check("TC-1404",!player.InputLocked&&save.TrySave("farmisland",out _)&&save.TryRead(out var data,out _)&&data.IslandOrders.Completed==2);
        save.NewGame();Check("TC-1405",m.Completed==0&&save.TryRead(out data,out _)&&save.TryRestore(data)&&m.Completed==2&&m.Delivered(1,farm.Day));
        player.GlobalPosition=island.Entities.GetNode<Node2D>("VillageExit").GlobalPosition;Check("TC-1406",island.TryInteract());await Wait(tree,scenes,GreenwoodWorld.VillagePath);
        var village=(GreenhavenWorld)tree.CurrentScene;player=village.Entities.GetNode<PlayerController>("Player");var cooking=village.GetNode<CookingHud>("CookingHud");cooking.Open();
        Check("TC-1407",cooking.TryCook(9)==CraftResult.Unavailable);cooking.GetNode<Button>("Root/Panel/Previous").EmitSignal(BaseButton.SignalName.Pressed);
        Check("TC-1408",cooking.GetNode<Button>("Root/Panel/Cook9").Visible&&cooking.TryCook(9)==CraftResult.Success&&inv.Bag.Count("sunpear_juice")==1);cooking.Close();
        player.GlobalPosition=village.Entities.GetNode<Node2D>("Elara").GlobalPosition;var shop=village.GetNode<ElaraHud>("ElaraHud");Check("TC-1409",village.TryInteract());shop.ShowShop();var p=shop.GetNode<Panel>("Root/DialoguePanel");p.GetNode<Button>("ShopPrev").EmitSignal(BaseButton.SignalName.Pressed);
        var buy=p.GetNode<Button>("BuyStarleaf");Check("TC-1410",buy.Visible&&buy.Text.Contains("Lá Sao"));buy.EmitSignal(BaseButton.SignalName.Pressed);Check("TC-1411",inv.Bag.Count("starleaf_seed")==1);shop.Close();
        Check("TC-1412",session.State.Quest==FirstFlowStage.NotStarted&&save.TrySave("greenhaven",out _));
    }
    private void Check(string id,bool pass){GD.Print(id+(pass?" PASS":" FAIL"));if(!pass)_failures++;}
}
