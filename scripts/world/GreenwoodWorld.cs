using Godot;
using PixelFantasy.Core;
using PixelFantasy.Player;
using PixelFantasy.Systems;
using L = PixelFantasy.Systems.LocaleText;
using PixelFantasy.UI;

namespace PixelFantasy.World;

public partial class GreenwoodWorld : World
{
    public const string Path = "res://scenes/world/greenwood.tscn";
    public const string VillagePath = "res://scenes/world/greenhaven.tscn";
    public const float Reach = 28;
    private GameManager _game;
    private PreferenceSession _prefs;
    private SceneManager _scenes;
    private PlayerController _player;
    private SessionInventory _bag;
    private NpcModel _quest;
    private CombatModel _combat;
    private InventoryHud _hud;
    private Label _status;
    private Label _objective;
    private Node2D _secret;
    private Node2D _exit;
    private Node2D _ruin;
    private AetherHud _puzzle;
    private Sprite2D _channelSprite;
    private Texture2D _dryChannel;
    private Texture2D _flowChannel;
    private WaterGlints _glints;
    private CharacterBody2D _slime;
    private Sprite2D _slimeSprite;
    private Sprite2D _sword;
    private Texture2D _slimeIdle;
    private CombatSpriteSheet _slimeFrames;
    private Texture2D _slimeSquash, _slimeRise;
    private double _time;
    private Node2D _training;
    private FarmingModel _seasonFarm;private int _slimeSeason=-1;
    private Sprite2D _practiceIcon;
    private AetherBolt _bolt;
    private AetherStyle _practiceStyle => _combat.FieldStyle;
    private int _practiceHits;
    public int PracticeHits => _practiceHits;
    public bool CombatActionActive => _combat?.Action.Active == true;
    public int ActionFrame => _combat?.Action.Frame ?? 0;
    public const string PracticeLabel = "Combat practice (no rewards)";
    private Vector2 _slimeHome;
    private readonly SlimeBehavior _behavior=new();
    private EncounterIndicator _enemyIndicator;
    private WorldAudio _audio;
    private DayNightCycle _cycle;
    private MistwoodModel _mist;private CartographyModel _chart;private Node2D _mistGate;

