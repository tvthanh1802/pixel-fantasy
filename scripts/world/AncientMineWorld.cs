using Godot;
using PixelFantasy.Core;
using PixelFantasy.Player;
using PixelFantasy.Systems;
using PixelFantasy.UI;
using L=PixelFantasy.Systems.LocaleText;

namespace PixelFantasy.World;

// A mine with an optional, stationary ancient sentinel challenge.
public partial class AncientMineWorld : World
{
    public const string Path="res://scenes/world/ancient_mine.tscn";
    private GameManager _game;
    private SceneManager _scenes;
    private SessionInventory _session;
    private PlayerController _player;
    private InventoryHud _hud;
    private Node2D _exit,_crystalNook;
    private WorldAudio _audio;
    private DayNightCycle _cycle;
    private CombatModel _combat;
    private ConstructModel _construct;
    private Node2D _sentinel;
    private Sprite2D _sentinelArt;
    private EncounterIndicator _indicator;
    private Texture2D _awakeArt,_dormantArt;
    private CombatSpriteSheet _sentinelFrames;
    private PreferenceSession _prefs;
    private double _visualTime;
    private Label _status;
    private Sprite2D _sword;
    private AetherBolt _bolt;
    private Sprite2D _restoredSeal;
    public bool CombatActionActive => _combat?.Action.Active == true;
    public int ActionFrame => _combat?.Action.Frame ?? 0;
    public const float PulseRadius=38, Reach=30;

    // Two chambers with a wide connecting passage and irregular stone walls.
    public static bool IsFloor(int x,int y) =>
        (x>=3&&x<=18&&y>=3&&y<=18 && !(x<=5&&y<=5) && !(x>=16&&y>=16)) ||
        (x>=18&&x<=24&&y>=9&&y<=13) ||
        (x>=24&&x<=36&&y>=3&&y<=18 && !(x>=34&&y<=5) && !(x>=34&&y>=16));

