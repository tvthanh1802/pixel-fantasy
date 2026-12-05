using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Text.Json.Nodes;
using Godot;
using PixelFantasy.Core;
using PixelFantasy.Player;
using PixelFantasy.Systems;
using PixelFantasy.UI;
using PixelFantasy.World;

namespace PixelFantasy.Tests;

public partial class Week18LandTest : Node
{
    private int _failures;
    private readonly string _path="user://week18_"+Guid.NewGuid().ToString("N")+".json";
    private readonly string _prefs="user://week18_prefs_"+Guid.NewGuid().ToString("N")+".json";
    public override void _Ready(){ProcessMode=ProcessModeEnum.Always;CallDeferred(MethodName.Run);}
    private async void Run()
    {
        var tree=GetTree();
        try {if(tree.CurrentScene==this)tree.CurrentScene=null;await Cases(tree);}
        catch(Exception ex){_failures++;GD.PushError(ex.ToString());}
        finally
        {
            foreach(string suffix in new[]{"",".bak",".tmp",".bak.tmp"})File.Delete(ProjectSettings.GlobalizePath(_path+suffix));
            File.Delete(ProjectSettings.GlobalizePath(_prefs));tree.Quit(_failures==0?0:1);
        }
    }
    private async Task Cases(SceneTree tree)
    {
        var wood=GD.Load<ItemDefinition>("res://resources/items/wood.tres");
        var stone=GD.Load<ItemDefinition>("res://resources/items/stone.tres");
        var seed=GD.Load<ItemDefinition>("res://resources/items/moonroot_seed.tres");
        var crop=GD.Load<ItemDefinition>("res://resources/items/moonroot.tres");
        var wand=GD.Load<ItemDefinition>("res://resources/items/watering_wand.tres");
        var farm=new FarmingModel();var bag=new InventoryModel(8);var npc=new NpcModel();
        Check("TC-679",farm.Tier==LandTier.Homestead&&farm.ActivePlotCount==6&&farm.CapturePlots().Length==6);
        Check("TC-680",!farm.IsValid(6)&&!farm.IsValid(-1)&&!farm.IsValid(12));
        bag.TryAdd(seed,8);
        Check("TC-681",!farm.TryPlant(6,bag,seed)&&bag.Count(seed.Id)==8&&!farm.TryWater(6)&&!farm.TryHarvest(6,bag,crop,seed));
        Check("TC-682",npc.TryUpgradeLand(farm,bag)==LandUpgradeResult.InsufficientCoins&&npc.Coins==12&&farm.Tier==LandTier.Homestead);
        npc.Restore(40,FirstFlowStage.NotStarted,0,new[]{Rune.Water,Rune.Moon,Rune.Leaf});
        bag.TryAdd(wood,12);bag.TryAdd(stone,7);
        Check("TC-683",npc.TryUpgradeLand(farm,bag)==LandUpgradeResult.MissingMaterials&&bag.Count("wood")==12&&bag.Count("stone")==7&&npc.Coins==40);
        bag.TryAdd(stone,1);farm.TryPlant(0,bag,seed);farm.TryWater(0);farm.TryPlant(1,bag,seed);
        int bagEvents=0,farmEvents=0,npcEvents=0;bool consistent=true;
        void Verify(){consistent &= farm.Tier==LandTier.Cottage&&npc.Coins==10&&bag.Count("wood")==0&&bag.Count("stone")==0;}
        bag.Changed+=()=>{bagEvents++;Verify();};farm.Changed+=()=>{farmEvents++;Verify();};npc.Changed+=()=>{npcEvents++;Verify();};
        Check("TC-684",npc.PreviewLandUpgrade(farm,bag)==LandUpgradeResult.Success&&bagEvents+farmEvents+npcEvents==0);
        Check("TC-685",npc.TryUpgradeLand(farm,bag)==LandUpgradeResult.Success&&consistent&&bagEvents==1&&farmEvents==1&&npcEvents==1);
        Check("TC-686",farm.ActivePlotCount==12&&farm.CapturePlots().Length==12&&farm.GetPlot(0)==new FarmPlotState(CropStage.Sprout,true)&&farm.GetPlot(1)==new FarmPlotState(CropStage.Sprout,false));
        Check("TC-687",Enumerable.Range(6,6).All(i=>farm.GetPlot(i)==default));
        Check("TC-688",npc.TryUpgradeLand(farm,bag)==LandUpgradeResult.AlreadyUpgraded&&npc.Coins==10&&bagEvents==1);
        Check("TC-689",farm.TryPlant(11,bag,seed)&&farm.TryWater(11)&&!farm.IsValid(12));
        farm.AdvanceDay();Check("TC-690",farm.GetPlot(11).Stage==CropStage.Young&&farm.GetPlot(0).Stage==CropStage.Young);
        farm.TryWater(11);farm.AdvanceDay();Check("TC-691",farm.TryHarvest(11,bag,crop,seed)&&bag.Count(crop.Id)==1&&farm.GetPlot(11)==default);
        var expanded=Enumerable.Repeat(new FarmPlotState(CropStage.Sprout,false),12).ToArray();farm.Restore(1,expanded,FarmingModel.MorningMinute,LandTier.Cottage);
        bag.TryAdd(wand,1);Check("TC-692",farm.TryWaterWithWand(4,bag)==5&&farm.GetPlot(7).Watered&&!farm.GetPlot(8).Watered);
        Check("TC-693",farm.TryWaterWithWand(7,bag)==3&&farm.GetPlot(10).Watered&&!farm.GetPlot(9).Watered);
        farm.Restore(6,expanded,FarmingModel.MorningMinute,LandTier.Cottage);
        Check("TC-694",Enumerable.Range(0,12).All(i=>farm.GetPlot(i).Watered));
        farm.AdvanceDay();Check("TC-695",Enumerable.Range(0,12).All(i=>farm.GetPlot(i).Stage==CropStage.Young));
        farm.Restore(1,new FarmPlotState[6]);Check("TC-696",farm.ActivePlotCount==6&&!farm.IsValid(11)&&farm.GetPlot(11)==default);
        var save=tree.Root.GetNode<SaveSession>("SaveSession");save.ActivePath=_path;
        var prefs=tree.Root.GetNode<PreferenceSession>("PreferenceSession");prefs.ActivePath=_prefs;prefs.TryCommit(PlayerPreferences.Defaults with{Language="vi"});
        var session=tree.Root.GetNode<SessionInventory>("SessionInventory");var scenes=tree.Root.GetNode<SceneManager>("SceneManager");
        farm=tree.Root.GetNode<FarmingSession>("FarmingSession").Farm;npc=tree.Root.GetNode<NpcSession>("NpcSession").State;
        save.NewGame();tree.Root.GetNode<GameManager>("GameManager").StartGame();
        tree.ChangeSceneToFile(GreenwoodWorld.VillagePath);await Wait(tree,scenes,GreenwoodWorld.VillagePath);
        var village=(GreenhavenWorld)tree.CurrentScene;var player=village.GetNode<PlayerController>("Entities/Player");
        var hud=village.GetNode<LandHud>("LandHud");var board=village.Entities.GetNode<Node2D>("LandBoard");
        var house=village.Entities.GetNode<Sprite2D>("Cottage/Sprite2D");var starter=house.Texture;
        Check("TC-697",village.Entities.GetChildren().OfType<FarmPlot>().Count(p=>p.Visible)==6&&village.Entities.GetNode<FarmPlot>("FarmPlot11").Visible==false);
        Check("TC-698",village.FindNearest(village.Entities.GetNode<FarmPlot>("FarmPlot11").GlobalPosition)!=village.Entities.GetNode<FarmPlot>("FarmPlot11"));
        Check("TC-699",board.GetNode<Sprite2D>("Sprite2D").Texture.GetSize()==new Vector2(24,32));
        player.GlobalPosition=board.GlobalPosition;
        Check("TC-700",village.TryInteract()&&hud.IsOpen&&player.InputLocked);
        var btn=hud.GetNode<Button>("Root/Panel/Upgrade");
        Check("TC-701",btn.Disabled&&hud.GetNode<Label>("Root/Panel/Tier").Text.Contains("6 luống"));
        Check("TC-702",!village.TryInteract()&&!village.GetNode<AdventureHud>("AdventureHud").OpenJournal());
        double minute=farm.MinuteOfDay;village.GetNode<DayNightCycle>("DayNightCycle").Tick(10);
        Check("TC-703",farm.MinuteOfDay==minute);
        hud.Close();Check("TC-704",!player.InputLocked&&!hud.IsOpen);
        npc.Restore(45,FirstFlowStage.NotStarted,0,new[]{Rune.Water,Rune.Moon,Rune.Leaf});session.Bag.TryAdd(wood,13);session.Bag.TryAdd(stone,9);session.Bag.TryAdd(seed,4);
        farm.TryPlant(0,session.Bag,seed);
        Check("TC-705",village.TryInteract()&&!btn.Disabled&&btn.Text=="Nâng cấp nhà vườn");
        btn.EmitSignal(BaseButton.SignalName.Pressed);
        Check("TC-706",hud.Confirming&&farm.Tier==LandTier.Homestead&&npc.Coins==45&&btn.Text=="Xác nhận nâng cấp");
        hud.Close();Check("TC-707",!hud.Confirming&&npc.Coins==45&&session.Bag.Count("wood")==13);
        Check("TC-708",village.TryInteract());btn.EmitSignal(BaseButton.SignalName.Pressed);btn.EmitSignal(BaseButton.SignalName.Pressed);
        Check("TC-709",farm.Tier==LandTier.Cottage&&npc.Coins==15&&session.Bag.Count("wood")==1&&session.Bag.Count("stone")==1);
        Check("TC-710",village.Entities.GetChildren().OfType<FarmPlot>().Count(p=>p.Visible)==12&&house.Texture!=starter&&house.Texture.GetSize()==new Vector2(80,80));
        Check("TC-711",btn.Disabled&&hud.GetNode<Label>("Root/Panel/Tier").Text.Contains("12 luống")&&farm.GetPlot(0).Stage==CropStage.Sprout);
        hud.Close();var last=village.Entities.GetNode<FarmPlot>("FarmPlot11");player.GlobalPosition=last.GlobalPosition;
        Check("TC-712",village.FindNearest(last.GlobalPosition)==last&&village.TryInteract()&&farm.GetPlot(11).Stage==CropStage.Sprout);
        Check("TC-713",village.TryInteract()&&farm.GetPlot(11).Watered);
        Check("TC-714",save.TrySave("greenhaven",out _)&&save.TryRead(out var snap,out _)&&snap.Tier==LandTier.Cottage&&snap.Plots.Length==12&&snap.Plots[11].Watered);
        string file=ProjectSettings.GlobalizePath(_path);string original=File.ReadAllText(file);
        var json=JsonNode.Parse(original).AsObject();json["Tier"]=1;File.WriteAllText(file,json.ToJsonString());
        Check("TC-715",!save.TryRead(out _,out _));
        json["Tier"]=99;File.WriteAllText(file,json.ToJsonString());Check("TC-716",!save.TryRead(out _,out _));
        json["Tier"]=2;var arr=json["Plots"].AsArray();while(arr.Count>6)arr.RemoveAt(arr.Count-1);
        File.WriteAllText(file,json.ToJsonString());Check("TC-717",!save.TryRead(out _,out _));
        json.Remove("Tier");File.WriteAllText(file,json.ToJsonString());Check("TC-718",save.TryRead(out var old,out _)&&old.Tier==LandTier.Homestead&&old.Plots.Length==6);
        File.WriteAllText(file,original);save.NewGame();
        Check("TC-719",farm.Tier==LandTier.Homestead&&!last.Visible&&house.Texture==starter&&farm.GetPlot(11)==default);
        Check("TC-720",save.TryRead(out snap,out _)&&save.TryRestore(snap)&&last.Visible&&farm.GetPlot(11).Watered&&house.Texture!=starter);
        player.GlobalPosition=village.Entities.GetNode<Node2D>("ForestGate").GlobalPosition;Check("TC-721",village.TryInteract());await Wait(tree,scenes,GreenwoodWorld.Path);
        var forest=(GreenwoodWorld)tree.CurrentScene;forest.GetNode<PlayerController>("Entities/Player").GlobalPosition=forest.Entities.GetNode<Node2D>("VillageExit").GlobalPosition;
        Check("TC-722",forest.TryInteract());await Wait(tree,scenes,GreenwoodWorld.VillagePath);
        village=(GreenhavenWorld)tree.CurrentScene;Check("TC-723",village.Entities.GetChildren().OfType<FarmPlot>().Count(p=>p.Visible)==12&&farm.GetPlot(11).Stage==CropStage.Sprout);
        player=village.GetNode<PlayerController>("Entities/Player");prefs.TryCommit(prefs.Current with{Language="en"});player.GlobalPosition=village.Entities.GetNode<Node2D>("LandBoard").GlobalPosition;
        hud=village.GetNode<LandHud>("LandHud");Check("TC-724",village.TryInteract()&&hud.GetNode<Label>("Root/Panel/Tier").Text.Contains("12 plots"));hud.Close();
        player.GlobalPosition=village.Entities.GetNode<Node2D>("Cottage").GlobalPosition;
        Check("TC-725",village.TryInteract()&&farm.Day==2&&farm.GetPlot(11).Stage==CropStage.Young);
        Check("TC-726",save.TrySave("greenhaven",out _)&&save.TryReadBackup(out var backup,out _)&&backup.Tier==LandTier.Cottage&&backup.Plots.Length==12);
        var water=village.GetNode<TileMapLayer>("Environment/Water");
        Check("TC-727",village.Entities.GetChildren().OfType<FarmPlot>().All(p=>water.GetCellSourceId(water.LocalToMap(water.ToLocal(p.GlobalPosition)))<0));
        var plots=village.Entities.GetChildren().OfType<FarmPlot>().ToArray();
        Check("TC-728",plots.Select(p=>p.GlobalPosition).Distinct().Count()==12&&plots.All(p=>village.FindNearest(p.GlobalPosition)==p));
    }
    private async Task Wait(SceneTree tree,SceneManager scenes,string path)
    {
        for(int i=0;i<240;i++){await ToSignal(tree,SceneTree.SignalName.ProcessFrame);if(tree.CurrentScene?.SceneFilePath==path&&!scenes.IsTransitioning)return;}
        throw new Exception("Scene transition timed out: "+path);
    }
    private void Check(string id,bool pass){GD.Print(id+(pass?" PASS":" FAIL"));if(!pass)_failures++;}
}
