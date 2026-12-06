using Godot;
using PixelFantasy.Core;
using PixelFantasy.Player;
using PixelFantasy.Systems;
using L = PixelFantasy.Systems.LocaleText;
using PixelFantasy.UI;

namespace PixelFantasy.World;

public partial class GreenhavenWorld : World
{
    // Keep dynamically loaded village textures rooted across scene visits. The
    // native cache can otherwise reuse a RefCounted whose managed handle is finalizing.

    public const float InteractionRange = 24.0f;
    private GameManager _game;
    private SceneManager _scenes;
    private SessionInventory _session;
    private PlayerController _player;
    private Node2D _chest;
    private InventoryHud _hud;
    private FarmingSession _farming;
    private Node2D _cottage;
    private Elara _elara;
    private Node2D _forestGate;
    private CombatModel _combat;
    private ElaraHud _elaraHud;
    private NpcModel _quest;
    private Sprite2D _trough;
    private Sprite2D _planter;
    private Sprite2D _newBed;
    private Texture2D _dryTrough;
    private Texture2D _dryPlanter;
    private Texture2D _flowTrough;
    private Texture2D _lushPlanter;
    private WaterGlints _glints;
    private ProfileSession _profile;
    private WorldAudio _audio;
    private DayNightCycle _cycle;
    private WeatherPresentation _weather;
    private Node2D _garrick, _workbench;
    private CraftingHud _crafting;
    private LandHud _landHud;
    private CookingHud _cooking;
    private FriendshipHud _friendshipHud;
    private Node2D _hearth,_requestBoard,_mineGate,_lyra,_forge;
    private MemoryJournal _memory;
    private Sprite2D _researchJournal,_routeChart;
    private CartographyModel _cartography;
    private ConstructModel _construct;
    private Node2D _mill;
    private MillModel _milling;
    private SanctuaryModel _sanctuary;
    private SanctuaryHud _sanctuaryHud;
    private Texture2D _helperAwake,_helperSleep;private ExpeditionHud _dispatchHud;private Node2D _dispatchBoard,_helperSite;private FarmHelperModel _helper;private TeaGardenModel _teaGarden;private TeaGardenHud _teaHud;private Node2D _teaSite;
    private Node2D _sanctuarySite,_irrigationSite,_islandDock;private FarmExpansionHud _expansionHud;
    private Sprite2D _shelter,_troughArt,_hare,_finch;
    private Texture2D[] _creatureArt;
    private Sprite2D _coreDisplay;
    private AdventureHud _adventure;
    private Sprite2D _aetherLantern;
    private PointLight2D _aetherGlow;
    private RequestHud _requests;
    private Node2D _landBoard;
    private Sprite2D _houseSprite;
    private Texture2D _houseStarter,_houseUpgraded;
    private Node2D _fairSite;private LanternFairHud _fairHud;private LanternFairModel _fair;private FrostArchiveModel _archive;
    private readonly Sprite2D[] _fairLights=new Sprite2D[4];private readonly PointLight2D[] _fairGlow=new PointLight2D[4];private Sprite2D _archiveDisplay;
    private Node2D _farmsteadGate,_guildBoard;private AwakeningPanel _guildPanel;private AwakeningModel _awakening;
    private Node2D _forgeDoor,_millDoor,_gardenNook;
    private readonly System.Collections.Generic.Dictionary<Node2D,(string Path,string Label)> _civicDoors=new();
    private Node2D _homeDoor,_mistResearch;private MistwoodModel _mist;private Sprite2D _mistDisplay;