    public static Texture2D GlowTexture()
    {
        var gradient=new Gradient();gradient.SetColor(0,Colors.White);gradient.SetColor(1,new Color(1,1,1,0));
        return new GradientTexture2D{Gradient=gradient,Width=128,Height=128,Fill=GradientTexture2D.FillEnum.Radial,FillFrom=new Vector2(.5f,.5f),FillTo=new Vector2(1,.5f)};
    }
    public override void _Ready()
    {
        var floor=GetNode<TileMapLayer>("Ground");var walls=GetNode<TileMapLayer>("Walls");
        for(int y=0;y<22;y++)for(int x=0;x<40;x++)
        {
            var c=new Vector2I(x,y);
            if(IsFloor(x,y))floor.SetCell(c,0,new Vector2I((x*7+y*13)%3,0));
            else walls.SetCell(c,0,new Vector2I(3,0));
        }
        // Timber is a distinct visual layer on existing wall collision, never a new obstacle.
        var supports=new Node2D{Name="TimberSupports",ZIndex=1};walls.AddChild(supports);
        var supportArt=RuntimeTextureCache.Load("res://assets/sprites/environment/v76/polish/mine_support.png");
        foreach(var cell in new Vector2I[]{new(8,2),new(14,2),new(19,8),new(23,8),new(27,2),new(32,2)})
        {
            if(walls.GetCellSourceId(cell)<0 || floor.GetCellSourceId(cell+Vector2I.Down)<0)continue;
            supports.AddChild(new Sprite2D{Texture=supportArt,Position=walls.MapToLocal(cell)+new Vector2(0,-4)});
        }
        var trail = new Node2D { Name = "MineralTrail" };
        floor.AddChild(trail);
        var marker = RuntimeTextureCache.Load("res://assets/sprites/living_seasons/aether_mote.png");
        foreach (Vector2I cell in new[] { new Vector2I(14,11), new Vector2I(17,11), new Vector2I(20,10), new Vector2I(23,11), new Vector2I(26,12), new Vector2I(29,12) })
            if (IsFloor(cell.X,cell.Y))
                trail.AddChild(new Sprite2D { Texture = marker, Position = floor.MapToLocal(cell), Modulate = new Color(1,1,1,.55f) });
        base._Ready();
        _crystalNook=V76WorldDetails.Nook(this,"CrystalNook",new Vector2I(10,8),"polish/crystal_nook");
        var v67Anchor=Entities.GetNode<Node2D>("AncientSentinel");
        v67Anchor.AddChild(new Sprite2D{Name="V67TrailDetail",Texture=RuntimeTextureCache.Load("res://assets/sprites/environment/meadow/waystone.png"),Position=new Vector2(-28,10)});
        _game=GetNode<GameManager>("/root/GameManager");_scenes=GetNode<SceneManager>("/root/SceneManager");
        _session=GetNode<SessionInventory>("/root/SessionInventory");_player=Entities.GetNode<PlayerController>("Player");
        _combat=GetNode<CombatSession>("/root/CombatSession").State;
        _combat.SetEncounterStamina(true);
        _bolt=new AetherBolt{Name="AetherBolt",Visible=false,ZIndex=6};AddChild(_bolt);
        _construct=GetNode<CombatSession>("/root/CombatSession").Construct;_sentinel=Entities.GetNode<Node2D>("AncientSentinel");
        _sentinelArt=_sentinel.GetNode<Sprite2D>("Sprite2D");_awakeArt=RuntimeTextureCache.Load("res://assets/sprites/environment/mine/sentinel_awake.png");_dormantArt=RuntimeTextureCache.Load("res://assets/sprites/environment/mine/sentinel_dormant.png");
        _prefs=GetNode<PreferenceSession>("/root/PreferenceSession");
        _sentinelFrames=CombatSpriteSheet.Load("res://assets/sprites/combat/guardian_enemy_frames.png",48,5);
        _sentinelArt.TextureFilter=CanvasItem.TextureFilterEnum.Nearest;
        _indicator=new EncounterIndicator{Name="EncounterIndicator",ZIndex=4};_sentinel.AddChild(_indicator);
        _restoredSeal=new Sprite2D{Name="RestoredSeal",Texture=RuntimeTextureCache.Load("res://assets/sprites/combat/guardian_restored.svg"),Position=new Vector2(0,-40),Visible=false};
        _sentinel.AddChild(_restoredSeal);
        _construct.Changed+=RefreshSentinel;RefreshSentinel();
        _sword=new Sprite2D{Name="SentinelSwing",Texture=RuntimeTextureCache.Load("res://assets/sprites/greenwood/sword.png"),Visible=false,ZIndex=2};_player.AddChild(_sword);_exit=Entities.GetNode<Node2D>("VillageExit");
        _hud=new InventoryHud{Name="InventoryHud"};AddChild(_hud);_hud.Configure(_session);_hud.SetCombatRegion(TryAetherPulse,TryDodge,TryWard);
        _player.AddChild(new DefenseAura{Name="DefenseAura"});
        foreach(Node node in _hud.GetNode<Control>("HUD").GetChildren())
            if(node is Label label&&label.Text.StartsWith("GREENHAVEN"))label.Text=L.T("Ancient Mine").ToUpperInvariant()+"  /  "+GetNode<ProfileSession>("/root/ProfileSession").PlayerName;
            else if(node is Label controls&&controls.Text.StartsWith("WASD"))controls.Text=L.T("WASD  Move   E  Interact   Space  Attack   I  Bag   F  Eat");
        _status=new Label{Name="SentinelStatus",Position=new Vector2(218,51),Size=new Vector2(400,24),MouseFilter=Control.MouseFilterEnum.Ignore};_status.AddThemeFontSizeOverride("font_size",13);_hud.GetNode<Control>("HUD").AddChild(_status);
        var save=new SaveHud{Name="SaveHud"};AddChild(save);save.Configure(_player,"ancientmine");
        var tools=new AdventureHud{Name="AdventureHud"};AddChild(tools);tools.Configure(this,_player,true);
        _audio=new WorldAudio{Name="WorldAudio"};AddChild(_audio);_audio.Configure(_player,GetNode<NpcSession>("/root/NpcSession").State,true,Vector2.Zero,true);
        _cycle=new DayNightCycle{Name="DayNightCycle"};AddChild(_cycle);_cycle.Configure(_player,_hud,true,true);
        foreach(var pos in new[]{new Vector2(145,104),new Vector2(280,200),new Vector2(403,160),new Vector2(513,248)})
        {
            var post=new Node2D{Position=pos};Entities.AddChild(post);
            post.AddChild(new Sprite2D{Texture=RuntimeTextureCache.Load("res://assets/sprites/environment/mine/lantern.png"),Position=new Vector2(0,-16)});
            post.AddChild(new PointLight2D{Texture=GlowTexture(),Position=new Vector2(0,-20),Color=new Color("F6D889"),Energy=.65f});
        }
    }
    private bool Active=>_player!=null&&!_player.InputLocked&&!_hud.IsOpen&&_game.IsPlaying&&!_scenes.IsTransitioning&&!GetTree().Paused;
    public Node2D Nearest()
    {
        Node2D selected=null;float best=24*24;
        foreach(Node node in Entities.GetChildren())
        {
            if(node is not Node2D candidate||(candidate!=_exit&&candidate!=_crystalNook&&candidate!=_sentinel&&candidate is not GatheringSite&&candidate is not MemoryTablet&&candidate is not SurveyBeacon))continue;
            float distance=_player.GlobalPosition.DistanceSquaredTo(candidate.GlobalPosition);
            if(distance<=best){selected=candidate;best=distance;}
        }
        return selected;
    }
    public override void _Process(double delta)
    {
        if(_hud==null)return;
        _cycle.Tick(delta);
        _status.Text=L.F("Sentinel: {0}/{1}",_construct.Health,ConstructModel.MaxHealth)
            +(_construct.Charge>0?"  ·  "+L.T("Pulse charging!"):"");
        _indicator.SetIntent(_construct.Recovering?3:_construct.Awake?1:0);
        _indicator.UpdateState(_construct.Health,ConstructModel.MaxHealth,_construct.Awake,_construct.Charge>0?(float)(1-_construct.Charge/ConstructModel.Windup+.01):0,PulseRadius);
        if(Active)_visualTime+=delta;
        UpdateSentinelVisual();
        var near=Nearest();_hud.SetPrompt(near!=null&&near==_crystalNook?"E  Inspect crystal nook":near==_exit?"E  Return to Greenhaven":near==_sentinel?(_construct.Claimed?"Sentinel at peace":_construct.Defeated?"E  Claim sentinel core":_construct.Awake?"Space  Strike | Step away from pulse":"E  Awaken sentinel (optional)"):near is SurveyBeacon beacon?beacon.Prompt():near is MemoryTablet tablet?tablet.Prompt():near is GatheringSite site?site.Prompt():"",near?.GlobalPosition);
    }
    public bool TryInteract()
    {
        if(!Active)return false;
        var near=Nearest();
        if(near!=null&&near==_crystalNook){_hud.Notify("Crystal nook: dormant Aether glimmers in the rock.");return true;}
        if(near==_exit)return _scenes.ChangeScene(GreenwoodWorld.VillagePath)==Error.Ok;
        if(near==_sentinel)
        {
            if(_construct.Defeated)
            {
                if(!_construct.Claim(_session.Bag)){_hud.Notify(_construct.Claimed?"Sentinel at peace":"Backpack is full");return false;}
                _hud.Notify("Sentinel core recovered");_audio.Emit(WorldCue.Pickup,_sentinel.GlobalPosition);return true;
            }
            if(!_construct.Awaken())return false;
            _hud.Notify("Sentinel challenge started. Step away when it glows.");_audio.Emit(WorldCue.Restore,_sentinel.GlobalPosition);return true;
        }
        if(near is SurveyBeacon beacon)return beacon.Inspect(_hud,_audio);
        if(near is MemoryTablet tablet)return tablet.Inspect(_hud,_audio);
        return near is GatheringSite site&&site.Interact(_hud,_audio);
    }
    private void RefreshSentinel(){UpdateSentinelVisual();_restoredSeal.Visible=_construct.Defeated;}
    private void UpdateSentinelVisual()
    {
        if(_sentinelFrames==null)
        {
            _sentinelArt.Texture=_construct.Awake?_awakeArt:_dormantArt;
            _sentinelArt.Modulate=_construct.Charge>0?new Color("ffc785"):Colors.White;return;
        }
        _sentinelArt.Modulate=Colors.White;
        bool reduced=_prefs.Current.ReducedMotion;
        int row=_construct.Defeated?4:!_construct.Awake?0:_construct.Charge>0?2:_construct.Recovering?3:1;
        int frame=row switch
        {
            2=>CombatSpriteSheet.ProgressFrame(1-_construct.Charge/ConstructModel.Windup,reduced,2),
            3=>CombatSpriteSheet.ProgressFrame(_construct.RecoveryProgress,reduced),
            _=>CombatSpriteSheet.LoopFrame(_visualTime,row==0?1:3,reduced)
        };
        _sentinelArt.Texture=_sentinelFrames.GetFrame(row,frame);
    }
    public override void _PhysicsProcess(double delta)
    {
        if(!Active){_combat?.Action.Cancel();_combat?.CancelCharge();_bolt?.Cancel();return;}
        _combat.Tick(delta);
        _bolt.Advance(delta);
        _combat.Action.Advance(delta);
        _sword.Visible=_combat.Action.Active&&_combat.Action.Style==AetherStyle.Blade&&_combat.Action.Frame>=2;
        float d=_player.GlobalPosition.DistanceTo(_sentinel.GlobalPosition);
        if(_construct.Awake&&d>110)_construct.Sleep();
        if(_construct.Tick(delta,d<=PulseRadius&&AetherPulse.CanReach(_player,_sentinel,PulseRadius,false),_combat)){_hud.Notify("Sentinel pulse! Step away.");_audio.Emit(WorldCue.Hit,_player.GlobalPosition);}
        if(_combat.NeedsRetreat){_player.InputLocked=true;if(_scenes.ChangeScene(GreenwoodWorld.VillagePath)!=Error.Ok)_player.InputLocked=false;}
    }
    public bool TryDodge()
    {
        if(!(Active)||!_combat.TryDodge())return false;
        _player.BeginDodge();_hud.Notify("Dodge!");return true;
    }
    public bool TryWard()
    {
        if(!(Active)||!GetNode<NpcSession>("/root/NpcSession").State.IsFlowRestored||!_combat.TryWard())return false;
        _hud.Notify("Aether Ward!");_audio.Emit(WorldCue.Restore,_player.GlobalPosition);return true;
    }

