using System;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using PixelFantasy.Core;
using PixelFantasy.Player;
using PixelFantasy.Systems;
using PixelFantasy.UI;
using PixelFantasy.World;

namespace PixelFantasy.Tests;

public partial class Week04FarmingTest : Node
{
    private int _failures;
    private const string WorldPath = "res://scenes/world/world.tscn";
    private const string GreenhavenPath = "res://scenes/world/greenhaven.tscn";

    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Always;
        CallDeferred(MethodName.Run);
    }

    private async void Run()
    {
        SceneTree tree = GetTree();
        try
        {
            if (tree.CurrentScene == this) tree.CurrentScene = null;
            await RunCases(tree);
        }
        catch (Exception ex)
        {
            _failures++;
            GD.PushError(ex.ToString());
        }
        finally { tree.Quit(_failures == 0 ? 0 : 1); }
    }

    private async Task RunCases(SceneTree tree)
    {
        ItemDefinition seed = GD.Load<ItemDefinition>("res://resources/items/moonroot_seed.tres");
        ItemDefinition crop = GD.Load<ItemDefinition>("res://resources/items/moonroot.tres");
        ItemDefinition wood = GD.Load<ItemDefinition>("res://resources/items/wood.tres");
        Check("TC-159", seed?.Id == "moonroot_seed" && crop?.Id == "moonroot" &&
            seed.Icon.GetSize() == new Vector2(24,24) && crop.Icon.GetSize() == new Vector2(24,24));
        FarmingModel farm = new();
        InventoryModel bag = new(3);
        Check("TC-160", FarmingModel.PlotCount == 6 && farm.Day == 1 && farm.Year == 1 && farm.SeasonName == "Spring");
        Check("TC-161", !farm.TryPlant(-1, bag, seed) && !farm.TryPlant(6, bag, seed) &&
            !farm.TryPlant(0, bag, seed) && farm.GetPlot(0).Stage == CropStage.Empty);
        Check("TC-162", bag.TryAdd(seed, 6) && farm.TryPlant(0, bag, seed) &&
            bag.Count(seed.Id) == 5 && farm.GetPlot(0).Stage == CropStage.Sprout);
        Check("TC-163", !farm.TryPlant(0, bag, seed) && bag.Count(seed.Id) == 5);
        Check("TC-164", !farm.TryWater(1) && !farm.TryWater(-1) && !farm.TryHarvest(0, bag, crop, seed));
        farm.AdvanceDay();
        Check("TC-165", farm.Day == 2 && farm.GetPlot(0).Stage == CropStage.Sprout);
        Check("TC-166", farm.TryWater(0) && farm.GetPlot(0).Watered && !farm.TryWater(0));
        farm.AdvanceDay();
        Check("TC-167", farm.GetPlot(0).Stage == CropStage.Young && !farm.GetPlot(0).Watered);
        farm.AdvanceDay();
        Check("TC-168", farm.GetPlot(0).Stage == CropStage.Young && !farm.TryHarvest(0, bag, crop, seed));
        Check("TC-169", farm.TryWater(0));
        farm.AdvanceDay();
        Check("TC-170", farm.GetPlot(0).Stage == CropStage.Mature && !farm.TryWater(0));
        InventoryModel full = new(1);
        full.TryAdd(wood, 99);
        Check("TC-171", !farm.TryHarvest(0, full, crop, seed) && farm.GetPlot(0).Stage == CropStage.Mature &&
            full.Count(wood.Id) == 99);
        InventoryModel oneSlot = new(1);
        Check("TC-172", !farm.TryHarvest(0, oneSlot, crop, seed) && oneSlot.Count(crop.Id) == 0 &&
            farm.GetPlot(0).Stage == CropStage.Mature);
        Check("TC-173", farm.TryHarvest(0, bag, crop, seed) && bag.Count(crop.Id) == 1 &&
            bag.Count(seed.Id) == 6 && farm.GetPlot(0).Stage == CropStage.Empty);
        Check("TC-174", !farm.TryHarvest(0, bag, crop, seed) && bag.Count(crop.Id) == 1);
        for (int i=0;i<6;i++) farm.TryPlant(i, bag, seed);
        Check("TC-175", Enumerable.Range(0,6).All(i => farm.GetPlot(i).Stage == CropStage.Sprout) &&
            bag.Count(seed.Id) == 0);
        farm.TryWater(1); farm.AdvanceDay();
        Check("TC-176", farm.GetPlot(1).Stage == CropStage.Young && farm.GetPlot(0).Stage == CropStage.Sprout);
        while (farm.Day < 15) farm.AdvanceDay();
        Check("TC-177", farm.SeasonName == "Summer" && farm.DayOfSeason == 1 && farm.Year == 1);
        while (farm.Day < 57) farm.AdvanceDay();
        Check("TC-178", farm.SeasonName == "Spring" && farm.DayOfSeason == 1 && farm.Year == 2);

        SceneManager scenes = tree.Root.GetNode<SceneManager>("SceneManager");
        if (tree.ChangeSceneToFile("res://scenes/main/main.tscn") != Error.Ok)
            throw new InvalidOperationException("Cannot bootstrap.");
        await WaitForScene(tree, scenes, WorldPath);
        if (scenes.ChangeScene(GreenhavenPath) != Error.Ok) throw new InvalidOperationException("Cannot enter.");
        await WaitForScene(tree, scenes, GreenhavenPath);
        GreenhavenWorld world = (GreenhavenWorld)tree.CurrentScene;
        PlayerController player = world.GetNode<PlayerController>("Entities/Player");
        SessionInventory session = tree.Root.GetNode<SessionInventory>("SessionInventory");
        FarmingSession farming = tree.Root.GetNode<FarmingSession>("FarmingSession");
        InventoryHud hud = world.GetNode<InventoryHud>("InventoryHud");
        Check("TC-179", world.GetNode("Entities").GetChildren().OfType<FarmPlot>().Count(p=>p.Visible) == 6 &&
            world.GetNodeOrNull<StaticBody2D>("Entities/Cottage") is not null);
        Check("TC-180", farming.StarterSuppliesClaimed && session.Chest.Count(seed.Id) == 6);
        player.GlobalPosition = new Vector2(280,174);
        Check("TC-181", world.TryInteract() && hud.ChestOpen);
        hud.GetNode<TextureButton>("HUD/InventoryPanel/Chest/ChestSlot0").EmitSignal(BaseButton.SignalName.Pressed);
        Check("TC-182", session.Bag.Count(seed.Id) == 6 && session.Chest.Count(seed.Id) == 0);
        world.CloseInventory();
        FarmPlot plot = world.GetNode<FarmPlot>("Entities/FarmPlot0");
        player.GlobalPosition = plot.GlobalPosition;
        Check("TC-183", world.FindNearest(player.GlobalPosition) == plot && world.TryInteract() &&
            farming.Farm.GetPlot(0).Stage == CropStage.Sprout && plot.GetNode<Sprite2D>("Crop").Visible);
        Check("TC-184", world.TryInteract() && farming.Farm.GetPlot(0).Watered && !world.TryInteract());
        player.GlobalPosition = new Vector2(171,240);
        Check("TC-185", world.TryInteract() && farming.Farm.Day == 2 &&
            farming.Farm.GetPlot(0).Stage == CropStage.Young);
        player.GlobalPosition = plot.GlobalPosition;
        Check("TC-186", world.TryInteract() && farming.Farm.GetPlot(0).Watered);
        player.GlobalPosition = new Vector2(171,240);
        Check("TC-187", world.TryInteract() && farming.Farm.Day == 3 &&
            farming.Farm.GetPlot(0).Stage == CropStage.Mature);
        player.GlobalPosition = plot.GlobalPosition;
        Check("TC-188", world.TryInteract() && session.Bag.Count(crop.Id) == 1 &&
            session.Bag.Count(seed.Id) == 6 && !plot.GetNode<Sprite2D>("Crop").Visible);
        Check("TC-189", world.TryInteract() && farming.Farm.GetPlot(0).Stage == CropStage.Sprout);
        if (scenes.ChangeScene(WorldPath) != Error.Ok) throw new InvalidOperationException("Cannot leave.");
        await WaitForScene(tree, scenes, WorldPath);
        if (scenes.ChangeScene(GreenhavenPath) != Error.Ok) throw new InvalidOperationException("Cannot return.");
        await WaitForScene(tree, scenes, GreenhavenPath);
        Check("TC-190", farming.Farm.Day == 3 && farming.Farm.GetPlot(0).Stage == CropStage.Sprout &&
            session.Chest.Count(seed.Id) == 0 && session.Bag.Count(seed.Id) == 5 &&
            tree.CurrentScene.GetNode<Sprite2D>("Entities/FarmPlot0/Crop").Visible);
    }

    private static async Task WaitForScene(SceneTree tree, SceneManager scenes, string path)
    {
        for (int i=0;i<240;i++)
        {
            if (!scenes.IsTransitioning && tree.CurrentScene?.SceneFilePath == path) return;
            await tree.ToSignal(tree, SceneTree.SignalName.ProcessFrame);
        }
        throw new TimeoutException("Scene did not load: " + path);
    }

    private void Check(string id, bool ok)
    {
        if (!ok) _failures++;
        GD.Print(id + ": " + (ok ? "PASS" : "FAIL"));
    }
}