    public override void _Ready()
    {
        base._Ready();
        var v67Anchor=Entities.GetNode<Node2D>("VillageWell");
        v67Anchor.AddChild(new Sprite2D{Name="V67TrailDetail",Texture=RuntimeTextureCache.Load("res://assets/sprites/environment/meadow/basket.png"),Position=new Vector2(21,5)});
        _profile=GetNode<ProfileSession>("/root/ProfileSession");
        _game = GetNode<GameManager>("/root/GameManager");
        _scenes = GetNode<SceneManager>("/root/SceneManager");
        GetNode<CanvasLayer>("DebugUI").Visible=OS.IsDebugBuild();
        GetNode<Button>("DebugUI/Return").Text=L.T("Prototype");
        _session = GetNode<SessionInventory>("/root/SessionInventory");
        _player = Entities.GetNodeOrNull<PlayerController>("Player");
        _chest = Entities.GetNode<Node2D>("StorageChest");
        _forestGate = Entities.GetNode<Node2D>("ForestGate");
        _combat = GetNode<CombatSession>("/root/CombatSession").State;
        _combat.Rest();
        _cottage = Entities.GetNode<Node2D>("Cottage");
        foreach(var site in VillageWorkshopWorld.CivicSites)
            _civicDoors.Add(Entities.GetNode<Node2D>(site.Door),(site.Path,site.Label));
        _homeDoor=new Node2D{Name="HomeDoor",Position=new Vector2(196,239)};Entities.AddChild(_homeDoor);
        var plaque=new Label{Text=L.T("Home"),Position=new Vector2(-11,-14),MouseFilter=Control.MouseFilterEnum.Ignore};
        plaque.AddThemeFontSizeOverride("font_size",8);plaque.AddThemeColorOverride("font_color",new Color("f7dc93"));_homeDoor.AddChild(plaque);
        _mist=GetNode<NpcSession>("/root/NpcSession").Mistwood;
        _mistResearch=new Node2D{Name="MistResearch",Position=new Vector2(446,83)};Entities.AddChild(_mistResearch);
        _mistDisplay=new Sprite2D{Name="Sprite2D",Texture=RuntimeTextureCache.Load("res://assets/sprites/environment/cottage/mistbloom_vase.png"),Position=new Vector2(0,-12)};
        _mistResearch.AddChild(_mistDisplay);_mist.Changed+=RefreshMistResearch;RefreshMistResearch();
        _landBoard=Entities.GetNode<Node2D>("LandBoard");
        _hearth=Entities.GetNode<Node2D>("CookingHearth");
        _houseSprite=_cottage.GetNode<Sprite2D>("Sprite2D");
        _houseStarter=_houseSprite.Texture;
        _houseUpgraded=RuntimeTextureCache.Load("res://assets/sprites/world_overhaul/cottage_tier2.png");
        _farming = GetNode<FarmingSession>("/root/FarmingSession");
        _farming.EnsureStarterSupplies(_session);
        foreach (Node node in Entities.GetChildren())
            if (node is ResourcePickup pickup && !pickup.IsAvailable(_session))
            {
                pickup.Hide();
                pickup.QueueFree();
            }
        _hud = new InventoryHud { Name = "InventoryHud" };
        AddChild(_hud);
        _hud.Configure(_session);
        _irrigationSite=Entities.GetNode<Node2D>("IrrigationSite");_islandDock=Entities.GetNode<Node2D>("IslandDock");
        _farming.Farm.Changed += RefreshFarm;
        RefreshFarm();
        _elara = Entities.GetNode<Elara>("Elara");
        _elaraHud = new ElaraHud { Name = "ElaraHud" };
        AddChild(_elaraHud);
        _quest = GetNode<NpcSession>("/root/NpcSession").State;
        _awakening=GetNode<NpcSession>("/root/NpcSession").Awakening;
        _farmsteadGate=new Node2D{Name="FarmsteadGate",Position=new Vector2(65,305)};Entities.AddChild(_farmsteadGate);
        _farmsteadGate.AddChild(new Sprite2D{Texture=RuntimeTextureCache.Load("res://assets/sprites/world_overhaul/gate.png"),Position=new Vector2(0,-12)});
        _guildBoard=new Node2D{Name="GuildBoard",Position=new Vector2(262,101)};Entities.AddChild(_guildBoard);
        _guildBoard.AddChild(new Sprite2D{Name="Sprite",Texture=RuntimeTextureCache.Load("res://assets/sprites/environment/awakening/guild_banner.png"),Position=new Vector2(0,-16)});
        for(int i=0;i<3;i++){_guildBoard.AddChild(new Sprite2D{Name="Banner"+i,Texture=RuntimeTextureCache.Load("res://assets/sprites/environment/awakening/guild_banner.png"),Position=new Vector2(-28+28*i,-26),Scale=new Vector2(.65f,.65f),Modulate=new[]{new Color("a4e98d"),new Color("85eaff"),new Color("f3c892")}[i]});}
        _guildPanel=new AwakeningPanel{Name="GuildPanel"};AddChild(_guildPanel);_guildPanel.Configure(GetNode<NpcSession>("/root/NpcSession"),_farming.Farm,_session.Bag,true);_guildPanel.Closed+=()=>_player.InputLocked=false;
        _awakening.Changed+=RefreshAwakening;_farming.Farm.Changed+=RefreshAwakening;_quest.Changed+=RefreshAwakening;RefreshAwakening();
        _elaraHud.Configure(_quest, _session.Bag, _farming.Seed, _farming.Farm);
        _trough = Entities.GetNode<Sprite2D>("OldWaterTrough/Sprite2D");
        _planter = Entities.GetNode<Sprite2D>("ResearchPlanter/Sprite2D");
        _newBed = Entities.GetNode<Sprite2D>("NewMoonrootBed/Sprite2D");
        _dryTrough = _trough.Texture;
        _dryPlanter = _planter.Texture;
        _flowTrough = RuntimeTextureCache.Load("res://assets/sprites/world_overhaul/water_trough_flowing.png");
        _lushPlanter = RuntimeTextureCache.Load("res://assets/sprites/world_overhaul/lush_planter.png");
        _glints = new WaterGlints { Name = "WaterGlints", Position = new Vector2(0,-13), ZIndex = 1 };
        _trough.GetParent().AddChild(_glints);
        _quest.Changed += RefreshGarden;
        _farming.Farm.Changed += RefreshGarden;
        RefreshGarden();
        _elaraHud.Closed += () => _player.InputLocked = false;
        SaveHud saveHud = new() { Name = "SaveHud" };
        AddChild(saveHud);
        saveHud.Configure(_player, "greenhaven");
        GuideHud guide=new() {Name="GuideHud"};AddChild(guide);guide.Configure(_player);
        _adventure=new AdventureHud{Name="AdventureHud"};AddChild(_adventure);_adventure.Configure(this,_player,false);
        _audio=new WorldAudio{Name="WorldAudio"};AddChild(_audio);_audio.Configure(_player,_quest,false,((Node2D)_trough.GetParent()).GlobalPosition);
        _cycle=new DayNightCycle{Name="DayNightCycle"};AddChild(_cycle);_cycle.Configure(_player,_hud,false);
        _weather=new WeatherPresentation{Name="WeatherPresentation"};AddChild(_weather);_weather.Configure(this,_hud,false);
        _garrick=Entities.GetNode<Node2D>("Garrick");
        _workbench=Entities.GetNode<Node2D>("CraftingWorkbench");
        _crafting=new CraftingHud{Name="CraftingHud"};AddChild(_crafting);_crafting.Configure(_session.Bag,_session.Chest);
        _crafting.Closed+=()=>_player.InputLocked=false;
        _crafting.Crafted+=()=>{_audio.Emit(WorldCue.Pickup,_workbench.GlobalPosition);_player.GetNode<PlayerAnimation>("AnimatedSprite2D").PlayAction(_player.FacingDirection,CharacterAction.Craft,.30f);};
        _landHud=new LandHud{Name="LandHud"};AddChild(_landHud);_landHud.Configure(_farming.Farm,_session.Bag,_quest);
        _landHud.Closed+=()=>_player.InputLocked=false;
        _landHud.Upgraded+=()=>_audio.Emit(WorldCue.Restore,_cottage.GlobalPosition);
        _cooking=new CookingHud{Name="CookingHud"};AddChild(_cooking);_cooking.Configure(_session.Bag);
        _cooking.Closed+=()=>_player.InputLocked=false;
        _cooking.Cooked+=()=>_audio.Emit(WorldCue.Pickup,_hearth.GlobalPosition);
        _friendshipHud=new FriendshipHud{Name="FriendshipHud"};AddChild(_friendshipHud);
        _friendshipHud.Configure(GetNode<NpcSession>("/root/NpcSession").Friendship,_session.Bag,_farming.Farm);
        _friendshipHud.Closed+=()=>_player.InputLocked=false;
        _lyra=Entities.GetNode<Node2D>("Lyra");_memory=GetNode<NpcSession>("/root/NpcSession").Memory;
        _researchJournal=Entities.GetNode<Sprite2D>("ResearchJournal");_memory.Changed+=RefreshResearch;_cartography=GetNode<NpcSession>("/root/NpcSession").Cartography;
        _routeChart=Entities.GetNode<Sprite2D>("RouteChart");_cartography.Changed+=RefreshResearch;RefreshResearch();
        _forge=Entities.GetNode<Node2D>("Forge");_mill=Entities.GetNode<Node2D>("Windmill");_milling=new MillModel(_session.Bag);
        _forgeDoor=WorkshopDoor("ForgeDoor",_forge.Position+new Vector2(18,16));
        _millDoor=WorkshopDoor("MillDoor",_mill.Position+new Vector2(18,16));
        _construct=GetNode<CombatSession>("/root/CombatSession").Construct;
        _sanctuary=GetNode<NpcSession>("/root/NpcSession").Sanctuary;
        _sanctuarySite=Entities.GetNode<Node2D>("SanctuarySite");
        _shelter=_sanctuarySite.GetNode<Sprite2D>("Shelter");_troughArt=_sanctuarySite.GetNode<Sprite2D>("Trough");
        _hare=_sanctuarySite.GetNode<Sprite2D>("Moonhare");_finch=_sanctuarySite.GetNode<Sprite2D>("Fernfinch");
        _creatureArt=new[]{RuntimeTextureCache.Load("res://assets/sprites/creatures/moonhare_awake.png"),RuntimeTextureCache.Load("res://assets/sprites/creatures/moonhare_sleep.png"),RuntimeTextureCache.Load("res://assets/sprites/creatures/fernfinch_awake.png"),RuntimeTextureCache.Load("res://assets/sprites/creatures/fernfinch_sleep.png")};
        _sanctuary.Changed+=RefreshSanctuary;_farming.Farm.Changed+=RefreshSanctuary;_farming.Farm.ClockChanged+=RefreshCreaturePose;RefreshSanctuary();
        _sanctuaryHud=new SanctuaryHud{Name="SanctuaryHud"};AddChild(_sanctuaryHud);_sanctuaryHud.Configure(_sanctuary,_session.Bag,_farming.Farm);_sanctuaryHud.Closed+=()=>_player.InputLocked=false;
        _teaGarden=GetNode<NpcSession>("/root/NpcSession").TeaGarden;_teaSite=Entities.GetNode<Node2D>("TeaGardenSite");_teaGarden.Changed+=RefreshTea;RefreshTea();
        _teaHud=new TeaGardenHud{Name="TeaGardenHud"};AddChild(_teaHud);_teaHud.Configure(_teaGarden,GetNode<NpcSession>("/root/NpcSession").Friendship,_session.Bag,_farming.Farm);_teaHud.Closed+=()=>_player.InputLocked=false;
        _dispatchBoard=Entities.GetNode<Node2D>("ExpeditionBoard");_helperSite=Entities.GetNode<Node2D>("HelperSite");_helper=GetNode<NpcSession>("/root/NpcSession").FarmHelper;
        _dispatchHud=new ExpeditionHud{Name="ExpeditionHud"};AddChild(_dispatchHud);_dispatchHud.Configure(GetNode<NpcSession>("/root/NpcSession"),_session.Bag,_farming.Farm);_dispatchHud.Closed+=()=>_player.InputLocked=false;
        _helperAwake=RuntimeTextureCache.Load("res://assets/sprites/creatures/sproutling_awake.png");_helperSleep=RuntimeTextureCache.Load("res://assets/sprites/creatures/sproutling_sleep.png");
        _expansionHud=new FarmExpansionHud{Name="FarmExpansionHud"};AddChild(_expansionHud);_expansionHud.Configure(_farming.Farm,_session.Bag,_helper);_expansionHud.Closed+=()=>_player.InputLocked=false;
        _helper.Changed+=RefreshHelper;_farming.Farm.ClockChanged+=RefreshHelper;RefreshHelper();
        _coreDisplay=Entities.GetNode<Sprite2D>("SentinelCoreDisplay");_construct.Changed+=RefreshCore;RefreshCore();
        _mineGate=Entities.GetNode<Node2D>("MineGate");
        var lantern=new Node2D{Name="WorkshopLantern",Position=new Vector2(405,263)};Entities.AddChild(lantern);
        _aetherLantern=new Sprite2D{Name="Sprite2D",Texture=RuntimeTextureCache.Load("res://assets/sprites/environment/mine/lantern.png"),Position=new Vector2(0,-16)};lantern.AddChild(_aetherLantern);
        _aetherGlow=new PointLight2D{Name="Glow",Texture=AncientMineWorld.GlowTexture(),Color=new Color("72e8dc"),Energy=.8f,Position=new Vector2(0,-20)};lantern.AddChild(_aetherGlow);
        _session.Bag.Changed+=RefreshLantern;_session.Chest.Changed+=RefreshLantern;RefreshLantern();
        _requestBoard=Entities.GetNode<Node2D>("CommunityBoard");
        _requests=new RequestHud{Name="RequestHud"};AddChild(_requests);
        _requests.Configure(GetNode<NpcSession>("/root/NpcSession"),_session.Bag,_farming.Farm);
        _requests.Closed+=()=>_player.InputLocked=false;
        _requests.Delivered+=()=>_audio.Emit(WorldCue.Pickup,_requestBoard.GlobalPosition);
        var npcSession=GetNode<NpcSession>("/root/NpcSession");_fair=npcSession.LanternFair;_archive=npcSession.FrostArchive;
        _fairSite=new Node2D{Name="LanternFair",Position=new Vector2(310,111)};Entities.AddChild(_fairSite);
        _fairSite.AddChild(new Sprite2D{Name="Pavilion",Texture=RuntimeTextureCache.Load("res://assets/sprites/environment/fair/pavilion.png"),Position=new Vector2(0,-19)});
        for(int i=0;i<4;i++)
        {
            _fairLights[i]=new Sprite2D{Name="Lantern"+i,Texture=RuntimeTextureCache.Load($"res://assets/sprites/environment/fair/lantern{i}.png"),Position=new Vector2(-20+i*13,-16)};
            _fairSite.AddChild(_fairLights[i]);
            _fairGlow[i]=new PointLight2D{Name="Glow"+i,Texture=AncientMineWorld.GlowTexture(),Color=new Color(new[]{"87dca1","f3ce73","ed9865","8ee4ee"}[i]),Energy=.2f,Position=_fairLights[i].Position};_fairSite.AddChild(_fairGlow[i]);
        }
        _archiveDisplay=new Sprite2D{Name="ArchiveDisplay",Texture=RuntimeTextureCache.Load("res://assets/sprites/environment/frostlands/lectern.png"),Position=new Vector2(30,-9)};_fairSite.AddChild(_archiveDisplay);
        _fairHud=new LanternFairHud{Name="LanternFairHud"};AddChild(_fairHud);_fairHud.Configure(npcSession,_farming.Farm,_session.Bag);_fairHud.Closed+=()=>_player.InputLocked=false;_fairHud.Rewarded+=()=>_audio.Emit(WorldCue.Restore,_fairSite.GlobalPosition);
        _fair.Changed+=RefreshFair;_archive.Changed+=RefreshFair;_quest.Changed+=RefreshFair;_farming.Farm.Changed+=RefreshFair;RefreshFair();
        _alden=new StaticBody2D{Name="Alden",Position=ElaraSchedule.AldenAnchor(_farming.Farm),CollisionMask=0};
        Entities.AddChild(_alden);
        _alden.AddChild(new Sprite2D{Name="Sprite2D",Position=new Vector2(0,-16),Texture=RuntimeTextureCache.Load("res://assets/sprites/world_overhaul/alden_v65.png")});
        _alden.AddChild(new CollisionShape2D{Position=new Vector2(0,-4),Shape=new RectangleShape2D{Size=new Vector2(12,8)}});
        RefreshSchedule();
        var life=new VillageLife{Name="VillageLife",ZIndex=1};AddChild(life);
        life.Configure(_garrick,_lyra);
        var livingArt = new LivingWorldArt { Name = "LivingWorldArt" };
        AddChild(livingArt);
        livingArt.Configure(this);
        for(int i=0;i<2;i++)
        {
            var sprite=i==0?_hare:_finch;var idle=new AnimalIdle{Name="Idle",DayOnly=true};sprite.AddChild(idle);idle.Configure(sprite,i*2);
        }
        _gardenNook=V76WorldDetails.Nook(this,"GardenNook",new Vector2I(5,4),"stone_arch");
        var chime=new Sprite2D{Name="WindChime",Texture=RuntimeTextureCache.Load("res://assets/sprites/environment/greenhaven/wind_chime.png"),Position=new Vector2(23,-40),ZIndex=1};_cottage.AddChild(chime);
    }