    public bool TryAetherPulse() =>
        GetNode<NpcSession>("/root/NpcSession").State.IsFlowRestored && BeginAttack(AetherStyle.Staff,false);

    public bool TryAttack() => BeginAttack(_combat.FieldStyle,false);

    private bool BeginAttack(AetherStyle style,bool charged)
    {
        if(!Active||!_construct.Awake||_construct.Defeated||_bolt.InFlight)return false;
        bool spell=style==AetherStyle.Staff;
        bool ranged=style!=AetherStyle.Blade;
        if(spell&&!GetNode<NpcSession>("/root/NpcSession").State.IsFlowRestored)return false;
        float reach=spell?AetherPulse.Reach:style==AetherStyle.Bow?84:Reach;
        if(ranged&&!AetherPulse.CanReach(_player,_sentinel,reach))return false;
        if(!_combat.TryAttackAction(spell,style,charged))return false;
        Vector2 direction=_player.FacingDirection.Normalized();
        int combo=_combat.ComboStep;
        _audio.Emit(WorldCue.Swing,_player.GlobalPosition);
        void Hit()
        {
            if(!Active)return;
            int before=_construct.Health;
            bool counter=style==AetherStyle.Blade&&_construct.Recovering;
            int damage=charged||counter?2:1;
            if(!_construct.ResolveStrike(damage,spell?(charged?1.2:.6):0))return;
            var spark=new ImpactSpark{Direction=direction,Damage=before-_construct.Health,Style=style,Counter=counter};
            AddChild(spark);spark.GlobalPosition=style==AetherStyle.Blade?_sentinel.GlobalPosition+new Vector2(0,-8):_bolt.GlobalPosition;
            _audio.Emit(WorldCue.Hit,_sentinel.GlobalPosition);
            _hud.Notify(_construct.Defeated?"Sentinel rests. Claim its core.":"Hit!");
        }
        return _combat.Action.Begin(style,direction,charged,() =>
        {
            Vector2 offset=_sentinel.GlobalPosition-_player.GlobalPosition;
            bool hit=AetherPulse.CanReach(_player,_sentinel,reach,false)&&(offset.IsZeroApprox()||direction.Dot(offset.Normalized())>=.35f);
            if(ranged)
            {
                if(hit) _bolt.LaunchAt(_player,_sentinel,style,Hit,charged);
            }
            else
            {
                _sword.Position=direction*15+new Vector2(0,-9);_sword.Rotation=direction.Angle()+Mathf.Pi/2;
                var arc=new SwingArc{Facing=direction,ComboStep=charged?3:combo,Charged=charged};AddChild(arc);
                arc.GlobalPosition=_player.GlobalPosition+new Vector2(0,-9);
                if(hit)Hit();else _combat.ResetCombo();
            }
        });
    }
    public override void _ExitTree(){_combat?.ClearDefense();_combat?.SetEncounterStamina(false);if(_construct!=null){_construct.Changed-=RefreshSentinel;_construct.Sleep();}}
    public bool TryEat()=>Active&&_hud.TryEatSelected(_combat);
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
        if(!_game.IsPlaying||GetTree().Paused||_scenes.IsTransitioning)return;
        if(input.IsActionPressed(InputActions.Inventory)||(_hud.IsOpen&&input.IsActionPressed("ui_cancel")))
        {
            if(_hud.IsOpen){_hud.Close();_player.InputLocked=false;}
            else if(!_player.InputLocked){_hud.Open(false);_player.InputLocked=true;}
        }
        else if(input.IsActionPressed(InputActions.Interact))TryInteract();
        else if(input.IsActionPressed(InputActions.ChargeAttack)){if(Active&&_construct.Awake&&!_bolt.InFlight&&_combat.BeginCharge(_combat.FieldStyle))_hud.Notify("Charging...");}
        else if(input.IsActionReleased(InputActions.ChargeAttack)){var style=_combat.ChargeStyle;if(_combat.ReleaseCharge()&&style==_combat.FieldStyle)BeginAttack(style,true);}
        else if(input.IsActionPressed(InputActions.Attack))TryAttack();
        else if(input.IsActionPressed(InputActions.Pulse))TryAetherPulse();
        else if(input.IsActionPressed(InputActions.Dodge))TryDodge();
        else if(input.IsActionPressed(InputActions.Ward))TryWard();
        else if(input.IsActionPressed(InputActions.Eat))TryEat();
        else if(input is InputEventKey key&&key.Pressed&&!key.Echo&&(long)key.PhysicalKeycode>=49&&(long)key.PhysicalKeycode<=56)_hud.Select((int)key.PhysicalKeycode-49);
        else return;
        GetViewport().SetInputAsHandled();
    }
}


