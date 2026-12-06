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

public partial class Week20CookingTest : Node
{
    private int _failures;
    private readonly string _path = "user://week20_" + Guid.NewGuid().ToString("N") + ".json";
    private readonly string _prefs = "user://week20_prefs_" + Guid.NewGuid().ToString("N") + ".json";
    public override void _Ready() { ProcessMode = ProcessModeEnum.Always; CallDeferred(MethodName.Run); }
    private async void Run()
    {
        var tree = GetTree();
        try { if (tree.CurrentScene == this) tree.CurrentScene = null; await Cases(tree); }
        catch (Exception ex) { _failures++; GD.PushError(ex.ToString()); }

        finally
        {
            // Release the active world before shutting down the test.
            var activeScene = tree.CurrentScene;

            if (activeScene != null)
            {
                tree.CurrentScene = null;
                activeScene.QueueFree();

                await ToSignal(tree, SceneTree.SignalName.ProcessFrame);
                await ToSignal(tree, SceneTree.SignalName.ProcessFrame);
            }

            foreach (string suffix in new[] { "", ".bak", ".tmp", ".bak.tmp" })
            {
                File.Delete(ProjectSettings.GlobalizePath(_path + suffix));
            }

            File.Delete(ProjectSettings.GlobalizePath(_prefs));

            tree.Quit(_failures == 0 ? 0 : 1);
        }

    }
    private static ItemDefinition Item(string id) => GD.Load<ItemDefinition>($"res://resources/items/{id}.tres");
    private async Task Cases(SceneTree tree)
    {
        var moon = Item("moonroot"); var sun = Item("sunberry"); var frost = Item("frostbloom");
        var stew = Item("moonroot_stew"); var jam = Item("sunberry_jam"); var tea = Item("frostbloom_tea");
        var bag = new InventoryModel(6); var cook = new CookingModel(bag); var combat = new CombatModel();
        Check("TC-772", CookingModel.RecipeCount == 12 && cook.Output(0).Item.Id == stew.Id && cook.Output(1).Item.Id == jam.Id && cook.Output(2).Item.Id == tea.Id);
        Check("TC-773", CookingModel.Food(stew.Id).Value.Healing == 2 && CookingModel.Food(jam.Id).Value.Healing == 3 && CookingModel.Food(tea.Id).Value.Healing == 4 && CookingModel.Food(moon.Id) == null);
        Check("TC-774", new[] { stew, jam, tea }.All(x => x.Icon.GetSize() == new Vector2(24, 24)) && stew.Icon != jam.Icon);
        var batchBag = new InventoryModel(2); var batch = new CookingModel(batchBag);
        batchBag.TryAdd(moon, 10);
        Check("V293-cook-preview", batch.Preview(0, 5) == CraftResult.Success && batchBag.Count(moon.Id) == 10);
        Check("V293-cook-rollback", batch.Cook(0, 6) == CraftResult.MissingMaterials && batchBag.Count(moon.Id) == 10);
        Check("V293-cook-batch", batch.Cook(0, 5) == CraftResult.Success && batchBag.Count(stew.Id) == 5 && batchBag.Count(moon.Id) == 0);
        int events = 0; bag.Changed += () => events++;
        Check("TC-775", cook.Cook(-1) == CraftResult.Unavailable && cook.Cook(12) == CraftResult.Unavailable && cook.Preview(0) == CraftResult.MissingMaterials && events == 0);
        bag.TryAdd(moon, 5); bag.TryAdd(sun, 1); bag.TryAdd(frost, 1); int before = events;
        Check("TC-776", cook.Preview(0) == CraftResult.Success && bag.Count(moon.Id) == 5 && events == before);
        Check("TC-777", cook.Cook(0) == CraftResult.Success && bag.Count(moon.Id) == 3 && bag.Count(stew.Id) == 1 && events == before + 1);
        Check("TC-778", cook.Cook(1) == CraftResult.Success && bag.Count(moon.Id) == 2 && bag.Count(sun.Id) == 0 && bag.Count(jam.Id) == 1);
        Check("TC-779", cook.Cook(2) == CraftResult.Success && bag.Count(moon.Id) == 1 && bag.Count(frost.Id) == 0 && bag.Count(tea.Id) == 1);
        Check("TC-780", cook.Cook(1) == CraftResult.MissingMaterials && bag.Count(moon.Id) == 1 && bag.Count(jam.Id) == 1);
        var tiny = new InventoryModel(1); var tinyCook = new CookingModel(tiny); tiny.TryAdd(moon, 3);
        Check("TC-781", tinyCook.Preview(0) == CraftResult.BackpackFull && tinyCook.Cook(0) == CraftResult.BackpackFull && tiny.Count(moon.Id) == 3);
        tiny.TryRemove(moon.Id, 1); Check("TC-782", tinyCook.Cook(0) == CraftResult.Success && tiny.Count(moon.Id) == 0 && tiny.Count(stew.Id) == 1);
        Check("TC-783", CookingModel.Eat(bag, combat, stew.Id, out int n) == FoodResult.FullHealth && n == 0 && bag.Count(stew.Id) == 1);
        Check("TC-784", CookingModel.Eat(bag, combat, moon.Id, out n) == FoodResult.Unavailable && n == 0);
        Check("TC-785", CookingModel.Eat(tiny, combat, jam.Id, out n) == FoodResult.MissingFood);
        combat.Restore(1, 3); combat.TrySwing(false); double cd = combat.AttackCooldown;
        bool coherent = false; bag.Changed += () => coherent = combat.Health == 3 && bag.Count(stew.Id) == 0;
        Check("TC-786", CookingModel.Eat(bag, combat, stew.Id, out n) == FoodResult.Success && n == 2 && combat.Health == 3 && coherent && combat.AttackCooldown == cd);
        Check("TC-787", CookingModel.Eat(bag, combat, jam.Id, out n) == FoodResult.Success && n == 2 && combat.Health == 5 && bag.Count(jam.Id) == 0);
        combat.Restore(0, 3); Check("TC-788", CookingModel.Eat(bag, combat, tea.Id, out n) == FoodResult.Unavailable && n == 0 && bag.Count(tea.Id) == 1);
        combat.Restore(1, 3); Check("TC-789", CookingModel.Eat(bag, combat, tea.Id, out n) == FoodResult.Success && n == 4 && combat.Health == 5 && bag.Count(tea.Id) == 0);
        Check("TC-790", InputMap.HasAction(InputActions.Eat) && InputMap.ActionGetEvents(InputActions.Eat).OfType<InputEventKey>().Any(x => x.PhysicalKeycode == Key.F));
        var save = tree.Root.GetNode<SaveSession>("SaveSession"); save.ActivePath = _path;
        var prefs = tree.Root.GetNode<PreferenceSession>("PreferenceSession"); prefs.ActivePath = _prefs; prefs.TryCommit(PlayerPreferences.Defaults with { Language = "vi" });
        var inv = tree.Root.GetNode<SessionInventory>("SessionInventory");
        var scenes = tree.Root.GetNode<SceneManager>("SceneManager");
        var farm = tree.Root.GetNode<FarmingSession>("FarmingSession").Farm;
        combat = tree.Root.GetNode<CombatSession>("CombatSession").State;
        save.NewGame(); tree.Root.GetNode<GameManager>("GameManager").StartGame();
        tree.ChangeSceneToFile(GreenwoodWorld.VillagePath); await Wait(tree, scenes, GreenwoodWorld.VillagePath);
        var village = (GreenhavenWorld)tree.CurrentScene; var player = village.GetNode<PlayerController>("Entities/Player");
        var hearth = village.Entities.GetNode<Node2D>("CookingHearth"); var hud = village.GetNode<CookingHud>("CookingHud");
        var terrain = village.GetNode<TileMapLayer>("Environment/Water");
        Check("TC-791", hearth.GetNode<Sprite2D>("Sprite2D").Texture.GetSize() == new Vector2(48, 48) && terrain.GetCellSourceId(terrain.LocalToMap(terrain.ToLocal(hearth.GlobalPosition))) < 0);
        Check("TC-792", village.FindNearest(hearth.GlobalPosition) == hearth && hud.TryCook(0) == CraftResult.Unavailable);
        player.GlobalPosition = hearth.GlobalPosition + new Vector2(0, 12);
        Check("TC-793", village.FindNearest(player.GlobalPosition) == hearth && village.TryInteract() && hud.IsOpen && player.InputLocked);
        var btn = hud.GetNode<Button>("Root/Panel/Cook0");
        Check("TC-794", btn.Disabled && hud.GetNode<Label>("Root/Panel/Title").Text.Contains("Nấu ăn"));
        Check("TC-795", !village.TryInteract() && !village.TryEat() && !village.GetNode<AdventureHud>("AdventureHud").OpenJournal());
        double minute = farm.MinuteOfDay; village.GetNode<DayNightCycle>("DayNightCycle").Tick(10);
        Check("TC-796", farm.MinuteOfDay == minute);
        inv.Bag.TryAdd(moon, 4); inv.Bag.TryAdd(sun, 1); inv.Bag.TryAdd(frost, 1);
        Check("TC-797", !btn.Disabled && btn.Text == "Nấu");
        btn.EmitSignal(BaseButton.SignalName.Pressed);
        Check("TC-798", inv.Bag.Count(stew.Id) == 1 && inv.Bag.Count(moon.Id) == 2);
        Check("TC-799", hud.TryCook(1) == CraftResult.Success && hud.TryCook(2) == CraftResult.Success && inv.Bag.Count(jam.Id) == 1 && inv.Bag.Count(tea.Id) == 1);
        prefs.TryCommit(prefs.Current with { Language = "en" });
        Check("TC-800", hud.GetNode<Label>("Root/Panel/Recipe2").Text == "Frostbloom tea  (+4 HP)" && btn.Disabled);
        hud.Close(); Check("TC-801", !player.InputLocked && !hud.IsOpen);
        var inventoryHud = village.GetNode<InventoryHud>("InventoryHud");
        int Slot(string id) => Enumerable.Range(0, inv.Bag.Capacity).First(i => inv.Bag.GetSlot(i)?.Item.Id == id);
        inventoryHud.Select(Slot(stew.Id));
        Check("TC-802", !village.TryEat() && inv.Bag.Count(stew.Id) == 1);
        player.GlobalPosition = village.Entities.GetNode<Node2D>("ForestGate").GlobalPosition;
        Check("TC-803", village.TryInteract()); await Wait(tree, scenes, GreenwoodWorld.Path);
        var forest = (GreenwoodWorld)tree.CurrentScene; inventoryHud = forest.GetNode<InventoryHud>("InventoryHud");
        int jamSlot = Slot(jam.Id); forest._UnhandledInput(new InputEventKey { PhysicalKeycode = (Key)(49 + jamSlot), Pressed = true });
        Check("TC-804", inventoryHud.SelectedItem?.Id == jam.Id);
        combat.Restore(2, 3); forest._UnhandledInput(new InputEventAction { Action = InputActions.Eat, Pressed = true });
        Check("TC-805", combat.Health == 5 && inv.Bag.Count(jam.Id) == 0);
        inventoryHud.Select(Slot(tea.Id)); combat.Restore(1, 3);
        var tools = forest.GetNode<AdventureHud>("AdventureHud"); Check("TC-806", tools.OpenJournal() && !forest.TryEat() && inv.Bag.Count(tea.Id) == 1); tools.Close();
        Check("TC-807", forest.TryEat() && combat.Health == 5 && inv.Bag.Count(tea.Id) == 0);
        Check("TC-808", save.TrySave("greenwood", out _) && save.TryRead(out var snap, out _) && snap.Bag.Any(x => x?.Id == stew.Id) && snap.Health == 5);
        save.NewGame(); Check("TC-809", inv.Bag.Count(stew.Id) == 0 && save.TryRead(out snap, out _) && save.TryRestore(snap) && inv.Bag.Count(stew.Id) == 1);
        inventoryHud.Select(Slot(stew.Id)); combat.Restore(2, 3);
        Check("TC-810", forest.TryEat() && combat.Health == 4 && inv.Bag.Count(stew.Id) == 0);
        Check("TC-811", save.TrySave("greenwood", out _) && save.TryRead(out snap, out _) && snap.Health == 4 && save.TryReadBackup(out var backup, out _) && backup.Bag.Any(x => x?.Id == stew.Id));
    }
    private async Task Wait(SceneTree tree, SceneManager scenes, string path)
    {
        for (int i = 0; i < 240; i++) { await ToSignal(tree, SceneTree.SignalName.ProcessFrame); if (tree.CurrentScene?.SceneFilePath == path && !scenes.IsTransitioning) return; }
        throw new Exception("Scene transition timed out: " + path);
    }
    private void Check(string id, bool pass) { GD.Print(id + (pass ? " PASS" : " FAIL")); if (!pass) _failures++; }
}