    public override void _Ready()
    {
        base._Ready();
        var v67Anchor=Entities.GetNode<Node2D>("AncientChannel");
        v67Anchor.AddChild(new Sprite2D{Name="V67TrailDetail",Texture=RuntimeTextureCache.Load("res://assets/sprites/environment/meadow/waystone.png"),Position=new Vector2(-22,8)});
        _game = GetNode<GameManager>("/root/GameManager");
        _prefs=GetNode<PreferenceSession>("/root/PreferenceSession");
        _scenes = GetNode<SceneManager>("/root/SceneManager");
        _bag = GetNode<SessionInventory>("/root/SessionInventory");
        _quest = GetNode<NpcSession>("/root/NpcSession").State;
        _combat = GetNode<CombatSession>("/root/CombatSession").State;
        _player = Entities.GetNode<PlayerController>("Player");
        _combat.SetEncounterStamina(true);
        _bolt = new AetherBolt { Name="AetherBolt", ZIndex=6, Visible=false }; AddChild(_bolt);
        _training = new Node2D { Name="TrainingDummy", Position=new Vector2(112,200) }; Entities.AddChild(_training);
        _training.AddChild(new Sprite2D { Name="PracticeFloor", Texture=RuntimeTextureCache.Load("res://assets/sprites/combat/practice_court.png"), ZIndex=-1 });
        _training.AddChild(new Sprite2D { Name="DummyArt", Texture=RuntimeTextureCache.Load("res://assets/sprites/combat/practice_dummy.svg"), Position=new Vector2(0,-14) });
        _practiceIcon=new Sprite2D{Name="PracticeStyle",Texture=RuntimeTextureCache.Load($"res://assets/sprites/combat/style_{_practiceStyle.ToString().ToLowerInvariant()}.svg"),Position=new Vector2(0,-40),ZIndex=3};
        _training.AddChild(_practiceIcon);
        _exit = Entities.GetNode<Node2D>("VillageExit");
        _secret=new Node2D{Name="FernNook",Position=new Vector2(164,368)};Entities.AddChild(_secret);
        _secret.AddChild(new Sprite2D{Name="Marker",Texture=RuntimeTextureCache.Load("res://assets/sprites/environment/v76/polish/fern_marker.png"),Position=new Vector2(0,-12)});
        _ruin = Entities.GetNode<Node2D>("AncientChannel");
        _mist=GetNode<NpcSession>("/root/NpcSession").Mistwood;_chart=GetNode<NpcSession>("/root/NpcSession").Cartography;
        _mistGate=new Node2D{Name="MistwoodGate",Position=new Vector2(691,369)};Entities.AddChild(_mistGate);
        var gate=new Sprite2D{Name="Sprite2D",Texture=RuntimeTextureCache.Load("res://assets/sprites/world_overhaul/gate.png"),Position=new Vector2(0,-15)};
        _mistGate.AddChild(gate);gate.Modulate=_mist.Opened?Colors.White:new Color("a4a3b0");
        _channelSprite = _ruin.GetNode<Sprite2D>("Sprite2D");
        _dryChannel = _channelSprite.Texture;
        _flowChannel = RuntimeTextureCache.Load("res://assets/sprites/world_overhaul/channel_flowing.png");
        _glints = new WaterGlints { Name = "WaterGlints", Position = new Vector2(6,-8), ZIndex = 1, Length = 18 };
        _ruin.AddChild(_glints);
        _quest.Changed += RefreshChannel;
        RefreshChannel();
        var livingArt = new GreenwoodLivingArt { Name = "GreenwoodLivingArt" };
        AddChild(livingArt);
        livingArt.Configure(this, _ruin);
        _slime = Entities.GetNode<CharacterBody2D>("Slime");
        _slimeHome = _slime.GlobalPosition;
        _enemyIndicator=new EncounterIndicator{Name="EncounterIndicator",ZIndex=4};_slime.AddChild(_enemyIndicator);
        _slimeSprite = _slime.GetNode<Sprite2D>("Sprite2D");
        _slimeIdle = _slimeSprite.Texture;
        _seasonFarm=GetNode<FarmingSession>("/root/FarmingSession").Farm;
        RefreshSlimeSeason();
        if(_slimeFrames!=null)_slimeSprite.Texture=_slimeFrames.GetFrame(0,0);
        _slimeSprite.TextureFilter=CanvasItem.TextureFilterEnum.Nearest;
        _slime.Visible = !_combat.IsDefeated;
        _slimeSquash = RuntimeTextureCache.Load("res://assets/sprites/world_overhaul/slime_squash.png");
        _slimeRise = RuntimeTextureCache.Load("res://assets/sprites/world_overhaul/slime_rise.png");
        _sword = new Sprite2D { Name = "TrainingSword", Texture = RuntimeTextureCache.Load("res://assets/sprites/greenwood/sword.png"), Visible = false, ZIndex = 3 };
        _player.AddChild(_sword);
        foreach (Node node in Entities.GetChildren())
            if (node is ResourcePickup pickup && !pickup.IsAvailable(_bag)) { pickup.Hide(); pickup.QueueFree(); }

        _hud = new InventoryHud { Name = "InventoryHud" };
        AddChild(_hud);
        _hud.Configure(_bag);
        SetupLabels();
        _hud.SetCombatRegion(TryAetherPulse,TryDodge,TryWard);
        _player.AddChild(new DefenseAura{Name="DefenseAura"});
        _puzzle = new AetherHud { Name = "AetherHud" };
        AddChild(_puzzle);
        _puzzle.Configure(_quest, GetNode<FarmingSession>("/root/FarmingSession").Farm);
        _puzzle.Closed += () => { _player.InputLocked = false; if (_quest.IsFlowRestored) _hud.Notify("Water flows again! Return to Elara."); };
        _puzzle.Restored += () => { var burst=new AetherBurst{Name="AetherBurst"};AddChild(burst);burst.GlobalPosition=_ruin.GlobalPosition+new Vector2(0,-8); };
        SaveHud saveHud = new() { Name = "SaveHud" };
        AddChild(saveHud);
        saveHud.Configure(_player, "greenwood");
        AdventureHud tools=new(){Name="AdventureHud"};AddChild(tools);tools.Configure(this,_player,true);
        _audio=new WorldAudio{Name="WorldAudio"};AddChild(_audio);_audio.Configure(_player,_quest,true,_ruin.GlobalPosition);
        _cycle=new DayNightCycle{Name="DayNightCycle"};AddChild(_cycle);_cycle.Configure(_player,_hud,true);
        var weather=new WeatherPresentation{Name="WeatherPresentation"};AddChild(weather);weather.Configure(this,_hud,true);
    }

