using Godot;
using PixelFantasy.Core;
using PixelFantasy.Player;
using PixelFantasy.Systems;
using L = PixelFantasy.Systems.LocaleText;
using PixelFantasy.World;

namespace PixelFantasy.UI;

public partial class AdventureHud : CanvasLayer
{
    private PlayerController _player;
    private PixelFantasy.World.World _world;
    private MemoryPanel _memory;
    private CartographyPanel _cartography;
    private GameManager _game;
    private SceneManager _scenes;
    private NpcModel _quest;
    private FarmingModel _farm;
    private Control _buttons, _journal;
    private bool _menuExpanded;private Button _hubMenu;private readonly System.Collections.Generic.List<Button> _menuItems=new();
    private SettingsPanel _settings;
    private PausePanel _pause;
    private bool _pauseFromSettings;
    private Panel _hubMenuFrame;
    private EquipmentPanel _equipment;
    private MasteryPanel _mastery;
    private FieldGuidePanel _guide;
    private ManagementPanel _management;
    private RegionMap _map;private WorldAtlas _atlas;private string _region;
    private OptionButton _journalFilter;
    private string _localStage,_localObjective;
    private Label _objective, _schedule, _forecast, _questStage;
    private PixelMeter _questProgress;
    private Button _track;
    private Panel _waypoint;
    private Label _waypointLabel;
    private double _waypointTime, _menuIdle;
    public string TrackedLandmark=>_map?.TrackedLandmark;
    private Elara _elara;
    private TextureRect _art;
    private Panel _leylinePage;
    private readonly TextureRect[] _leylineIcons=new TextureRect[5];
    private readonly Label[] _leylineDescriptions=new Label[5];
    private bool _forest, _mine, _island,_indoor,_cottage,_mistwood,_frostlands, _ownsPause;
    public bool IsOpen => _ownsPause;

