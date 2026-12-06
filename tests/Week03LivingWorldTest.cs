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

public partial class Week03LivingWorldTest : Node
{
    private const string WorldPath = "res://scenes/world/world.tscn";
    private const string GreenhavenPath = "res://scenes/world/greenhaven.tscn";
    private int _failures;

    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Always;
        CallDeferred(MethodName.Run);
    }

    private async void Run()
    {
        SceneTree tree = GetTree();
        GameManager game = GetNode<GameManager>("/root/GameManager");
        try
        {
            // Keep the runner alive across ChangeScene calls.
            if (tree.CurrentScene == this) tree.CurrentScene = null;
            await RunCases(tree, game);
        }
        catch (Exception exception)
        {
            _failures++;
            GD.PushError(exception.ToString());
        }
        finally
        {
            if (game.IsPaused) game.ResumeGame();
            // Release the active world before shutting down the managed engine.
            if(tree.CurrentScene is Node current && current!=this)
            {
                tree.CurrentScene=null;
                current.QueueFree();
                await ToSignal(tree,SceneTree.SignalName.ProcessFrame);
                await ToSignal(tree,SceneTree.SignalName.ProcessFrame);
            }
            tree.Quit(_failures == 0 ? 0 : 1);
        }
    }

    private async Task RunCases(SceneTree tree, GameManager game)
    {
        ItemDefinition wood = GD.Load<ItemDefinition>("res://resources/items/wood.tres");
        ItemDefinition stone = GD.Load<ItemDefinition>("res://resources/items/stone.tres");
        Check("TC-132", wood?.Id == "wood" && stone?.Id == "stone" &&
            wood.Icon?.GetSize() == new Vector2(24, 24) && stone.Icon?.GetSize() == new Vector2(24, 24));
        InventoryModel bag = new(2);
        int events = 0;
        bag.Changed += () => events++;
        Check("TC-133", bag.Capacity == 2 && bag.GetSlot(0) is null && bag.GetSlot(-1) is null);
        Check("TC-134", bag.TryAdd(wood, 98) && bag.Count("wood") == 98 && events == 1);
        Check("TC-135", bag.TryAdd(wood, 3) && bag.GetSlot(0)?.Quantity == 99 && bag.GetSlot(1)?.Quantity == 2);
        Check("TC-136", !bag.TryAdd(stone, 1) && bag.Count("stone") == 0 && events == 2);
        Check("TC-137", !bag.TryAdd(wood, 0) && !bag.TryAdd(wood, -1) && !bag.TryAdd(wood, 10000));
        Check("TC-138", !bag.TryRemoveAt(1, 3) && !bag.TryRemoveAt(9, 1) && bag.Count("wood") == 101);
        Check("TC-139", bag.TryRemoveAt(1, 2) && bag.GetSlot(1) is null && events == 3);
        InventoryModel chest = new(1);
        Check("TC-140", bag.TryTransferTo(0, chest, 20) && bag.Count("wood") == 79 && chest.Count("wood") == 20);
        Check("TC-141", !bag.TryTransferTo(0, chest, 80) && !bag.TryTransferTo(0, bag, 1) && bag.Count("wood") == 79);
        Check("TC-142", chest.TryAdd(wood, 79) && !bag.TryTransferTo(0, chest, 1) && bag.Count("wood") == 79);
        Check("TC-143", chest.TryTransferTo(0, bag, 99) && chest.Count("wood") == 0 && bag.Count("wood") == 178);

        SessionInventory isolated = new();
        try
        {
            Check("TC-144", isolated.TryCollect("test/wood", wood, 3) && !isolated.TryCollect("test/wood", wood, 3)
                && isolated.Bag.Count("wood") == 3);
            Check("TC-145", isolated.Bag.TryAdd(wood, isolated.Bag.Capacity * wood.MaxStack - 3) &&
                !isolated.TryCollect("test/stone", stone, 1) && !isolated.IsCollected("test/stone"));
        }
        finally { isolated.Free(); }

        SceneManager scenes = GetNode<SceneManager>("/root/SceneManager");
        if (tree.ChangeSceneToFile("res://scenes/main/main.tscn") != Error.Ok)
            throw new InvalidOperationException("Cannot load bootstrap.");
        await WaitForScene(tree, scenes, WorldPath);
        Check("TC-146", InputMap.HasAction(InputActions.Interact) && InputMap.HasAction(InputActions.Inventory));
        Check("TC-147", tree.CurrentScene.GetNodeOrNull<Button>("DebugUI/Center/Panel/Greenhaven") is not null);
        if (scenes.ChangeScene(GreenhavenPath) != Error.Ok) throw new InvalidOperationException("Cannot enter Greenhaven.");
        await WaitForScene(tree, scenes, GreenhavenPath);
        GreenhavenWorld world = (GreenhavenWorld)tree.CurrentScene;
        PlayerController player = world.GetNode<PlayerController>("Entities/Player");
        InventoryHud hud = world.GetNode<InventoryHud>("InventoryHud");
        SessionInventory session = tree.Root.GetNode<SessionInventory>("SessionInventory");
        TileMapLayer water = world.GetNode<TileMapLayer>("Environment/Water");
        Check("TC-148", world.GetNode<TileMapLayer>("Environment/Ground").GetUsedCells().Count == 880 &&
            water.CollisionEnabled && water.GetUsedCells().Count > 20);
        Check("TC-149", world.GetNode("Entities").GetChildren().OfType<ResourcePickup>().Count() == 8);
        player.GlobalPosition = new Vector2(50, 210);
        Check("TC-150", world.FindNearest(player.GlobalPosition) is null && !world.TryInteract());
        ResourcePickup pickup = world.GetNode<ResourcePickup>("Entities/Wood1");
        player.GlobalPosition = pickup.GlobalPosition;
        Check("TC-151", world.FindNearest(player.GlobalPosition) == pickup);
        Check("TC-152", world.TryInteract() && session.Bag.Count("wood") == 3 &&
            session.IsCollected("greenhaven/wood1") && !world.TryInteract());
        player.GlobalPosition = new Vector2(280, 174);
        Check("TC-153", world.TryInteract() && hud.IsOpen && hud.ChestOpen && player.InputLocked);
        hud.GetNode<TextureButton>("HUD/InventoryPanel/BagSlot0").EmitSignal(BaseButton.SignalName.Pressed);
        Check("TC-154", session.Bag.Count("wood") == 0 && session.Chest.Count("wood") == 3);
        world.CloseInventory();
        Check("TC-155", !hud.IsOpen && !player.InputLocked);
        game.PauseGame();
        Check("TC-156", !world.TryInteract());
        game.ResumeGame();
        if (scenes.ChangeScene(WorldPath) != Error.Ok) throw new InvalidOperationException("Cannot leave Greenhaven.");
        await WaitForScene(tree, scenes, WorldPath);
        if (scenes.ChangeScene(GreenhavenPath) != Error.Ok) throw new InvalidOperationException("Cannot return.");
        await WaitForScene(tree, scenes, GreenhavenPath);
        await tree.ToSignal(tree, SceneTree.SignalName.ProcessFrame);
        GreenhavenWorld returned = (GreenhavenWorld)tree.CurrentScene;
        Check("TC-157", session.Chest.Count("wood") == 3 && session.Bag.Count("wood") == 0 &&
            returned.GetNodeOrNull<Node>("Entities/Wood1") is null);
        Check("TC-158", returned.GetNode("Entities").GetChildren().OfType<PlayerController>().Count() == 1);
    }

    private static async Task WaitForScene(SceneTree tree, SceneManager manager, string path)
    {
        for (int i = 0; i < 240; i++)
        {
            if (!manager.IsTransitioning && tree.CurrentScene?.SceneFilePath == path) return;
            await tree.ToSignal(tree, SceneTree.SignalName.ProcessFrame);
        }
        throw new TimeoutException("Scene did not load: " + path);
    }

    private void Check(string id, bool result)
    {
        if (!result) _failures++;
        GD.Print(id + ": " + (result ? "PASS" : "FAIL"));
    }
}