    public override void _ExitTree()
    {
        if (_quest is not null) _quest.Changed -= RefreshChannel;
        _combat?.ClearDefense();
        _combat?.SetEncounterStamina(false);
    }

    private void RefreshChannel()
    {
        _channelSprite.Texture = _quest.IsFlowRestored ? _flowChannel : _dryChannel;
        _glints.Visible = _quest.IsFlowRestored;
    }

    public static int SlimeFrame(double phase, bool moving, bool reduced)
    {
        if (reduced) return 0;
        int tick = (int)(phase * (moving ? 8 : 3)) % 4;
        return tick == 1 ? 1 : tick == 2 && moving ? 2 : 0;
    }

    private void RefreshSlimeSeason()
    {
        int season=_seasonFarm.SeasonIndex;if(season==_slimeSeason)return;_slimeSeason=season;
        _slimeFrames=CombatSpriteSheet.Load(CombatSpriteSheet.SlimeSeasonPath(season),32,4)??CombatSpriteSheet.Load(CombatSpriteSheet.SlimeSeasonPath(0),32,4);
    }

    private void UpdateSlimeVisual()
    {
        RefreshSlimeSeason();
        bool moving=_slime.Velocity.LengthSquared()>4;
        bool reduced=_prefs.Current.ReducedMotion;
        if(_slimeFrames==null)
        {
            int legacyFrame=SlimeFrame(_time,moving,reduced);
            _slimeSprite.Texture=legacyFrame==1?_slimeSquash:legacyFrame==2?_slimeRise:_slimeIdle;
            return;
        }
        int row=_behavior.Telegraphing?2:_behavior.Recovering?3:moving?1:0;
        int frame=row switch
        {
            2=>CombatSpriteSheet.ProgressFrame(_behavior.Charge,reduced,2),
            3=>CombatSpriteSheet.ProgressFrame(_behavior.RecoveryProgress,reduced),
            _=>CombatSpriteSheet.LoopFrame(_time,moving?8:3,reduced)
        };
        _slimeSprite.Texture=_slimeFrames.GetFrame(row,frame);
    }

    private void SetupLabels()
    {
        Control root = _hud.GetNode<Control>("HUD");
        foreach (Node child in root.GetChildren())
            if (child is Label label && label.Text.StartsWith("GREENHAVEN"))
                label.Text = "GREENWOOD  /  "+GetNode<ProfileSession>("/root/ProfileSession").PlayerName;
            else if (child is Label instructions && instructions.Text.StartsWith("WASD"))
                instructions.Text = L.T("WASD Move   E Interact   Space Swing   I Bag   F Eat");
        _status = new Label { Name = "CombatStatus", Position = new Vector2(218, 51), Size = new Vector2(105, 24), MouseFilter = Control.MouseFilterEnum.Ignore };
        _status.AddThemeFontSizeOverride("font_size", 11);
        _status.AddThemeColorOverride("font_color", new Color("ffd78f"));
        root.AddChild(_status);
        _objective = new Label { Name = "ForestObjective", Position = new Vector2(325, 51), Size = new Vector2(300, 24), HorizontalAlignment = HorizontalAlignment.Right, MouseFilter = Control.MouseFilterEnum.Ignore };
        _objective.AddThemeFontSizeOverride("font_size", 12);
        root.AddChild(_objective);
    }