    public void Configure(PixelFantasy.World.World world,PlayerController player,bool forest)
    {
        _world=world;_player=player;_forest=forest&&world is not VillageWorkshopWorld;_mine=world is AncientMineWorld;_island=world is FarmIslandWorld;_indoor=world is GreenhouseWorld;_cottage=world is CottageWorld;_mistwood=world is MistwoodWorld;_frostlands=world is FrostlandsWorld;Layer=12;ProcessMode=ProcessModeEnum.Always;
        _game=GetNode<GameManager>("/root/GameManager");_scenes=GetNode<SceneManager>("/root/SceneManager");
        _quest=GetNode<NpcSession>("/root/NpcSession").State;_farm=GetNode<FarmingSession>("/root/FarmingSession").Farm;
        _region=world is VillageWorkshopWorld?"greenhaven":world is FrontierWorld frontier?frontier.RegionId:_frostlands?"frostlands":_cottage?"cottage":_mistwood?"mistwood":_indoor?"greenhouse":_island?"farmisland":_mine?"ancientmine":_forest?"greenwood":"greenhaven";
        GetNode<SessionInventory>("/root/SessionInventory").Management.Visit(_region);
        _buttons=new Control{Name="Buttons",MouseFilter=Control.MouseFilterEnum.Ignore};AddChild(_buttons);_buttons.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        _hubMenuFrame=HubSkin.Plate(_buttons,"ToolMenuFrame",new Vector2(489,60),new Vector2(147,184),"sky");
        _hubMenuFrame.Hide();
        ButtonAt(_buttons,"Equipment","Gear (K)",493,63,139,()=>OpenEquipment());
        ButtonAt(_buttons,"Mastery","Skills (L)",493,89,139,()=>OpenMastery());
        ButtonAt(_buttons,"FieldGuide","Guide (H)",493,115,139,()=>OpenGuide());
        ButtonAt(_buttons,"Compass","Compass (C)",493,141,139,()=>OpenCartography());
        ButtonAt(_buttons,"Memory","Memory (J)",493,167,139,()=>OpenMemory());
        ButtonAt(_buttons,"Settings","Settings (F1)",493,193,139,()=>OpenSettings());
        ButtonAt(_buttons,"Management","Management",493,219,139,()=>OpenManagement());
        foreach(Node n in _buttons.GetChildren())if(n is Button b){_menuItems.Add(b);b.Hide();}
        ButtonAt(_buttons,"Map","M",531,325,42,()=>OpenJournal());
        ButtonAt(_buttons,"HubMenu","≡",579,325,53,()=>SetHubMenu(!_menuExpanded));
        _hubMenu=_buttons.GetNode<Button>("HubMenu");_hubMenu.TooltipText=L.T("Menu / Gear / Skills / Settings");
        foreach(var name in new[]{"Map","HubMenu"}){var b=_buttons.GetNode<Button>(name);b.Size=new Vector2(b.Size.X,29);b.AddThemeStyleboxOverride("normal",HubSkin.Frame("wood"));}
        _waypoint=new Panel{Name="Waypoint",Position=new Vector2(493,60),Size=new Vector2(139,54),Visible=false,MouseFilter=Control.MouseFilterEnum.Ignore};_buttons.AddChild(_waypoint);_waypoint.AddThemeStyleboxOverride("panel",HubSkin.Frame("sky"));
        _waypointLabel=LabelAt(_waypoint,"",7,6,125,42,11);_waypointLabel.Name="Direction";_waypointLabel.AutowrapMode=TextServer.AutowrapMode.WordSmart;
        _journal=new Control{Name="Journal",MouseFilter=Control.MouseFilterEnum.Stop};AddChild(_journal);_journal.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        var journalFrame=HubSkin.Plate(_journal,"JournalFrame",new Vector2(4,4),new Vector2(632,352),"moss");journalFrame.MouseFilter=Control.MouseFilterEnum.Stop;
        LabelAt(_journal,world is VillageWorkshopWorld indoorRoom?L.T(indoorRoom.RoomName).ToUpperInvariant()+" / JOURNAL":world is FrontierWorld?SaveSession.RegionName(_region).ToUpperInvariant()+" / JOURNAL":_frostlands?"FROSTLANDS / JOURNAL":_cottage?"COTTAGE / JOURNAL":_mistwood?"MISTWOOD / JOURNAL":_indoor?"GREENHOUSE / JOURNAL":_island?"WILLOW ISLE  /  JOURNAL":_mine?"ANCIENT MINE  /  JOURNAL":forest?"GREENWOOD  /  JOURNAL":"GREENHAVEN  /  JOURNAL",20,12,600,29,20);
        _forecast=LabelAt(_journal,"",390,15,230,24,11);
        _forecast.HorizontalAlignment=HorizontalAlignment.Right;
        _map=new RegionMap{Name="RegionMap",Position=new Vector2(20,50),Size=new Vector2(372,207)};_journal.AddChild(_map);_map.Configure(world,player,forest);_map.TooltipText=L.T("Right click: place or clear a custom pin");
        _art=new TextureRect{Name="JournalArt",Position=new Vector2(412,50),Size=new Vector2(208,80),Texture=GD.Load<Texture2D>("res://assets/sprites/ui/journal_art.png"),TextureFilter=CanvasItem.TextureFilterEnum.Nearest,ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,StretchMode=TextureRect.StretchModeEnum.KeepAspectCovered,MouseFilter=Control.MouseFilterEnum.Ignore};_journal.AddChild(_art);
        LabelAt(_journal,world is VillageWorkshopWorld room?L.T("1 Village exit")+"\n2 "+L.T(room.StationName):world is FrontierWorld fw?string.Join("\n",System.Linq.Enumerable.Select(fw.Landmarks,(m,i)=>(i+1)+" "+m.Item2)):_frostlands?"1 Mistwood exit\n2 Moon page\n3 Sun page\n4 River page\n5 Archive core":_cottage?"1 Village exit\n2 Bed\n3 Design desk\n4 Chest\n5 Hearth":_mistwood?"1 Greenwood exit\n2–4 Echo stones\n5–6 Mistleaf\n7 Tea shelter":_indoor?"1 Island exit\n2 Planters\n3 Emitter\n4 Chest":_island?"1 Village exit | 2 Hut\n3 Chest | 4 Farm\n5 Helper | 6 Orchard\n7 Hive | 8 Coop\n9 Barn | 10 Dock\n11 Pond | 12 Duck\n13 Glasshouse | 14 Orders\n15 Mooncap | 16 Crystal\n17 Lighthouse | 18 Shrine\n19 Tideflower":_mine?"1 Village exit\n2 Copper vein\n3 Copper vein\n4 Aether crystal vein\n5 Inscription\n6 Survey beacon":forest?"1 Village exit\n2 Ancient channel":"1 Cottage\n2 Chest\n3 Farm\n4 Elara\n5 Forest gate\n6 Workshop",412,133,208,124,_island?10:12);
        if(world.Entities.GetNodeOrNull<Elara>("Elara") is Elara elara)
        {
            _elara=elara;
            _schedule=LabelAt(_journal,"",412,231,208,27,10);
            _schedule.AutowrapMode=TextServer.AutowrapMode.WordSmart;
        }
        LabelAt(_journal,world is VillageWorkshopWorld||_frostlands||_cottage||_mistwood||_indoor||_island?"Blue: you | Gold: exit":_mine?"Blue: you | Gold: exit | 7 Sentinel":forest?"Blue: you | Gold: goal | 3 Wood, 4 Stone, 5 Inscription, 6 Beacon, 7 Hare, 8 Finch":"7 Wood · 8 Stone · 9 Land · 10 Cook · 11 Board · 12 Mine · 13 Lyra · 14 Forge · 15 Mill · 16 Refuge · 17 Tea · 18 Trips · 19 Helper · 20 Pump · 21 Isle · 22–24 Rooms",20,260,600,22,9);
        _map.LandmarkSelected+=label=>{if(label!=null&&_journalFilter.Selected==0)_objective.Text=L.F("Selected landmark: {0}",L.T(label));UpdateTrackButton();};
        _questStage=LabelAt(_journal,"",20,282,260,23,12);
        _questStage.Name="QuestStage";
        _journalFilter=new OptionButton{Name="QuestFilter",Position=new Vector2(350,278),Size=new Vector2(140,26)};_journalFilter.AddThemeFontSizeOverride("font_size",10);_journal.AddChild(_journalFilter);
        _journalFilter.ItemSelected+=_=>ApplyJournalFilter();
        _questProgress=new PixelMeter{Name="QuestProgress",Position=new Vector2(260,288),Size=new Vector2(82,10),Segments=4,Fill=new Color("83d3ad")};_journal.AddChild(_questProgress);
        _objective=LabelAt(_journal,"",20,306,475,43,13);_objective.Name="QuestObjective";_objective.AutowrapMode=TextServer.AutowrapMode.WordSmart;
        ButtonAt(_journal,"Close","Close (Esc)",516,306,104,Close);
        ButtonAt(_journal,"Atlas","World atlas (T)",516,250,104,()=>{PFMotion.Dismiss(_journal);_atlas.Open(_region,GetNode<SaveSession>("/root/SaveSession").Capture(_region));});
        ButtonAt(_journal,"Track","Track pin",516,278,104,()=>ToggleTracking());
        _track=_journal.GetNode<Button>("Track");UpdateTrackButton();
        // Dedicated page instead of covering the map during normal navigation.
        _leylinePage=HubSkin.Plate(_journal,"LeylinePage",new Vector2(12,46),new Vector2(616,232),"sky");
        _leylinePage.MouseFilter=Control.MouseFilterEnum.Stop;
        var atlas=GD.Load<Texture2D>("res://assets/sprites/ui/leyline_badges.png");
        for(int i=0;i<5;i++)
        {
            int y=8+i*43;
            HubSkin.Plate(_leylinePage,"LeylineRow"+i,new Vector2(8,y),new Vector2(600,42),"moss");
            _leylineIcons[i]=new TextureRect{Name="LeylineBadge"+i,Position=new Vector2(16,y+5),Size=new Vector2(32,32),Texture=new AtlasTexture{Atlas=atlas,Region=new Rect2(i*32,0,32,32)},ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,TextureFilter=CanvasItem.TextureFilterEnum.Nearest,MouseFilter=Control.MouseFilterEnum.Ignore};
            _leylinePage.AddChild(_leylineIcons[i]);
            _leylineDescriptions[i]=LabelAt(_leylinePage,"",58,y+3,530,36,12);
            _leylineDescriptions[i].AutowrapMode=TextServer.AutowrapMode.WordSmart;
        }
        _leylinePage.Hide();
        _journal.Hide();
        _memory=new MemoryPanel{Name="MemoryPanel"};AddChild(_memory);_memory.Configure(GetNode<NpcSession>("/root/NpcSession").Memory);_memory.Closed+=Close;
        _cartography=new CartographyPanel{Name="CartographyPanel"};AddChild(_cartography);_cartography.Configure(GetNode<NpcSession>("/root/NpcSession"),world,player);_cartography.Closed+=Close;
        _equipment=new EquipmentPanel{Name="EquipmentPanel"};AddChild(_equipment);_equipment.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        _equipment.Configure(GetNode<SessionInventory>("/root/SessionInventory"),world.GetNode<InventoryHud>("InventoryHud"),GetNode<ProfileSession>("/root/ProfileSession"),GetNode<CombatSession>("/root/CombatSession").State);_equipment.Closed+=Close;
        _mastery=new MasteryPanel{Name="MasteryPanel"};AddChild(_mastery);_mastery.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);_mastery.Configure(GetNode<SaveSession>("/root/SaveSession").Mastery,_quest);_mastery.Closed+=Close;
        _guide=new FieldGuidePanel{Name="FieldGuidePanel"};AddChild(_guide);_guide.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        _guide.Configure(GetNode<SaveSession>("/root/SaveSession"),_region);_guide.Closed+=Close;
        _atlas=new WorldAtlas{Name="WorldAtlas"};AddChild(_atlas);_atlas.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);_atlas.Configure();_atlas.Closed+=Close;_atlas.Travel+=Travel;
        _management=new ManagementPanel{Name="ManagementPanel"};AddChild(_management);_management.Configure();_management.Closed+=Close;
        _settings=new SettingsPanel{Name="SettingsPanel"};AddChild(_settings);_settings.Closed+=OnSettingsClosed;ConfigurePausePanel();
    }

    private void ConfigurePausePanel()
    {
        _pause=new PausePanel{Name="PausePanel"};
        AddChild(_pause);
        _pause.ResumeRequested+=Close;
        _pause.ToolRequested+=tool=>
        {
            if(!_ownsPause)return;
            Close();
            // Close/reacquire in this same callback, before any gameplay frame.
            // Keep the same existing panels and gameplay ownership rules.
            switch(tool)
            {
                case "Journal": OpenJournal();break;
                case "World atlas": OpenAtlas();break;
                case "Gear (K)": OpenEquipment();break;
                case "Skills (L)": OpenMastery();break;
                case "Guide (H)": OpenGuide();break;
                case "Compass (C)": OpenCartography();break;
                case "Memory (J)": OpenMemory();break;
                case "Management": OpenManagement();break;
            }
        };
        _pause.SettingsRequested+=()=>
        {
            if(!_ownsPause)return;
            _pauseFromSettings=true;
            _pause.Close();
            _settings.Open();
        };
        _pause.LeaveRequested+=()=>
        {
            if(!_ownsPause)return;
            Close();
            _scenes.ChangeScene(SaveSession.MenuPath);
        };
    }

    public bool OpenPause()
    {
        if(!Acquire())return false;
        _pause.Open(_region);
        return true;
    }

    private void OnSettingsClosed()
    {
        if(_ownsPause&&_pauseFromSettings)
        {
            _pauseFromSettings=false;
            _pause.Open(_region);
        }
        else Close();
    }

    private void SetHubMenu(bool open)
    {
        _menuExpanded=open;_menuIdle=0;
        _hubMenuFrame.Visible=open;
        foreach(var b in _menuItems)b.Visible=open;
        _hubMenu.Text=open?"×":"≡";
        if(open)_buttons.RemoveMeta("menu_access_suspended");else { _buttons.SetMeta("menu_access_suspended",true); var focus=GetViewport().GuiGetFocusOwner();if(focus!=null&&_buttons.IsAncestorOf(focus))focus.ReleaseFocus(); }
        _world.GetNodeOrNull<InventoryHud>("InventoryHud")?.SetHubExpanded(open);
        _world.GetNodeOrNull<SaveHud>("SaveHud")?.SetHubExpanded(open);
        _world.GetNodeOrNull<GuideHud>("GuideHud")?.SetHubExpanded(open);
        if(open){_waypoint?.Hide();if(_buttons.IsVisibleInTree()){MenuAccess.FocusFirst(_buttons);_menuItems[0].GrabFocus();}}else UpdateWaypoint();
    }

    private bool Acquire()
    {
        if(_ownsPause || _player.InputLocked || _scenes.IsTransitioning || !_game.IsPlaying)return false;
        if(!_game.PauseGame())return false;
        SetHubMenu(false);_ownsPause=true;_player.InputLocked=true;_buttons.Hide();return true;
    }
    public bool OpenJournal()
    {
        if(!Acquire())return false;
        _map.RefreshOptionalMarkers();
        _questStage.Text=L.F("The First Flow  •  {0}/4",(int)_quest.Quest);
        _questProgress.SetFraction((int)_quest.Quest/4f,true);
        var objective=QuestJournal.Resolve(_forest,_quest.Quest,_quest.HasNewGarden(_farm.Day));
        if(_region is "greenhaven" or "greenwood" or "cottage")
        {
            int scene=FirstFlowIllustration.Scene(_quest.Quest,_forest,_quest.HasNewGarden(_farm.Day),GetNode<ProfileSession>("/root/ProfileSession").Completed);
            _art.Texture=GD.Load<Texture2D>(FirstFlowIllustration.Path(scene));
            _art.StretchMode=TextureRect.StretchModeEnum.KeepAspectCentered;
            _art.TooltipText=L.F("The First Flow · scene {0}/6",scene);
        }
        else if(_mistwood)
        {
            int scene=FirstFlowIllustration.WoodScene(GetNode<NpcSession>("/root/NpcSession").Mistwood.GroveAwakened);
            _art.Texture=GD.Load<Texture2D>(FirstFlowIllustration.Path(scene));
            _art.StretchMode=TextureRect.StretchModeEnum.KeepAspectCentered;
        }
        else _art.Texture=GD.Load<Texture2D>(_quest.IsFlowRestored?"res://assets/sprites/ui/restored_garden_journal.png":"res://assets/sprites/ui/journal_art.png");
        _forecast.Text=_mine?"":L.F("Tomorrow: {0}",_farm.TomorrowWeather is WeatherKind next?L.T(WeatherCalendar.Name(next)):L.T("Calendar limit reached."));
        if(_schedule!=null)_schedule.Text=L.T(ElaraSchedule.SeasonalActivity(_farm,_elara.Position,_quest.IsFlowRestored));
        _objective.Text=L.T(_indoor?"Grow crops in any season inside the greenhouse.":_island?"Tend the farm, fill deliveries and restore the lighthouse.":_mine?"Gather ore and Aether crystals; return to Garrick to craft a lantern.":objective.Description);_map.SetTarget(_indoor?"IslandExit":_mine||_island?"VillageExit":objective.Target);if(_cottage){_questStage.Text=L.T("Home design");_questProgress.SetFraction(0,true);_objective.Text=L.T("Craft and arrange furniture at the design desk.");_map.SetTarget("DesignDesk");}
        if(_elara!=null && _quest.HasNewGarden(_farm.Day) && _quest.Quest==FirstFlowStage.RewardClaimed)
        {
            var npcs=GetNode<NpcSession>("/root/NpcSession");
            if(LanternFairModel.IsCelebration(_farm))
            { _objective.Text=L.T("Celebrate the Lantern Fair at the village pavilion.");_map.SetTarget("LanternFair"); }
            else if(npcs.Requests.Status(0)!=RequestStatus.Completed)
            { _objective.Text=L.T("Deliver garden supplies at the request board to water two plots each morning.");_map.SetTarget("CommunityBoard"); }
            else
            {
                _objective.Text=L.T(LeylineProgress.StoryLead(npcs));
                _map.SetTarget(npcs.Memory.ReviewedCount<MemoryJournal.Count||!npcs.Cartography.Charted?"Lyra":!npcs.Mistwood.Delivered?"ForestGate":!npcs.FrostArchive.Delivered?"ForestGate":"LanternFair");
            }
        }
        if(_forest && !_mistwood && _quest.Quest==FirstFlowStage.ChannelDiscovered)
            _objective.Text=L.F("Align the runes at the channel ({0}/3 correct).",_quest.Puzzle.AlignedCount);
        if(_mistwood){var mist=GetNode<NpcSession>("/root/NpcSession").Mistwood;_questStage.Text=L.F("Echo stones: {0}/3",mist.SurveyCount);_questProgress.SetFraction(mist.SurveyCount/3f,true);_objective.Text=L.T(mist.GroveAwakened?"Return to Greenhaven with your survey.":mist.Complete?"Awaken root, canopy, seed":"Survey the three echo stones.");string target=mist.Complete&&!mist.GroveAwakened?"EchoStone"+WoodLeylinePuzzle.Order[mist.Grove.Step]:"GreenwoodExit";for(int i=0;i<3;i++)if(!mist.Surveyed(i)){target="EchoStone"+i;break;}_map.SetTarget(target);}
        if(_frostlands){var archive=GetNode<NpcSession>("/root/NpcSession").FrostArchive;_questStage.Text=L.F("Archive pages: {0}/3",archive.PageCount);_questProgress.SetFraction(archive.PageCount/3f,true);_objective.Text=L.T(archive.Restored?"Return to the Lantern Fair.":archive.PageCount==3?"Align the runes at the archive core.":"Find and read the three archive pages.");string target=archive.Restored?"MistwoodExit":"ArchiveCore";for(int i=0;i<3;i++)if(!archive.Found(i)){target="ArchivePage"+i;break;}_map.SetTarget(target);}
        if(_world is VillageWorkshopWorld room){_questStage.Text=L.T(room.RoomName);_objective.Text=L.T(room.CivicRoom==0?"Use the station or return to Greenhaven.":"Inspect the room or return to Greenhaven.");_map.SetTarget("Station");_questProgress.SetFraction(0,true);}
        if(_world is FrontierWorld frontier){_questStage.Text=SaveSession.RegionName(_region);_objective.Text=frontier.JournalObjective;_map.SetTarget(frontier.JournalTarget);_questProgress.SetFraction(0,true);}
        _localStage=_questStage.Text;_localObjective=_objective.Text;_journalFilter.Clear();foreach(string filter in new[]{"Current region","Main quest","Active requests","Completed quests","Aether leylines"})_journalFilter.AddItem(L.T(filter));_journalFilter.Select(Mathf.Clamp(MenuMemory.Read(this,"journal_filter",0).AsInt32(),0,4));ApplyJournalFilter();
        _map.QueueRedraw();UpdateTrackButton();PFMotion.Reveal(_journal);MenuAccess.FocusFirst(_journal);_journal.GetNode<Button>("Close").GrabFocus();return true;
    }
    private void ApplyJournalFilter()
    {
        if(_localStage==null)return;
        int filter=_journalFilter.Selected;
        MenuMemory.Write(this,"journal_filter",filter);
        _questProgress.Visible=filter==0;
        _leylinePage.Visible=filter==4;
        _track.Disabled=filter==4;
        if(filter==4)
        {
            var npc=GetNode<NpcSession>("/root/NpcSession");
            _questStage.Text=L.F("Aether · {0}/5",LeylineProgress.RestoredCount(npc));
            _objective.Text=L.T(LeylineProgress.StoryLead(npc));
            for(int i=0;i<5;i++)
            {
                var info=LeylineProgress.Get(npc,(LeylineKind)i);
                _leylineIcons[i].Modulate=info.Restored?Colors.White:new Color(.62f,.62f,.62f);
                _leylineDescriptions[i].Text=L.T("Leyline "+info.Kind)+" · "+L.T(info.Restored?"Restored":"Dormant")+"  /  "+L.T(info.Restored?info.Visual:info.Next)+"\n"+L.T(info.Benefit);
            }
            return;
        }
        UpdateTrackButton();
        if(filter==0){_questStage.Text=_localStage;_objective.Text=_localObjective;return;}
        if(filter==1){_questStage.Text=L.T("Main quest");_objective.Text=L.T(QuestJournal.Resolve(_forest,_quest.Quest,_quest.HasNewGarden(_farm.Day)).Description);return;}
        var requests=GetNode<NpcSession>("/root/NpcSession").Requests;
        _questStage.Text=L.T(filter==2?"Active requests":"Completed quests");
        var entries=new System.Collections.Generic.List<string>();
        if(filter==3&&_quest.Quest==FirstFlowStage.RewardClaimed)entries.Add(L.T("The First Flow"));
        for(int i=0;i<CommunityRequests.Count;i++)
            if(requests.Status(i)==(filter==2?RequestStatus.Accepted:RequestStatus.Completed))entries.Add(L.T(CommunityRequests.Spec(i).Title));
        _objective.Text=entries.Count==0?L.T("No matching quests"):string.Join(" · ",entries);
    }
    private void UpdateTrackButton()
    {
        if(_track==null)return;
        if(_leylinePage?.Visible==true){_track.Disabled=true;return;}
        bool clear=_map.TrackedLandmark!=null&&(_map.SelectedLandmark==null||_map.SelectedLandmark==_map.TrackedLandmark);
        _track.Text=L.T(clear?"Clear pin":"Track pin");
        _track.Disabled=!clear&&_map.SelectedLandmark==null;
    }
    public bool ToggleTracking()
    {
        if(!_ownsPause||!_journal.Visible||_leylinePage.Visible)return false;
        string selected=_map.SelectedLandmark;
        string next=selected==_map.TrackedLandmark||selected==null?null:selected;
        if(selected==null&&_map.TrackedLandmark==null)return false;
        if(!_map.SetTracked(next))return false;
        UpdateTrackButton();return true;
    }
    public void UpdateWaypoint()
    {
        if(_menuExpanded){_waypoint.Hide();return;}
        if(!_map.TryLandmark(_map.TrackedLandmark,out Node2D node,out string label))
        {
            if(_map.TrackedLandmark!=null)_map.SetTracked(null);
            _waypoint.Hide();return;
        }
        Vector2 delta=node.GlobalPosition-_player.GlobalPosition;
        string direction=delta.Length()<=20?L.T("Nearby"):L.T(Mathf.Abs(delta.X)>Mathf.Abs(delta.Y)?delta.X>0?"East":"West":delta.Y>0?"South":"North");
        string distance=L.F("{0} · {1} tiles",direction,Mathf.CeilToInt(delta.Length()/16));
        _waypointLabel.Text=L.T(label)+"\n"+distance;
        _waypoint.Show();
    }
    public bool OpenAtlas(){if(!Acquire())return false;_atlas.Open(_region,GetNode<SaveSession>("/root/SaveSession").Capture(_region));return true;}
    private void Travel(string region){if(!_ownsPause||!_atlas.Visible||!WorldAtlas.CanTravel(_region,region,GetNode<SaveSession>("/root/SaveSession").Capture(_region)))return;Close();_scenes.ChangeScene(SaveSession.RegionPath(region));}
    public bool OpenMemory(){if(!Acquire())return false;_memory.Open(false);return true;}
    public bool OpenLyra()
    {
        if(_world is not GreenhavenWorld village||!village.NearLyra()||!Acquire())return false;
        _memory.Open(true);return true;
    }
    public bool OpenCartography()
    {
        if(!Acquire())return false;
        _cartography.Open(_world is GreenhavenWorld village&&village.NearLyra());return true;
    }
    public bool OpenEquipment(){if(!Acquire())return false;_equipment.Open();return true;}
    public bool OpenMastery(){if(!Acquire())return false;_mastery.Open();return true;}
    public bool OpenGuide(){if(!Acquire())return false;_guide.Open();return true;}
    public bool OpenManagement(){if(!Acquire())return false;_management.Open();return true;}
    public bool OpenSettings(){if(!Acquire())return false;_settings.Open();return true;}
    public void Close()
    {
        if(!_ownsPause)return;
        _ownsPause=false;_pauseFromSettings=false;_pause?.Close();
        PFMotion.FadeOut(_journal);_atlas.Hide();_memory.Dismiss();_cartography.Dismiss();_settings.Hide();PFMotion.Dismiss(_equipment);PFMotion.Dismiss(_mastery);PFMotion.FadeOut(_guide);PFMotion.FadeOut(_management);_player.InputLocked=false;
        _game.ResumeGame();_buttons.Show();UpdateWaypoint();
    }
    public override void _Process(double delta)
    {
        if(_buttons is not null){_buttons.Visible=!(_world.GetNodeOrNull<InventoryHud>("InventoryHud")?.CinematicActive??false)&&!_ownsPause&&!_player.InputLocked&&!_scenes.IsTransitioning&&_game.IsPlaying;_waypointTime+=delta;if(!_buttons.Visible&&_menuExpanded)SetHubMenu(false);if(_menuExpanded){bool hover=new Rect2(340,57,295,155).HasPoint(_buttons.GetLocalMousePosition())||_hubMenu.GetRect().HasPoint(_buttons.GetLocalMousePosition());_menuIdle=hover?0:_menuIdle+delta;if(_menuIdle>=6&&!_menuItems.Contains(GetViewport().GuiGetFocusOwner() as Button))SetHubMenu(false);}if(_buttons.Visible&&_waypointTime>=.2){_waypointTime=0;UpdateWaypoint();}}
    }
    public override void _Input(InputEvent input)
    {
        if (GetViewport().GuiGetFocusOwner() is LineEdit && !input.IsActionPressed("ui_cancel")) return;
        if(input.IsActionPressed("ui_cancel"))
        {
            if(_ownsPause)
            {
                if(_settings.Visible&&_pauseFromSettings)_settings.Cancel();
                else Close();
                GetViewport().SetInputAsHandled();return;
            }
            if(_menuExpanded){SetHubMenu(false);GetViewport().SetInputAsHandled();return;}
            if(OpenPause()){GetViewport().SetInputAsHandled();return;}
        }
        // Pause/settings overlays should never route map/skills shortcuts into the world.
        if(_ownsPause&&(_pause.Visible||_pauseFromSettings))return;
        if(_ownsPause&&input.IsActionPressed(InputActions.Journal)){Close();GetViewport().SetInputAsHandled();return;}
        if(!_ownsPause&&input.IsActionPressed(InputActions.Journal)){if(OpenJournal())GetViewport().SetInputAsHandled();return;}
        if(input is not InputEventKey key || !key.Pressed || key.Echo)return;
        if(_ownsPause && (key.Keycode is Key.Escape or Key.M or Key.F1 or Key.J or Key.C or Key.K or Key.L or Key.H or Key.T)){Close();GetViewport().SetInputAsHandled();}
        else if(!_ownsPause && (key.Keycode==Key.T?OpenAtlas():key.Keycode==Key.M?OpenJournal():key.Keycode==Key.J?OpenMemory():key.Keycode==Key.C?OpenCartography():key.Keycode==Key.K?OpenEquipment():key.Keycode==Key.L?OpenMastery():key.Keycode==Key.H?OpenGuide():key.Keycode==Key.F1&&OpenSettings()))GetViewport().SetInputAsHandled();
    }
    public override void _ExitTree(){if(_ownsPause && GodotObject.IsInstanceValid(_game))_game.ResumeGame();}
    private static void ButtonAt(Control parent,string name,string text,int x,int y,int w,System.Action action)
    {
        var b=new Button{Name=name,Text=L.T(text),Position=new Vector2(x,y),Size=new Vector2(w,21),FocusMode=Control.FocusModeEnum.All};
        b.AddThemeFontSizeOverride("font_size",11);b.Pressed+=action;parent.AddChild(b);
    }
    private static Label LabelAt(Control parent,string text,int x,int y,int w,int h,int font)
    {
        var label=new Label{Text=L.T(text),Position=new Vector2(x,y),Size=new Vector2(w,h),MouseFilter=Control.MouseFilterEnum.Ignore};
        HubSkin.Caption(label,font);parent.AddChild(label);return label;
    }
}
