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

public partial class Week37OrchardTest : Node
{
    private int _failures;
    private readonly string _path="user://week37_"+Guid.NewGuid().ToString("N")+".json";
    private readonly string _prefs="user://week37_prefs_"+Guid.NewGuid().ToString("N")+".json";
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
        var farm=new FarmingModel();var m=new OrchardModel();var npc=new NpcModel();var bag=new InventoryModel(8);
        bag.TryAdd(Item("wood"),3);Check("TC-1258",m.Plant(0,farm,bag,npc)==TradeResult.Unavailable&&bag.Count("wood")==3);
        farm.Restore(1,new FarmPlotState[12],tier:LandTier.Cottage,irrigation:true,island:true);
        Check("TC-1259",m.Plant(-1,farm,bag,npc)==TradeResult.Unavailable&&m.Plant(3,farm,bag,npc)==TradeResult.Unavailable);
        Check("TC-1260",m.Plant(0,farm,new InventoryModel(1),npc)==TradeResult.MissingItem&&npc.Coins==12);
        Check("TC-1261",m.Plant(0,farm,bag,npc)==TradeResult.Success&&npc.Coins==4&&bag.Count("wood")==2&&m.Stage(0,1)==OrchardStage.Sapling);
        Check("TC-1262",m.Plant(0,farm,bag,npc)==TradeResult.Unavailable&&m.Plant(1,farm,bag,npc)==TradeResult.InsufficientCoins);
        Check("TC-1263",m.Stage(0,3)==OrchardStage.Sapling&&m.Stage(0,4)==OrchardStage.Blossom&&m.Stage(0,5)==OrchardStage.Blossom&&m.Stage(0,6)==OrchardStage.Ripe);
        Check("TC-1264",m.Harvest(0,farm,bag)==CareResult.NotReady);
        for(int i=0;i<5;i++)farm.AdvanceDay();var tiny=new InventoryModel(1);tiny.TryAdd(Item("wood"),1);
        Check("TC-1265",m.Harvest(0,farm,tiny)==CareResult.BackpackFull&&m.Stage(0,6)==OrchardStage.Ripe);
        Check("TC-1266",m.Harvest(0,farm,bag)==CareResult.Success&&bag.Count("sunpear")==2&&m.Stage(0,6)==OrchardStage.Blossom&&m.Harvest(0,farm,bag)==CareResult.NotReady);
        Check("TC-1267",m.Stage(0,8)==OrchardStage.Blossom&&m.Stage(0,9)==OrchardStage.Ripe&&npc.Sell(bag,"sunpear")==TradeResult.Success&&npc.Coins==16);
        Check("TC-1268",!OrchardModel.Valid(new(new OrchardTree(2,5),default,default,false,0,0),6,true)&&!OrchardModel.Valid(m.Capture(),6,false));
        var save=tree.Root.GetNode<SaveSession>("SaveSession");save.ActivePath=_path;var prefs=tree.Root.GetNode<PreferenceSession>("PreferenceSession");prefs.ActivePath=_prefs;prefs.TryCommit(PlayerPreferences.Defaults with{Language="vi"});
        var inv=tree.Root.GetNode<SessionInventory>("SessionInventory");var scenes=tree.Root.GetNode<SceneManager>("SceneManager");farm=tree.Root.GetNode<FarmingSession>("FarmingSession").Farm;var session=tree.Root.GetNode<NpcSession>("NpcSession");
        save.NewGame();tree.Root.GetNode<GameManager>("GameManager").StartGame();Unlock(farm,session,inv.Bag);m=session.Orchard;
        tree.ChangeSceneToFile(FarmIslandWorld.Path);await Wait(tree,scenes,FarmIslandWorld.Path);
        var island=(FarmIslandWorld)tree.CurrentScene;var player=island.Entities.GetNode<PlayerController>("Player");var site=island.Entities.GetNode<Node2D>("OrchardTree0");var sprite=site.GetNode<Sprite2D>("Sprite2D");var water=island.GetNode<TileMapLayer>("Water");
        Check("TC-1269",water.GetCellSourceId(water.LocalToMap(water.ToLocal(site.GlobalPosition)))==-1&&sprite.Texture.ResourcePath.Contains("island_sign"));
        inv.Bag.TryAdd(Item("wood"),1);player.GlobalPosition=site.GlobalPosition;
        Check("TC-1270",island.TryInteract()&&sprite.Texture.ResourcePath.Contains("sunpear_sapling"));
        for(int i=0;i<3;i++)farm.AdvanceDay();Check("TC-1271",sprite.Texture.ResourcePath.Contains("sunpear_blossom"));
        for(int i=0;i<2;i++)farm.AdvanceDay();Check("TC-1272",sprite.Texture.ResourcePath.Contains("sunpear_ripe"));
        Check("TC-1273",island.TryInteract()&&inv.Bag.Count("sunpear")==2&&sprite.Texture.ResourcePath.Contains("sunpear_blossom"));
        Check("TC-1274",save.TrySave("farmisland",out _)&&save.TryRead(out var data,out _)&&data.Orchard.Tree0.HarvestDay==6);
        save.NewGame();Check("TC-1275",!m.AnyTree&&save.TryRead(out data,out _)&&save.TryRestore(data)&&m.AnyTree&&m.Tree(0).HarvestDay==6);
    }
    internal static void Unlock(FarmingModel farm,NpcSession session,InventoryModel bag)
    {
        foreach(var id in new[]{MemoryClue.ForestInscription,MemoryClue.MineRecord}){session.Memory.Discover(id);session.Memory.Interpret(id);}
        session.Cartography.Calibrate(session.Memory);session.Cartography.Survey(SurveySite.Greenwood);session.Cartography.Survey(SurveySite.AncientMine);session.Cartography.Chart();
        session.Expeditions.Restore(new(ExpeditionRoute.None,0,1));session.FarmHelper.Restore(new(true,0,0,0));
        farm.Restore(1,new FarmPlotState[12],tier:LandTier.Cottage,irrigation:true,island:true);
    }
    private void Check(string id,bool pass){GD.Print(id+(pass?" PASS":" FAIL"));if(!pass)_failures++;}
}
