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

public partial class Week80PolishTest : Node
{
    private int _failures;
    private readonly string _prefs="user://week80_"+Guid.NewGuid().ToString("N")+".json";
    public override void _Ready(){ProcessMode=ProcessModeEnum.Always;CallDeferred(MethodName.Run);}
    private async void Run()
    {
        var tree=GetTree();
        try{if(tree.CurrentScene==this)tree.CurrentScene=null;await Cases(tree);}
        catch(Exception ex){_failures++;GD.PushError(ex.ToString());}
        finally{Input.ActionRelease(InputActions.MoveRight);File.Delete(ProjectSettings.GlobalizePath(_prefs));tree.Quit(_failures==0?0:1);}
    }
    private async Task Wait(SceneTree tree,string path)
    {
        for(int i=0;i<240;i++){await ToSignal(tree,SceneTree.SignalName.ProcessFrame);if(tree.CurrentScene?.SceneFilePath==path)return;}
        throw new Exception("Scene timed out: "+path);
    }
    private async Task Frames(SceneTree tree,int count){for(int i=0;i<count;i++)await ToSignal(tree,SceneTree.SignalName.PhysicsFrame);}
    private static ItemDefinition Item(string id)=>GD.Load<ItemDefinition>($"res://resources/items/{id}.tres");
    private async Task Cases(SceneTree tree)
    {
        var source = new InventoryModel(4);
        var target = new InventoryModel(1);
        var material = new ItemDefinition { Id="test_wood", DisplayName="Test wood", MaxStack=10 };
        source.TryAdd(material,16); target.TryAdd(material,7);
        Check("TC-STORE-1",source.TransferMatchingTo(target,1)==3);
        Check("TC-STORE-2",source.GetSlot(0)?.Quantity==10 && source.Count(material.Id)==13 && target.Count(material.Id)==10);
        Check("TC-STORE-3",source.TransferMatchingTo(target,1)==0 && source.TransferMatchingTo(source)==0);
        var prefs=tree.Root.GetNode<PreferenceSession>("PreferenceSession");prefs.ActivePath=_prefs;
        prefs.TryCommit(PlayerPreferences.Defaults);
        tree.Root.GetNode<SaveSession>("SaveSession").NewGame();tree.Root.GetNode<GameManager>("GameManager").StartGame();
        var inv=tree.Root.GetNode<SessionInventory>("SessionInventory");var bag=inv.Bag;
        var combat=tree.Root.GetNode<CombatSession>("CombatSession").State;
        var sceneManager=tree.Root.GetNode<SceneManager>("SceneManager");
        tree.ChangeSceneToFile(GreenwoodWorld.VillagePath);await Wait(tree,GreenwoodWorld.VillagePath);
        var world=(GreenhavenWorld)tree.CurrentScene;var player=world.Entities.GetNode<PlayerController>("Player");
        var hud=world.GetNode<InventoryHud>("InventoryHud");
        var root=hud.GetNode<Control>("HUD");var panel=root.GetNode<Panel>("InventoryPanel");
        var inspector=panel.GetNode<Panel>("ItemInspector");
        Check("TC-1542",ItemPresentation.Rarity("wood")==ItemRarity.Common&&ItemPresentation.Rarity("aether_crystal")==ItemRarity.Rare);
        Check("TC-1543",ItemPresentation.Category("moonroot_seed")==ItemCategory.Seed&&ItemPresentation.Category("garden_charm")==ItemCategory.Equipment&&ItemPresentation.Category("tide_elixir")==ItemCategory.Food);
        Check("TC-1544",ItemPresentation.Tooltip(new ItemStack(Item("moonroot_seed"),3)).Contains("Watered days: 2"));
        bag.TryAdd(Item("tide_elixir"),2);bag.TryAdd(Item("wood"),3);
        hud.Open(false);hud.Select(0);
        var category=panel.GetNode<OptionButton>("CategoryFilter");
        category.Select((int)ItemCategory.Food+1);
        category.EmitSignal(OptionButton.SignalName.ItemSelected,(long)category.Selected);
        Check("V29-filter",panel.GetNode<TextureButton>("BagSlot0").Modulate.A==1 && panel.GetNode<TextureButton>("BagSlot1").Modulate.A<.5f);
        category.Select(0);category.EmitSignal(OptionButton.SignalName.ItemSelected,0L);
        var search=panel.GetNode<LineEdit>("ItemSearch");
        search.Text="WOOD";search.EmitSignal(LineEdit.SignalName.TextChanged,search.Text);
        Check("V293-search",panel.GetNode<TextureButton>("BagSlot1").Modulate.A==1&&panel.GetNode<TextureButton>("BagSlot0").Modulate.A<.5f);
        search.Text="";search.EmitSignal(LineEdit.SignalName.TextChanged,"");
        Check("TC-1545",inspector.Visible&&inspector.GetNode<Label>("ItemName").Text==Item("tide_elixir").DisplayName);
        Check("TC-1546",inspector.GetNode<Label>("ItemDetail").Text.Contains("+5 HP")&&panel.GetNode<Label>("BagCapacity").Text=="2/32");
        var slot0=panel.GetNode<TextureButton>("BagSlot0");var slot1=panel.GetNode<TextureButton>("BagSlot1");
        Check("TC-1547",slot0.GetNode<ColorRect>("RarityMark").Color==ItemPresentation.ColorFor(ItemRarity.Rare)&&slot0.GetNode<ColorRect>("RarityMark").MouseFilter==Control.MouseFilterEnum.Ignore);
        Check("TC-1548",slot0.TooltipText.Contains("Rare")&&slot0.TooltipText.Contains("Stack: 2/"));
        slot1.EmitSignal(Control.SignalName.MouseEntered);Check("TC-1549",inspector.GetNode<Label>("ItemName").Text=="Wood");
        slot1.EmitSignal(Control.SignalName.MouseExited);Check("TC-1550",inspector.GetNode<Label>("ItemName").Text==Item("tide_elixir").DisplayName);
        prefs.TryCommit(prefs.Current with{Language="vi"});
        Check("TC-1551",slot0.TooltipText.Contains("Hiếm")&&inspector.GetNode<Label>("ItemType").Text.Contains("Thức ăn"));
        prefs.TryCommit(PlayerPreferences.Defaults);hud.Close();hud.Open(true);
        Check("TC-1552",!inspector.Visible&&panel.GetNode<Button>("CloseBag").Visible);
        panel.GetNode<Button>("TransferMode").EmitSignal(BaseButton.SignalName.Pressed);
        slot1.EmitSignal(BaseButton.SignalName.Pressed);
        Check("V293-half-transfer",bag.Count("wood")==1&&inv.Chest.Count("wood")==2);
        inv.Chest.TryTransferTo(0,bag,2);
        hud.Close();
        var wood=world.Entities.GetNode<ResourcePickup>("Wood1");int prior=bag.Count("wood");
        Check("TC-1553",wood.TryCollect(inv)&&bag.Count("wood")==prior+3);
        var badge=world.Entities.GetChildren().OfType<PickupBadge>().Single();
        Check("TC-1554",badge.Quantity==3&&badge.Item.Id=="wood"&&!wood.TryCollect(inv));
        badge._Process(PickupBadge.Lifetime+1);Check("TC-1555",badge.IsQueuedForDeletion());
        var fade=sceneManager.GetNode<SceneArrivalFade>("SceneArrivalFade");fade.Begin();
        Check("TC-1556",fade.Active&&fade.GetNode<ColorRect>("Shade").MouseFilter==Control.MouseFilterEnum.Ignore);
        fade._Process(SceneArrivalFade.Duration+1);Check("TC-1557",!fade.Active&&!fade.GetNode<ColorRect>("Shade").Visible);
        var plot=world.Entities.GetNode<FarmPlot>("FarmPlot0");var crop=plot.GetNode<Sprite2D>("Crop");
        plot.Render(new FarmPlotState(CropStage.Mature,false));Vector2 anchor=crop.Position;int updates=plot.RenderUpdates;
        plot._Process(.6);Check("TC-1558",Math.Abs(crop.Position.X-anchor.X)<=1&&crop.Position.Y==anchor.Y&&plot.RenderUpdates==updates);
        prefs.TryCommit(prefs.Current with{ReducedMotion=true});plot._Process(.2);
        Check("TC-1559",crop.Position==anchor);plot.Render(default);Check("TC-1560",!plot.IsProcessing()&&!crop.Visible);
        fade.Begin();Check("TC-1561",!fade.Active);
        prefs.TryCommit(PlayerPreferences.Defaults);
        var camera=player.GetNode<Camera2D>("Camera2D");var lead=camera.GetNode<CameraLookAhead>("CameraLookAhead");
        var dust=player.GetNode<PlayerMotionEffects>("MotionEffects");
        Input.ActionPress(InputActions.MoveRight);await Frames(tree,20);
        Check("TC-1562",lead.Lead.Length()<=CameraLookAhead.MaxLead+1&&lead.Lead.X>=0&&camera.Offset==Vector2.Zero);
        dust._Process(.2);Check("TC-1563",dust.ActiveCount>=0&&dust.ActiveCount<=8);
        Input.ActionRelease(InputActions.MoveRight);prefs.TryCommit(prefs.Current with{ReducedMotion=true});
        lead._PhysicsProcess(.1);dust._Process(.1);
        Check("TC-1564",lead.Lead==Vector2.Zero&&dust.ActiveCount==0);
        hud.Select(0);var eat=root.GetNode<Button>("QuickEat");var attack=root.GetNode<Button>("QuickAttack");
        Check("TC-1565",eat.Disabled&&!attack.Visible&&eat.Text.Contains("+5"));
        combat.TryDamage();hud._Process(.01);Check("TC-1566",!eat.Disabled);
        eat.EmitSignal(BaseButton.SignalName.Pressed);await ToSignal(tree,SceneTree.SignalName.ProcessFrame);await ToSignal(tree,SceneTree.SignalName.ProcessFrame);
        Check("TC-1567",combat.Health==CombatModel.MaxHealth&&bag.Count("tide_elixir")==1);
        var adventure=world.GetNode<AdventureHud>("AdventureHud");Check("TC-1568",adventure.OpenJournal());
        var map=adventure.GetNode<RegionMap>("Journal/RegionMap");var cottage=world.Entities.GetNode<Node2D>("Cottage");
        Check("TC-1569",map.SelectAt(map.MapPosition(cottage.GlobalPosition))&&adventure.ToggleTracking()&&adventure.TrackedLandmark=="Cottage");
        Check("TC-1570",map.TerrainBuildCount==1&&!map.SetTracked("no_such_site"));
        adventure.Close();adventure.UpdateWaypoint();
        Check("TC-1571",adventure.GetNode<Panel>("Buttons/Waypoint").Visible&&adventure.GetNode<Label>("Buttons/Waypoint/Direction").Text.Contains("Cottage"));
        adventure.OpenJournal();Check("TC-1572",adventure.ToggleTracking()&&adventure.TrackedLandmark==null);adventure.Close();
        Check("TC-1573",!adventure.GetNode<Panel>("Buttons/Waypoint").Visible);
        var craft=world.GetNode<CraftingHud>("CraftingHud");craft.Open();
        var craftPanel=craft.GetNode<Panel>("Root/Panel");
        Check("TC-1574",craftPanel.GetThemeStylebox("panel") is StyleBoxTexture&&craftPanel.GetNode<Panel>("RecipeFrame0").Visible&&craftPanel.GetNode<Panel>("RecipeFrame3").Visible==false);
        Check("TC-1575",!craftPanel.GetNode<Button>("Craft0").Disabled&&craftPanel.GetNode<Label>("ReadyCount").Text=="Ready: 1/3");
        Check("TC-1576",craftPanel.GetNode<Label>("Costs1").GetThemeColor("font_color")==new Color("f2ab91"));
        craftPanel.GetNode<Button>("Previous").EmitSignal(BaseButton.SignalName.Pressed);Check("TC-1577",craft.Page==2&&craftPanel.GetNode<Panel>("RecipeFrame6").Visible);
        craft.Close();
        var cook=world.GetNode<CookingHud>("CookingHud");cook.Open();var cookPanel=cook.GetNode<Panel>("Root/Panel");
        Check("TC-1578",cookPanel.GetThemeStylebox("panel") is StyleBoxTexture&&cookPanel.GetNode<Label>("ReadyCount").Text=="Ready: 0/4");
        bag.TryAdd(Item("moonroot"),2);
        Check("TC-1579",!cookPanel.GetNode<Button>("Cook0").Disabled&&cookPanel.GetNode<Label>("ReadyCount").Text=="Ready: 1/4");
        Check("TC-1580",cook.TryCook(0)==CraftResult.Success&&bag.Count("moonroot_stew")==1&&cookPanel.GetNode<Button>("Cook0").Disabled);
        cook.Close();
        tree.ChangeSceneToFile(GreenwoodWorld.Path);await Wait(tree,GreenwoodWorld.Path);
        var forest=(GreenwoodWorld)tree.CurrentScene;player=forest.Entities.GetNode<PlayerController>("Player");
        var forestHud=forest.GetNode<InventoryHud>("InventoryHud");attack=forestHud.GetNode<Button>("HUD/QuickAttack");
        Check("TC-1581",attack.Visible==prefs.Current.TouchControls&&!attack.Disabled&&forest.Entities.GetNode<WildCreature>("WildMoonhare").HasNode("Idle"));
        var slime=forest.Entities.GetNode<CharacterBody2D>("Slime");player.GlobalPosition=new Vector2(74,248);
        Check("TC-1582",forest.TryAttack()&&combat.SlimeHealth==CombatModel.SlimeMaxHealth&&forest.GetChildren().OfType<SwingArc>().Count()==0);
        combat.Action.Advance(.16);
        Check("TC-1583",!forest.TryAttack()&&forest.GetChildren().OfType<SwingArc>().Count()==1);
        combat.Tick(1);player.GlobalPosition=slime.GlobalPosition+new Vector2(0,-20);
        Check("TC-1584a",forest.TryAttack()&&combat.SlimeHealth==CombatModel.SlimeMaxHealth);
        combat.Action.Advance(.16);Check("TC-1584",combat.SlimeHealth==CombatModel.SlimeMaxHealth-1);
        var spark=forest.GetChildren().OfType<ImpactSpark>().Single();Check("TC-1585",spark.Direction==player.FacingDirection);
        foreach(var arc in forest.GetChildren().OfType<SwingArc>())arc._Process(SwingArc.Lifetime+1);
        Check("TC-1586",forest.GetChildren().OfType<SwingArc>().All(a=>a.IsQueuedForDeletion()));
        Check("TC-1587",forest.GetNode<AdventureHud>("AdventureHud").TrackedLandmark==null);
    }
    private void Check(string id,bool pass){GD.Print(id+(pass?" PASS":" FAIL"));if(!pass)_failures++;}
}

