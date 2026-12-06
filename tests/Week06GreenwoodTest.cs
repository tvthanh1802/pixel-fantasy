using System;
using System.Threading.Tasks;
using Godot;
using PixelFantasy.Core;
using PixelFantasy.Player;
using PixelFantasy.Systems;
using PixelFantasy.UI;
using PixelFantasy.World;

namespace PixelFantasy.Tests;

public partial class Week06GreenwoodTest : Node
{
    private int _failures;
    public override void _Ready() { ProcessMode = ProcessModeEnum.Always; CallDeferred(MethodName.Run); }
    private async void Run()
    {
        SceneTree tree = GetTree();
        try { if (tree.CurrentScene == this) tree.CurrentScene = null; await Cases(tree); }
        catch (Exception e) { _failures++; GD.PushError(e.ToString()); }
        finally { tree.Quit(_failures == 0 ? 0 : 1); }
    }
    private async Task Cases(SceneTree tree)
    {
        CombatModel combo = new();
        Check("V43-01",combo.TryAttackAction()&&combo.ComboStep==1&&!combo.TryAttackAction());
        combo.Tick(CombatModel.AttackInterval);
        Check("V43-02",combo.TryAttackAction()&&combo.ComboStep==2&&combo.AttackCooldown==.40);
        combo.Tick(.40);
        Check("V43-03",combo.TryAttackAction()&&combo.ComboStep==3);
        combo.Tick(1);
        Check("V43-04",combo.ComboStep==0&&combo.TryAttackAction(false,AetherStyle.Bow)&&combo.ComboStep==1);
        combo.Tick(.45);
        Check("V43-05",combo.TryAttackAction(false,AetherStyle.Bow)&&combo.ComboStep==2);
        combo.Tick(.45);
        Check("V43-06",combo.TryAttackAction(false,AetherStyle.Bow)&&combo.ComboStep==1&&combo.TryDodge()&&combo.ComboStep==0);
        var warning=new SlimeBehavior();
        Check("V43-07",!warning.TickStrike(.01,10,true)&&warning.Telegraphing);
        Check("V43-08",!warning.TickStrike(.2,10,true)&&warning.Charge>0);
        Check("V43-09",!warning.TickStrike(.3,30,true)&&!warning.Telegraphing);
        Check("V43-10",!warning.TickStrike(1,10,true)&&warning.Telegraphing&&warning.TickStrike(.5,10,true));
        Check("V43-11",!warning.TickStrike(.01,10,true)&&!warning.Telegraphing);
        CombatModel charged = new();
        Check("V54-01",charged.BeginCharge()&&!charged.TrySwing(true));
        charged.Tick(.2);
        Check("V54-02",!charged.ReleaseCharge()&&charged.SlimeHealth==3);
        Check("V54-03",charged.BeginCharge());
        charged.Tick(CombatModel.ChargeDuration);
        Check("V54-04",charged.ReleaseCharge()&&charged.TrySwing(true,false,true)&&charged.SlimeHealth==1);
        Check("V54-05",!charged.BeginCharge());
        charged.Tick(1);
        Check("V54-06",charged.BeginCharge()&&charged.TryDodge()&&!charged.Charging);
        CombatModel evolution=new();
        Check("V67-01",evolution.BeginCharge(AetherStyle.Bow)&&evolution.RequiredCharge==.8);
        evolution.Tick(.65);
        Check("V67-02",!evolution.ReleaseCharge()&&evolution.BeginCharge(AetherStyle.Staff));
        evolution.Tick(1);
        Check("V67-03",evolution.ReleaseCharge()&&evolution.TryAttackAction(false,AetherStyle.Staff,true)&&evolution.AttackCooldown==1);
        evolution.Tick(1);
        Check("V67-04",evolution.TryDodge()&&!evolution.TryDodge()&&!evolution.BeginCharge());
        var patrol=new SlimeBehavior();
        Check("V67-05",patrol.PatrolTarget(Vector2.Zero,Vector2.Zero,new Vector2(20,0),1,false)!=Vector2.Zero&&patrol.Intent==SlimeIntent.Patrol);
        Check("V67-06",patrol.PatrolTarget(Vector2.Zero,Vector2.Zero,new Vector2(20,0),1,true)==new Vector2(20,0)&&patrol.Intent==SlimeIntent.Pursue);
        Check("V67-07",patrol.PatrolTarget(Vector2.Zero,new Vector2(20,0),new Vector2(40,0),1,false)==Vector2.Zero&&patrol.Intent==SlimeIntent.Return);
        Check("V67-08",CameraLookAhead.HitKick(CameraLookAhead.HitDuration).Length()==2&&CameraLookAhead.HitKick(0)==Vector2.Zero);
        CombatModel m = new();
        Check("TC-223", m.Health == 5 && m.SlimeHealth == 3);
        Check("TC-224", m.TrySwing(false) && m.SlimeHealth == 3);
        Check("TC-225", !m.TrySwing(true));
        m.Tick(double.NaN); m.Tick(-1);
        Check("TC-226", m.AttackCooldown == CombatModel.AttackInterval);
        m.Tick(1);
        Check("TC-227", m.TrySwing(true) && m.SlimeHealth == 2);
        Check("TC-228", m.TryContact() && m.Health == 4);
        Check("TC-229", !m.TryContact() && m.Health == 4);
        m.Tick(1); m.TrySwing(true); m.Tick(1); m.TrySwing(true);
        Check("TC-230", m.IsDefeated && m.SlimeHealth == 0);
        Check("TC-231", !m.TryContact());
        m.Rest();
        Check("TC-232", m.Health == 5 && m.IsDefeated);
        CombatModel other = new();
        for (int i = 0; i < 5; i++) { other.TryContact(); other.Tick(1); }
        Check("TC-233", other.NeedsRetreat && !other.TrySwing(true) && !other.TryContact());
        other.Rest();
        Check("TC-234", !other.NeedsRetreat && other.Health == 5);
        NpcModel quest = new();
        Check("TC-235", !quest.DiscoverChannel());
        Check("TC-236", quest.AcceptFirstFlow() && quest.DiscoverChannel());
        Check("TC-237", quest.Quest == FirstFlowStage.ChannelDiscovered && !quest.DiscoverChannel() && !quest.AcceptFirstFlow());
        SceneManager scenes = tree.Root.GetNode<SceneManager>("SceneManager");
        if (tree.ChangeSceneToFile("res://scenes/main/main.tscn") != Error.Ok) throw new InvalidOperationException("Bootstrap failed");
        await Wait(tree, scenes, "res://scenes/world/world.tscn");
        scenes.ChangeScene(GreenwoodWorld.VillagePath);
        await Wait(tree, scenes, GreenwoodWorld.VillagePath);
        GreenhavenWorld village = (GreenhavenWorld)tree.CurrentScene;
        PlayerController player = village.GetNode<PlayerController>("Entities/Player");
        var villageCamera=player.GetNode<Camera2D>("Camera2D");
        Check("TC-V76-PIXEL-07",village.TextureFilter==CanvasItem.TextureFilterEnum.Nearest
            && village.GetNode<TileMapLayer>("Environment/Ground").TextureFilter==CanvasItem.TextureFilterEnum.Nearest
            && villageCamera.GlobalPosition==villageCamera.GlobalPosition.Round());
        NpcModel state = tree.Root.GetNode<NpcSession>("NpcSession").State;
        state.AcceptFirstFlow();
        player.GlobalPosition = village.GetNode<Node2D>("Entities/ForestGate").GlobalPosition;
        Check("TC-238", village.TryInteract());
        await Wait(tree, scenes, GreenwoodWorld.Path);
        GreenwoodWorld forest = (GreenwoodWorld)tree.CurrentScene;
        Check("TC-V76-ART-04",forest.GetNode<TileMapLayer>("Ground").GetCellAtlasCoords(new Vector2I(10,23)).Y==1);
        Check("TC-V76-ART-01",forest.Entities.GetNode<Sprite2D>("FernNook/Marker").Texture.ResourcePath.EndsWith("/polish/fern_marker.png"));
        player = forest.GetNode<PlayerController>("Entities/Player");
        var forestCamera=player.GetNode<Camera2D>("Camera2D");
        Check("TC-V76-PIXEL-08",forest.GetNode<TileMapLayer>("Ground").TextureFilter==CanvasItem.TextureFilterEnum.Nearest
            && forest.GetNode<TileMapLayer>("Water").TextureFilter==CanvasItem.TextureFilterEnum.Nearest
            && forestCamera.GlobalPosition==forestCamera.GlobalPosition.Round());
        Check("TC-239", forest.GetNode<TileMapLayer>("Ground").GetUsedCells().Count == 1344);
        Check("TC-240", forest.GetNode<TileMapLayer>("Water").GetUsedCells().Count > 0 && forest.CameraBounds.Size == new Vector2I(768,448));
        Check("TC-241", forest.GetNode<Sprite2D>("Entities/Slime/Sprite2D").Texture.GetSize() == new Vector2(32,32));
        var combat = tree.Root.GetNode<CombatSession>("CombatSession").State;
        var bag = tree.Root.GetNode<SessionInventory>("SessionInventory").Bag;
        var wood = forest.GetNode<ResourcePickup>("Entities/ForestWood");
        player.GlobalPosition = wood.GlobalPosition;
        Check("TC-242", forest.TryInteract() && bag.Count("wood") == 2);
        Check("TC-243", !forest.TryInteract());
        var slime = forest.GetNode<CharacterBody2D>("Entities/Slime");
        player.GlobalPosition = new Vector2(74,248);
        Check("TC-244", forest.TryAttack() && combat.SlimeHealth == 3);
        Check("TC-245", !forest.TryAttack());
        combat.Tick(1.0);
        player.GlobalPosition = slime.GlobalPosition + new Vector2(0,-20);
        Check("TC-246", forest.TryAttack() && combat.SlimeHealth == 2);
        combat.Tick(1.0);
        player.GlobalPosition = slime.GlobalPosition + new Vector2(0,20);
        Check("TC-247", forest.TryAttack() && combat.SlimeHealth == 2);
        combat.Tick(1); combat.TrySwing(true); combat.Tick(1); combat.TrySwing(true);
        Check("TC-248", combat.IsDefeated);
        var channel = forest.GetNode<Node2D>("Entities/AncientChannel");
        player.GlobalPosition = channel.GlobalPosition + new Vector2(0,20);
        Check("TC-249", forest.TryInteract() && state.Quest == FirstFlowStage.ChannelDiscovered);
        Check("TC-250", forest.TryInteract() && forest.GetNode<AetherHud>("AetherHud").IsOpen && !state.DiscoverChannel());
        forest.GetNode<AetherHud>("AetherHud").Close();
        player.GlobalPosition = forest.GetNode<Node2D>("Entities/VillageExit").GlobalPosition;
        Check("TC-251", forest.TryInteract());
        await Wait(tree, scenes, GreenwoodWorld.VillagePath);
        village = (GreenhavenWorld)tree.CurrentScene;
        player = village.GetNode<PlayerController>("Entities/Player");
        Check("TC-252", combat.Health == 5 && combat.IsDefeated && bag.Count("wood") == 2);
        player.GlobalPosition = village.GetNode<Elara>("Entities/Elara").GlobalPosition + new Vector2(0,20);
        Check("TC-253", village.TryInteract() && village.GetNode<ElaraHud>("ElaraHud").GetNode<Label>("Root/DialoguePanel/Dialogue").Text.Contains("found the old channel"));
        village.GetNode<ElaraHud>("ElaraHud").Close();
        player.GlobalPosition = village.GetNode<Node2D>("Entities/ForestGate").GlobalPosition;
        Check("TC-254", village.TryInteract());
        await Wait(tree, scenes, GreenwoodWorld.Path);
        forest = (GreenwoodWorld)tree.CurrentScene;
        Check("TC-255", !forest.GetNode<CharacterBody2D>("Entities/Slime").Visible &&
            (forest.GetNodeOrNull<ResourcePickup>("Entities/ForestWood") is not ResourcePickup pickup || pickup.IsQueuedForDeletion()));
        Check("TC-256", state.Quest == FirstFlowStage.ChannelDiscovered);
    }
    private static async Task Wait(SceneTree tree, SceneManager scenes, string path)
    {
        for (int i = 0; i < 240; i++) { if (!scenes.IsTransitioning && tree.CurrentScene?.SceneFilePath == path) return; await tree.ToSignal(tree, SceneTree.SignalName.ProcessFrame); }
        throw new TimeoutException(path);
    }
    private void Check(string id, bool ok) { GD.Print(id + (ok ? ": PASS" : ": FAIL")); if (!ok) _failures++; }
}
