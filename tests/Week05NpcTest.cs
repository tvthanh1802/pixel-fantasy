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

public partial class Week05NpcTest : Node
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
        ItemDefinition stone = GD.Load<ItemDefinition>("res://resources/items/stone.tres");
        NpcModel model = new();
        InventoryModel bag = new(4);
        int updates = 0;
        model.Changed += () => updates++;
        Check("TC-191", model.Coins == NpcModel.StarterCoins && model.Quest == FirstFlowStage.NotStarted);
        Check("TC-192", model.AcceptFirstFlow() && model.Quest == FirstFlowStage.InvestigateGreenwood && updates == 1);
        Check("TC-193", !model.AcceptFirstFlow() && updates == 1);
        Check("TC-194", model.BuySeed(bag, wood) == TradeResult.Unavailable && model.Coins == 12);
        Check("TC-195", model.BuySeed(bag, seed) == TradeResult.Success && model.Coins == 9 && bag.Count(seed.Id) == 1);
        InventoryModel full = new(1);
        full.TryAdd(wood, wood.MaxStack);
        Check("TC-196", model.BuySeed(full, seed) == TradeResult.BackpackFull && model.Coins == 9 && full.Count(wood.Id) == wood.MaxStack);
        Check("TC-197", model.Sell(bag, seed.Id) == TradeResult.Unavailable && bag.Count(seed.Id) == 1);
        Check("TC-198", model.Sell(bag, crop.Id) == TradeResult.MissingItem && model.Coins == 9);
        bag.TryAdd(crop, 1); bag.TryAdd(wood, 2); bag.TryAdd(stone, 1);
        Check("TC-199", model.Sell(bag, crop.Id) == TradeResult.Success && model.Coins == 15 && bag.Count(crop.Id) == 0);
        Check("TC-200", model.Sell(bag, wood.Id) == TradeResult.Success && model.Coins == 17 && bag.Count(wood.Id) == 1);
        Check("TC-201", model.Sell(bag, stone.Id) == TradeResult.Success && model.Coins == 19 && bag.Count(stone.Id) == 0);
        for (int i = 0; i < 6; i++) model.BuySeed(bag, seed);
        Check("TC-202", model.Coins == 1 && bag.Count(seed.Id) == 7);
        Check("TC-203", model.BuySeed(bag, seed) == TradeResult.InsufficientCoins && model.Coins == 1 && bag.Count(seed.Id) == 7);
        Check("TC-204", updates == 11);

        SceneManager scenes = tree.Root.GetNode<SceneManager>("SceneManager");
        if (tree.ChangeSceneToFile("res://scenes/main/main.tscn") != Error.Ok)
            throw new InvalidOperationException("Cannot bootstrap.");
        await WaitForScene(tree, scenes, WorldPath);
        if (scenes.ChangeScene(GreenhavenPath) != Error.Ok) throw new InvalidOperationException("Cannot enter.");
        await WaitForScene(tree, scenes, GreenhavenPath);
        GreenhavenWorld world = (GreenhavenWorld)tree.CurrentScene;
        PlayerController player = world.GetNode<PlayerController>("Entities/Player");
        SessionInventory session = tree.Root.GetNode<SessionInventory>("SessionInventory");
        NpcModel state = tree.Root.GetNode<NpcSession>("NpcSession").State;
        Elara npc = world.GetNode<Elara>("Entities/Elara");
        ElaraHud hud = world.GetNode<ElaraHud>("ElaraHud");
        Control panel = hud.GetNode<Control>("Root/DialoguePanel");
        var tradeBag=new InventoryModel(2);
        var trader=new NpcModel();
        int initialCoins=trader.Coins;
        Check("V293-buy-batch",trader.BuySeed(tradeBag,seed,3)==TradeResult.Success&&tradeBag.Count(seed.Id)==3&&trader.Coins==initialCoins-9);
        Check("V293-buy-rollback",trader.BuySeed(tradeBag,seed,5)==TradeResult.InsufficientCoins&&tradeBag.Count(seed.Id)==3&&trader.Coins==initialCoins-9);
        tradeBag.TryAdd(crop,3);
        Check("V293-sell-batch",trader.Sell(tradeBag,crop.Id,2)==TradeResult.Success&&tradeBag.Count(crop.Id)==1&&trader.Coins==initialCoins+3);
        Check("V293-sell-rollback",trader.Sell(tradeBag,crop.Id,2)==TradeResult.MissingItem&&tradeBag.Count(crop.Id)==1&&trader.Coins==initialCoins+3);
        Check("TC-205", world.GetNodeOrNull<StaticBody2D>("Entities/ResearchPlanter") != null &&
            world.GetNodeOrNull<StaticBody2D>("Entities/HerbWorkbench") != null && npc.GetNode<CollisionShape2D>("Collider").Shape != null);
        Check("TC-206", npc.GetNode<Sprite2D>("Sprite2D").Texture.GetSize() == new Vector2(32,32) &&
            panel.GetNode<TextureRect>("Portrait").Texture.GetSize() == new Vector2(96,96) &&
            panel.GetNode<TextureRect>("Portrait").Texture.ResourcePath==NpcDialoguePortrait.Path(FriendNpc.Elara,DialogueExpression.Concerned));
        player.GlobalPosition = new Vector2(50,210);
        Check("TC-207", !world.TryInteract() && !hud.IsOpen);
        player.GlobalPosition = npc.GlobalPosition + new Vector2(0,20);
        Check("TC-208", world.FindNearest(player.GlobalPosition) == npc && world.TryInteract() && hud.IsOpen && player.InputLocked);
        var speech=panel.GetNode<Label>("Dialogue");
        hud._Process(.1);
        Check("V29-speech",speech.VisibleCharacters>0&&speech.VisibleRatio<1);
        hud.Advance();
        Check("V29-skip",speech.VisibleRatio==1&&state.Quest==FirstFlowStage.NotStarted);
        Check("TC-209", npc.Facing == Vector2.Down && !world.TryInteract());
        world.OpenInventory(false);
        Check("TC-210", !world.GetNode<InventoryHud>("InventoryHud").IsOpen && player.InputLocked);
        Check("TC-211", panel.GetNode<Label>("Dialogue").Text.Contains("Greenwood") && panel.GetNode<Button>("Accept").Visible);
        panel.GetNode<Button>("Accept").EmitSignal(BaseButton.SignalName.Pressed);
        Check("TC-212", state.Quest == FirstFlowStage.InvestigateGreenwood && !panel.GetNode<Button>("Accept").Visible &&
            hud.GetNode<Label>("Root/Objective").Text.Contains("FIRST FLOW"));
        panel.GetNode<Button>("Trade").EmitSignal(BaseButton.SignalName.Pressed);
        Check("TC-213", hud.IsShopping && panel.GetNode<Button>("BuySeed").Visible);
        panel.GetNode<Button>("BuySeed").EmitSignal(BaseButton.SignalName.Pressed);
        Check("TC-214", state.Coins == 9 && session.Bag.Count(seed.Id) == 1);
        panel.GetNode<Button>("SellCrop").EmitSignal(BaseButton.SignalName.Pressed);
        Check("TC-215", state.Coins == 9 && panel.GetNode<Label>("Feedback").Text.Contains("don't have"));
        session.Bag.TryAdd(crop, 1);
        panel.GetNode<Button>("SellCrop").EmitSignal(BaseButton.SignalName.Pressed);
        Check("TC-216", state.Coins == 15 && session.Bag.Count(crop.Id) == 0);
        hud.Back();
        Check("TC-217", hud.IsOpen && !hud.IsShopping && player.InputLocked);
        hud.Back();
        Check("TC-218", !hud.IsOpen && !player.InputLocked);
        npc.Face(Vector2.Right);
        Check("TC-219", npc.Facing == Vector2.Right && npc.GetNode<Sprite2D>("Sprite2D").FlipH);
        npc.Face(Vector2.Up);
        Check("TC-220", npc.Facing == Vector2.Up && !npc.GetNode<Sprite2D>("Sprite2D").FlipH);
        if (scenes.ChangeScene(WorldPath) != Error.Ok) throw new InvalidOperationException("Cannot leave.");
        await WaitForScene(tree, scenes, WorldPath);
        if (scenes.ChangeScene(GreenhavenPath) != Error.Ok) throw new InvalidOperationException("Cannot return.");
        await WaitForScene(tree, scenes, GreenhavenPath);
        world = (GreenhavenWorld)tree.CurrentScene;
        hud = world.GetNode<ElaraHud>("ElaraHud");
        Check("TC-221", state.Coins == 15 && state.Quest == FirstFlowStage.InvestigateGreenwood &&
            session.Bag.Count(seed.Id) == 1 && !hud.IsOpen && hud.GetNode<Label>("Root/Objective").Text.Contains("FIRST FLOW"));
        player = world.GetNode<PlayerController>("Entities/Player");
        npc = world.GetNode<Elara>("Entities/Elara");
        player.GlobalPosition = npc.GlobalPosition + new Vector2(-20,0);
        Check("TC-222", world.TryInteract() && npc.Facing == Vector2.Left &&
            !hud.GetNode<Button>("Root/DialoguePanel/Accept").Visible);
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
