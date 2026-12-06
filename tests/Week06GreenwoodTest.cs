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
        var clock=new CombatActionClock();int impacts=0;
        var slimeSheet=CombatSpriteSheet.Load("res://assets/sprites/combat/slime_enemy_frames.png",32,4);
        Check("V73-art-01",slimeSheet!=null&&slimeSheet.Rows==4&&slimeSheet.GetFrame(2,3).Region==new Rect2(96,64,32,32));
        Check("V73-art-02",CombatSpriteSheet.LoopFrame(.25,8,false)==2&&CombatSpriteSheet.LoopFrame(5,8,true)==0);
        Check("V73-art-03",CombatSpriteSheet.ProgressFrame(.99,false)==3&&CombatSpriteSheet.ProgressFrame(.99,true,2)==2);
        var guardianSheet=CombatSpriteSheet.Load("res://assets/sprites/combat/guardian_enemy_frames.png",48,5);
        Check("V73-art-04",guardianSheet!=null&&guardianSheet.Rows==5&&guardianSheet.GetFrame(4,3).Region==new Rect2(144,192,48,48));
        var effectSheet=CombatSpriteSheet.Load("res://assets/sprites/combat/combat_impact_frames.png",16,3);
        Check("V73-art-05",effectSheet!=null&&effectSheet.Rows==3&&effectSheet.GetFrame(2,3).Region==new Rect2(48,32,16,16));
        var projectiles=CombatSpriteSheet.Load("res://assets/sprites/combat/projectile_frames.png",32,4);
        var cues=CombatSpriteSheet.Load("res://assets/sprites/combat/combat_cue_frames.png",32,4);
        Check("V73-art-06",projectiles!=null&&projectiles.GetFrame(3,3).Region==new Rect2(96,96,32,32));
        Check("V73-art-07",cues!=null&&cues.GetFrame(3,2).Region==new Rect2(64,96,32,32));
        Check("V73-art-08",DefenseAura.ChargeFrame(0,.8)==0&&DefenseAura.ChargeFrame(.79,.8)==2&&DefenseAura.ChargeFrame(.8,.8)==3);
        for(int season=0;season<4;season++)
        {
            var seasonal=CombatSpriteSheet.Load(CombatSpriteSheet.SlimeSeasonPath(season),32,4);
            Check("V73-season-"+season,seasonal!=null&&seasonal.GetFrame(2,3).Region==new Rect2(96,64,32,32));
        }
        Check("V73-contact",AetherBolt.TrySweptContact(Vector2.Zero,new Vector2(60,0),new Vector2(30,0),8,out Vector2 contact)&&contact.IsEqualApprox(new Vector2(22,0)));
        Check("V73-wall-first",!AetherBolt.TrySweptContact(Vector2.Zero,new Vector2(15,0),new Vector2(30,0),8,out _));
        Check("V73-01",clock.Begin(AetherStyle.Blade,Vector2.Down,false,()=>impacts++)&&clock.Frame==0);
        clock.Advance(.079);Check("V73-02",impacts==0&&clock.Frame==1);
        clock.Advance(.001);Check("V73-03",impacts==1&&clock.Frame==2);
        clock.Advance(1);Check("V73-04",!clock.Active&&impacts==1);
        Check("V73-05",clock.Begin(AetherStyle.Bow,Vector2.Right,true,()=>impacts++));
        clock.Cancel();clock.Advance(1);Check("V73-06",impacts==1&&!clock.Active);
        Check("V73-07",AetherBolt.SweptHit(Vector2.Zero,new Vector2(60,0),new Vector2(30,2),8));
        Check("V73-08",!AetherBolt.SweptHit(Vector2.Zero,new Vector2(60,0),new Vector2(30,12),8));
        var endurance=new CombatModel();endurance.SetEncounterStamina(true);
        Check("V73-09",endurance.TryAttackAction(false,AetherStyle.Bow,true)&&endurance.Stamina==76);
        endurance.Tick(.75);Check("V73-10",endurance.TryAttackAction(true,AetherStyle.Staff,true)&&endurance.Stamina==42);
        endurance.Tick(1);Check("V73-11",endurance.TryAttackAction(false,AetherStyle.Blade,true)&&endurance.Stamina==20);
        endurance.Tick(.75);Check("V73-12",!endurance.TryAttackAction(false,AetherStyle.Bow,true)&&endurance.Stamina==20);
        endurance.Tick(5);Check("V73-13",endurance.Stamina==100);
        var foe=new SlimeBehavior();foe.TickStrike(.01,10,true);foe.Interrupt(.6);
        Check("V73-14",!foe.Telegraphing&&foe.Recovering&&!foe.TickStrike(.1,10,true));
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
        var dummy=forest.GetNode<Node2D>("Entities/TrainingDummy");
        player.GlobalPosition=dummy.GlobalPosition;
        int beforeHealth=combat.SlimeHealth,beforeCoins=state.Coins,beforeWood=bag.Count("wood");
        Check("V73-15",forest.TryInteract()&&combat.FieldStyle==AetherStyle.Bow&&forest.TryAttack());
        combat.Action.Advance(.16);forest.GetNode<AetherBolt>("AetherBolt").Advance(1);
        Check("V73-16",forest.PracticeHits==1&&combat.SlimeHealth==beforeHealth&&state.Coins==beforeCoins&&bag.Count("wood")==beforeWood);
        combat.Tick(2);combat.SetFieldStyle(AetherStyle.Blade);

        player.GlobalPosition = new Vector2(74,248);
        Check("TC-244", forest.TryAttack() && combat.SlimeHealth == 3);
        Check("TC-245", !forest.TryAttack());
        combat.Action.Advance(.16); combat.Tick(1.0);
        player.GlobalPosition = slime.GlobalPosition + new Vector2(0,-20);
        Check("TC-246a", forest.TryAttack() && combat.SlimeHealth == 3);
        combat.Action.Advance(.079); Check("V73-preimpact",combat.SlimeHealth==3);
        combat.Action.Advance(.001); Check("TC-246",combat.SlimeHealth==2);
        combat.Action.Advance(.16); combat.Tick(1.0);
        player.GlobalPosition = slime.GlobalPosition + new Vector2(0,20);
        Check("TC-247a", forest.TryAttack() && combat.SlimeHealth == 2);
        combat.Action.Advance(.16); Check("TC-247",combat.SlimeHealth==2);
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


