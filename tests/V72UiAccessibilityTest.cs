using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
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

    private static void Joy(Viewport viewport, JoyButton button)
    {
        viewport.PushInput(new InputEventJoypadButton{ButtonIndex=button,Pressed=true});
        viewport.PushInput(new InputEventJoypadButton{ButtonIndex=button,Pressed=false});
    }
    private bool JoyTo(Control root, Control target)
    {
        var viewport=root.GetViewport();
        int count=MenuAccess.Targets(root).Count;
        for(int i=0;i<count;i++)
        {
            if(viewport.GuiGetFocusOwner()==target)return true;
            Joy(viewport,JoyButton.DpadRight);
        }
        return viewport.GuiGetFocusOwner()==target;
    }
    private async Task<Node> LoadRegion(SceneManager scenes,string path)
    {
        if(scenes.ChangeScene(path)!=Error.Ok)throw new InvalidOperationException("Cannot load "+path);
        for(int i=0;i<240 && (GetTree().CurrentScene?.SceneFilePath!=path||scenes.IsTransitioning);i++)
            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
        await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
        if(GetTree().CurrentScene?.SceneFilePath!=path)throw new InvalidOperationException("Scene not loaded "+path);
        return GetTree().CurrentScene;
    }

    private async Task ControllerRing(string id, Control root)
    {
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        var targets = MenuAccess.Targets(root);
        var seen = new HashSet<Control>();
        var viewport = root.GetViewport();
        for (int i = 0; i < targets.Count; i++)
        {
            var owner = viewport.GuiGetFocusOwner();
            if (owner != null) seen.Add(owner);
            viewport.PushInput(new InputEventJoypadButton { ButtonIndex=JoyButton.DpadRight, Pressed=true });
            viewport.PushInput(new InputEventJoypadButton { ButtonIndex=JoyButton.DpadRight, Pressed=false });
        }
        Check(id+"-right-ring", targets.Count>0 && seen.SetEquals(targets));
        foreach (var direction in new[]{JoyButton.DpadLeft,JoyButton.DpadUp,JoyButton.DpadDown})
        {
            viewport.PushInput(new InputEventJoypadButton{ButtonIndex=direction,Pressed=true});
            viewport.PushInput(new InputEventJoypadButton{ButtonIndex=direction,Pressed=false});
            Check(id+"-"+direction,targets.Contains(viewport.GuiGetFocusOwner()));
        }
    }

    private async Task LegacyLayout(string id, Control panel)
    {
        await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
        await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
        var controls=panel.GetChildren().OfType<Control>().Where(c=>c.Visible && (c is Label or Button or TextureRect)).ToArray();
        Check(id+"-width",controls.All(c=>c.Position.X>=0 && c.Position.X+c.Size.X<=panel.Size.X));
        Check(id+"-no-overlap",controls.All(c=>controls.All(d=>c==d||!c.GetRect().Intersects(d.GetRect()))));
        Check(id+"-touch",controls.OfType<Button>().All(b=>b.Size.Y>=32));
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
            var meadowModel=new AwakeningModel();
            meadowModel.Restore(default(AwakeningProgress) with {MeadowOwned=true});
            Check("eight-cells",AwakeningModel.MeadowCells==8&&MeadowParcel.Pads.Length==8);
            Check("meadow-preview",meadowModel.CanPlaceMeadow(7,1,true)&&!meadowModel.CanPlaceMeadow(7,1,false));
            Check("meadow-place-move-rotate",meadowModel.SetMeadow(7,1,true)&&meadowModel.MoveMeadow(7,6,true)&&meadowModel.RotateMeadow(6,true));
            Check("meadow-undo-blocked",!meadowModel.UndoMeadow(_=>false)&&meadowModel.CanUndoMeadow);
            Check("meadow-undo",meadowModel.UndoMeadow(_=>true)&&meadowModel.MeadowFacing(6)==0&&!meadowModel.CanUndoMeadow);
            Check("meadow-store",meadowModel.SetMeadow(6,0,true)&&meadowModel.MeadowCount==0);
            Check("meadow-persist-valid",AwakeningModel.ValidMeadow(meadowModel.State));
            Check("elara-production",NpcDialoguePortrait.Load(FriendNpc.Elara,DialogueExpression.Happy) is Texture2D e && e.GetSize()==new Vector2(96,96) && e.ResourcePath.EndsWith("/elara/production_happy.png"));
            Check("garrick-production",NpcDialoguePortrait.Path(FriendNpc.Garrick).EndsWith("/garrick/production_neutral.png"));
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
            var title=(TitleMenu)await LoadRegion(scenes,SaveSession.MenuPath);
            await ControllerRing("title",title);
            var titleSettings=title.GetNode<SettingsPanel>("SettingsPanel");
            Check("title-settings-reachable",JoyTo(title,title.GetNode<Button>("Settings")));
            Joy(title.GetViewport(),JoyButton.A);
            Check("title-settings-open",titleSettings.Visible);
            await ControllerRing("title-settings",titleSettings);
            var volume=titleSettings.FindChild("Volume",true,false) as HSlider;
            Check("volume-reachable",volume!=null&&JoyTo(titleSettings,volume));
            if(volume!=null)
            {
                double previous=volume.Value;
                Joy(titleSettings.GetViewport(),previous>=volume.MaxValue?JoyButton.LeftShoulder:JoyButton.RightShoulder);
                Check("volume-joypad-adjust",volume.Value!=previous);
            }
            titleSettings.Cancel();
            var village = (GreenhavenWorld)await LoadRegion(scenes,GreenwoodWorld.VillagePath);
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
            await ControllerRing("pause",adventure.GetNode<Control>("PausePanel"));
            adventure.Close();
            Check("pause-release", !tree.Paused);
            prefs.TryCommit(prefs.Current with {Language="vi",LargeDialogue=true});
            shop.Open(); await ControllerRing("elara-dialogue",shop.GetNode<Control>("Root/DialoguePanel"));
            await LegacyLayout("elara-dialogue",shop.GetNode<Control>("Root/DialoguePanel"));
            shop.ShowShop();
            for(int i=0;i<9;i++){
                await ControllerRing("shop-page-"+i,shop.GetNode<Control>("Root/DialoguePanel"));
                await LegacyLayout("shop-page-"+i,shop.GetNode<Control>("Root/DialoguePanel"));
                Check("shop-next-reachable-"+i,JoyTo(shop.GetNode<Control>("Root/DialoguePanel"),next));
                Joy(shop.GetViewport(),JoyButton.A);
            }
            shop.Close();
            for(int i=0;i<3;i++){
                craft.Open(i);await ControllerRing("craft-"+i,craft.GetNode<Control>("Root/Panel"));
                await LegacyLayout("craft-"+i,craft.GetNode<Control>("Root/Panel"));craft.Close();
            }
            var friends=village.GetNode<FriendshipHud>("FriendshipHud");
            foreach(var npc in new[]{FriendNpc.Elara,FriendNpc.Garrick}){
                friends.Open(npc);await ControllerRing("friend-"+npc,friends.GetNode<Control>("Root"));
                var fp=friends.GetNode<Control>("Root/Panel");
                await LegacyLayout("friend-"+npc,fp);
                Check("single-portrait-"+npc,!fp.GetNode<TextureRect>("GarrickPortrait").Visible &&
                    fp.GetNode<TextureRect>("ElaraPortrait").Texture is Texture2D portrait &&
                    portrait.GetSize()==new Vector2(96,96) &&
                    new[]{DialogueExpression.Neutral,DialogueExpression.Happy,DialogueExpression.Concerned,DialogueExpression.Curious}
                        .Any(expression=>portrait.ResourcePath==NpcDialoguePortrait.Path(npc,expression)));
                friends.Close();
            }
            var cooking=village.GetNode<CookingHud>("CookingHud");cooking.Open();
            await ControllerRing("cooking",cooking.GetNode<Control>("Root"));await LegacyLayout("cooking",cooking.GetNode<Control>("Root/Panel"));cooking.Close();
            var land=village.GetNode<LandHud>("LandHud");land.Open();await ControllerRing("land",land.GetNode<Control>("Root"));land.Close();
            var requests=village.GetNode<RequestHud>("RequestHud");requests.Open();await ControllerRing("requests",requests.GetNode<Control>("Root"));requests.Close();
            var expedition=village.GetNode<ExpeditionHud>("ExpeditionHud");expedition.Open(false);await ControllerRing("expedition",expedition.GetNode<Control>("Root"));expedition.Close();
            expedition.Open(true);await ControllerRing("helper",expedition.GetNode<Control>("Root"));expedition.Close();
            var expansion=village.GetNode<FarmExpansionHud>("FarmExpansionHud");expansion.Open();await ControllerRing("expansion",expansion.GetNode<Control>("Root"));expansion.Close();
            var sanctuary=village.GetNode<SanctuaryHud>("SanctuaryHud");sanctuary.Open();await ControllerRing("sanctuary",sanctuary.GetNode<Control>("Root"));sanctuary.Close();
            var tea=village.GetNode<TeaGardenHud>("TeaGardenHud");tea.Open();await ControllerRing("tea",tea.GetNode<Control>("Root"));tea.Close();
            var fair=village.GetNode<LanternFairHud>("LanternFairHud");fair.Open();await ControllerRing("fair",fair.GetNode<Control>("Root"));fair.Close();
            var guild=village.GetNode<AwakeningPanel>("GuildPanel");guild.Open();await ControllerRing("guild",guild.GetNode<Control>("Root"));guild.Close();
            hud.Open(false);await ControllerRing("inventory",panel);
            Check("filter-controller-reachable",JoyTo(panel,filter));
            Joy(panel.GetViewport(),JoyButton.A);
            var popup=filter.GetPopup();
            Check("filter-popup-open",popup.Visible);
            if(popup.Visible)
            {
                await ToSignal(tree, SceneTree.SignalName.ProcessFrame);
                await ToSignal(tree, SceneTree.SignalName.ProcessFrame);

                Input.ParseInputEvent(new InputEventJoypadButton { Device=0, ButtonIndex=JoyButton.DpadDown, Pressed=true });
                Input.FlushBufferedEvents();
                await ToSignal(tree, SceneTree.SignalName.ProcessFrame);
                Input.ParseInputEvent(new InputEventJoypadButton { Device=0, ButtonIndex=JoyButton.DpadDown, Pressed=false });
                Input.FlushBufferedEvents();
                await ToSignal(tree, SceneTree.SignalName.ProcessFrame);

                Input.ParseInputEvent(new InputEventJoypadButton { Device=0, ButtonIndex=JoyButton.A, Pressed=true });
                Input.FlushBufferedEvents();
                await ToSignal(tree, SceneTree.SignalName.ProcessFrame);
                Input.ParseInputEvent(new InputEventJoypadButton { Device=0, ButtonIndex=JoyButton.A, Pressed=false });
                Input.FlushBufferedEvents();
                await ToSignal(tree, SceneTree.SignalName.ProcessFrame);
                await ToSignal(tree, SceneTree.SignalName.ProcessFrame);
                Check("filter-popup-accept",!popup.Visible);
                if(popup.Visible)popup.Hide();
            }
            hud.Close();
            hud.Open(true);await ControllerRing("chest",panel);hud.Close();

            // Enter the tools branch from pause using D-pad and A, not shortcuts.
            string[] toolIds={"Journal","WorldAtlas","EquipmentPanel","MasteryPanel","FieldGuidePanel","CartographyPanel","MemoryPanel","ManagementPanel"};
            for(int i=0;i<toolIds.Length;i++)
            {
                Check("pause-open-"+i,adventure.OpenPause());
                var pauseRoot=adventure.GetNode<Control>("PausePanel");
                Check("tools-reachable-"+i,JoyTo(pauseRoot,pauseRoot.GetNode<Button>("Panel/Tools")));
                Joy(pauseRoot.GetViewport(),JoyButton.A);
                await ControllerRing("pause-tools-"+i,pauseRoot);
                Check("tool-reachable-"+i,JoyTo(pauseRoot,pauseRoot.GetNode<Button>($"Panel/Tool{i}")));
                Joy(pauseRoot.GetViewport(),JoyButton.A);
                var tool=adventure.GetNode<Control>(toolIds[i]);
                Check("tool-open-"+i,tool.Visible);
                await ControllerRing("tool-"+toolIds[i],tool);
                if(tool is FieldGuidePanel guide)
                {
                    guide.OpenCatalog(false);await ControllerRing("catalog-plants",guide);
                    guide.OpenCatalog(true);await ControllerRing("catalog-creatures",guide);
                }
                adventure.Close();
            }
            Check("settings-open",adventure.OpenSettings());
            await ControllerRing("game-settings",adventure.GetNode<Control>("SettingsPanel"));
            adventure.Close();

            // Test fixtures enter existing region scenes directly; no progression
            // gates are changed by product code. Navigation within each uses joypad.
            var npcs=tree.Root.GetNode<NpcSession>("NpcSession");
            var grove=await LoadRegion(scenes,GreenwoodWorld.Path);
            npcs.State.AcceptFirstFlow();npcs.State.DiscoverChannel();
            var aether=grove.GetNode<AetherHud>("AetherHud");aether.Open();
            await ControllerRing("aether",aether.GetNode<Control>("Root/PuzzlePanel"));aether.Close();

            var cottage=await LoadRegion(scenes,CottageWorld.Path);
            var home=cottage.GetNode<HomePanel>("HomePanel");home.Open();
            await ControllerRing("home",home.GetNode<Control>("Root"));
            await LegacyLayout("home",home.GetNode<Control>("Root/Panel"));home.Close();

            var island=await LoadRegion(scenes,FarmIslandWorld.Path);
            var livestock=island.GetNode<LivestockHud>("LivestockHud");
            foreach(var kind in new[]{LivestockKind.Hen,LivestockKind.Cow,LivestockKind.Duck})
            {
                livestock.Open(kind);await ControllerRing("livestock-"+kind,livestock.GetNode<Control>("Root"));livestock.Close();
            }
            var orders=island.GetNode<IslandOrdersHud>("IslandOrdersHud");orders.Open();
            await ControllerRing("orders",orders.GetNode<Control>("Root"));orders.Close();
            npcs.Fishing.Restore(new FishingProgress(true,false,false,0,0));
            var bag=tree.Root.GetNode<SessionInventory>("SessionInventory").Bag;
            Check("fishing-fixture",bag.TryAdd(GD.Load<ItemDefinition>("res://resources/items/goldenwheat.tres"),1));
            var fishing=island.GetNode<FishingHud>("FishingHud");
            Check("fishing-open",fishing.Open());await ControllerRing("fishing",fishing.GetNode<Control>("Root"));fishing.Close();

            var frost=await LoadRegion(scenes,FrostlandsWorld.Path);
            var archive=frost.GetNode<FrostArchiveHud>("FrostArchiveHud");
            foreach(bool atCore in new[]{false,true})
            {
                archive.Open(atCore);await ControllerRing("frost-"+atCore,archive.GetNode<Control>("Root"));archive.Close();
            }

            var farmstead=await LoadRegion(scenes,FrontierWorld.FarmsteadPath);
            var meadow=farmstead.GetNode<MeadowParcel>("MeadowParcel");
            meadow.Open();
            var meadowPanel=(Control)meadow.FindChild("MeadowPanel",true,false);
            Check("meadow-single-panel",meadowPanel!=null&&meadowPanel.FindChild("PlacementGrid",true,false)!=null);
            await ControllerRing("meadow-locked",meadowPanel);meadow.Close();
            npcs.Awakening.Restore(npcs.Awakening.State with{MeadowOwned=true});
            meadow.Open();Check("meadow-grid-visible",meadow.GridPreviewVisible);
            await ControllerRing("meadow-owned",meadowPanel);meadow.Close();

            var sunscar=await LoadRegion(scenes,FrontierWorld.SunscarPath);
            var caravan=sunscar.GetNode<AwakeningPanel>("CaravanPanel");caravan.Open();
            await ControllerRing("caravan",caravan.GetNode<Control>("Root"));caravan.Close();
        }
        catch (Exception ex) { _failures++; GD.PushError(ex.ToString()); }
        finally { tree.Quit(_failures == 0 ? 0 : 1); }
    }
}