    private void RefreshFair()
    {
        _fairSite.Visible=_quest.IsFlowRestored;
        for(int i=0;i<4;i++)
        {
            bool lit=_fair.Lit(i)||LanternFairModel.IsCelebration(_farming.Farm)&&i==_farming.Farm.SeasonIndex;
            _fairLights[i].Modulate=lit?Colors.White:new Color("66717b");_fairGlow[i].Enabled=lit&&_quest.IsFlowRestored;
        }
        _archiveDisplay.Visible=_archive.Delivered;
    }

    private void RefreshMistResearch()
    {
        _mistResearch.Visible=_mist.Opened;
        _mistDisplay.Modulate=_mist.Delivered?Colors.White:new Color(.68f,.72f,.75f,.8f);
    }

    private void RefreshSanctuary()
    {
        _shelter.Visible=_troughArt.Visible=_sanctuary.Built;
        _sanctuarySite.GetNode<Sprite2D>("SiteSign").Visible=!_sanctuary.Built;
        _sanctuarySite.GetNode<CollisionShape2D>("Collider").SetDeferred("disabled",!_sanctuary.Built);
        _hare.Visible=_sanctuary.Get(SanctuaryKind.Moonhare).Adopted;_finch.Visible=_sanctuary.Get(SanctuaryKind.Fernfinch).Adopted;
        RefreshCreaturePose();
    }
    private void RefreshCreaturePose()
    {
        bool night=_farming.Farm.Part==Daypart.Night;_hare.Texture=_creatureArt[night?1:0];_finch.Texture=_creatureArt[night?3:2];
    }
    private void RefreshTea()
    {
        _teaSite.GetNode<Sprite2D>("Sign").Visible=!_teaGarden.Built;
        _teaSite.GetNode<Sprite2D>("Pavilion").Visible=_teaSite.GetNode<Sprite2D>("TeaTable").Visible=_teaGarden.Built;
        _teaSite.GetNode<Sprite2D>("Charm").Visible=_teaGarden.CharmClaimed;
        _teaSite.GetNode<CollisionShape2D>("Collider").SetDeferred("disabled",!_teaGarden.Built);
    }
    private void RefreshHelper()
    {
        _helperSite.GetNode<Sprite2D>("Sign").Visible=!_helper.Built;
        _helperSite.GetNode<Sprite2D>("Station").Visible=_helperSite.GetNode<Sprite2D>("Spirit").Visible=_helper.Built;
        _helperSite.GetNode<Sprite2D>("Spirit").Texture=_farming.Farm.Part==Daypart.Night?_helperSleep:_helperAwake;
    }
    private void RefreshCore()=>_coreDisplay.Visible=_construct.Claimed;
    private Node2D WorkshopDoor(string name,Vector2 p)
    {
        var door=new Node2D{Name=name,Position=p};Entities.AddChild(door);
        door.AddChild(new Sprite2D{Name="EntryMarker",Texture=RuntimeTextureCache.Load("res://assets/sprites/environment/v76/path_gravel.png"),ZIndex=-1});
        return door;
    }
    private void RefreshResearch(){_researchJournal.Visible=_memory.ReviewedCount>0;_routeChart.Visible=_cartography.Charted;}
    private void RefreshAwakening(){_farmsteadGate.Visible=_farming.Farm.FarmsteadUnlocked;_guildBoard.Visible=_quest.IsFlowRestored;for(int i=0;i<3;i++)_guildBoard.GetNode<Sprite2D>("Banner"+i).Visible=(_awakening.State.Guilds&(1<<i))!=0;_guildBoard.GetNode<Sprite2D>("Sprite").Modulate=_awakening.State.Delivered?new Color("8fefc4"):Colors.White;}
    public bool NearLyra()=>_player!=null&&FindNearest(_player.GlobalPosition)==_lyra;

