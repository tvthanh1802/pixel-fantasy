using System;
using System.Collections.Generic;
using Godot;
using PixelFantasy.Core;
using PixelFantasy.Player;
using PixelFantasy.Systems;
using PixelFantasy.UI;
namespace PixelFantasy.World;

public partial class FrontierWorld : QuietRegionWorld
{
    public const string FarmsteadPath="res://scenes/world/farmstead.tscn",SunscarPath="res://scenes/world/sunscar.tscn",LostCityPath="res://scenes/world/lostcity.tscn",VaultPath="res://scenes/world/aethervault.tscn",SkyPath="res://scenes/world/skylands.tscn";
    private const string Art="res://assets/sprites/environment/awakening/",Island="res://assets/sprites/environment/island/",Mist="res://assets/sprites/environment/mistwood/",Frost="res://assets/sprites/environment/frostlands/";
    [Export] public string RegionId {get;set;}="farmstead";
    private MeadowParcel _meadow; private Node2D _meadowBoard,_meadowNook;
    private AwakeningModel _awakening;private CombatModel _combat;private AwakeningPanel _panel;
    private Node2D _exit,_chest,_rest,_market,_gate,_guardian,_core,_vaultGate,_forge,_skiff,_loot;
    private Node2D _training; private int _practiceHits;
    public int PracticeHits=>_practiceHits;
    public bool CombatActionActive=>_combat?.Action.Active==true;
    public int ActionFrame=>_combat?.Action.Frame??0;
    private AetherBolt _bolt;private Button _skill;private Vector2 _guardianHome;private float _patrolTime;private bool IsVault=>RegionId=="aethervault";private bool IsSky=>RegionId=="skylands";
    private readonly Node2D[] _decor=new Node2D[6];private readonly CollisionShape2D[] _gardenColliders=new CollisionShape2D[6];private readonly Texture2D[] _decorArt=new Texture2D[4];
    private readonly Node2D[] _fragments=new Node2D[3];private readonly List<Node2D> _targets=new();private readonly List<FarmPlot> _plots=new();
    private Node2D[] _targetArray;private Label _status;private double _charge,_recovery;private bool _widePulse;private EncounterIndicator _bossIndicator;private Control _styles;private PointLight2D _glow; private Sprite2D _guardianSeal;
    private CombatSpriteSheet _guardianFrames; private PreferenceSession _combatPrefs; private double _guardianVisualTime;
    public (string,string)[] Landmarks=>IsVault?new[]{("Exit","Lost City exit"),("Forge","Aether forge"),("Guardian","Vault sentinel"),("Loot","Reward cache"),("Skiff","Sky skiff")}:IsSky?new[]{("Exit","Vault skiff"),("Core","Sky beacon")}:RegionId=="farmstead"?new[]{("Exit","Greenhaven exit"),("Rest","Rest and save"),("Chest","Shared chest"),("FarmPlot21","Annex plots")}:RegionId=="sunscar"?new[]{("Exit","Frostlands exit"),("Market","Caravan market"),("Gate","Lost City gate")}:new[]{("Exit","Sunscar exit"),("Fragment0","Leaf fragment"),("Fragment1","River fragment"),("Fragment2","Moon fragment"),("Guardian","Aether guardian"),("Core","Restoration core"),("VaultGate","Aether Vault")};
    public string JournalObjective=>IsVault?_awakening.State.VaultLoot?"Repair the sky skiff (3 planks, 2 crystals).":"Upgrade your style at the forge, calm the sentinel and open its cache.":IsSky?_awakening.State.SkyRestored?"Sky beacon restored. Return to Greenhaven.":"Travel to the sky beacon and restore its light.":RegionId=="farmstead"?"Grow crops on twelve additional plots. Rest at the lodge to save.":RegionId=="sunscar"?"Complete two caravan contracts, then open the Lost City gate.":_awakening.State.Restored?"Bring the restored archive home to the guild board.":"Find three fragments. Calm the guardian or offer materials at the core.";
    public string JournalTarget=>IsVault?_awakening.State.VaultLoot?"Skiff":_awakening.State.VaultHits>=AwakeningModel.VaultMaxHits?"Loot":"Guardian":IsSky?"Core":RegionId=="farmstead"?"FarmPlot21":RegionId=="sunscar"?_awakening.TradeCount<2?"Market":"Gate":_awakening.State.Restored?"Exit":"Core";
    public bool HubReady=>_awakening!=null;
    public string HubObjective=>IsVault?_awakening.State.VaultLoot?"Repair sky skiff":_awakening.CanVaultAttack?"Calm the sentinel":"Collect the cache":IsSky?_awakening.State.SkyRestored?"Return to Greenhaven":"Restore sky beacon":RegionId=="sunscar"?"Caravan contracts":RegionId=="lostcity"?_awakening.State.Delivered?"Explore the Aether Vault":_awakening.State.Restored?"Deliver the archive":"Recover archive fragments":"Tend the farmstead";
    public string HubDetail=>IsVault?_awakening.State.VaultLoot?"3 planks + 2 crystals":_awakening.CanVaultAttack?$"{_awakening.State.VaultHits}/{AwakeningModel.VaultMaxHits}":"Cache on the east path":IsSky?_awakening.State.SkyRestored?"Waystone unlocked":"Follow the island path":RegionId=="sunscar"?$"{_awakening.TradeCount}/2":RegionId=="lostcity"?$"{_awakening.FragmentCount}/3":"Twelve annex plots";
    public override void _Ready()
    {
        var ground=GetNode<TileMapLayer>("Ground");var water=GetNode<TileMapLayer>("Water");
        for(int y=0;y<28;y++)for(int x=0;x<48;x++)
        {
            bool block=x==0||y==0||x==47||y==27||IsSky&&(x<3||x>44||y<3||y>24||x>=19&&x<=25&&(y<11||y>15))||IsVault&&x>=23&&x<=25&&(y<9||y>18)||RegionId=="sunscar"&&x>=22&&x<=28&&y>=6&&y<=12;
            bool path=x>=4&&x<=43&&(y==12||y==13||y==21)||y>=4&&y<=23&&(x==5||x==6||x==35||x==36);
            // Permanent meadow lanes are cosmetic path tiles, never placement cells or extra production.
            if(RegionId=="farmstead")path|=y==23&&x>=26&&x<=41 || y>=21&&y<=25&&(x==29||x==33||x==37||x==41) || y==7&&x>=36&&x<=43 || x==43&&y>=5&&y<=7;
            (block?water:ground).SetCell(new Vector2I(x,y),0,new Vector2I((x+y*3)%4,block?2:path?1:0));
        }
        _exit=Target("Exit",new(56,224),IsSky?Art+"sky_skiff.png":Mist+"trail_gate.png");
        if(RegionId=="farmstead")
        {
            _rest=Target("Rest",new(180,111),Island+"island_hut.png",true);
            _chest=Target("Chest",new(252,111),"res://assets/sprites/environment/greenhaven/storage_chest.png");
            for(int i=0;i<12;i++){var p=new FarmPlot{Name="FarmPlot"+(FarmingModel.FarmsteadStart+i),PlotIndex=FarmingModel.FarmsteadStart+i,Position=new Vector2(200+(i%3)*42,176+(i/3)*42)};p.AddChild(new Sprite2D{Name="Soil",ZIndex=-1});p.AddChild(new Sprite2D{Name="Crop",Visible=false});Entities.AddChild(p);_plots.Add(p);_targets.Add(p);}
            for(int i=0;i<8;i++)Prop("Tree"+i,new Vector2(90+i*78,60+(i%2)*16),Mist+"mist_pine.png",solid:true);
            _decorArt[0]=RuntimeTextureCache.Load(Island+"island_sign.png");_decorArt[1]=RuntimeTextureCache.Load("res://assets/sprites/environment/greenhaven/garden_lantern.png");_decorArt[2]=RuntimeTextureCache.Load(Island+"sunpear_ripe.png");_decorArt[3]=RuntimeTextureCache.Load(Island+"beehive.png");
            for(int i=0;i<6;i++)
            {
                _decor[i]=Target("Decor"+i,new Vector2(455+(i%3)*78,206+(i/3)*82),Island+"island_sign.png");
                _gardenColliders[i]=FarmIslandWorld.Footprint(_decor[i],20,false);
            }
            Prop("WaterChannel",new(490,162),Island+"water_channel.png");
            _meadowBoard=Target("MeadowBoard",MeadowParcel.BoardPosition,Island+"island_sign.png");
        }
        else if(RegionId=="sunscar")
        {
            _market=Target("Market",new(246,220),Art+"caravan.png",true);_gate=Target("Gate",new(690,224),Mist+"trail_gate.png");
            for(int i=0;i<10;i++)Prop("Palm"+i,new Vector2(95+i*61,i%2==0?98:340),Art+"palm.png",solid:true);
            Prop("CaravanShelter",new(505,315),Art+"caravan.png",solid:true);
        }
        else if(IsVault)
        {
            _forge=Target("Forge",new(160,126),"res://assets/sprites/environment/greenhaven/forge.png",true);
            _guardian=Target("Guardian",new(415,220),Art+"guardian.png");
            _guardianHome=_guardian.Position;
            _loot=Target("Loot",new(585,154),"res://assets/sprites/environment/greenhaven/storage_chest.png",true);
            _skiff=Target("Skiff",new(665,304),Art+"sky_skiff.png",true);
            for(int i=0;i<8;i++)Prop("Pillar"+i,new Vector2(112+i*79,i%2==0?88:360),Art+"pillar.png",solid:true);
            _bolt=new AetherBolt{Name="AetherBolt",ZIndex=6,Visible=false};AddChild(_bolt);
        }
        else if(IsSky)
        {
            _core=Target("Core",new(640,224),Frost+"archive_core.png",true);
            for(int i=0;i<8;i++)Prop("SkyTree"+i,new Vector2(120+(i%4)*140,i<4?100:350),Mist+"mist_pine.png",solid:true);
            for(int i=0;i<6;i++)Prop("SkyFlower"+i,new Vector2(118+i*100,250+(i%2)*48),"res://assets/sprites/environment/greenhaven/aether_flowers.png");
            _glow=new PointLight2D{Texture=AncientMineWorld.GlowTexture(),Color=new Color("8cf5d7"),Energy=1.2f,Enabled=false};_core.AddChild(_glow);
        }
        else
        {
            _vaultGate=Target("VaultGate",new(682,224),Mist+"trail_gate.png");
            _fragments[0]=Target("Fragment0",new(170,92),Frost+"lectern.png",true);_fragments[1]=Target("Fragment1",new(560,96),Frost+"lectern.png",true);_fragments[2]=Target("Fragment2",new(560,350),Frost+"lectern.png",true);
            _training=Target("TrainingDummy",new(112,240),"res://assets/sprites/combat/practice_dummy.svg");
            _training.AddChild(new Sprite2D{Name="PracticeFloor",Texture=RuntimeTextureCache.Load("res://assets/sprites/combat/practice_court.png"),ZIndex=-1,TextureFilter=CanvasItem.TextureFilterEnum.Nearest});
            _guardian=Target("Guardian",new(428,215),Art+"guardian.png");_core=Target("Core",new(380,350),Frost+"archive_core.png",true);
            for(int i=0;i<8;i++)Prop("Pillar"+i,new Vector2(120+i*78,135+(i%2)*160),Art+"pillar.png",solid:true);
            _glow=new PointLight2D{Texture=AncientMineWorld.GlowTexture(),Color=new Color("82f2d8"),Energy=.9f,Enabled=false};_core.AddChild(_glow);
        }
        if(RegionId=="farmstead"){_meadowNook=V76WorldDetails.Nook(this,"MeadowNook",new Vector2I(43,5),"wildflower_border");if(_meadowNook!=null)_targets.Add(_meadowNook);}
        _targetArray=_targets.ToArray();base._Ready();_awakening=GetNode<NpcSession>("/root/NpcSession").Awakening;
        SetupRegion(RegionId,SaveSession.RegionName(RegionId),false,RegionId=="farmstead"?"village":"mistwood");
        if (RegionId=="farmstead")
        {
            _meadow=new MeadowParcel{Name="MeadowParcel",ZIndex=-1};AddChild(_meadow);
            _meadow.Configure(Entities,Player,_awakening,Inventory.Bag,Npcs.State,Farm);
        }
        _combat=GetNode<CombatSession>("/root/CombatSession").State;if(_guardian!=null){_guardianFrames=CombatSpriteSheet.Load("res://assets/sprites/combat/guardian_enemy_frames.png",48,5);_combatPrefs=GetNode<PreferenceSession>("/root/PreferenceSession");Player.AddChild(new DefenseAura{Name="CombatChargeAura"});_combat.SetEncounterStamina(true);if(_bolt==null){_bolt=new AetherBolt{Name="AetherBolt",ZIndex=6,Visible=false};AddChild(_bolt);}Hud.SetCombatRegion();_bossIndicator=new EncounterIndicator{Name="BossIndicator",ZIndex=4};_guardian.AddChild(_bossIndicator);_guardianSeal=new Sprite2D{Name="RestoredSeal",Texture=RuntimeTextureCache.Load("res://assets/sprites/combat/guardian_restored.svg"),Position=new Vector2(0,-48),Visible=false,TextureFilter=CanvasItem.TextureFilterEnum.Nearest};_guardian.AddChild(_guardianSeal);}
        if(RegionId=="sunscar"){_panel=new AwakeningPanel{Name="CaravanPanel"};AddChild(_panel);_panel.Configure(Npcs,Farm,Inventory.Bag,false);_panel.Closed+=()=>Player.InputLocked=false;}
        _status=new Label{Name="FrontierStatus",Position=new Vector2(155,55),Size=new Vector2(330,23),MouseFilter=Control.MouseFilterEnum.Ignore};_status.AddThemeFontSizeOverride("font_size",12);Hud.GetNode<Control>("HUD").AddChild(_status);
        if(_guardian!=null)
        {
            _styles=new Control{Name="StyleButtons",Position=new Vector2(155,78),MouseFilter=Control.MouseFilterEnum.Ignore};Hud.GetNode<Control>("HUD").AddChild(_styles);
            for(int i=0;i<3;i++){var style=(AetherStyle)i;var b=new Button{Name=style.ToString(),Text=LocaleText.T(style.ToString()),Icon=RuntimeTextureCache.Load($"res://assets/sprites/combat/style_{style.ToString().ToLowerInvariant()}.svg"),Position=new Vector2(74*i,0),Size=new Vector2(70,26),FocusMode=Control.FocusModeEnum.None};_styles.AddChild(b);b.Pressed+=()=>{if(Active&&!_combat.Action.Active&&!_bolt.InFlight){_combat.CancelCharge();_combat.ResetCombo();_awakening.SelectStyle(style);}};}
            var strike=new Button{Name="Strike",Text=LocaleText.T("Strike"),Position=new Vector2(222,0),Size=new Vector2(70,26),FocusMode=Control.FocusModeEnum.None};_styles.AddChild(strike);strike.Pressed+=()=>Strike();
            if(IsVault){_skill=new Button{Name="VaultSkill",Text="Skill (Q)",Position=new Vector2(222,29),Size=new Vector2(70,26),FocusMode=Control.FocusModeEnum.None};_styles.AddChild(_skill);_skill.Pressed+=()=>Strike(true);}
            foreach(var pair in new[]{("Dodge (Shift)",(Action)(()=>{if(Active&&_combat.TryDodge()){_combat.Action.Cancel();Player.BeginDodge();}})),("Ward (R)",(Action)(()=>{if(Active)_combat.TryWard();}))}){var b=new Button{Text=pair.Item1,Position=new Vector2(pair.Item1.StartsWith("Dodge")?0:128,29),Size=new Vector2(122,26),FocusMode=Control.FocusModeEnum.None};_styles.AddChild(b);b.Pressed+=pair.Item2;}
        }
        Farm.Changed+=Refresh;_awakening.Changed+=Refresh;Refresh();
    }
    public static bool GardenFootprintOverlaps(Vector2 player,Vector2 anchor)
    {
        Vector2 delta=player-anchor-new Vector2(0,-17);
        return Mathf.Abs(delta.X)<15 && Mathf.Abs(delta.Y)<8;
    }
    private Node2D Target(string name,Vector2 p,string art,bool solid=false){var n=Prop(name,p,art,solid:solid);_targets.Add(n);return n;}
    private void Refresh()
    {
        if(_status==null)return;
        foreach(var p in _plots)p.Render(Farm.GetPlot(p.PlotIndex));
        for(int i=0;i<6;i++)if(_decor[i]!=null){var sprite=_decor[i].GetNode<Sprite2D>("Sprite2D");sprite.Texture=_decorArt[_awakening.GardenAt(i)];sprite.Position=new Vector2(0,3-sprite.Texture.GetHeight()/2f);_gardenColliders[i].SetDeferred("disabled",_awakening.GardenAt(i)==0);}
        var s=_awakening.State;
        if(_styles!=null){foreach(var style in Enum.GetValues<AetherStyle>())_styles.GetNode<Button>(style.ToString()).ThemeTypeVariation=style==s.Style?AetherButtonSkin.Selected:"";}
        if(_guardian!=null){if(_guardianSeal!=null)_guardianSeal.Visible=IsVault?s.VaultHits>=AwakeningModel.VaultMaxHits:s.Restored||s.GuardianHits>=6;_guardian.GetNode<Sprite2D>("Sprite2D").Modulate=(IsVault?s.VaultHits>=AwakeningModel.VaultMaxHits:s.Restored||s.GuardianHits>=6)?new Color("91e4bd"):Colors.White;if(_glow!=null)_glow.Enabled=s.Restored;for(int i=0;i<3;i++)if(_fragments[i]!=null)_fragments[i].GetNode<Sprite2D>("Sprite2D").Modulate=(s.Fragments&(1<<i))!=0?Colors.White:new Color("889aa2");}
        if(IsSky)_glow.Enabled=s.SkyRestored;
        _status.Visible=IsVault||RegionId=="lostcity";_status.Text=IsVault?$"Vault sentinel {AwakeningModel.VaultMaxHits-s.VaultHits}/{AwakeningModel.VaultMaxHits} · {s.Style} +{_awakening.Rank(s.Style)}":IsSky?s.SkyRestored?"Sky beacon restored":"Follow the path to the sky beacon":RegionId=="farmstead"?"Farmstead  •  12/24 main plots here":RegionId=="sunscar"?$"Caravan contracts: {_awakening.TradeCount}/3":s.Restored?"Aether network restored":$"Fragments {_awakening.FragmentCount}/3  •  {s.Style}  •  Guardian {6-s.GuardianHits}/6";
    }
    public override void _Process(double delta)
    {
        if(Hud==null)return;Cycle.Tick(delta);
        if(Active)_guardianVisualTime+=delta;UpdateGuardianVisual();
        var n=Nearest(_targetArray);string prompt=n==null?"":n==_exit?"E  Return":n==_meadowNook?"E  Inspect wildflowers":n==_meadowBoard?"E  "+LocaleText.T("Preview / manage meadow parcel"):n==_chest?"E  Shared storage":n==_rest?"E  Rest + recovery autosave":n==_market?"E  Caravan contracts":n==_gate?"E  Lost City (2 contracts + 2 fittings + 1 crystal)":n==_vaultGate?"E  Aether Vault (deliver archive first)":n==_forge?$"E  Upgrade {_awakening.State.Style} ({_awakening.UpgradeCost(_awakening.State.Style)} crystal + fittings)":n==_loot?"E  Collect sentinel cache":n==_skiff?"E  Skylands skiff (3 planks + 2 crystals)":n==_core?IsSky?(_awakening.State.SkyRestored?"Sky beacon restored":"E  Restore sky beacon"):_awakening.State.Restored?"Network restored":"E  Restore (3 fragments; calm guardian or 2 crystals + 2 fittings)":n==_training?"E  Practice / choose style and strike":n==_guardian?"Select style and strike / LMB":Array.IndexOf(_decor,n)>=0?"E  Change decoration (free)":n is FarmPlot p?Farm.GetPlot(p.PlotIndex).Stage switch{CropStage.Empty=>"E  Plant selected seed",CropStage.Mature=>"E  Harvest",_=>"E  Water"}:"E  Read fragment";
        Hud.SetPrompt(prompt,n?.GlobalPosition);
        if(_styles!=null)_styles.Visible=Active;
    }
    private void UpdateGuardianVisual()
    {
        if(_guardian==null||_guardianFrames==null)return;
        var s=_awakening.State;
        bool restored=IsVault?s.VaultHits>=AwakeningModel.VaultMaxHits:s.Restored||s.GuardianHits>=6;
        bool reduced=_combatPrefs.Current.ReducedMotion;
        double duration=IsVault&&s.VaultHits>=6?1.65:2.2;
        int row=restored?4:_recovery>0?3:_charge>0?2:Player.GlobalPosition.DistanceTo(_guardian.GlobalPosition)>118?0:1;
        int f=row==2?CombatSpriteSheet.ProgressFrame(_charge/duration,reduced,2):
            row==3?CombatSpriteSheet.ProgressFrame(1-_recovery/1.2,reduced):
            CombatSpriteSheet.LoopFrame(_guardianVisualTime,3,reduced);
        var art=_guardian.GetNode<Sprite2D>("Sprite2D");
        art.Position=new Vector2(0,-21);art.TextureFilter=CanvasItem.TextureFilterEnum.Nearest;
        art.Texture=_guardianFrames.GetFrame(row,f);art.Modulate=Colors.White;
    }
    public override void _PhysicsProcess(double delta)
    {
        if(_guardian==null||!Active){_combat?.CancelCharge();_combat?.Action.Cancel();_bolt?.Cancel();return;}
        
        _combat.Tick(delta);
        _bolt.Advance(delta);
        _combat.Action.Advance(delta);
        if(IsVault){_skill.Disabled=_awakening.Rank(_awakening.State.Style)==0||!_combat.CanPulse||_bolt.InFlight;
            if(_awakening.CanVaultAttack&&_charge<=0&&_recovery<=0){_patrolTime+=(float)delta;_guardian.Position=_guardianHome+new Vector2(Mathf.Sin(_patrolTime/1.3f)*22,0);}}
        if(IsVault?!_awakening.CanVaultAttack:_awakening.State.Restored||_awakening.State.GuardianHits>=6){_charge=0;_bossIndicator.UpdateState(0,1,false);return;}
        float distance=Player.GlobalPosition.DistanceTo(_guardian.GlobalPosition);
        if(distance>118){_bossIndicator.SetIntent(0);_charge=0;_bossIndicator.UpdateState(IsVault?AwakeningModel.VaultMaxHits-_awakening.State.VaultHits:6-_awakening.State.GuardianHits,IsVault?AwakeningModel.VaultMaxHits:6,false);_guardian.GetNode<Sprite2D>("Sprite2D").Modulate=Colors.White;return;}
        double duration=IsVault&&_awakening.State.VaultHits>=6?1.65:2.2;
        float radius=_widePulse?100:62;
        if(_recovery>0){_bossIndicator.SetIntent(3);_recovery=Math.Max(0,_recovery-delta);_bossIndicator.UpdateState(IsVault?AwakeningModel.VaultMaxHits-_awakening.State.VaultHits:6-_awakening.State.GuardianHits,IsVault?AwakeningModel.VaultMaxHits:6,true);_guardian.GetNode<Sprite2D>("Sprite2D").Modulate=Colors.White;return;}
        _bossIndicator.SetIntent(1);
        _charge+=delta;
        _bossIndicator.UpdateState(IsVault?AwakeningModel.VaultMaxHits-_awakening.State.VaultHits:6-_awakening.State.GuardianHits,IsVault?AwakeningModel.VaultMaxHits:6,true,(float)Math.Min(1,_charge/duration),radius);
        _guardian.GetNode<Sprite2D>("Sprite2D").Modulate=_charge>=1.2?new Color("ffcb79"):Colors.White;
        if(_charge>=duration){_charge=0;_recovery=IsVault?.8:1.0;_widePulse=!_widePulse;if(distance<radius&&AetherPulse.CanReach(Player,_guardian,radius,false)&&_combat.TryDamage())Hud.Notify("Guardian pulse! Dodge or ward.");if(_combat.NeedsRetreat){_combat.Rest();Scenes.ChangeScene(IsVault?LostCityPath:SunscarPath);}}
    }
    private void Strike(bool skill=false,bool charged=false)
    {
        if(!Active||_guardian==null||_combat.Action.Active)return;
        var style=_awakening.State.Style;
        Vector2 from=Player.GlobalPosition;
        bool practice=_training!=null&&from.DistanceTo(_training.GlobalPosition)<110&&from.DistanceTo(_training.GlobalPosition)<from.DistanceTo(_guardian.GlobalPosition);
        Node2D target=practice?_training:_guardian;
        Vector2 to=target.GlobalPosition,direction=(to-from).Normalized();if(direction.IsZeroApprox())direction=Player.FacingDirection;
        float reach=IsVault?_awakening.VaultReach:_awakening.Reach;
        if(_bolt.InFlight||!AetherPulse.CanReach(Player,target,reach,false)||
           !(practice?_combat.TryAttackAction(style==AetherStyle.Staff,style,charged):IsVault?_awakening.BeginVaultAttack(from.DistanceTo(to),_combat,skill,charged):_awakening.BeginCityAttack(from.DistanceTo(to),_combat,charged)))
        {Hud.Notify("Out of reach, blocked or recovering.");return;}
        bool melee=style==AetherStyle.Blade&&!skill;
        void Hit()
        {
            if(!Active)return;
            if(melee&&(!AetherPulse.CanReach(Player,target,reach,false)||(!(target.GlobalPosition-Player.GlobalPosition).IsZeroApprox()&&direction.Dot((target.GlobalPosition-Player.GlobalPosition).Normalized())<.35f)))return;
            if(practice){_practiceHits++;Hud.Notify($"Practice: {_practiceHits} hits (no rewards)");var trainingSpark=new ImpactSpark{Damage=charged?2:1,Style=style};AddChild(trainingSpark);trainingSpark.GlobalPosition=melee?target.GlobalPosition+new Vector2(0,-8):_bolt.GlobalPosition;return;}
            int before=IsVault?_awakening.State.VaultHits:_awakening.State.GuardianHits;
            bool counter=melee&&_recovery>0;
            if(!(IsVault?_awakening.ResolveVaultHit(style,skill,charged||counter):_awakening.ResolveCityHit(style,charged||counter)))return;
            if(style==AetherStyle.Staff){_charge=0;_recovery=Math.Max(_recovery,charged?1.2:.6);}
            int damage=(IsVault?_awakening.State.VaultHits:_awakening.State.GuardianHits)-before;
            Audio.Emit(WorldCue.Hit,_guardian.GlobalPosition);
            var spark=new ImpactSpark{Damage=damage,Direction=direction,Style=style,Counter=counter};AddChild(spark);spark.GlobalPosition=melee?_guardian.GlobalPosition+new Vector2(0,-8):_bolt.GlobalPosition;
            if((IsVault?_awakening.State.VaultHits>=AwakeningModel.VaultMaxHits:_awakening.State.GuardianHits>=6)) GetNode<SaveSession>("/root/SaveSession").Mastery.Award(MasteryKind.Adventure);
        }
        _combat.Action.Begin(style,direction,charged,() =>
        {
            if (!Active || !AetherPulse.CanReach(Player,target,reach,false)) return;
            if(melee)
            {
                var arc=new SwingArc{Facing=direction,ComboStep=charged?3:_combat.ComboStep,Charged=charged};
                AddChild(arc);arc.GlobalPosition=Player.GlobalPosition+new Vector2(0,-9);Hit();
            }
            else
            {
                to=target.GlobalPosition;
                _bolt.LaunchAt(Player,target,style,Hit,charged);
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
        if(Active&&_guardian!=null)
        {
            if(IsVault&&input.IsActionPressed(InputActions.Pulse)){Strike(true);GetViewport().SetInputAsHandled();return;}
            if(input.IsActionPressed(InputActions.ChargeAttack)){if(!_bolt.InFlight&&_combat.BeginCharge(_awakening.State.Style))Hud.Notify("Charging...");GetViewport().SetInputAsHandled();return;}
            if(input.IsActionReleased(InputActions.ChargeAttack)){var style=_combat.ChargeStyle;if(_combat.ReleaseCharge()&&style==_awakening.State.Style)Strike(false,true);GetViewport().SetInputAsHandled();return;}
            if(input.IsActionPressed(InputActions.Attack)){Strike();GetViewport().SetInputAsHandled();return;}
            if(input.IsActionPressed(InputActions.Dodge)){if(_combat.TryDodge()){_combat.Action.Cancel();Player.BeginDodge();}GetViewport().SetInputAsHandled();return;}
            if(input.IsActionPressed(InputActions.Ward)){_combat.TryWard();GetViewport().SetInputAsHandled();return;}
        }
        base._UnhandledInput(input);
    }
    public override bool TryInteract()
    {
        if(!Active)return false;var n=Nearest(_targetArray);if(n==null)return false;
        if(n==_meadowNook){Hud.Notify("Wildflower refuge: leave some land for nature.");return true;}
        if(n==_exit)return Scenes.ChangeScene(IsSky?VaultPath:IsVault?LostCityPath:RegionId=="farmstead"?GreenwoodWorld.VillagePath:RegionId=="sunscar"?FrostlandsWorld.Path:SunscarPath)==Error.Ok;
        if(n==_meadowBoard){_meadow.Open();return true;}
        if(n==_chest){ToggleBag(true);return true;}
        if(n==_rest){if(Farm.Day==int.MaxValue)return false;Farm.AdvanceDay();_combat.Rest();var save=GetNode<SaveSession>("/root/SaveSession");bool ok=save.TrySaveRecovery(RegionId,out string message);Hud.Notify(ok?"Rested • recovery snapshot saved":message);Audio.Emit(WorldCue.Rest,n.GlobalPosition);return true;}
        if(n==_market){Player.InputLocked=true;_panel.Open();return true;}
        if(n==_gate){if(_awakening.OpenCity(Inventory.Bag))return Scenes.ChangeScene(LostCityPath)==Error.Ok;Hud.Notify("Need two contracts, 2 fittings, 1 crystal.");return false;}
        if(n==_vaultGate){if(_awakening.OpenVault())return Scenes.ChangeScene(VaultPath)==Error.Ok;Hud.Notify("Deliver the archive to Greenhaven first.");return false;}
        if(n==_forge){bool ok=_awakening.Forge(_awakening.State.Style,Inventory.Bag);Hud.Notify(ok?"Style upgraded! Q skill unlocked.":"Max rank or insufficient crystals and fittings.");return ok;}
        if(n==_loot){bool ok=_awakening.ClaimVault(Inventory.Bag,GD.Load<ItemDefinition>("res://resources/items/aether_crystal.tres"),GD.Load<ItemDefinition>("res://resources/items/stone_fitting.tres"));Hud.Notify(ok?"Cache: 4 crystals and 3 fittings":"Calm sentinel first; check bag space or existing reward.");return ok;}
        if(n==_skiff){if(_awakening.OpenSky(Inventory.Bag))return Scenes.ChangeScene(SkyPath)==Error.Ok;Hud.Notify("Need cache, 3 planks and 2 crystals.");return false;}
        if(n==_core&&IsSky){bool ok=_awakening.RestoreSky(Npcs.State);Hud.Notify(ok?"Sky beacon restored! +65 coins":"Already restored.");if(ok)Audio.Emit(WorldCue.Restore,n.GlobalPosition);return ok;}
        if(n==_core){bool ok=_awakening.RestoreCity(Inventory.Bag);Hud.Notify(ok?"Aether restored! Return to the guild board.":"Need three fragments and a calm guardian or offering.");if(ok)Audio.Emit(WorldCue.Restore,n.GlobalPosition);return ok;}
        if(n==_training){Strike();return true;}
        if(n==_guardian){Strike();return true;}
        for(int i=0;i<3;i++)if(n==_fragments[i]){bool ok=_awakening.Discover(i);Hud.Notify(ok?"Archive fragment discovered":"Fragment already recorded");return ok;}
        int decor=Array.IndexOf(_decor,n);
        if(decor>=0)
        {
            // Keep the player outside the future footprint before changing a slot.
            if(_awakening.GardenAt(decor)!=3 && GardenFootprintOverlaps(Player.GlobalPosition,n.GlobalPosition))return false;
            return _awakening.CycleGarden(decor,Farm.FarmsteadUnlocked);
        }
        if(n is FarmPlot plot)
        {
            int i=plot.PlotIndex;var state=Farm.GetPlot(i);var seed=CropCatalog.BySeed(Hud.SelectedItem?.Id)!=null?Hud.SelectedItem:GetNode<FarmingSession>("/root/FarmingSession").Seed;
            var spec=CropCatalog.Get(state.Kind);
            bool ok=state.Stage==CropStage.Empty?Farm.TryPlant(i,Inventory.Bag,seed):state.Stage==CropStage.Mature?Farm.TryHarvest(i,Inventory.Bag,GD.Load<ItemDefinition>($"res://resources/items/{spec.Id}.tres"),GD.Load<ItemDefinition>($"res://resources/items/{spec.SeedId}.tres")):Inventory.Bag.Count(CraftingModel.WandId)>0?Farm.TryWaterWithWand(i,Inventory.Bag)>0:Farm.TryWater(i);
            Hud.Notify(ok?"Farm action complete":"Check seeds, season, water or bag space.");if(ok)Hud.PlayTool(state.Stage==CropStage.Empty?PixelFantasy.Player.ToolPose.Plant:state.Stage==CropStage.Mature?PixelFantasy.Player.ToolPose.Harvest:PixelFantasy.Player.ToolPose.Water,n.GlobalPosition);if(ok)Audio.Emit(state.Stage==CropStage.Empty?WorldCue.Plant:state.Stage==CropStage.Mature?WorldCue.Harvest:WorldCue.Water,n.GlobalPosition);return ok;
        }
        return false;
    }
    protected override bool HandleModal(InputEvent input){if(_meadow?.IsOpen==true){if(input.IsActionPressed("ui_cancel"))_meadow.Close();return true;}if(_panel?.IsOpen!=true)return false;if(input.IsActionPressed("ui_cancel"))_panel.Close();return true;}
    public override void _ExitTree(){if(_guardian!=null){_combat?.ClearDefense();_combat?.SetEncounterStamina(false);}if(Farm!=null)Farm.Changed-=Refresh;if(_awakening!=null)_awakening.Changed-=Refresh;}
}