    public override void _PhysicsProcess(double delta)
    {
        if (_combat?.NeedsRetreat==true&&_game.IsPlaying&&!_scenes.IsTransitioning&&!GetTree().Paused) { _player.InputLocked=true; if (_scenes.ChangeScene(VillagePath)!=Error.Ok) _player.InputLocked=false; return; }
        if (!Active) { _combat?.CancelCharge(); _combat?.Action.Cancel(); _bolt?.Cancel(); return; }
        _combat.Tick(delta);
        _bolt.Advance(delta);
        _combat.Action.Advance(delta);
        _time += delta;
        _sword.Visible = _combat.Action.Active && _combat.Action.Style == AetherStyle.Blade && _combat.Action.Frame >= 2;

        if (!_combat.IsDefeated && !_combat.NeedsRetreat)
        {
            Vector2 target = _behavior.PatrolTarget(_slimeHome,_slime.GlobalPosition,_player.GlobalPosition,delta,AetherPulse.CanReach(_player,_slime,SlimeBehavior.ReleaseRadius,false));
            Vector2 move = target - _slime.GlobalPosition;
            _slime.Velocity = !_behavior.Telegraphing && !_behavior.Recovering && move.Length() > 4 ? move.Normalized() * (_behavior.Intent==SlimeIntent.Patrol?15:30) : Vector2.Zero;
            _slime.MoveAndSlide();
            if (_behavior.TickStrike(delta,_player.GlobalPosition.DistanceTo(_slime.GlobalPosition),_behavior.Intent==SlimeIntent.Pursue) && AetherPulse.CanReach(_player,_slime,SlimeBehavior.StrikeRadius,false) && _combat.TryContact())
            { _hud.Notify("Slime bumps you! Step away.");_audio.Emit(WorldCue.Hit,_player.GlobalPosition); }
            UpdateSlimeVisual();
        }
        _slime.Visible = !_combat.IsDefeated;
        _enemyIndicator.SetIntent(_behavior.Recovering?3:_behavior.Intent==SlimeIntent.Pursue?1:_behavior.Intent==SlimeIntent.Return?2:0);
        _enemyIndicator.UpdateState(_combat.SlimeHealth,CombatModel.SlimeMaxHealth,_behavior.Intent==SlimeIntent.Pursue||_combat.SlimeHealth<CombatModel.SlimeMaxHealth,_behavior.Telegraphing?Mathf.Max(.02f,_behavior.Charge):0,SlimeBehavior.StrikeRadius);
        if (_combat.NeedsRetreat)
        {
            _player.InputLocked = true;
            if (_scenes.ChangeScene(VillagePath) != Error.Ok) _player.InputLocked = false;
        }
    }