    private void RefreshLantern()
    {
        bool owned=_session.Bag.Count("aether_lantern")+_session.Chest.Count("aether_lantern")>0;
        _aetherLantern.Visible=owned;_aetherGlow.Enabled=owned;
    }

    public override void _ExitTree()
    {
        if(_awakening!=null){_awakening.Changed-=RefreshAwakening;_farming.Farm.Changed-=RefreshAwakening;_quest.Changed-=RefreshAwakening;}
        if (_farming is not null)
        {
            _farming.Farm.Changed -= RefreshFarm;
            _farming.Farm.Changed -= RefreshGarden;
        }
        if(_mist!=null)_mist.Changed-=RefreshMistResearch;
        if(_fair!=null)_fair.Changed-=RefreshFair;if(_archive!=null)_archive.Changed-=RefreshFair;if(_quest!=null)_quest.Changed-=RefreshFair;if(_farming!=null)_farming.Farm.Changed-=RefreshFair;
        if(_memory!=null)_memory.Changed-=RefreshResearch;
        if(_cartography!=null)_cartography.Changed-=RefreshResearch;
        if(_construct!=null)_construct.Changed-=RefreshCore;
        if(_teaGarden!=null)_teaGarden.Changed-=RefreshTea;
        if(_helper!=null){_helper.Changed-=RefreshHelper;_farming.Farm.ClockChanged-=RefreshHelper;}
        if(_sanctuary!=null){_sanctuary.Changed-=RefreshSanctuary;_farming.Farm.Changed-=RefreshSanctuary;_farming.Farm.ClockChanged-=RefreshCreaturePose;}
        if (_quest is not null) _quest.Changed -= RefreshGarden;
        if(_session!=null){_session.Bag.Changed-=RefreshLantern;_session.Chest.Changed-=RefreshLantern;}
    }

