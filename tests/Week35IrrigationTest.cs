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

public partial class Week35IrrigationTest : Node
{
    private int _failures;
    private readonly string _path="user://week35_"+Guid.NewGuid().ToString("N")+".json";
    private readonly string _prefs="user://week35_prefs_"+Guid.NewGuid().ToString("N")+".json";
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
        var farm=new FarmingModel();var bag=new InventoryModel(8);
        bag.TryAdd(Item("copper_ingot"),2);bag.TryAdd(Item("stone_fitting"),2);
        Check("TC-1220",farm.BuildIrrigation(bag)==CareResult.Unavailable&&bag.Count("copper_ingot")==2);
        farm.UpgradeLand();Check("TC-1221",farm.BuildIrrigation(new InventoryModel(8))==CareResult.MissingMaterials&&!farm.IrrigationBuilt);
        Check("TC-1222",farm.BuildIrrigation(bag)==CareResult.Success&&farm.IrrigationBuilt&&bag.Count("copper_ingot")==0&&bag.Count("stone_fitting")==0);
        Check("TC-1223",farm.BuildIrrigation(bag)==CareResult.Unavailable);
        var plots=new FarmPlotState[12];for(int i=0;i<6;i++)plots[i]=new(CropStage.Sprout,false);
        farm.Restore(3,plots,tier:LandTier.Cottage,irrigation:true);farm.AdvanceDay();
        Check("TC-1224",farm.GetPlot(0).Watered&&farm.GetPlot(2).Watered&&!farm.GetPlot(3).Watered);
        farm.AdvanceDay();Check("TC-1225",farm.GetPlot(0).Stage==CropStage.Young&&farm.GetPlot(0).Watered&&!farm.GetPlot(3).Watered);
        farm.AdvanceDay();Check("TC-1226",farm.GetPlot(0).Stage==CropStage.Mature&&!farm.GetPlot(0).Watered&&farm.GetPlot(3).Watered);
        var save=tree.Root.GetNode<SaveSession>("SaveSession");save.ActivePath=_path;var prefs=tree.Root.GetNode<PreferenceSession>("PreferenceSession");prefs.ActivePath=_prefs;prefs.TryCommit(PlayerPreferences.Defaults with{Language="vi"});
        var inv=tree.Root.GetNode<SessionInventory>("SessionInventory");var scenes=tree.Root.GetNode<SceneManager>("SceneManager");farm=tree.Root.GetNode<FarmingSession>("FarmingSession").Farm;
        save.NewGame();tree.Root.GetNode<GameManager>("GameManager").StartGame();farm.UpgradeLand();
        tree.ChangeSceneToFile(GreenwoodWorld.VillagePath);await Wait(tree,scenes,GreenwoodWorld.VillagePath);
        var village=(GreenhavenWorld)tree.CurrentScene;var site=village.Entities.GetNode<Node2D>("IrrigationSite");var player=village.Entities.GetNode<PlayerController>("Player");var water=village.GetNode<TileMapLayer>("Environment/Water");
        Check("TC-1227",water.GetCellSourceId(water.LocalToMap(water.ToLocal(site.GlobalPosition)))==-1&&!site.GetNode<Sprite2D>("Pump").Visible);
        player.GlobalPosition=site.GlobalPosition;var hud=village.GetNode<FarmExpansionHud>("FarmExpansionHud");
        Check("TC-1228",village.TryInteract()&&hud.IsOpen&&player.InputLocked&&hud.GetNode<Label>("Root/Panel/Title").Text.Contains("TƯỚI"));
        inv.Bag.TryAdd(Item("copper_ingot"),2);inv.Bag.TryAdd(Item("stone_fitting"),2);
        Check("TC-1229",hud.TryBuildPump()==CareResult.Success&&site.GetNode<Sprite2D>("Pump").Visible&&site.GetNode<Sprite2D>("Channel").Visible);
        Check("TC-1230",hud.TryUnlockIsland()==CareResult.Unavailable);hud.Close();
        Check("TC-1231",!player.InputLocked&&save.TrySave("greenhaven",out _)&&save.TryRead(out var data,out _)&&data.IrrigationBuilt&&!data.IslandUnlocked);
        save.NewGame();Check("TC-1232",!farm.IrrigationBuilt&&save.TryRead(out data,out _)&&save.TryRestore(data)&&farm.IrrigationBuilt&&site.GetNode<Sprite2D>("Pump").Visible);
        var path=ProjectSettings.GlobalizePath(_path);var json=JsonNode.Parse(File.ReadAllText(path)).AsObject();json["Tier"]=1;while(json["Plots"].AsArray().Count>6)json["Plots"].AsArray().RemoveAt(6);File.WriteAllText(path,json.ToJsonString());
        Check("TC-1233",!save.TryRead(out _,out _));
    }
    private void Check(string id,bool pass){GD.Print(id+(pass?" PASS":" FAIL"));if(!pass)_failures++;}
}