    public override void _Process(double delta)
    {
        if (_hud is null) return;
        _cycle.Tick(delta);
        if (_status is null) SetupLabels();
        _status.Text = L.F("Slime: {0}/{1}",_combat.SlimeHealth,CombatModel.SlimeMaxHealth);
        _status.TooltipText=L.T(CurrentStyle.ToString());
        _objective.Text = L.T(_quest.IsFlowRestored ? "Water flows - return to Elara" : _quest.Quest == FirstFlowStage.ChannelDiscovered ? "Align the ancient runes" : "Explore: find the ancient channel");
        Node2D near = Nearest();
        _hud.SetPrompt(near == _training ? L.F("E  Switch practice style: {0}", L.T(_practiceStyle.ToString())) : near==_secret?"E  Inspect fern nook":near == _exit ? "E  Return to Greenhaven" : near==_mistGate?L.T(_mist.Opened?"E  Enter Mistwood":_mist.CanOpen(_quest,_chart)?"E  Repair trail (2 wood + 1 stone)":"Restore the flow and chart the route"):near == _ruin ? (_quest.IsFlowRestored ? "E  Inspect flowing channel" : _quest.Quest == FirstFlowStage.ChannelDiscovered ? "E  Align ancient runes" : "E  Inspect ancient channel") :
            near is WildCreature wild?wild.Prompt():near is SurveyBeacon beacon ? beacon.Prompt() : near is MemoryTablet tablet ? tablet.Prompt() : near is GatheringSite gathering ? gathering.Prompt() : near is ResourcePickup p ? L.F("E  Pick up {0}",L.T(p.Item.DisplayName)) : "",near?.GlobalPosition);
    }

    private Node2D Nearest()
    {
        Node2D result = null;
        float best = 24 * 24;
        foreach (Node child in Entities.GetChildren())
        {
            if (child is not Node2D node || node.IsQueuedForDeletion()) continue;
            if (node != _training && node != _secret && node != _mistGate && node != _exit && node != _ruin && node is not GatheringSite && node is not MemoryTablet && node is not SurveyBeacon && (node is not WildCreature wild||!wild.Available) && (node is not ResourcePickup p || !p.IsAvailable(_bag))) continue;
            float distance = _player.GlobalPosition.DistanceSquaredTo(node.GlobalPosition);
            if (distance <= best) { best = distance; result = node; }
        }
        return result;
    }

    public bool TryInteract()
    {
        if (_player.InputLocked || _hud.IsOpen || _puzzle.IsOpen || !_game.IsPlaying || _scenes.IsTransitioning || GetTree().Paused || _combat.NeedsRetreat) return false;
        Node2D near = Nearest();
        if(near==_secret){_hud.Notify("Fern Nook: an old marker points back to Greenhaven.");return true;}
        if (near == _training)
        {
            if (_combat.Action.Active || _bolt.InFlight) return false;
            _combat.CancelCharge(); _combat.ResetCombo();
            _combat.SetFieldStyle((AetherStyle)(((int)_practiceStyle+1)%3));
            _practiceIcon.Texture=RuntimeTextureCache.Load($"res://assets/sprites/combat/style_{_practiceStyle.ToString().ToLowerInvariant()}.svg");
            _hud.Notify(L.F("Practice: {0}", L.T(_practiceStyle.ToString()))); return true;
        }
        if (near == _exit) return _scenes.ChangeScene(VillagePath) == Error.Ok;
        if(near==_mistGate)
        {
            if(_mist.Opened)return _scenes.ChangeScene(MistwoodWorld.Path)==Error.Ok;
            bool ok=_mist.Open(_quest,_chart,_bag.Bag);
            _hud.Notify(L.T(ok?"Mistwood trail repaired":_mist.CanOpen(_quest,_chart)?"Need 2 wood and 1 stone":"Restore the flow and chart the route"));
            if(ok){_mistGate.GetNode<Sprite2D>("Sprite2D").Modulate=Colors.White;_audio.Emit(WorldCue.Restore,near.GlobalPosition);}return ok;
        }
        if (near == _ruin)
        {
            if (_quest.IsFlowRestored) { _hud.Notify("Water is flowing towards Greenhaven."); return false; }
            if (_quest.DiscoverChannel()) { _audio.Emit(WorldCue.Talk,_ruin.GlobalPosition);_hud.Notify("Ancient runes! Inspect again to align them."); return true; }
            if (_quest.Quest == FirstFlowStage.ChannelDiscovered)
            {
                _puzzle.Open();
                _player.InputLocked = true;
                return true;
            }
            _hud.Notify("Ask Elara about this channel.");
            return false;
        }
        if(near is WildCreature wild)return wild.Observe(_hud,_audio);
        if(near is SurveyBeacon beacon)return beacon.Inspect(_hud,_audio);
        if(near is MemoryTablet tablet)return tablet.Inspect(_hud,_audio);
        if(near is GatheringSite gathering)return gathering.Interact(_hud,_audio);
        if (near is ResourcePickup pickup)
        {
            string item = L.T(pickup.Item.DisplayName);
            int quantity = pickup.Quantity;
            bool ok = pickup.TryCollect(_bag);
            _hud.Notify(ok ? $"+{quantity} {item}" : "Backpack is full");
            if(ok)_audio.Emit(WorldCue.Pickup,pickup.GlobalPosition);
            return ok;
        }
        return false;
    }

