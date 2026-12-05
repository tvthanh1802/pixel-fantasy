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

public partial class Week28MillTest : Node
{
    private int _failures;
    private readonly string _path="user://week28_"+Guid.NewGuid().ToString("N")+".json";
    private readonly string _prefs="user://week28_prefs_"+Guid.NewGuid().ToString("N")+".json";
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
        var seed=Item("goldenwheat_seed");var wheat=Item("goldenwheat");var flour=Item("wheat_flour");var bread=Item("hearth_bread");var wood=Item("wood");
        var spec=CropCatalog.Get(CropKind.Goldenwheat);var farm=new FarmingModel();var bag=new InventoryModel(8);var npc=new NpcModel();
        Check("TC-1064",spec.Days==3&&spec.SeedPrice==4&&spec.SellPrice==9&&spec.Suitable(0)&&spec.Suitable(1)&&spec.Suitable(2)&&!spec.Suitable(3));
        Check("TC-1065",npc.BuySeed(bag,seed)==TradeResult.Success&&bag.Count(seed.Id)==1&&npc.Coins==8);
        farm.Restore(43,new FarmPlotState[6]);Check("TC-1066",!farm.TryPlant(0,bag,seed)&&bag.Count(seed.Id)==1);
        farm.Restore(1,new FarmPlotState[6]);Check("TC-1067",farm.TryPlant(0,bag,seed)&&farm.GetPlot(0).Kind==CropKind.Goldenwheat);
        for(int i=0;i<3;i++){farm.TryWater(0);farm.AdvanceDay();}
        Check("TC-1068",farm.GetPlot(0).Stage==CropStage.Mature&&farm.GetPlot(0).Growth==3&&CropCatalog.Valid(farm.GetPlot(0)));
        Check("TC-1069",farm.TryHarvest(0,bag,wheat,seed)&&bag.Count(wheat.Id)==1&&bag.Count(seed.Id)==1);
        var mill=new MillModel(bag);Check("TC-1070",mill.Preview()==CraftResult.MissingMaterials&&mill.Grind()==CraftResult.MissingMaterials&&bag.Count(wheat.Id)==1);
        bag.TryAdd(wheat,3);Check("TC-1071",mill.Grind()==CraftResult.Success&&mill.Grind()==CraftResult.Success&&bag.Count(flour.Id)==2&&bag.Count(wheat.Id)==0);
        var tiny=new InventoryModel(1);tiny.TryAdd(wheat,3);var tinyMill=new MillModel(tiny);
        Check("TC-1072",tinyMill.Grind()==CraftResult.BackpackFull&&tiny.Count(wheat.Id)==3);tiny.TryRemove(wheat.Id,1);
        Check("TC-1073",tinyMill.Grind()==CraftResult.Success&&tiny.Count(flour.Id)==1);
        var cook=new CookingModel(bag);Check("TC-1074",cook.Preview(3)==CraftResult.MissingMaterials&&CookingModel.Food(bread.Id).Value.Healing==3);
        bag.TryAdd(wood,1);Check("TC-1075",cook.Cook(3)==CraftResult.Success&&bag.Count(bread.Id)==1&&bag.Count(flour.Id)==1);
        var combat=new CombatModel();combat.TryDamage();combat.Tick(1);combat.TryDamage();
        Check("TC-1076",CookingModel.Eat(bag,combat,bread.Id,out int healed)==FoodResult.Success&&healed==2&&combat.Health==5);
        Check("TC-1077",npc.Sell(bag,flour.Id)==TradeResult.Success&&npc.Coins==30);
        var save=tree.Root.GetNode<SaveSession>("SaveSession");save.ActivePath=_path;
        var prefs=tree.Root.GetNode<PreferenceSession>("PreferenceSession");prefs.ActivePath=_prefs;prefs.TryCommit(PlayerPreferences.Defaults with{Language="vi"});
        var inv=tree.Root.GetNode<SessionInventory>("SessionInventory");var scenes=tree.Root.GetNode<SceneManager>("SceneManager");
        save.NewGame();tree.Root.GetNode<GameManager>("GameManager").StartGame();farm=tree.Root.GetNode<FarmingSession>("FarmingSession").Farm;
        tree.ChangeSceneToFile(GreenwoodWorld.VillagePath);await Wait(tree,scenes,GreenwoodWorld.VillagePath);
        var village=(GreenhavenWorld)tree.CurrentScene;var p=village.Entities.GetNode<PlayerController>("Player");var millNode=village.Entities.GetNode<StaticBody2D>("Windmill");var water=village.GetNode<TileMapLayer>("Environment/Water");
        Check("TC-1078",water.GetCellSourceId(water.LocalToMap(water.ToLocal(millNode.GlobalPosition)))==-1&&millNode.GetNode<Sprite2D>("Sprite2D").Texture!=null&&millNode.GetNode<CollisionShape2D>("Collider").Shape!=null);
        p.GlobalPosition=village.Entities.GetNode<Node2D>("Elara").GlobalPosition;var shop=village.GetNode<ElaraHud>("ElaraHud");Check("TC-1079",village.TryInteract());shop.ShowShop();
        var panel=shop.GetNode<Panel>("Root/DialoguePanel");var page=panel.GetNode<Button>("ShopPage");page.EmitSignal(BaseButton.SignalName.Pressed);page.EmitSignal(BaseButton.SignalName.Pressed);
        var buy=panel.GetNode<Button>("BuyWheat");Check("TC-1080",buy.Visible&&buy.Text.Contains("Lúa Vàng")&&!panel.GetNode<Button>("BuySunberry").Visible);buy.EmitSignal(BaseButton.SignalName.Pressed);Check("TC-1081",inv.Bag.Count(seed.Id)==1);shop.Close();
        var plot=village.Entities.GetNode<FarmPlot>("FarmPlot0");p.GlobalPosition=plot.GlobalPosition;var hud=village.GetNode<InventoryHud>("InventoryHud");
        hud.Select(System.Linq.Enumerable.First(System.Linq.Enumerable.Range(0,inv.Bag.Capacity),i=>inv.Bag.GetSlot(i)?.Item.Id==seed.Id));
        Check("TC-1082",village.TryInteract()&&plot.GetNode<Sprite2D>("Crop").Texture.ResourcePath.Contains("goldenwheat/sprout"));
        for(int i=0;i<3;i++){farm.TryWater(0);farm.AdvanceDay();}
        Check("TC-1083",plot.GetNode<Sprite2D>("Crop").Texture.ResourcePath.Contains("goldenwheat/mature")&&village.TryInteract());
        inv.Bag.TryAdd(wheat,3);p.GlobalPosition=millNode.GlobalPosition;
        Check("TC-1084",village.TryInteract()&&village.TryInteract()&&inv.Bag.Count(flour.Id)==2&&!village.TryInteract());
        inv.Bag.TryAdd(wood,1);p.GlobalPosition=village.Entities.GetNode<Node2D>("CookingHearth").GlobalPosition;var kitchen=village.GetNode<CookingHud>("CookingHud");
        Check("TC-1085",village.TryInteract()&&kitchen.GetNode<Label>("Root/Panel/Recipe3").Text.Contains("Bánh mì")&&kitchen.TryCook(3)==CraftResult.Success);kitchen.Close();
        Check("TC-1086",save.TrySave("greenhaven",out _));save.NewGame();
        Check("TC-1087",save.TryRead(out var snap,out _)&&save.TryRestore(snap)&&inv.Bag.Count(bread.Id)==1&&inv.Bag.Count(flour.Id)==1&&inv.Bag.Count(seed.Id)==1);
    }
    private void Check(string id,bool pass){GD.Print(id+(pass?" PASS":" FAIL"));if(!pass)_failures++;}
}
