using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using PixelFantasy.Core;
using PixelFantasy.Player;
using PixelFantasy.Systems;
using PixelFantasy.UI;
using PixelFantasy.World;

namespace PixelFantasy.Tests;

public partial class Week16CraftingTest : Node
{
    private int _failures;
    private readonly string _path="user://week16_"+Guid.NewGuid().ToString("N")+".json";
    private readonly string _prefs="user://week16_prefs_"+Guid.NewGuid().ToString("N")+".json";
    public override void _Ready(){ProcessMode=ProcessModeEnum.Always;CallDeferred(MethodName.Run);}
    private async void Run()
    {
        var tree=GetTree();
        try { if(tree.CurrentScene==this)tree.CurrentScene=null;await Cases(tree); }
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
        var bag=new InventoryModel(3);var chest=new InventoryModel(3);
        var batchBag=new InventoryModel(2);var batch=new CraftingModel(batchBag,new InventoryModel(2));
        batchBag.TryAdd(wood,10);
        Check("V293-craft-preview",batch.Preview(0,5)==CraftResult.Success&&batchBag.Count("wood")==10);
        Check("V293-craft-rollback",batch.Craft(0,6)==CraftResult.MissingMaterials&&batchBag.Count("wood")==10);
        Check("V293-craft-batch",batch.Craft(0,5)==CraftResult.Success&&batchBag.Count("wooden_plank")==5&&batchBag.Count("wood")==0);
        Check("V293-unique-tool",batch.Craft(2,5)!=CraftResult.Success);
        var craft=new CraftingModel(bag,chest);int changes=0;bag.Changed+=()=>changes++;
        Check("TC-586",CraftingModel.RecipeCount==8&&craft.Output(2).Item.Id==CraftingModel.WandId);
        Check("TC-587",craft.Craft(-1)==CraftResult.Unavailable&&craft.Craft(8)==CraftResult.Unavailable);
        Check("TC-588",craft.Preview(0)==CraftResult.MissingMaterials&&craft.Craft(0)==CraftResult.MissingMaterials&&changes==0);
        bag.TryAdd(wood,3);bag.TryAdd(stone,3);bag.TryAdd(seed,1);int before=changes;
        Check("TC-589",craft.Preview(0)==CraftResult.BackpackFull&&craft.Craft(0)==CraftResult.BackpackFull&&bag.Count("wood")==3&&changes==before);
        bag.TryRemove("wood",1);before=changes;
        Check("TC-590",craft.Preview(0)==CraftResult.Success&&changes==before&&bag.Count("wood")==2);
        Check("TC-591",craft.Craft(0)==CraftResult.Success&&bag.Count("wood")==0&&bag.Count("wooden_plank")==1&&changes==before+1);
        Check("TC-592",craft.Craft(1)==CraftResult.BackpackFull&&bag.Count("stone")==3);
        bag.TryRemove("stone",1);
        Check("TC-593",craft.Craft(1)==CraftResult.Success&&bag.Count("stone_fitting")==1);
        before=changes;Check("TC-594",craft.Craft(2)==CraftResult.Success&&bag.Count(CraftingModel.WandId)==1&&bag.Count("wooden_plank")==0&&bag.Count("stone_fitting")==0&&changes==before+1);
        Check("TC-595",craft.Craft(2)==CraftResult.AlreadyOwned);
        Check("TC-596",bag.TryTransferTo(Enumerable.Range(0,bag.Capacity).First(i=>bag.GetSlot(i)?.Item.Id==CraftingModel.WandId),chest,1)&&craft.Preview(2)==CraftResult.AlreadyOwned);
        var farm=new FarmingModel();var plots=Enumerable.Repeat(new FarmPlotState(CropStage.Sprout,false),6).ToArray();farm.Restore(1,plots);
        Check("TC-597",farm.TryWaterWithWand(1,bag)==0);
        chest.TryTransferTo(0,bag,1);
        Check("TC-598",farm.TryWaterWithWand(1,bag)==4&&farm.GetPlot(0).Watered&&farm.GetPlot(2).Watered&&farm.GetPlot(4).Watered&&!farm.GetPlot(3).Watered&&!farm.GetPlot(5).Watered);
        Check("TC-599",farm.TryWaterWithWand(1,bag)==0);
        farm.AdvanceDay();Check("TC-600",farm.GetPlot(1).Stage==CropStage.Young&&farm.GetPlot(3).Stage==CropStage.Sprout);
        plots[0]=new(CropStage.Mature,false);plots[2]=default;farm.Restore(1,plots);
        Check("TC-601",farm.TryWaterWithWand(1,bag)==2&&!farm.GetPlot(0).Watered&&!farm.GetPlot(2).Watered);
        Check("TC-602",farm.TryWaterWithWand(-1,bag)==0&&farm.TryWaterWithWand(0,bag)==0&&farm.TryWaterWithWand(2,bag)==0);
        farm.Restore(6,plots);Check("TC-603",farm.TryWaterWithWand(1,bag)==0);
        var save=tree.Root.GetNode<SaveSession>("SaveSession");save.ActivePath=_path;
        var prefs=tree.Root.GetNode<PreferenceSession>("PreferenceSession");prefs.ActivePath=_prefs;prefs.TryCommit(PlayerPreferences.Defaults with{Language="vi"});
        var session=tree.Root.GetNode<SessionInventory>("SessionInventory");var scenes=tree.Root.GetNode<SceneManager>("SceneManager");
        save.NewGame();tree.Root.GetNode<GameManager>("GameManager").StartGame();
        session.Bag.TryAdd(wood,4);session.Bag.TryAdd(stone,4);
        tree.ChangeSceneToFile(GreenwoodWorld.VillagePath);await Wait(tree,scenes,GreenwoodWorld.VillagePath);
        var village=(GreenhavenWorld)tree.CurrentScene;var player=village.GetNode<PlayerController>("Entities/Player");
        var hud=village.GetNode<CraftingHud>("CraftingHud");
        var garrick=village.GetNode<Node2D>("Entities/Garrick");
        var bench=village.GetNode<Node2D>("Entities/CraftingWorkbench");
        Check("TC-604",garrick.GetNode<Sprite2D>("Sprite2D").Texture.GetSize()==new Vector2(32,32)&&bench.GetNode<Sprite2D>("Sprite2D").Texture.GetSize()==new Vector2(48,40));
        player.GlobalPosition=garrick.GlobalPosition+new Vector2(0,12);
        Check("TC-605",village.TryInteract()&&hud.IsOpen&&player.InputLocked);
        Check("TC-606",hud.GetNode<Label>("Root/Panel/Title").Text=="GARRICK  /  Xưởng chế tạo"&&hud.GetNode<Button>("Root/Panel/Craft0").Text=="Chế tạo");
        Check("TC-607",!village.TryInteract()&&!village.GetNode<AdventureHud>("AdventureHud").OpenJournal());
        Check("TC-608",hud.GetNode<Button>("Root/Panel/Craft2").Disabled);
        Check("TC-609",hud.TryCraft(0)==CraftResult.Success&&hud.TryCraft(1)==CraftResult.Success&&!hud.GetNode<Button>("Root/Panel/Craft2").Disabled);
        Check("TC-610",hud.TryCraft(2)==CraftResult.Success&&hud.GetNode<Label>("Root/Panel/Feedback").Text.Contains("Trượng tưới cây"));
        Check("TC-611",hud.GetNode<Button>("Root/Panel/Craft2").Disabled&&hud.TryCraft(2)==CraftResult.AlreadyOwned);
        hud.Close();Check("TC-612",!hud.IsOpen&&!player.InputLocked&&hud.TryCraft(0)==CraftResult.Unavailable);
        player.GlobalPosition=bench.GlobalPosition+new Vector2(0,12);Check("TC-613",village.TryInteract()&&hud.IsOpen);
        hud.TryCraft(0);hud.TryCraft(1);hud.Close();
        Check("TC-614",save.TrySave("greenhaven",out _)&&save.TryRead(out var snapshot,out _)&&snapshot.Schema==3);
        save.NewGame();Check("TC-615",session.Bag.Count(CraftingModel.WandId)==0&&save.TryRead(out snapshot,out _)&&save.TryRestore(snapshot)&&session.Bag.Count(CraftingModel.WandId)==1&&session.Bag.Count("wooden_plank")==1&&session.Bag.Count("stone_fitting")==1);
        player.GlobalPosition=village.GetNode<Node2D>("Entities/ForestGate").GlobalPosition;Check("TC-616",village.TryInteract());await Wait(tree,scenes,GreenwoodWorld.Path);
        Check("TC-617",session.Bag.Count(CraftingModel.WandId)==1);
        var forest=(GreenwoodWorld)tree.CurrentScene;
        forest.GetNode<PlayerController>("Entities/Player").GlobalPosition=forest.Entities.GetNode<Node2D>("VillageExit").GlobalPosition;
        Check("TC-618",forest.TryInteract());await Wait(tree,scenes,GreenwoodWorld.VillagePath);
        village=(GreenhavenWorld)tree.CurrentScene;player=village.GetNode<PlayerController>("Entities/Player");
        var liveFarm=tree.Root.GetNode<FarmingSession>("FarmingSession").Farm;
        liveFarm.Restore(1,Enumerable.Repeat(new FarmPlotState(CropStage.Sprout,false),6).ToArray());
        player.GlobalPosition=village.Entities.GetNode<Node2D>("FarmPlot1").GlobalPosition;
        Check("TC-619",village.TryInteract()&&liveFarm.GetPlot(0).Watered&&liveFarm.GetPlot(1).Watered&&liveFarm.GetPlot(2).Watered&&liveFarm.GetPlot(4).Watered&&!liveFarm.GetPlot(5).Watered);
        prefs.TryCommit(prefs.Current with{Language="en"});
        player.GlobalPosition=village.Entities.GetNode<Node2D>("Garrick").GlobalPosition;
        hud=village.GetNode<CraftingHud>("CraftingHud");
        Check("TC-620",village.TryInteract()&&hud.GetNode<Label>("Root/Panel/Title").Text=="GARRICK  /  Workshop");
        double minute=liveFarm.MinuteOfDay;
        village.GetNode<DayNightCycle>("DayNightCycle").Tick(5);
        Check("TC-621",liveFarm.MinuteOfDay==minute);
        hud.Close();
        var water=village.GetNode<TileMapLayer>("Environment/Water");
        Check("TC-622",new[]{"Garrick","CraftingWorkbench"}.All(id=>water.GetCellSourceId(water.LocalToMap(water.ToLocal(village.Entities.GetNode<Node2D>(id).GlobalPosition)))<0));

    }
    private async Task Wait(SceneTree tree,SceneManager scenes,string path)
    {
        for(int i=0;i<180;i++){await ToSignal(tree,SceneTree.SignalName.ProcessFrame);if(tree.CurrentScene?.SceneFilePath==path&&!scenes.IsTransitioning)return;}
        throw new Exception("Scene transition timed out: "+path);
    }
    private void Check(string id,bool pass){GD.Print(id+(pass?" PASS":" FAIL"));if(!pass)_failures++;}
}