    public bool TryEat()
    {
        if(_player.InputLocked || _hud.IsOpen || _puzzle.IsOpen || !_game.IsPlaying || _scenes.IsTransitioning || GetTree().Paused || _combat.NeedsRetreat)return false;
        return _hud.TryEatSelected(_combat);
    }

    public bool TryDodge()
    {
        if(!(!_player.InputLocked&&!_hud.IsOpen&&!_puzzle.IsOpen&&_game.IsPlaying&&!_scenes.IsTransitioning&&!GetTree().Paused)||!_combat.TryDodge())return false;
        _player.BeginDodge();_hud.Notify("Dodge!");return true;
    }
    public bool TryWard()
    {
        if(!(!_player.InputLocked&&!_hud.IsOpen&&!_puzzle.IsOpen&&_game.IsPlaying&&!_scenes.IsTransitioning&&!GetTree().Paused)||!_quest.IsFlowRestored||!_combat.TryWard())return false;
        _hud.Notify("Aether Ward!");_audio.Emit(WorldCue.Restore,_player.GlobalPosition);return true;
    }

    private bool Active => _player != null && !_player.InputLocked && !_hud.IsOpen && !_puzzle.IsOpen
        && _game.IsPlaying && !_scenes.IsTransitioning && !GetTree().Paused && !_combat.NeedsRetreat;

    private bool NearPractice => _training != null && _player.GlobalPosition.DistanceTo(_training.GlobalPosition) <= 96
        && _player.GlobalPosition.DistanceTo(_training.GlobalPosition) < _player.GlobalPosition.DistanceTo(_slime.GlobalPosition);
    private AetherStyle CurrentStyle => _combat.FieldStyle;
    public bool TryAetherPulse() => _quest.IsFlowRestored && BeginAttack(AetherStyle.Staff,false,true);
    public bool TryAttack() => BeginAttack(CurrentStyle,false,false);
    private bool TryAttack(bool charged) => BeginAttack(CurrentStyle,charged,false);

