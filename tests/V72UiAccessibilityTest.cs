using System;
using Godot;
using PixelFantasy.Core;
using PixelFantasy.Systems;
using PixelFantasy.UI;
using PixelFantasy.World;

namespace PixelFantasy.Tests;

public partial class V72UiAccessibilityTest : Node
{
    private int _failures;
    public override void _Ready() => CallDeferred(MethodName.Run);

    private void Check(string id, bool condition)
    {
        GD.Print($"TC-V72-{id}: {(condition ? "PASS" : "FAIL")}");
        if (!condition) _failures++;
    }

    private async void Run()
    {
        SceneTree tree = GetTree();
        try
        {
            Check("season-cell", SeasonalUi.Region(3,3) == new Rect2(48,48,16,16));
            Check("season-animation", SeasonalUi.FrameAt(.31,false) == 2);
            Check("season-animation-end", SeasonalUi.FrameAt(1,false) == 0);
            Check("season-reduced-motion", SeasonalUi.FrameAt(.31,true) == 0);
            Check("season-palette", SeasonalUi.Accent(0) != SeasonalUi.Accent(1));
            Check("season-atlas", GD.Load<Texture2D>("res://assets/sprites/ui/v72/season_seals.png").GetSize() == new Vector2(64,64));
            Check("search-accents", InventorySearch.Matches("da go", "Đá", "Gỗ"));
            Check("search-case", InventorySearch.Matches("MOON ROOT", "Moonroot"));
            Check("search-id", InventorySearch.Matches("stone_fitting", "Phụ kiện đá", "stone_fitting"));
            Check("search-negative", !InventorySearch.Matches("wood seed", "Wood"));
            Check("search-empty", InventorySearch.Matches("  ", "Wood"));
            Check("missing-units", MaterialRequirements.Missing(2, 5) == 3);
            Check("missing-zero", MaterialRequirements.Missing(8, 5) == 0);
            Check("meadow-locked", !MaterialRequirements.MeadowAffordable(false, 999, 999, 999));
            Check("meadow-coins", !MaterialRequirements.MeadowAffordable(true, 44, 3, 2));
            Check("meadow-planks", !MaterialRequirements.MeadowAffordable(true, 45, 2, 2));
            Check("meadow-fittings", !MaterialRequirements.MeadowAffordable(true, 45, 3, 1));
            Check("meadow-exact", MaterialRequirements.MeadowAffordable(true, 45, 3, 2));
            LocaleText.SetLanguage("en");
            Check("english-shortage", MaterialRequirements.Describe("Wood", 1, 3).Contains("Missing 2"));
            LocaleText.SetLanguage("vi");
            Check("vietnamese-shortage", MaterialRequirements.Describe("Gỗ", 1, 3).Contains("Thiếu 2"));
            Check("requirements-complete", MaterialRequirements.Describe("Gỗ", 3, 3).Contains("✓"));
            LocaleText.SetLanguage("en");
            foreach (string name in new[] {"requirement_ready", "requirement_missing"})
            {
                Texture2D texture = GD.Load<Texture2D>($"res://assets/sprites/ui/v72/{name}.png");
                Check("asset-" + name, texture != null && texture.GetSize() == new Vector2(16,16));
            }

            if (tree.CurrentScene == this) tree.CurrentScene = null;
            var prefs = tree.Root.GetNode<PreferenceSession>("PreferenceSession");
            prefs.TryCommit(prefs.Current with { ReducedMotion = false });
            tree.Root.GetNode<SaveSession>("SaveSession").NewGame();
            tree.Root.GetNode<GameManager>("GameManager").StartGame();
            var scenes = tree.Root.GetNode<SceneManager>("SceneManager");
            if (scenes.ChangeScene(GreenwoodWorld.VillagePath) != Error.Ok)
                throw new InvalidOperationException("Cannot load Greenhaven");
            for (int i = 0; i < 240 && tree.CurrentScene?.SceneFilePath != GreenwoodWorld.VillagePath; i++)
                await ToSignal(tree, SceneTree.SignalName.ProcessFrame);
            await ToSignal(tree, SceneTree.SignalName.ProcessFrame);
            var village = (GreenhavenWorld)tree.CurrentScene;
            var hud = village.GetNode<InventoryHud>("InventoryHud");
            var panel = hud.GetNode<Panel>("HUD/InventoryPanel");
            var search = panel.GetNode<LineEdit>("ItemSearch");
            var filter = panel.GetNode<OptionButton>("CategoryFilter");
            Check("compact-hotbar", hud.GetNode<Control>("HUD/HotbarFrame").Size.X == 288);
            Check("touch-slot-size", hud.GetNode<Control>("HUD/HotbarSlot0").Size == new Vector2(32,32));
            hud.Open(false);
            Check("inventory-focus", hud.GetViewport().GuiGetFocusOwner() != null);
            search.Text = "seed";
            filter.Select(2);
            search.EmitSignal(LineEdit.SignalName.TextChanged, search.Text);
            int previousPage = hud.BagPage;
            hud.Close();
            Check("close-logical", !hud.IsOpen);
            Check("fade-no-focus", panel.FocusBehaviorRecursive == Control.FocusBehaviorRecursiveEnum.Disabled || !panel.Visible);
            Check("fade-no-pointer", panel.MouseBehaviorRecursive == Control.MouseBehaviorRecursiveEnum.Disabled || !panel.Visible);
            hud.Open(false);
            Check("bag-search-memory", search.Text == "seed");
            Check("bag-filter-memory", filter.Selected == 2 && hud.BagPage == previousPage);
            Check("reopen-restores-input", panel.FocusBehaviorRecursive != Control.FocusBehaviorRecursiveEnum.Disabled);
            hud.Close();
            hud.Open(true);
            Check("chest-independent", search.Text == "" && filter.Selected == 0);
            search.Text = "wood"; hud.Close(); hud.Open(false);
            Check("bag-independent", search.Text == "seed"); hud.Close();

            var craft = village.GetNode<CraftingHud>("CraftingHud");
            craft.Open(0);
            Check("craft-requirement-row", craft.GetNode<Label>("Root/Panel/Costs0").Text.Length > 0);
            craft.SetPage(1); craft.Close(); craft.Open();
            Check("craft-page-memory", craft.Page == 1); craft.Close();
            var shop = village.GetNode<ElaraHud>("ElaraHud");
            shop.Open(); shop.ShowShop();
            var next = shop.GetNode<Button>("Root/DialoguePanel/ShopPage");
            for (int i = 0; i < 7; i++) next.EmitSignal(BaseButton.SignalName.Pressed);
            string pageLabel = next.Text; shop.Close();
            shop.Open(); shop.ShowShop();
            Check("shop-page-memory", next.Text == pageLabel); shop.Close();
            var adventure = village.GetNode<AdventureHud>("AdventureHud");
            Check("pause-open", adventure.OpenPause());
            var focus = hud.GetViewport().GuiGetFocusOwner() as Button;
            Check("pause-focus", focus != null && !string.IsNullOrEmpty(focus.FocusNeighborBottom.ToString()));
            adventure.Close();
            Check("pause-release", !tree.Paused);
        }
        catch (Exception ex) { _failures++; GD.PushError(ex.ToString()); }
        finally { tree.Quit(_failures == 0 ? 0 : 1); }
    }
}