    private Sprite2D _storyMarker,_storyBloom;
    private void RefreshGarden()
    {
        if(_storyMarker==null){_storyMarker=new Sprite2D{Name="FlowTrailMarker",Position=new Vector2(-25,-16),TextureFilter=CanvasItem.TextureFilterEnum.Nearest};_trough.GetParent().AddChild(_storyMarker);}
        if(_storyBloom==null){_storyBloom=new Sprite2D{Name="StoryBloom",Position=new Vector2(26,-12),TextureFilter=CanvasItem.TextureFilterEnum.Nearest};_planter.GetParent().AddChild(_storyBloom);}
        _storyMarker.Texture=RuntimeTextureCache.Load(_quest.IsFlowRestored?"res://assets/sprites/story_v75/flow_marker.png":"res://assets/sprites/story_v75/trail_marker.png");
        _storyBloom.Texture=RuntimeTextureCache.Load(_quest.HasNewGarden(_farming.Farm.Day)?"res://assets/sprites/story_v75/garden_bloom.png":"res://assets/sprites/story_v75/garden_sprout.png");_storyBloom.Visible=_quest.IsFlowRestored;
        _trough.Texture = _quest.IsFlowRestored ? _flowTrough : _dryTrough;
        _planter.Texture = _quest.IsFlowRestored ? _lushPlanter : _dryPlanter;
        _glints.Visible = _quest.IsFlowRestored;
        _newBed.Visible = _quest.HasNewGarden(_farming.Farm.Day);
    }

    private void RefreshFarm()
    {
        foreach (Node node in Entities.GetChildren())
            if (node is FarmPlot plot)
            {
                plot.Visible=_farming.Farm.IsValid(plot.PlotIndex);
                plot.Render(_farming.Farm.GetPlot(plot.PlotIndex));
            }
        _irrigationSite.GetNode<Sprite2D>("Pump").Visible=_irrigationSite.GetNode<Sprite2D>("Channel").Visible=_farming.Farm.IrrigationBuilt;
        _irrigationSite.GetNode<Sprite2D>("Sign").Visible=!_farming.Farm.IrrigationBuilt;
        _islandDock.GetNode<Sprite2D>("Boat").Modulate=_farming.Farm.IslandUnlocked?Colors.White:new Color(.55f,.55f,.55f);
        _houseSprite.Texture=_farming.Farm.Tier!=LandTier.Homestead?_houseUpgraded:_houseStarter;
        _hud.SetCalendar(_farming.Farm);
    }

    private void RefreshSchedule()
    {
        // Only scene entry sets an initial station; live changes are walked.
        if(!_scheduleInitialized){_elara.Position=ElaraSchedule.Anchor(_farming.Farm);_scheduleInitialized=true;}
    }
    private bool _scheduleInitialized;
    private StaticBody2D _alden;

    public override void _PhysicsProcess(double delta)
    {
        if(_player==null||_player.InputLocked||_garrick==null||_lyra==null)return;
        WalkStation(_elara,ElaraSchedule.CommunityAnchor(_farming.Farm,0,ElaraSchedule.Anchor(_farming.Farm)),delta);
        WalkStation(_garrick,ElaraSchedule.CommunityAnchor(_farming.Farm,1,ElaraSchedule.GarrickAnchor(_farming.Farm)),delta);
        WalkStation(_lyra,ElaraSchedule.CommunityAnchor(_farming.Farm,2,ElaraSchedule.LyraAnchor(_farming.Farm)),delta);
        if(_alden!=null)WalkStation(_alden,ElaraSchedule.AldenAnchor(_farming.Farm),delta);
    }
    private readonly System.Collections.Generic.Dictionary<Node2D,(Vector2 Goal,System.Collections.Generic.Queue<Vector2> Path)> _routes=new();
    private readonly System.Collections.Generic.Dictionary<Node2D,double> _retry=new();
    // Used by both live movement and the integration regression on the loaded map.
    internal bool NpcEdgeClear(StaticBody2D body,Vector2 from,Vector2 to)
    {
        var water=GetNode<TileMapLayer>("Environment/Water");
        var ground=GetNode<TileMapLayer>("Environment/Ground");
        int samples=Mathf.Max(1,Mathf.CeilToInt(from.DistanceTo(to)/4f));
        for(int i=1;i<=samples;i++)
        {
            var point=from.Lerp(to,i/(float)samples);
            // Cover the actor's feet as well as its center.
            foreach(var offset in NpcFootSamples)
            {
                var worldPoint=Entities.ToGlobal(point+offset);
                if(water.GetCellSourceId(water.LocalToMap(water.ToLocal(worldPoint)))!=-1||
                    ground.GetCellSourceId(ground.LocalToMap(ground.ToLocal(worldPoint)))==-1)return false;
            }
        }
        uint mask=body.CollisionMask;
        try
        {
            body.CollisionMask=uint.MaxValue;
            var transform=body.GlobalTransform;transform.Origin=Entities.ToGlobal(from);
            return !body.TestMove(transform,Entities.ToGlobal(to)-transform.Origin,null,.08f,true);
        }
        finally{body.CollisionMask=mask;}
    }
    private static readonly Vector2[] NpcFootSamples={Vector2.Zero,new(-5,-7),new(5,-7),new(-5,-1),new(5,-1)};
    internal System.Collections.Generic.Queue<Vector2> PlanNpcRoute(StaticBody2D npc,Vector2 start,Vector2 goal)=>
        VillageRoute.Find(start,goal,(a,b)=>NpcEdgeClear(npc,a,b),CameraBounds,VillageRoute.StationApproachRadius);

    private void WalkStation(Node2D npc,Vector2 target,double delta)
    {
        if(npc is not StaticBody2D body||npc.Position.IsEqualApprox(target))return;
        if(_player.GlobalPosition.DistanceTo(npc.GlobalPosition)<24)return;
        if(!_routes.TryGetValue(npc,out var route)||route.Goal!=target||route.Path.Count==0)
        {
            if(route.Goal==target&&_retry.TryGetValue(npc,out var remaining)&&remaining>0){_retry[npc]=remaining-delta;return;}
            route=(target,PlanNpcRoute(body,npc.Position,target));_routes[npc]=route;_retry[npc]=2;
        }
        if(route.Path.Count==0)return;
        var next=route.Path.Peek();
        if(npc.Position.IsEqualApprox(next)){route.Path.Dequeue();return;}
        var destination=npc.Position.MoveToward(next,Mathf.Clamp((float)delta,0,.25f)*32);
        if(!NpcEdgeClear(body,npc.Position,destination)){route.Path.Clear();return;}
        if(npc is Elara elara)elara.Face(destination-npc.Position);
        npc.Position=destination;
        if(destination.IsEqualApprox(next))route.Path.Dequeue();
    }

    private ItemDefinition SelectedSeed => CropCatalog.BySeed(_hud.SelectedItem?.Id) is not null ? _hud.SelectedItem : _farming.Seed;

