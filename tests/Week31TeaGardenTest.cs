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

public partial class Week31TeaGardenTest : Node
{
    private int _failures;
    private readonly string _path="user://week31_"+Guid.NewGuid().ToString("N")+".json";
    private readonly string _prefs="user://week31_prefs_"+Guid.NewGuid().ToString("N")+".json";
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
        var seed=Item("jadeleaf_seed");var crop=Item("jadeleaf");var tea=Item("jade_tea");var bag=new InventoryModel(8);var model=new TeaGardenModel();var farm=new FarmingModel();var npc=new NpcModel();
        var spec=CropCatalog.Get(CropKind.Jadeleaf);
        Check("TC-1141",spec.Days==3&&spec.SeedPrice==5&&spec.SellPrice==12&&spec.Suitable(0)&&spec.Suitable(2)&&!spec.Suitable(1)&&!spec.Suitable(3));
        Check("TC-1142",npc.BuySeed(bag,seed)==TradeResult.Success&&bag.Count(seed.Id)==1&&npc.Coins==7);
        farm.Restore(15,new FarmPlotState[6]);Check("TC-1143",!farm.TryPlant(0,bag,seed));
        farm.Restore(1,new FarmPlotState[6]);Check("TC-1144",farm.TryPlant(0,bag,seed));
        for(int i=0;i<3;i++){farm.TryWater(0);farm.AdvanceDay();}
        Check("TC-1145",farm.GetPlot(0).Stage==CropStage.Mature&&farm.TryHarvest(0,bag,crop,seed)&&bag.Count(crop.Id)==1);
        Check("TC-1146",model.Brew(bag)==CraftResult.Unavailable&&model.Build(bag)==CareResult.MissingMaterials);
        bag.TryAdd(Item("wooden_plank"),3);bag.TryAdd(Item("stone_fitting"),1);
        Check("TC-1147",model.Build(bag)==CareResult.Success&&model.Built&&bag.Count("wooden_plank")==0&&model.Build(bag)==CareResult.Unavailable);
        Check("TC-1148",model.Brew(bag)==CraftResult.MissingMaterials);
        bag.TryAdd(Item("wood"),1);Check("TC-1149",model.Brew(bag,false)==CraftResult.Success&&bag.Count(crop.Id)==1&&model.Brew(bag)==CraftResult.Success&&bag.Count(tea.Id)==1);
        var combat=new CombatModel();combat.TryDamage();Check("TC-1150",CookingModel.Eat(bag,combat,tea.Id,out int healed)==FoodResult.Success&&healed==1);
        var tiny=new InventoryModel(2);tiny.TryAdd(crop,2);tiny.TryAdd(Item("wood"),2);
        Check("TC-1151",model.Brew(tiny)==CraftResult.BackpackFull&&tiny.Count(crop.Id)==2&&tiny.Count("wood")==2);
        var save=tree.Root.GetNode<SaveSession>("SaveSession");save.ActivePath=_path;var prefs=tree.Root.GetNode<PreferenceSession>("PreferenceSession");prefs.ActivePath=_prefs;prefs.TryCommit(PlayerPreferences.Defaults with{Language="vi"});
        var session=tree.Root.GetNode<NpcSession>("NpcSession");var inv=tree.Root.GetNode<SessionInventory>("SessionInventory");var scenes=tree.Root.GetNode<SceneManager>("SceneManager");farm=tree.Root.GetNode<FarmingSession>("FarmingSession").Farm;save.NewGame();tree.Root.GetNode<GameManager>("GameManager").StartGame();model=session.TeaGarden;
        tree.ChangeSceneToFile(GreenwoodWorld.VillagePath);await Wait(tree,scenes,GreenwoodWorld.VillagePath);
        var village=(GreenhavenWorld)tree.CurrentScene;var player=village.Entities.GetNode<PlayerController>("Player");var site=village.Entities.GetNode<StaticBody2D>("TeaGardenSite");var water=village.GetNode<TileMapLayer>("Environment/Water");
        Check("TC-1152",water.GetCellSourceId(water.LocalToMap(water.ToLocal(site.GlobalPosition)))==-1&&!site.GetNode<Sprite2D>("Pavilion").Visible);
        player.GlobalPosition=village.Entities.GetNode<Node2D>("Elara").GlobalPosition;var shop=village.GetNode<ElaraHud>("ElaraHud");Check("TC-1153",village.TryInteract());shop.ShowShop();var panel=shop.GetNode<Panel>("Root/DialoguePanel");var page=panel.GetNode<Button>("ShopPage");for(int i=0;i<3;i++)page.EmitSignal(BaseButton.SignalName.Pressed);
        var buy=panel.GetNode<Button>("BuyJadeleaf");Check("TC-1154",buy.Visible&&buy.Text.Contains("Lá Ngọc"));buy.EmitSignal(BaseButton.SignalName.Pressed);shop.Close();
        Check("TC-1155",inv.Bag.Count(seed.Id)==1);
        var plot=village.Entities.GetNode<FarmPlot>("FarmPlot0");player.GlobalPosition=plot.GlobalPosition;var ih=village.GetNode<InventoryHud>("InventoryHud");ih.Select(System.Linq.Enumerable.First(System.Linq.Enumerable.Range(0,inv.Bag.Capacity),i=>inv.Bag.GetSlot(i)?.Item.Id==seed.Id));
        Check("TC-1156",village.TryInteract()&&plot.GetNode<Sprite2D>("Crop").Texture.ResourcePath.Contains("jadeleaf/sprout"));
        for(int i=0;i<3;i++){farm.TryWater(0);farm.AdvanceDay();}
        Check("TC-1157",village.TryInteract()&&inv.Bag.Count(crop.Id)==1);
        inv.Bag.TryAdd(Item("wooden_plank"),3);inv.Bag.TryAdd(Item("stone_fitting"),1);inv.Bag.TryAdd(Item("wood"),1);player.GlobalPosition=site.GlobalPosition;var hud=village.GetNode<TeaGardenHud>("TeaGardenHud");
        Check("TC-1158",village.TryInteract()&&hud.IsOpen&&player.InputLocked&&hud.TryBuild()==CareResult.Success&&site.GetNode<Sprite2D>("Pavilion").Visible);
        Check("TC-1159",hud.TryBrew()==CraftResult.Success&&inv.Bag.Count(tea.Id)==1&&!village.TryInteract());hud.Close();
        Check("TC-1160",save.TrySave("greenhaven",out _)&&save.TryRead(out var data,out _)&&data.TeaGarden.Built);
        save.NewGame();Check("TC-1161",save.TryRead(out data,out _)&&save.TryRestore(data)&&model.Built&&inv.Bag.Count(tea.Id)==1);
    }
    private void Check(string id,bool pass){GD.Print(id+(pass?" PASS":" FAIL"));if(!pass)_failures++;}
}