    private bool BeginAttack(AetherStyle style, bool charged, bool pulse)
    {
        if (!Active || _bolt.InFlight) return false;
        bool practice = NearPractice && !pulse && AetherPulse.CanReach(_player,_training,
            style == AetherStyle.Blade ? Reach : style == AetherStyle.Bow ? 84 : 62);
        Node2D target = practice ? _training : _slime;
        if (!practice && style == AetherStyle.Staff && !_quest.IsFlowRestored) { _hud.Notify(L.T("Restore the flow to cast outside practice.")); return false; }
        float reach = style == AetherStyle.Blade ? Reach : style == AetherStyle.Bow ? 84 : AetherPulse.Reach;
        if (pulse && (_combat.IsDefeated || !AetherPulse.CanReach(_player,target,reach))) return false;
        if (!_combat.TryAttackAction(style == AetherStyle.Staff,style,charged)) return false;
        Vector2 direction = _player.FacingDirection.Normalized();
        int combo = _combat.ComboStep;
        _audio.Emit(WorldCue.Swing,_player.GlobalPosition);
        void Hit()
        {
            if (!Active) return;
            bool counter=style==AetherStyle.Blade&&!practice&&_behavior.Recovering;
            int damage = charged || counter ? 2 : 1;
            if (practice) { _practiceHits++; _hud.Notify(L.F("Practice hits: {0} (no rewards)", _practiceHits)); }
            else
            {
                if (!_combat.ResolveSlimeHit(damage)) return;
                if (style == AetherStyle.Staff) _behavior.Interrupt(charged ? 1.2 : .6);
                _slime.Visible = !_combat.IsDefeated;
                _hud.Notify(_combat.IsDefeated ? "Slime retreats into the forest!" : "Hit!");
            }
            _audio.Emit(WorldCue.Hit,target.GlobalPosition);
            var spark = new ImpactSpark { Direction=direction, Damage=damage, Style=style, Counter=counter };
            AddChild(spark); spark.GlobalPosition=style==AetherStyle.Blade?target.GlobalPosition+new Vector2(0,-8):_bolt.GlobalPosition;
        }
        return _combat.Action.Begin(style,direction,charged,() =>
        {
            if (!Active) return;
            Vector2 offset=target.GlobalPosition-_player.GlobalPosition;
            if (style == AetherStyle.Blade)
            {
                _sword.Position=direction*15+new Vector2(0,-9); _sword.Rotation=direction.Angle()+Mathf.Pi/2;
                var arc=new SwingArc { Facing=direction, ComboStep=charged?3:combo, Charged=charged };
                AddChild(arc); arc.GlobalPosition=_player.GlobalPosition+new Vector2(0,-9);
                if (AetherPulse.CanReach(_player,target,reach,false) && (offset.IsZeroApprox()||direction.Dot(offset.Normalized())>=.35f))
                    Hit();
                else _combat.ResetCombo();
            }
            else if (AetherPulse.CanReach(_player,target,reach,false) && (offset.IsZeroApprox()||direction.Dot(offset.Normalized())>=.35f))
            {
                _bolt.LaunchAt(_player,target,style,Hit,charged);
            }
        });
    }

    public override void _Notification(int what)
    {
        if (what == NotificationApplicationFocusOut || what == NotificationPaused)
        {
            _combat?.CancelCharge();
            _combat?.Action.Cancel();
            _bolt?.Cancel();
        }
    }

    public override void _UnhandledInput(InputEvent input)
    {
        if (!_game.IsPlaying || GetTree().Paused || _scenes.IsTransitioning) return;
        if (_puzzle.IsOpen)
        {
            if (input.IsActionPressed("ui_cancel")) _puzzle.Close();
            GetViewport().SetInputAsHandled();
            return;
        }
        if (input.IsActionPressed(InputActions.Inventory) ||
            (_hud.IsOpen && input.IsActionPressed("ui_cancel")))
        {
            if (_hud.IsOpen) { _hud.Close(); _player.InputLocked = false; }
            else if (!_player.InputLocked) { _hud.Open(false); _player.InputLocked = true; }
        }
        else if (input.IsActionPressed(InputActions.Eat)) TryEat();
        else if (input is InputEventKey select && select.Pressed && !select.Echo && (long)select.PhysicalKeycode>=49 && (long)select.PhysicalKeycode<=56) _hud.Select((int)select.PhysicalKeycode-49);
        else if (input.IsActionPressed(InputActions.Interact)) TryInteract();
        else if(input.IsActionPressed(InputActions.ChargeAttack)){if(Active&&!_bolt.InFlight&&_combat.BeginCharge(CurrentStyle))_hud.Notify("Charging...");}
        else if(input.IsActionReleased(InputActions.ChargeAttack)){var style=_combat.ChargeStyle;if(_combat.ReleaseCharge()&&style==CurrentStyle)TryAttack(true);}
        else if (input.IsActionPressed(InputActions.Attack)) TryAttack();
        else if(input.IsActionPressed(InputActions.Pulse))TryAetherPulse();
        else if(input.IsActionPressed(InputActions.Dodge))TryDodge();
        else if(input.IsActionPressed(InputActions.Ward))TryWard();
        else return;
        GetViewport().SetInputAsHandled();
    }
}