    private string PlotPrompt(FarmPlot plot)
    {
        FarmPlotState state = _farming.Farm.GetPlot(plot.PlotIndex);
        if (state.Stage == CropStage.Empty && CropCatalog.BySeed(SelectedSeed.Id) is CropSpec selection && selection.Kind != CropKind.Moonroot)
            return selection.Suitable(_farming.Farm.SeasonIndex) ? L.F("E  Plant {0}", L.T(selection.Name)) : L.T("Wrong season for this seed");
        if (state.Stage != CropStage.Empty && state.Kind != CropKind.Moonroot)
        {
            CropSpec spec = CropCatalog.Get(state.Kind);
            if (state.Stage == CropStage.Mature) return L.F("E  Harvest {0}", L.T(spec.Name));
            if (!spec.Suitable(_farming.Farm.SeasonIndex)) return L.T("Dormant until a suitable season");
            if (!state.Watered) return L.F("E  Water {0}", L.T(spec.Name));
        }
        return state.Stage switch
        {
            CropStage.Empty => _session.Bag.Count(SelectedSeed.Id)>0 ? "E  Plant Moonroot" : "Take or buy Moonroot seeds first",
            CropStage.Mature => "E  Harvest Moonroot",
            _ => state.Watered ? (_farming.Farm.Weather==WeatherKind.Rainy ? "Watered by rain - rest at the cottage" : "Watered - rest at the cottage") : "E  Water Moonroot"
        };
    }

    public override void _Process(double delta)
    {
        if (_player is null || _hud is null) return;
        _cycle.Tick(delta);
        RefreshSchedule();
        Node2D nearest = FindNearest(_player.GlobalPosition);
        if (nearest == _elara) _elara.Face(_player.GlobalPosition - _elara.GlobalPosition);
        _hud.SetPrompt(nearest is ResourcePickup pickup ? L.F("E  Pick up {0}",L.T(pickup.Item.DisplayName))
            : nearest is GatheringSite gathering ? gathering.Prompt()
            : nearest == _farmsteadGate ? "E  Farmstead annex"
            : nearest == _guildBoard ? (_awakening.State.Restored&&!_awakening.State.Delivered?"E  Deliver Lost City archive":"E  Guild projects")
            : nearest == _irrigationSite ? "E  Irrigation and island"
            : nearest == _islandDock ? (_farming.Farm.IslandUnlocked?"E  Sail to Willow Isle":"E  Unlock Willow Isle")
            : nearest == _dispatchBoard ? "E  Expeditions"
            : nearest == _helperSite ? "E  Farm helper"
            : nearest == _teaSite ? "E  Tea garden"
            : nearest == _sanctuarySite ? "E  Living sanctuary"
            : nearest == _mill ? "E  Grind 2 Goldenwheat into flour"
            : nearest != null && nearest == _gardenNook ? "E  Inspect quiet garden"
            : nearest!=null && _civicDoors.TryGetValue(nearest,out var civic) ? L.F("E  Enter {0}",L.T(civic.Label))
            : nearest == _forgeDoor ? "E  Enter forge"
            : nearest == _millDoor ? "E  Enter mill"
            : nearest == _forge ? "E  Use forge"
            : nearest == _lyra ? "E  " + L.T(ElaraSchedule.LyraActivity(_farming.Farm,_quest.IsFlowRestored))+"  |  G"
            : nearest == _mineGate ? "E  Enter Ancient Mine"
            : nearest == _forestGate ? "E  Enter Greenwood"
            : nearest == _elara ? "E  Talk to Elara  |  G  Friendship"
            : nearest == _garrick ? "E  " + L.T(ElaraSchedule.GarrickActivity(_farming.Farm)) + "  |  G"
            : nearest == _workbench ? "E  Open workshop"
            : nearest == _chest ? "E  Open storage chest"
            : nearest == _alden ? "E  "+L.T("Talk to Alden")+"  |  G"
            : nearest == _requestBoard ? "E  Community requests"
            : nearest == _hearth ? "E  Cook meals"
            : nearest == _landBoard ? "E  Manage land"
            : nearest == _fairSite ? (LanternFairModel.IsCelebration(_farming.Farm)?"E  Lantern celebration today":"E  Spirit Lantern Fair")
            : nearest == _homeDoor ? "E  Enter your cottage"
            : nearest == _mistResearch ? L.T(_mist.Delivered?"Mistbloom garden restored":_mist.GroveAwakened?"E  Deliver Mistwood survey":"Survey and awaken the grove")
            : nearest == _cottage ? "E  Rest until tomorrow"
            : nearest is FarmPlot plot ? PlotPrompt(plot) : "",nearest?.GlobalPosition);
    }

    public override void _UnhandledInput(InputEvent input)
    {
        if (_player is null || _hud is null || !_game.IsPlaying || GetTree().Paused || _scenes.IsTransitioning) return;
        if(_guildPanel.IsOpen){if(input.IsActionPressed("ui_cancel"))_guildPanel.Close();GetViewport().SetInputAsHandled();return;}
        if(_fairHud.IsOpen){if(input.IsActionPressed("ui_cancel"))_fairHud.Close();GetViewport().SetInputAsHandled();return;}
        if(_expansionHud.IsOpen){if(input.IsActionPressed("ui_cancel"))_expansionHud.Close();GetViewport().SetInputAsHandled();return;}
        if(_dispatchHud.IsOpen){if(input.IsActionPressed("ui_cancel"))_dispatchHud.Close();GetViewport().SetInputAsHandled();return;}
        if(_teaHud.IsOpen){if(input.IsActionPressed("ui_cancel"))_teaHud.Close();GetViewport().SetInputAsHandled();return;}
        if(_sanctuaryHud.IsOpen){if(input.IsActionPressed("ui_cancel"))_sanctuaryHud.Close();GetViewport().SetInputAsHandled();return;}
        if (_requests.IsOpen)
        {
            if(input.IsActionPressed("ui_cancel"))_requests.Close();
            GetViewport().SetInputAsHandled();return;
        }
        if (_friendshipHud.IsOpen)
        {
            if(input.IsActionPressed(InputActions.Friendship)||(input.IsActionPressed("ui_cancel")))_friendshipHud.Close();
            GetViewport().SetInputAsHandled();return;
        }
        if (_cooking.IsOpen)
        {
            if(input.IsActionPressed("ui_cancel"))_cooking.Close();
            GetViewport().SetInputAsHandled();return;
        }
        if (_landHud.IsOpen)
        {
            if(input.IsActionPressed("ui_cancel"))_landHud.Close();
            GetViewport().SetInputAsHandled();return;
        }
        if (_crafting.IsOpen)
        {
            if (input.IsActionPressed("ui_cancel")) _crafting.Close();
            GetViewport().SetInputAsHandled();
            return;
        }
        if (_elaraHud.IsOpen)
        {
            if (input.IsActionPressed("ui_cancel")) _elaraHud.Back();
            else if (input.IsActionPressed(InputActions.Interact)) _elaraHud.Advance();
            GetViewport().SetInputAsHandled();
            return;
        }
        if (input.IsActionPressed(InputActions.Inventory) ||
            (_hud.IsOpen && input.IsActionPressed("ui_cancel")))
        {
            if (_hud.IsOpen) CloseInventory();
            else OpenInventory(false);
        }
        else if (!_hud.IsOpen && input.IsActionPressed(InputActions.Friendship)) TryOpenFriendship();
        else if (!_hud.IsOpen && input.IsActionPressed(InputActions.Eat)) TryEat();
        else if (!_hud.IsOpen && input.IsActionPressed(InputActions.Interact))
        {
            TryInteract();
        }
        else if (input is InputEventKey key && key.Pressed && !key.Echo &&
            (long)key.PhysicalKeycode >= 49 && (long)key.PhysicalKeycode <= 56)
        {
            _hud.Select((int)key.PhysicalKeycode - 49);
        }
        else return;
        GetViewport().SetInputAsHandled();
    }

