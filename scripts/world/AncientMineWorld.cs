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
    private Label _status;
    private Sprite2D _sword;
    private double _swingTime;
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
        var supportArt=GD.Load<Texture2D>("res://assets/sprites/environment/v76/polish/mine_support.png");
        foreach(var cell in new Vector2I[]{new(8,2),new(14,2),new(19,8),new(23,8),new(27,2),new(32,2)})
        {
            if(walls.GetCellSourceId(cell)<0 || floor.GetCellSourceId(cell+Vector2I.Down)<0)continue;
            supports.AddChild(new Sprite2D{Texture=supportArt,Position=walls.MapToLocal(cell)+new Vector2(0,-4)});
        }
        var trail = new Node2D { Name = "MineralTrail" };
        floor.AddChild(trail);
        var marker = GD.Load<Texture2D>("res://assets/sprites/living_seasons/aether_mote.png");
        foreach (Vector2I cell in new[] { new Vector2I(14,11), new Vector2I(17,11), new Vector2I(20,10), new Vector2I(23,11), new Vector2I(26,12), new Vector2I(29,12) })
            if (IsFloor(cell.X,cell.Y))
                trail.AddChild(new Sprite2D { Texture = marker, Position = floor.MapToLocal(cell), Modulate = new Color(1,1,1,.55f) });
        base._Ready();
        _crystalNook=V76WorldDetails.Nook(this,"CrystalNook",new Vector2I(10,8),"polish/crystal_nook");
        var v67Anchor=Entities.GetNode<Node2D>("AncientSentinel");
        v67Anchor.AddChild(new Sprite2D{Name="V67TrailDetail",Texture=GD.Load<Texture2D>("res://assets/sprites/environment/meadow/waystone.png"),Position=new Vector2(-28,10)});
        _game=GetNode<GameManager>("/root/GameManager");_scenes=GetNode<SceneManager>("/root/SceneManager");
        _session=GetNode<SessionInventory>("/root/SessionInventory");_player=Entities.GetNode<PlayerController>("Player");
        _combat=GetNode<CombatSession>("/root/CombatSession").State;
        _construct=GetNode<CombatSession>("/root/CombatSession").Construct;_sentinel=Entities.GetNode<Node2D>("AncientSentinel");
        _sentinelArt=_sentinel.GetNode<Sprite2D>("Sprite2D");_awakeArt=GD.Load<Texture2D>("res://assets/sprites/environment/mine/sentinel_awake.png");_dormantArt=GD.Load<Texture2D>("res://assets/sprites/environment/mine/sentinel_dormant.png");
        _indicator=new EncounterIndicator{Name="EncounterIndicator",ZIndex=4};_sentinel.AddChild(_indicator);
        _construct.Changed+=RefreshSentinel;RefreshSentinel();
        _sword=new Sprite2D{Name="SentinelSwing",Texture=GD.Load<Texture2D>("res://assets/sprites/greenwood/sword.png"),Visible=false,ZIndex=2};_player.AddChild(_sword);_exit=Entities.GetNode<Node2D>("VillageExit");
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
            post.AddChild(new Sprite2D{Texture=GD.Load<Texture2D>("res://assets/sprites/environment/mine/lantern.png"),Position=new Vector2(0,-16)});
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
        _indicator.UpdateState(_construct.Health,ConstructModel.MaxHealth,_construct.Awake,_construct.Charge>0?(float)(1-_construct.Charge/ConstructModel.Windup+.01):0,PulseRadius);
        _sentinelArt.Modulate=_construct.Charge>0?new Color("ffc785"):Colors.White;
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
    private void RefreshSentinel(){_sentinelArt.Texture=_construct.Awake?_awakeArt:_dormantArt;}
    public override void _PhysicsProcess(double delta)
    {
        if(!Active)return;
        _combat.Tick(delta);
        if(_swingTime>0){_swingTime-=delta;_sword.Visible=_swingTime>0;}
        float d=_player.GlobalPosition.DistanceTo(_sentinel.GlobalPosition);
        if(_construct.Awake&&d>110)_construct.Sleep();
        if(_construct.Tick(delta,d<=PulseRadius,_combat)){_hud.Notify("Sentinel pulse! Step away.");_audio.Emit(WorldCue.Hit,_player.GlobalPosition);}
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

    public bool TryAetherPulse()
    {
        if(!Active||!_construct.Awake||!_combat.CanPulse||!GetNode<NpcSession>("/root/NpcSession").State.IsFlowRestored)return false;
        if(!AetherPulse.CanReach(_player,_sentinel)){_hud.Notify("Face a nearby enemy to cast.");return false;}
        if(!_construct.Strike(_combat,true,true))return false;
        Vector2 origin=_player.GlobalPosition+new Vector2(0,-8);
        AddChild(new AetherPulse{Position=ToLocal(origin),End=_sentinel.GlobalPosition+new Vector2(0,-8)-origin});
        _player.GetNode<PlayerAnimation>("AnimatedSprite2D").PlayAction(_player.FacingDirection,CharacterAction.Magic);
        _player.GetNode<PlayerAnimation>("AnimatedSprite2D").PlayAction(_player.FacingDirection);
        _audio.Emit(WorldCue.Restore,origin);_hud.Notify("Aether Pulse!");return true;
    }

    public bool TryAttack()
    {
        if(!Active)return false;
        bool hit=AetherPulse.CanReach(_player,_sentinel,Reach);
        int before=_construct.Health;
        if(!_construct.Strike(_combat,hit))return false;
        _sword.Position=_player.FacingDirection*15+new Vector2(0,-9);_sword.Rotation=_player.FacingDirection.Angle()+Mathf.Pi/2;_sword.Visible=true;_swingTime=.16;
        _player.GetNode<PlayerAnimation>("AnimatedSprite2D").PlayAction(_player.FacingDirection);
        var arc=new SwingArc{Facing=_player.FacingDirection,ComboStep=_combat.ComboStep};AddChild(arc);arc.GlobalPosition=_player.GlobalPosition+new Vector2(0,-9);
        _audio.Emit(before!=_construct.Health?WorldCue.Hit:WorldCue.Swing,_player.GlobalPosition);
        if(before!=_construct.Health)AddChild(new ImpactSpark{Position=_sentinel.GlobalPosition+new Vector2(0,-8),Direction=_player.FacingDirection,Damage=before-_construct.Health});
        if(before!=_construct.Health)_hud.Notify(_construct.Defeated?"Sentinel rests. Claim its core.":"Hit!");
        return true;
    }
    public override void _ExitTree(){_combat?.ClearDefense();if(_construct!=null){_construct.Changed-=RefreshSentinel;_construct.Sleep();}}
    public bool TryEat()=>Active&&_hud.TryEatSelected(_combat);
    public override void _UnhandledInput(InputEvent input)
    {
        if(!_game.IsPlaying||GetTree().Paused||_scenes.IsTransitioning)return;
        if(input.IsActionPressed(InputActions.Inventory)||(_hud.IsOpen&&input.IsActionPressed("ui_cancel")))
        {
            if(_hud.IsOpen){_hud.Close();_player.InputLocked=false;}
            else if(!_player.InputLocked){_hud.Open(false);_player.InputLocked=true;}
        }
        else if(input.IsActionPressed(InputActions.Interact))TryInteract();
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
