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

public partial class Week19CropTest : Node
{
    private int _failures;
    private readonly string _path = "user://week19_" + Guid.NewGuid().ToString("N") + ".json";
    private readonly string _prefs = "user://week19_prefs_" + Guid.NewGuid().ToString("N") + ".json";
    public override void _Ready() { ProcessMode = ProcessModeEnum.Always; CallDeferred(MethodName.Run); }
    private async void Run()
    {
        var tree = GetTree();
        try { if (tree.CurrentScene == this) tree.CurrentScene = null; await Cases(tree); }
        catch (Exception ex) { _failures++; GD.PushError(ex.ToString()); }
        finally
        {
            foreach (string suffix in new[] {"", ".bak", ".tmp", ".bak.tmp"}) File.Delete(ProjectSettings.GlobalizePath(_path + suffix));
            File.Delete(ProjectSettings.GlobalizePath(_prefs));
            if(tree.CurrentScene is Node current&&current!=this)
            {
                tree.CurrentScene=null;current.QueueFree();
                await ToSignal(tree,SceneTree.SignalName.ProcessFrame);
                await ToSignal(tree,SceneTree.SignalName.ProcessFrame);
            }
            GC.Collect();GC.WaitForPendingFinalizers();GC.Collect();
            await ToSignal(tree,SceneTree.SignalName.ProcessFrame);
            tree.Quit(_failures == 0 ? 0 : 1);
        }
    }
    private static ItemDefinition Item(string id) => GD.Load<ItemDefinition>($"res://resources/items/{id}.tres");
    private async Task Cases(SceneTree tree)
    {
        var sun = Item("sunberry_seed"); var sunCrop = Item("sunberry");
        var frost = Item("frostbloom_seed"); var frostCrop = Item("frostbloom");
        var moon = Item("moonroot_seed"); var moonCrop = Item("moonroot"); var wood = Item("wood");
        var bag = new InventoryModel(8); var farm = new FarmingModel(); var npc = new NpcModel();
        Check("TC-731", CropCatalog.Get(CropKind.Moonroot).Days == 2 && CropCatalog.Get(CropKind.Sunberry).Days == 3 && CropCatalog.Get(CropKind.Frostbloom).Days == 4);
        Check("TC-732", sun.Icon.GetSize() == new Vector2(24,24) && frost.Icon.GetSize() == new Vector2(24,24) && sunCrop.Icon != frostCrop.Icon);
        Check("TC-733", npc.BuySeed(bag,sun) == TradeResult.Success && npc.Coins == 8 && bag.Count(sun.Id) == 1);
        Check("TC-734", npc.BuySeed(bag,frost) == TradeResult.Success && npc.Coins == 3 && bag.Count(frost.Id) == 1);
        Check("TC-735", npc.BuySeed(bag,sun) == TradeResult.InsufficientCoins && npc.Coins == 3 && bag.Count(sun.Id) == 1);
        Check("TC-736", !farm.TryPlant(0,bag,frost) && bag.Count(frost.Id) == 1 && farm.GetPlot(0) == default);
        Check("TC-737", !farm.TryPlant(0,bag,wood));
        Check("TC-738", farm.TryPlant(0,bag,sun) && farm.GetPlot(0) == new FarmPlotState(CropStage.Sprout,false,CropKind.Sunberry));
        farm.AdvanceDay(); Check("TC-739", farm.GetPlot(0).Growth == 0);
        farm.TryWater(0); farm.AdvanceDay(); Check("TC-740", farm.GetPlot(0).Stage == CropStage.Young && farm.GetPlot(0).Growth == 1);
        farm.TryWater(0); farm.AdvanceDay(); Check("TC-741", farm.GetPlot(0).Stage == CropStage.Young && farm.GetPlot(0).Growth == 2);
        farm.TryWater(0); farm.AdvanceDay(); Check("TC-742", farm.GetPlot(0).Stage == CropStage.Mature && farm.GetPlot(0).Growth == 3);
        Check("TC-743", !farm.TryHarvest(0,bag,moonCrop,moon) && farm.GetPlot(0).Stage == CropStage.Mature);
        var tiny = new InventoryModel(1);
        Check("TC-744", !farm.TryHarvest(0,tiny,sunCrop,sun) && tiny.Count(sunCrop.Id) == 0 && farm.GetPlot(0).Stage == CropStage.Mature);
        Check("TC-745", farm.TryHarvest(0,bag,sunCrop,sun) && farm.GetPlot(0) == default && bag.Count(sun.Id) == 1 && bag.Count(sunCrop.Id) == 1);
        Check("TC-746", npc.Sell(bag,sunCrop.Id) == TradeResult.Success && npc.Coins == 13);
        farm.Restore(28,new FarmPlotState[6]); farm.TryPlant(0,bag,sun);farm.TryWater(0);farm.AdvanceDay();
        Check("TC-747", farm.SeasonIndex == 2 && farm.GetPlot(0).Growth == 1);
        farm.TryWater(0);farm.AdvanceDay(); Check("TC-748", farm.GetPlot(0).Growth == 1 && farm.GetPlot(0).Kind == CropKind.Sunberry);
        Check("TC-749", farm.TryPlant(1,bag,frost) && farm.GetPlot(1).Kind == CropKind.Frostbloom);
        for(int i=0;i<4;i++){farm.TryWater(1); farm.AdvanceDay();}
        Check("TC-750", farm.GetPlot(1).Growth == 4 && farm.GetPlot(1).Stage == CropStage.Mature);
        Check("TC-751", farm.TryHarvest(1,bag,frostCrop,frost) && npc.Sell(bag,frostCrop.Id) == TradeResult.Success && npc.Coins == 27);
        Check("TC-752", !CropCatalog.Valid(new FarmPlotState(CropStage.Young,false,CropKind.Sunberry,3)) && !CropCatalog.Valid(new FarmPlotState(CropStage.Empty,false,CropKind.Frostbloom)));
        Check("TC-753", !CropCatalog.Valid(new FarmPlotState(CropStage.Sprout,false,(CropKind)99)));
        var save = tree.Root.GetNode<SaveSession>("SaveSession"); save.ActivePath = _path;
        var prefs = tree.Root.GetNode<PreferenceSession>("PreferenceSession");prefs.ActivePath = _prefs; prefs.TryCommit(PlayerPreferences.Defaults with {Language="vi"});
        var inventory = tree.Root.GetNode<SessionInventory>("SessionInventory");
        farm = tree.Root.GetNode<FarmingSession>("FarmingSession").Farm;
        save.NewGame(); tree.Root.GetNode<GameManager>("GameManager").StartGame();
        tree.ChangeSceneToFile(GreenwoodWorld.VillagePath);
        for(int i=0;i<240 && tree.CurrentScene?.SceneFilePath!=GreenwoodWorld.VillagePath;i++) await ToSignal(tree,SceneTree.SignalName.ProcessFrame);
        var village=(GreenhavenWorld)tree.CurrentScene; var player=village.GetNode<PlayerController>("Entities/Player");
        var shop=village.GetNode<ElaraHud>("ElaraHud");
        player.GlobalPosition=village.Entities.GetNode<Node2D>("Elara").GlobalPosition;
        Check("TC-754", village.TryInteract()); shop.ShowShop();
        var panel=shop.GetNode<Panel>("Root/DialoguePanel");
        var page=panel.GetNode<Button>("ShopPage"); var buy=panel.GetNode<Button>("BuySunberry");
        Check("TC-755", page.Visible && !buy.Visible && panel.GetNode<Button>("BuySeed").Visible);
        page.EmitSignal(BaseButton.SignalName.Pressed);
        Check("TC-756", buy.Visible && buy.Text.Contains("Nhật Dương") && !panel.GetNode<Button>("BuySeed").Visible);
        panel.GetNode<Button>("BuySeed").EmitSignal(BaseButton.SignalName.Pressed);
        Check("TC-757", inventory.Bag.Count(moon.Id) == 0);
        buy.EmitSignal(BaseButton.SignalName.Pressed);
        Check("TC-758", inventory.Bag.Count(sun.Id) == 1);
        prefs.TryCommit(prefs.Current with{Language="en"});
        Check("TC-759", buy.Text == "Buy Sunberry: 4c" && page.Text == "Grain & flour (3/9)");
        shop.Close();
        var plot=village.Entities.GetNode<FarmPlot>("FarmPlot0");player.GlobalPosition=plot.GlobalPosition;
        var hud=village.GetNode<InventoryHud>("InventoryHud");
        int slot=Enumerable.Range(0,inventory.Bag.Capacity).First(i=>inventory.Bag.GetSlot(i)?.Item.Id==sun.Id);
        hud.Select(slot);
        Check("TC-760", village.TryInteract() && farm.GetPlot(0).Kind==CropKind.Sunberry);
        var sprite=plot.GetNode<Sprite2D>("Crop");
        Check("TC-761", sprite.Visible && sprite.Texture.ResourcePath.Contains("sunberry/sprout"));
        Check("TC-762", village.TryInteract() && farm.GetPlot(0).Watered);
        farm.AdvanceDay();Check("TC-763", sprite.Texture.ResourcePath.Contains("sunberry/young"));
        Check("TC-764", save.TrySave("greenhaven",out _) && save.TryRead(out var state,out _) && state.Plots[0].Kind==CropKind.Sunberry && state.Plots[0].Growth==1);
        string file=ProjectSettings.GlobalizePath(_path);string original=File.ReadAllText(file);
        var json=JsonNode.Parse(original).AsObject(); var plotJson=json["Plots"][0].AsObject();
        plotJson["Growth"]=99;File.WriteAllText(file,json.ToJsonString());Check("TC-765",!save.TryRead(out _,out _));
        plotJson["Kind"]=99;File.WriteAllText(file,json.ToJsonString());Check("TC-766",!save.TryRead(out _,out _));
        plotJson.Remove("Kind");plotJson.Remove("Growth");File.WriteAllText(file,json.ToJsonString());
        Check("TC-767",save.TryRead(out var legacy,out _) && legacy.Plots[0]==new FarmPlotState(CropStage.Young,false));
        File.WriteAllText(file,original);save.NewGame();
        Check("TC-768",save.TryRead(out state,out _) && save.TryRestore(state) && farm.GetPlot(0).Growth==1 && sprite.Texture.ResourcePath.Contains("sunberry/young"));
        for(int i=0;i<2;i++){farm.TryWater(0);farm.AdvanceDay();}
        Check("TC-769",sprite.Texture.ResourcePath.Contains("sunberry/mature") && village.TryInteract() && inventory.Bag.Count(sunCrop.Id)==1 && inventory.Bag.Count(sun.Id)==1);
    }
    private void Check(string id,bool pass){GD.Print(id+(pass?" PASS":" FAIL"));if(!pass)_failures++;}
}