    public Node2D FindNearest(Vector2 position)
    {
        Node2D selected = null;
        float best = InteractionRange * InteractionRange;
        foreach (Node child in Entities.GetChildren())
        {
            if (child is not Node2D candidate || candidate.IsQueuedForDeletion()) continue;
            if(candidate is FarmPlot locked && !_farming.Farm.IsValid(locked.PlotIndex))continue;
            if (!_civicDoors.ContainsKey(candidate) && (candidate!=_farmsteadGate||!_farming.Farm.FarmsteadUnlocked)&&(candidate!=_guildBoard||!_quest.IsFlowRestored)&&(candidate != _fairSite || !_quest.IsFlowRestored) && candidate != _homeDoor && candidate != _gardenNook && candidate != _forgeDoor && candidate != _millDoor && (candidate != _mistResearch || !_mist.Opened) && candidate != _chest && candidate != _cottage && candidate != _elara && candidate != _forestGate && candidate != _mineGate && candidate != _forge && candidate != _mill && candidate != _sanctuarySite && candidate != _teaSite && candidate != _irrigationSite && candidate != _islandDock && candidate != _dispatchBoard && candidate != _helperSite && candidate != _lyra && candidate != _garrick && candidate != _workbench && candidate != _landBoard && candidate != _hearth && candidate != _requestBoard && candidate != _alden && candidate is not FarmPlot && candidate is not GatheringSite &&
                (candidate is not ResourcePickup pickup || !pickup.IsAvailable(_session))) continue;
            float distance = position.DistanceSquaredTo(candidate.GlobalPosition);
            if (distance > best || (selected is not null && distance == best)) continue;
            selected = candidate;
            best = distance;
        }
        return selected;
    }

    public bool TryOpenFriendship()
    {
        if(_player is null||_player.InputLocked||_hud.IsOpen||!_game.IsPlaying||GetTree().Paused||_scenes.IsTransitioning)return false;
        Node2D near=FindNearest(_player.GlobalPosition);
        FriendNpc? target=near==_elara?FriendNpc.Elara:near==_garrick?FriendNpc.Garrick:near==_lyra?FriendNpc.Lyra:near==_alden?FriendNpc.Alden:null;
        _player.InputLocked=true;_friendshipHud.Open(target);
        if(target.HasValue)_audio.Emit(WorldCue.Talk,near.GlobalPosition);
        return true;
    }

    public bool TryEat()
    {
        if(_player is null || _player.InputLocked || _hud.IsOpen || !_game.IsPlaying || GetTree().Paused || _scenes.IsTransitioning)return false;
        return _hud.TryEatSelected(_combat);
    }

    public bool TryInteract()
    {
        if (_player is null || _player.InputLocked || _hud.IsOpen || _elaraHud.IsOpen || !_game.IsPlaying || GetTree().Paused || _scenes.IsTransitioning) return false;
        Node2D nearest = FindNearest(_player.GlobalPosition);
        if(nearest==_farmsteadGate)return _scenes.ChangeScene(FrontierWorld.FarmsteadPath)==Error.Ok;
        if(nearest==_guildBoard){if(_awakening.Deliver(_quest)){_hud.Notify("Lost City archive shared! +40 coins");_audio.Emit(WorldCue.Restore,_guildBoard.GlobalPosition);return true;}_player.InputLocked=true;_guildPanel.Open();return true;}
        if(nearest==_fairSite){_player.InputLocked=true;_fairHud.Open();return true;}
        if(nearest!=null&&nearest==_gardenNook){_hud.Notify("Quiet garden: travellers once rested here.");return true;}
        if(nearest!=null&&_civicDoors.TryGetValue(nearest,out var civic))return _scenes.ChangeScene(civic.Path)==Error.Ok;
        if(nearest==_forgeDoor)return _scenes.ChangeScene(VillageWorkshopWorld.ForgePath)==Error.Ok;
        if(nearest==_millDoor)return _scenes.ChangeScene(VillageWorkshopWorld.MillPath)==Error.Ok;
        if(nearest==_homeDoor)return _scenes.ChangeScene(CottageWorld.Path)==Error.Ok;
        if(nearest==_mistResearch)
        {
            bool ok=_mist.Deliver(_quest);
            _hud.Notify(L.T(ok?"Survey delivered! +15 coins · Mistbloom vase unlocked":_mist.Delivered?"Mistbloom garden restored":"Survey and awaken the grove"));
            if(ok)_audio.Emit(WorldCue.Restore,_mistResearch.GlobalPosition);return ok;
        }
        if(nearest==_islandDock&&_farming.Farm.IslandUnlocked)return _scenes.ChangeScene(FarmIslandWorld.Path)==Error.Ok;
        if(nearest==_irrigationSite||nearest==_islandDock){_player.InputLocked=true;_expansionHud.Open();return true;}
        if(nearest==_dispatchBoard||nearest==_helperSite){_player.InputLocked=true;_dispatchHud.Open(nearest==_helperSite);return true;}
        if(nearest==_teaSite){_player.InputLocked=true;_teaHud.Open();return true;}
        if(nearest==_sanctuarySite){_player.InputLocked=true;_sanctuaryHud.Open();return true;}
        if(nearest==_mill)
        {
            var result=_milling.Grind();_hud.Notify(result==CraftResult.Success?"Milled: Wheat flour":result==CraftResult.BackpackFull?"Backpack is full":"Need 2 Goldenwheat");
            if(result==CraftResult.Success)_audio.Emit(WorldCue.Pickup,_mill.GlobalPosition);return result==CraftResult.Success;
        }
        if(nearest==_forge){_player.InputLocked=true;_crafting.Open(2);_audio.Emit(WorldCue.Chest,_forge.GlobalPosition);return true;}
        if(nearest==_lyra){_audio.Emit(WorldCue.Talk,_lyra.GlobalPosition);return _adventure.OpenLyra();}
        if(nearest==_mineGate)return _scenes.ChangeScene(AncientMineWorld.Path)==Error.Ok;
        if(nearest==_requestBoard||nearest==_alden)
        {
            _player.InputLocked=true;_requests.Open();_audio.Emit(WorldCue.Chest,_requestBoard.GlobalPosition);return true;
        }
        if(nearest==_hearth)
        {
            _player.InputLocked=true;_cooking.Open();_audio.Emit(WorldCue.Chest,_hearth.GlobalPosition);return true;
        }
        if(nearest==_landBoard)
        {
            _player.InputLocked=true;_landHud.Open();
            _audio.Emit(WorldCue.Chest,_landBoard.GlobalPosition);
            return true;
        }
        if (nearest == _garrick || nearest == _workbench)
        {
            _player.InputLocked=true;
            _crafting.Open();
            _audio.Emit(WorldCue.Talk,nearest.GlobalPosition);
            return true;
        }
        if (nearest == _forestGate)
            return _scenes.ChangeScene(GreenwoodWorld.Path) == Error.Ok;
        if (nearest == _elara)
        {
            _elara.Face(_player.GlobalPosition - _elara.GlobalPosition);
            _elaraHud.Open();
            _audio.Emit(WorldCue.Talk,_elara.GlobalPosition);
            _profile.Observe(GuideFlags.Elara);
            _player.InputLocked = true;
            return true;
        }
        if(nearest is GatheringSite gathering)return gathering.Interact(_hud,_audio);
        if (nearest is ResourcePickup pickup)
        {
            string name = L.T(pickup.Item.DisplayName);
            int quantity = pickup.Quantity;
            if (!pickup.TryCollect(_session))
            {
                _hud.Notify("Backpack is full");
                return false;
            }
            _hud.Notify("+" + quantity + " " + name);
            _audio.Emit(WorldCue.Pickup,pickup.GlobalPosition);
            return true;
        }
        if (nearest is FarmPlot plot)
        {
            FarmPlotState state = _farming.Farm.GetPlot(plot.PlotIndex);
            bool success;
            string feedback;
            if (state.Stage == CropStage.Empty)
            {
                ItemDefinition seed = SelectedSeed;
                CropSpec spec = CropCatalog.BySeed(seed.Id).Value;
                success = _farming.Farm.TryPlant(plot.PlotIndex, _session.Bag, seed);
                feedback = success ? (_farming.Farm.Weather==WeatherKind.Rainy ? L.F("Planted: {0}; rain waters it.",L.T(spec.Name)) : L.F("Planted: {0}", L.T(spec.Name))) :
                    !spec.Suitable(_farming.Farm.SeasonIndex) ? "Wrong season for this seed" : "Take seeds from the storage chest first";
            }
            else if (state.Stage == CropStage.Mature)
            {
                CropSpec spec = CropCatalog.Get(state.Kind);
                var crop = GD.Load<ItemDefinition>($"res://resources/items/{spec.Id}.tres");
                var seed = GD.Load<ItemDefinition>($"res://resources/items/{spec.SeedId}.tres");
                success = _farming.Farm.TryHarvest(plot.PlotIndex, _session.Bag, crop, seed);
                feedback = success ? L.F("+1 {0}  +{1} seed", L.T(spec.Name),_farming.Farm.HarvestSeedCount) : "Backpack is full";
            }
            else
            {
                if(_session.Bag.Count(CraftingModel.WandId)>0)
                {
                    int count=_farming.Farm.TryWaterWithWand(plot.PlotIndex,_session.Bag);
                    success=count>0;
                    feedback=success?L.F("Watering wand: {0} plots watered",count):"Already watered today";
                }
                else
                {
                    success = _farming.Farm.TryWater(plot.PlotIndex);
                    feedback = success ? L.F("Watered: {0}", L.T(CropCatalog.Get(state.Kind).Name)) : "Already watered today";
                }
            }
            if(success && state.Stage==CropStage.Empty)
            {
                _profile.Observe(GuideFlags.Plant);
                if (_farming.Farm.GetPlot(plot.PlotIndex).Watered) _profile.Observe(GuideFlags.Water);
            }
            else if(success && state.Stage!=CropStage.Mature)_profile.Observe(GuideFlags.Water);
            if(success)_hud.PlayTool(state.Stage==CropStage.Empty?PixelFantasy.Player.ToolPose.Plant:state.Stage==CropStage.Mature?PixelFantasy.Player.ToolPose.Harvest:PixelFantasy.Player.ToolPose.Water,plot.GlobalPosition);
        if(success)_audio.Emit(state.Stage==CropStage.Empty?WorldCue.Plant:state.Stage==CropStage.Mature?WorldCue.Harvest:WorldCue.Water,plot.GlobalPosition);
            _hud.Notify(feedback);
            return success;
        }
        if (nearest == _cottage)
        {
            if (_farming.Farm.Day == int.MaxValue) { _hud.Notify("Calendar limit reached."); return false; }
            _player.GetNode<PlayerAnimation>("AnimatedSprite2D").PlayAction(_player.FacingDirection,CharacterAction.Sleep,.45f);_farming.Farm.AdvanceDay();_combat.Rest();
            _cycle.Tick(0);RefreshSchedule();
            _audio.Emit(WorldCue.Rest,_cottage.GlobalPosition);
            _profile.Observe(GuideFlags.Rest);
            bool saved=GetNode<SaveSession>("/root/SaveSession").TrySaveRecovery("greenhaven",out _);
            _hud.Notify(QuestJournal.MorningMessage(_farming.Farm,_quest,saved));
            return true;
        }
        if (nearest == _chest)
        {
            OpenInventory(true);
            _audio.Emit(WorldCue.Chest,_chest.GlobalPosition);
            _profile.Observe(GuideFlags.Chest);
            return true;
        }
        return false;
    }

    public void OpenInventory(bool chest)
    {
        if (_elaraHud.IsOpen || _hud.IsOpen || _player.InputLocked || !_game.IsPlaying || GetTree().Paused || _scenes.IsTransitioning) return;
        _hud.Open(chest);
        _player.InputLocked = true;
    }

    public void CloseInventory()
    {
        if (!_hud.IsOpen) return;
        _hud.Close();
        _player.InputLocked = _elaraHud.IsOpen || _crafting.IsOpen || _landHud.IsOpen || _cooking.IsOpen || _friendshipHud.IsOpen || _requests.IsOpen;
    }
}
