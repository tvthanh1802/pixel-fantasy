using Godot;
using PixelFantasy.Systems;
using L = PixelFantasy.Systems.LocaleText;

namespace PixelFantasy.UI;

public enum GameplayHudMode { Standard, Minimal, Cinematic }

public partial class InventoryHud : CanvasLayer
{
    private sealed class Slot
    {
        public InventorySlotButton Button;
        public TextureRect Icon;
        public Label Count;
        public ColorRect Rarity;
    }

    private SessionInventory _session;
    private PreferenceSession _prefs;
    private Control _root;
    private Panel _panel;
    private Control _chestArea;
    private Panel _inspectPanel;
    private TextureRect _inspectIcon;
    private Label _inspectName, _inspectType, _inspectDetail, _capacity;
    private Slot _hovered;
    private Button _quickEat,_quickAttack,_quickPulse,_quickDodge,_quickWard;
    private NpcModel _quest;
    private string _pulseLanguage;
    private int _pulseSeconds=-1;
    private bool _pulseUnlocked;
    private int _dodgeSeconds=-1,_wardSeconds=-1;
    private string _defenseLanguage;
    private bool _wardUnlocked;
    private PixelFantasy.Player.PlayerController _player;
    private CombatModel _combat;
    private bool _combatRegion;
    private string _quickState;
    private bool _hubExpanded;
    private Label _prompt;
    private Label _feedback;
    private Label _detail;
    private Label _calendar;
    private Label _hubTitle,_hubObjective,_hubDetail,_coins;
    private Button _interact,_pack,_promptClick;private NpcModel _hubNpc;private FarmingModel _hubFarm;private Vector2? _promptAnchor;
    private string _hubRegion,_hubLanguage;private FirstFlowStage? _hubStage;private int _hubDay=-1,_hubCoins=-1;private string _measuredPrompt;private float _promptWidth;
    private AdventureVitals _vitals;
    private MovementPad _movePad;
    private TextureRect _wateringCan;
    private Panel _promptFrame, _feedbackFrame, _vitalsFrame;
    private Texture2D _normal,_selected,_hover,_pressed;
    private Slot[] _hotbar;
    private Slot[] _bag;
    private Slot[] _chest;
    private const int PageSize=16;
    private OptionButton _categoryFilter;
    private LineEdit _search;
    private Button _transferMode;
    private bool _halfTransfer;
    private string _categoryLanguage;
    private int _bagPage,_chestPage;private Label _bagPageLabel,_chestPageLabel;private Button _bagPrev,_bagNext,_chestPrev,_chestNext;
    private int _selectedIndex;
    private int _nextDragToken,_dragToken,_dragIndex;
    private bool _dragChest;
    private ItemStack? _dragStack;
    public int BagPage=>_bagPage;public int ChestPage=>_chestPage;
    private double _feedbackTime;
    private double _questIdle;
    private bool _hotbarDrag;
    private Panel _questFrame;
    private Label _heldName, _arrival, _skillStatus;
    private TextureRect _chargeFrame;
    private ColorRect _chargeFill;
    private double _hotbarIdle, _arrivalTime=3, _xpTime;
    private Label _xpToast, _itemToast, _questToast;
    private FirstFlowStage _lastQuestStage;
    private double _questToastTime;
    private double _itemTime;
    private readonly System.Collections.Generic.Dictionary<string,(string Name,int Count)> _receiptGains=new();
    private bool _dragWasActive;
    private const float HudWidth=640, HudHeight=360;
    private readonly System.Collections.Generic.Dictionary<string,int> _bagTotals=new();
    private bool _bagBaseline;
    private readonly System.Collections.Generic.List<Control> _pointerPlates=new();
    private MasteryModel _mastery;
    private MasteryProgress _lastMastery;
    private bool _hotbarLocked;
    private readonly System.Collections.Generic.List<Control> _hotbarVisuals=new();
    private GameplayHudMode _previousMode;
    public GameplayHudMode Mode { get; private set; }
    public bool CinematicActive=>Mode==GameplayHudMode.Cinematic&&!IsOpen&&_player?.InputLocked!=true&&!GetTree().Paused;
    public bool HotbarLocked=>_hotbarLocked;
    public int SelectedIndex=>_selectedIndex;

    public bool IsOpen { get; private set; }
    public bool ChestOpen { get; private set; }
    public ItemDefinition SelectedItem => _session.Bag.GetSlot(_selectedIndex)?.Item;

    public void Configure(SessionInventory session)
    {
        _session = session;
        _prefs=GetNode<PreferenceSession>("/root/PreferenceSession");
        Mode=(GameplayHudMode)_prefs.GetMeta("gameplay_hud_mode",0).AsInt32();
        _previousMode=(GameplayHudMode)_prefs.GetMeta("gameplay_hud_previous",0).AsInt32();
        _hotbarLocked=_prefs.GetMeta("gameplay_hotbar_locked",false).AsBool();
        _mastery=GetNode<SaveSession>("/root/SaveSession").Mastery;
        _lastMastery=_mastery.Capture();
        _combat=GetNode<CombatSession>("/root/CombatSession").State;
        _quest=GetNode<NpcSession>("/root/NpcSession").State;
        _lastQuestStage=_quest.Quest;
        _player=GetParent().GetNodeOrNull<PixelFantasy.Player.PlayerController>("Entities/Player");
        _normal = GD.Load<Texture2D>("res://assets/sprites/ui/aether/slot_normal.png");
        _selected = GD.Load<Texture2D>("res://assets/sprites/ui/aether/slot_selected.png");
        _hover=GD.Load<Texture2D>("res://assets/sprites/ui/aether/slot_hover.png");
        _pressed=GD.Load<Texture2D>("res://assets/sprites/ui/aether/slot_pressed.png");
        Layer = 4;
        _root = new Control { Name = "HUD", MouseFilter = Control.MouseFilterEnum.Ignore, TextureFilter = CanvasItem.TextureFilterEnum.Nearest };
        AddChild(_root);
        _root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);

        HubSkin.Plate(_root,"HeaderBackground",new Vector2(8,7),new Vector2(172,27),"wood");
        // Keep the legacy region label for scene setup; the visible title is localized independently.
        MakeLabel(_root,"GREENHAVEN  /  "+GetNode<ProfileSession>("/root/ProfileSession").PlayerName,new Vector2(14,8),new Vector2(420,24),15).Hide();
        _hubNpc=_quest;_hubFarm=GetNode<FarmingSession>("/root/FarmingSession").Farm;
        var icon=new TextureRect{Name="RegionIcon",Position=new Vector2(9,2),Size=new Vector2(31,31),Texture=GD.Load<Texture2D>("res://assets/sprites/environment/homestead/cottage.png"),ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,StretchMode=TextureRect.StretchModeEnum.KeepAspectCentered,MouseFilter=Control.MouseFilterEnum.Ignore};_root.AddChild(icon);
        _hubTitle=MakeLabel(_root,"Greenhaven",new Vector2(39,8),new Vector2(136,25),15);_hubTitle.Name="RegionTitle";HubSkin.Caption(_hubTitle,15);_hubTitle.TextOverrunBehavior=TextServer.OverrunBehavior.TrimEllipsis;
        _questFrame=HubSkin.Plate(_root,"ObjectiveFrame",new Vector2(8,37),new Vector2(198,38),"moss");
        AddHubIcon("QuestGem","quest",new Vector2(15,42));
        _hubObjective=MakeLabel(_root,"",new Vector2(31,38),new Vector2(169,19),12);_hubObjective.Name="HubObjective";HubSkin.Caption(_hubObjective,12);_hubObjective.TextOverrunBehavior=TextServer.OverrunBehavior.TrimEllipsis;
        _hubDetail=MakeLabel(_root,"",new Vector2(15,56),new Vector2(185,16),10);_hubDetail.Name="HubDetail";HubSkin.Caption(_hubDetail,10);_hubDetail.TextOverrunBehavior=TextServer.OverrunBehavior.TrimEllipsis;
        HubSkin.Plate(_root,"TimeFrame",new Vector2(450,7),new Vector2(182,53),"sky");
        _calendar=MakeLabel(_root,"",new Vector2(458,31),new Vector2(112,17),10);_calendar.HorizontalAlignment=HorizontalAlignment.Left;HubSkin.Caption(_calendar,10);_calendar.TextOverrunBehavior=TextServer.OverrunBehavior.TrimEllipsis;
        AddHubIcon("CoinIcon","coin",new Vector2(568,34));
        _coins=MakeLabel(_root,"",new Vector2(580,31),new Vector2(44,17),11);_coins.Name="Coins";_coins.HorizontalAlignment=HorizontalAlignment.Right;HubSkin.Caption(_coins,11);_coins.TextOverrunBehavior=TextServer.OverrunBehavior.TrimEllipsis;
        _vitalsFrame=HubSkin.Plate(_root,"VitalsFrame",new Vector2(8,307),new Vector2(103,45),"wood");
        _vitals=new AdventureVitals{Name="Vitals",Position=new Vector2(13,312),Size=new Vector2(94,32)};
        _root.AddChild(_vitals);
        _vitals.Configure(GetNode<CombatSession>("/root/CombatSession").State,GetNode<PreferenceSession>("/root/PreferenceSession"));
        HubSkin.Plate(_root,"HotbarFrame",new Vector2(152,305),new Vector2(324,49),"moss");
        TextureRect wateringCan = _wateringCan = new()
        {
            Position = new Vector2(112, 316), Size = new Vector2(28, 28),
            Texture = GD.Load<Texture2D>("res://assets/sprites/ui/inventory/watering_can.png"),
            MouseFilter = Control.MouseFilterEnum.Ignore, ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered
        };
        _root.AddChild(wateringCan);
        var interact=_interact=new Button{Name="QuickInteract",Text="E / RMB",Position=new Vector2(493,286),Size=new Vector2(78,24),FocusMode=Control.FocusModeEnum.None,TooltipText=L.T("Interact with nearby object")};
        interact.AddThemeFontSizeOverride("font_size",11);
        _root.AddChild(interact);interact.Pressed+=()=>QuickAction(PixelFantasy.Core.InputActions.Interact);
        var pack=_pack=new Button{Name="QuickBag",Text="I",Position=new Vector2(493,325),Size=new Vector2(32,29),FocusMode=Control.FocusModeEnum.None,TooltipText=L.T("Backpack")};
        pack.AddThemeFontSizeOverride("font_size",11);
        _root.AddChild(pack);
        var compactWood=(StyleBoxTexture)HubSkin.Frame("wood").Duplicate();
        compactWood.SetContentMargin(Side.Left,4);compactWood.SetContentMargin(Side.Right,4);
        compactWood.SetContentMargin(Side.Top,3);compactWood.SetContentMargin(Side.Bottom,3);
        pack.AddThemeStyleboxOverride("normal",compactWood);pack.AddThemeConstantOverride("h_separation",2);pack.Pressed+=()=>QuickAction(PixelFantasy.Core.InputActions.Inventory);
        _quickEat=new Button{Name="QuickEat",Text="F",Position=new Vector2(493,249),Size=new Vector2(139,24),FocusMode=Control.FocusModeEnum.None};
        _quickEat.AddThemeFontSizeOverride("font_size",11);_root.AddChild(_quickEat);_quickEat.Pressed+=()=>QuickAction(PixelFantasy.Core.InputActions.Eat);
        _quickAttack=new Button{Name="QuickAttack",Text=L.T("Attack (LMB)"),Position=new Vector2(493,219),Size=new Vector2(139,24),FocusMode=Control.FocusModeEnum.None,Visible=false};
        _quickAttack.AddThemeFontSizeOverride("font_size",11);_root.AddChild(_quickAttack);_quickAttack.Pressed+=()=>QuickAction(PixelFantasy.Core.InputActions.Attack);
        _promptFrame = new Panel { Name="PromptFrame",Position=new Vector2(152,265),Size=new Vector2(336,25),Visible=false,MouseFilter=Control.MouseFilterEnum.Ignore };
        _root.AddChild(_promptFrame);
        _prompt = MakeLabel(_promptFrame, "", new Vector2(8,0), new Vector2(320,24), 12, true);
        HubSkin.Caption(_prompt,12);
        _prompt.TextOverrunBehavior=TextServer.OverrunBehavior.TrimEllipsis;
        _promptFrame.AddThemeStyleboxOverride("panel",HubSkin.Frame("wood"));
        _promptClick=new Button{Name="ClickInteract",Flat=true,FocusMode=Control.FocusModeEnum.None,MouseDefaultCursorShape=Control.CursorShape.PointingHand};_promptFrame.AddChild(_promptClick);_promptClick.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);_promptClick.Pressed+=()=>QuickAction(PixelFantasy.Core.InputActions.Interact);
        _feedbackFrame = new Panel { Name="FeedbackFrame",Position=new Vector2(152,278),Size=new Vector2(336,24),Visible=false,MouseFilter=Control.MouseFilterEnum.Ignore };
        _root.AddChild(_feedbackFrame);
        _feedback = MakeLabel(_feedbackFrame, "", new Vector2(8,0), new Vector2(320,24), 11, true);
        _feedbackFrame.AddThemeStyleboxOverride("panel",HubSkin.Frame("sky"));HubSkin.Caption(_feedback,11);
        _feedback.TextOverrunBehavior=TextServer.OverrunBehavior.TrimEllipsis;
        _hotbar = new Slot[8];
        for (int i = 0; i < _hotbar.Length; i++)
        {
            int index = i;
            _hotbar[i] = MakeSlot(_root, new Vector2(160 + i * 40, 316), () => Select(index));
            _hotbar[i].Button.Name = "HotbarSlot" + i;
            WireDrag(_hotbar[i],false,()=>index,true);
            var key=MakeLabel(_root, (i + 1).ToString(), new Vector2(160 + i * 40, 306), new Vector2(32, 13), 10,true);
            key.Name="HotbarKey"+i;HubSkin.Caption(key,10);
        }
        _heldName=MakeLabel(_root,"",new Vector2(152,279),new Vector2(324,18),11,true);
        _heldName.Name="HeldItem";_heldName.TextOverrunBehavior=TextServer.OverrunBehavior.TrimEllipsis;
        _arrival=MakeLabel(_root,"",new Vector2(220,70),new Vector2(200,26),16,true);_arrival.Name="RegionArrival";
        _chargeFrame=new TextureRect{Name="CombatChargeFrame",Position=new Vector2(264,291),Size=new Vector2(112,12),Texture=GD.Load<Texture2D>("res://assets/sprites/combat/charge_frame.svg"),MouseFilter=Control.MouseFilterEnum.Ignore,TextureFilter=CanvasItem.TextureFilterEnum.Nearest,Visible=false};
        _root.AddChild(_chargeFrame);
        _chargeFill=new ColorRect{Name="ChargeFill",Position=new Vector2(4,4),Size=new Vector2(0,4),Color=new Color("E8B85D"),MouseFilter=Control.MouseFilterEnum.Ignore};
        _chargeFrame.AddChild(_chargeFill);
        _skillStatus=MakeLabel(_root,"",new Vector2(8,252),new Vector2(103,25),10,true);_skillStatus.Name="SkillStatus";
        _xpToast=MakeLabel(_root,"",new Vector2(220,100),new Vector2(200,24),12,true);_xpToast.Name="XpToast";_xpToast.Hide();
        _itemToast=MakeLabel(_root,"",new Vector2(180,130),new Vector2(280,24),12,true);
        _questToast=MakeLabel(_root,"",new Vector2(180,76),new Vector2(280,24),12,true);
        _questToast.Name="QuestReceipt";HubSkin.Caption(_questToast,12);_questToast.Hide();
        _itemToast.Name="ItemReceipt";_itemToast.TextOverrunBehavior=TextServer.OverrunBehavior.TrimEllipsis;_itemToast.Hide();
        _panel = new Panel { Name = "InventoryPanel", Position = new Vector2(56, 65), Size = new Vector2(528, 222), Visible = false };
        _root.AddChild(_panel);
        _panel.AddThemeStyleboxOverride("panel", HubSkin.Frame());
        _categoryFilter = new OptionButton { Name = "CategoryFilter", Position = new Vector2(179, 95), Size = new Vector2(71, 26) };
        _categoryFilter.AddThemeFontSizeOverride("font_size", 10);
        _panel.AddChild(_categoryFilter);
        _categoryFilter.ItemSelected += _ => { _hovered = null; Refresh(); };
        RefreshCategories();
        MakeLabel(_panel, "Backpack", new Vector2(20, 7), new Vector2(90, 25), 14);
        _bag = MakeGrid(_panel, 20, 35, false);
        _chestArea = new Control { Name = "Chest", Position = new Vector2(260, 0), Size = new Vector2(250, 192) };
        _panel.AddChild(_chestArea);
        MakeLabel(_chestArea, "Storage chest", new Vector2(14, 7), new Vector2(230, 25), 16);
        _chest = MakeGrid(_chestArea, 14, 35, true);
        _bagPageLabel=MakeLabel(_panel,"",new Vector2(179,36),new Vector2(75,22),12,true);
        _bagPrev=SmallButton(_panel,"BagPrev",179,60,34,"<",()=>TurnPage(false,-1));
        _bagNext=SmallButton(_panel,"BagNext",216,60,34,">",()=>TurnPage(false,1));
        SmallButton(_panel,"SortBag",179,8,71,L.T("Sort"),()=>{if(IsOpen)SortInventory(false);});
        _chestPageLabel=MakeLabel(_chestArea,"",new Vector2(175,36),new Vector2(75,22),12,true);
        _chestPrev=SmallButton(_chestArea,"ChestPrev",175,60,34,"<",()=>TurnPage(true,-1));
        _chestNext=SmallButton(_chestArea,"ChestNext",212,60,34,">",()=>TurnPage(true,1));
        SmallButton(_chestArea,"SortChest",175,95,71,L.T("Sort"),()=>{if(IsOpen&&ChestOpen)SortInventory(true);});
        SmallButton(_panel,"ToHotbar",179,130,71,L.T("To hotbar"),()=>{if(IsOpen&&!ChestOpen&&_selectedIndex>=8){int index=0;for(int i=0;i<8;i++)if(_session.Bag.GetSlot(i)==null){index=i;break;}MoveSelectedToHotbar(index);}});
        SmallButton(_panel,"UseItem",267,165,125,L.T("Use item"),()=>{if(IsOpen&&!ChestOpen)TryEatSelected(_combat);});
        _panel.GetNode<Button>("ToHotbar").TooltipText=L.T("Move to first empty hotbar slot, or swap slot 1.");
        _search = new LineEdit { Name="ItemSearch", Position=new Vector2(20,165), Size=new Vector2(230,25) };
        _search.AddThemeFontSizeOverride("font_size", 11);
        _panel.AddChild(_search);
        _search.TextChanged += _ => { _hovered=null; Refresh(); };
        _transferMode=SmallButton(_panel,"TransferMode",275,165,130,"",()=>{_halfTransfer=!_halfTransfer;Refresh();});
        SmallButton(_panel,"StoreMatching",411,165,94,L.T("Store match"),()=>{if(IsOpen&&ChestOpen)Notify(L.F("Stored {0} items",_session.Bag.TransferMatchingTo(_session.Chest,8)));});
        _detail = MakeLabel(_panel, "", new Vector2(20, 195), new Vector2(492, 24), 12);
        _session.Bag.Changed += OnBagChanged;
        _session.Chest.Changed += Refresh;
        _prefs.Changed += Refresh;
        _inspectPanel = new Panel { Name="ItemInspector",Position=new Vector2(267,8),Size=new Vector2(250,151),MouseFilter=Control.MouseFilterEnum.Ignore };
        _panel.AddChild(_inspectPanel);
        _inspectIcon = new TextureRect { Name="Icon",Position=new Vector2(12,13),Size=new Vector2(44,44),ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,StretchMode=TextureRect.StretchModeEnum.KeepAspectCentered,MouseFilter=Control.MouseFilterEnum.Ignore };
        _inspectPanel.AddChild(_inspectIcon);
        _inspectName=MakeLabel(_inspectPanel,"",new Vector2(64,10),new Vector2(174,40),14);
        _inspectName.Name="ItemName";_inspectName.AutowrapMode=TextServer.AutowrapMode.WordSmart;
        _inspectType=MakeLabel(_inspectPanel,"",new Vector2(13,60),new Vector2(222,23),12);_inspectType.Name="ItemType";
        _inspectDetail=MakeLabel(_inspectPanel,"",new Vector2(13,84),new Vector2(222,52),12);_inspectDetail.Name="ItemDetail";_inspectDetail.AddThemeFontSizeOverride("font_size",10);_inspectDetail.AutowrapMode=TextServer.AutowrapMode.WordSmart;
        _capacity=MakeLabel(_panel,"",new Vector2(110,8),new Vector2(65,22),11,true);_capacity.Name="BagCapacity";
        SmallButton(_panel,"CloseBag",179,130,71,L.T("Close"),()=>QuickAction(PixelFantasy.Core.InputActions.Inventory)).Visible=false;
        _movePad=new MovementPad{Name="MovementPad",Position=new Vector2(8,250),Size=new Vector2(100,100)};
        _root.AddChild(_movePad);_movePad.Configure(_player,_prefs);
        foreach(Node node in _root.GetChildren())
            if(node is Control c&&(c.Name.ToString().StartsWith("Hotbar")||c==_heldName))_hotbarVisuals.Add(c);
        _pack.TooltipText=L.T("Backpack")+" (I) · F4 / F6 / F7";
        foreach(string name in new[]{"HeaderBackground","ObjectiveFrame","TimeFrame","VitalsFrame","HotbarFrame","PromptFrame","FeedbackFrame"})
            _pointerPlates.Add(_root.GetNode<Control>(name));
        // Keep the root transparent outside its actual panels; decorative frames cannot trigger world actions.
        foreach(Control plate in _pointerPlates)
            if(plate!=_promptFrame&&plate!=_feedbackFrame)plate.MouseFilter=Control.MouseFilterEnum.Stop;
        CaptureBagReceipt();
        Refresh();UpdateHub();_arrival.Text=_hubTitle.Text;
    }

    private TextureRect AddHubIcon(string name,string icon,Vector2 at)
    {
        var texture=new TextureRect{Name=name,Texture=HubSkin.Icon(icon),Position=at,Size=new Vector2(12,12),ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,MouseFilter=Control.MouseFilterEnum.Ignore};
        _root.AddChild(texture);
        return texture;
    }

    // Expanded tools are separate overlay buttons, never a second gameplay hotbar.
    public void SetHubExpanded(bool expanded)
    {
        _hubExpanded=expanded;
        UpdateQuickActions();
    }

    private void UpdateHub()
    {
        var farm=_hubFarm;
        string region=_hubRegion??(GetParent() is PixelFantasy.World.FrontierWorld fw?fw.RegionId:GetParent() switch{PixelFantasy.World.GreenhavenWorld=>"greenhaven",PixelFantasy.World.GreenwoodWorld=>"greenwood",PixelFantasy.World.AncientMineWorld=>"ancientmine",PixelFantasy.World.FarmIslandWorld=>"farmisland",PixelFantasy.World.GreenhouseWorld=>"greenhouse",PixelFantasy.World.CottageWorld=>"cottage",PixelFantasy.World.MistwoodWorld=>"mistwood",PixelFantasy.World.FrostlandsWorld=>"frostlands",_=>"greenhaven"});
        if(_hubRegion!=region||_hubLanguage!=L.Language||_hubStage!=_quest.Quest||_hubDay!=farm.Day)
        {
            _questIdle=0;_hubRegion=region;_hubLanguage=L.Language;_hubStage=_quest.Quest;_hubDay=farm.Day;
            _hubTitle.Text=L.T(SaveSession.RegionName(region));
            var (a,b)=region=="greenhaven"?_quest.Quest switch{FirstFlowStage.NotStarted=>("Meet Elara","Dry water trough"),FirstFlowStage.InvestigateGreenwood or FirstFlowStage.ChannelDiscovered=>("Ancient channel","Explore Greenwood"),FirstFlowStage.FlowRestored=>("Return to Elara","Claim Moonroot seeds"),FirstFlowStage.RewardClaimed when !_quest.HasNewGarden(farm.Day)=>("Visit tomorrow","Rest at the cottage"),_=>("Greenhaven","First Flow restored")}:region=="greenwood"?(_quest.Quest switch{FirstFlowStage.NotStarted=>("Meet Elara","Return to Greenhaven"),FirstFlowStage.InvestigateGreenwood=>("First Flow","Explore the ancient channel"),FirstFlowStage.ChannelDiscovered=>("Ancient channel","Align the three runes"),_=>("Return to Elara","Water flows again")}):("Explore "+SaveSession.RegionName(region),"Open the journal for objectives");
            _hubObjective.Text=L.T(a);_hubDetail.Text=L.T(b);
            if(region!="greenhaven")_calendar.Hide();else SetCalendar(farm);
        }
        if(GetParent() is PixelFantasy.World.FrontierWorld frontier && frontier.HubReady)
        {
            string current=L.T(frontier.HubObjective);
            if(_hubObjective.Text!=current){_hubObjective.Text=current;_questIdle=0;}
            string detail=L.T(frontier.HubDetail);
            if(_hubDetail.Text!=detail){_hubDetail.Text=detail;_questIdle=0;}
        }
        if(_hubCoins!=_hubNpc.Coins)
        {
            _hubCoins=_hubNpc.Coins;_coins.Text=_hubCoins.ToString();_coins.TooltipText=_coins.Text;
        }
        // Touch joystick occupies the lower-left; in combat the three skill buttons use
        // y=162..244. Keep the vital plate above those buttons, below the objective.
        _vitals.Position=_prefs.Current.TouchControls
            ?(_combatRegion?new Vector2(13,112):new Vector2(13,211))
            :new Vector2(13,312);
        _vitalsFrame.Position=_vitals.Position-new Vector2(5,_combatRegion?30:7);_vitalsFrame.Size=new Vector2(103,_combatRegion?71:45);
        if(!_promptFrame.Visible)return;
        Vector2? worldAnchor=_promptAnchor??_player?.GlobalPosition;
        Vector2 screen=worldAnchor is Vector2 anchor?GetParent<CanvasItem>().GetCanvasTransform()*anchor:new Vector2(320,310);
        if(_measuredPrompt!=_prompt.Text)
        {
            _measuredPrompt=_prompt.Text;
            _promptWidth=Mathf.Clamp(_prompt.GetThemeFont("font").GetStringSize(_prompt.Text,fontSize:12).X+26,100,334);
        }
        float w=_promptWidth;
        // Keep the bubble inside the central safe corridor, never over the joystick or combat actions.
        float maxY=_feedbackFrame.Visible?249:274;
        Vector2 position=PromptPosition(screen,w,_prefs.Current.TouchControls);
        _promptFrame.Position=new Vector2(position.X,Mathf.Min(position.Y,maxY)).Round();
        _promptFrame.Size=new Vector2(w,25);_prompt.Size=new Vector2(w-16,24);
    }

    internal static Vector2 PromptPosition(Vector2 screen,float width,bool touch)
    {
        float left=touch?114:8;
        return new Vector2(Mathf.Clamp(screen.X-width/2,left,490-width),Mathf.Clamp(screen.Y-62,118,274));
    }

    // A logical safe rectangle keeps projected world prompts and notifications inside the HUD.
    internal static Vector2 ClampHud(Vector2 position,Vector2 size,float top=8,float bottom=8)
    {
        return new Vector2(Mathf.Clamp(position.X,8,Mathf.Max(8,HudWidth-size.X-8)),
            Mathf.Clamp(position.Y,top,Mathf.Max(top,HudHeight-size.Y-bottom)));
    }

    // Queue through the same scene input route as the keyboard; no bypass of interaction guards.
    private void QuickAction(string action)
    {
        if(GetTree().Paused||GetViewport().GuiIsDragging()||GetNode<PixelFantasy.Core.SceneManager>("/root/SceneManager").IsTransitioning)return;
        if(action!=PixelFantasy.Core.InputActions.Inventory&&(IsOpen||_player?.InputLocked==true||CinematicActive))return;
        if(action==PixelFantasy.Core.InputActions.Inventory&&!IsOpen&&_player?.InputLocked==true)return;
        var input=new InputEventAction{Action=action,Pressed=true};
        Input.ParseInputEvent(input);
        Input.ParseInputEvent(new InputEventAction{Action=action,Pressed=false});
    }

    public override void _ExitTree()
    {
        if (_session is null) return;
        _session.Bag.Changed -= OnBagChanged;
        _session.Chest.Changed -= Refresh;
        _prefs.Changed -= Refresh;
    }

    public override void _Process(double delta)
    {
        UpdateQuickActions();UpdateHub();
        bool hoverQuest=new Rect2(8,36,204,42).HasPoint(_root.GetLocalMousePosition());
        if(hoverQuest)_questIdle=0;else _questIdle+=delta;
        bool expanded=_questIdle<4;
        bool questVisible=Mode!=GameplayHudMode.Minimal||expanded;
        _questFrame.Visible=_hubObjective.Visible=questVisible;
        _root.GetNode<TextureRect>("QuestGem").Visible=questVisible;
        _hubDetail.Visible=questVisible&&expanded;
        _questFrame.Size=new Vector2(198,expanded?38:22);

        UpdatePresentation(delta);
        if (_feedbackTime <= 0) return;
        _feedbackTime -= delta;
        if (_feedbackTime <= 0) { _feedback.Text = ""; _feedbackFrame.Hide(); }
    }

    private void UpdatePresentation(double delta)
    {
        bool canPlay=!IsOpen&&_player?.InputLocked!=true&&!GetTree().Paused;
        var held=SelectedItem;
        bool isGear=held?.Id is "field_axe" or "field_pickaxe" or "copper_pickaxe" or "watering_can" or "watering_wand" or "aether_lantern";
        _player?.GetNodeOrNull<PixelFantasy.Player.PlayerAnimation>("AnimatedSprite2D")?.SetHeldGear(canPlay&&isGear?held.Icon:null);
        _root.Visible=!CinematicActive;
        bool dragging=GetViewport().GuiIsDragging();
        if(_dragWasActive&&!dragging)_dragToken=0;
        _dragWasActive=dragging;
        _hotbarIdle+=delta;
        Vector2 mouse=_root.GetLocalMousePosition();
        bool hover=new Rect2(152,296,324,64).HasPoint(mouse);
        if(hover||IsOpen||_prefs.Current.TouchControls||dragging)_hotbarIdle=0;
        bool showBar=Mode!=GameplayHudMode.Minimal||_hotbarIdle<4||GetViewport().GuiIsDragging();
        foreach(Control visual in _hotbarVisuals)visual.Visible=showBar;
        // Preserve readability while revealing the player behind the hotbar.
        bool coversPlayer=_player!=null&&new Rect2(144,285,340,75).HasPoint(_root.GetGlobalTransformWithCanvas().AffineInverse()*_player.GetGlobalTransformWithCanvas().Origin);
        float alpha=canPlay&&!hover&&!dragging&&!_prefs.Current.TouchControls&&coversPlayer ? .45f : 1f;
        foreach(Control visual in _hotbarVisuals)visual.Modulate=new Color(1,1,1,alpha);
        _heldName.Visible=canPlay&&showBar&&_hotbarIdle<3&&!_promptFrame.Visible;
        _heldName.Text=(SelectedItem==null?L.T("Empty slot"):L.T(SelectedItem.DisplayName))+(_hotbarLocked?" ["+L.T("Locked")+"]":"");
        if(_quest.Quest!=_lastQuestStage)
        {
            if(_quest.Quest==FirstFlowStage.RewardClaimed)
            {
                _questToast.Text=L.Language=="vi"?"✓ Hoàn thành nhiệm vụ · First Flow":"✓ Quest complete · First Flow";
                _questToastTime=4;
            }
            _lastQuestStage=_quest.Quest;
        }
        _questToastTime=System.Math.Max(0,_questToastTime-delta);
        _questToast.Visible=canPlay&&_questToastTime>0;
        _arrivalTime-=delta;_arrival.Visible=canPlay&&_arrivalTime>0&&!_questToast.Visible;
        var now=_mastery.Capture();
        int gain=(now.Farming+now.Gathering+now.Adventure)-(_lastMastery.Farming+_lastMastery.Gathering+_lastMastery.Adventure);
        if(gain>0)
        {
            bool levelUp=now.Farming/MasteryModel.Step>_lastMastery.Farming/MasteryModel.Step||
                now.Gathering/MasteryModel.Step>_lastMastery.Gathering/MasteryModel.Step||
                now.Adventure/MasteryModel.Step>_lastMastery.Adventure/MasteryModel.Step;
            _xpToast.Text=(levelUp?L.T("Level up!")+" · ":"")+$"+{gain} XP";
            _xpToast.Modulate=levelUp?new Color("fbe3a6"):Colors.White;
            _xpTime=levelUp?4:2.5;
        }
        _lastMastery=now;_xpTime-=delta;_xpToast.Visible=canPlay&&_xpTime>0;
        _itemTime-=delta;
        if(_itemTime<=0)_receiptGains.Clear();
        _itemToast.Visible=canPlay&&_itemTime>0;
        if(_itemToast.Visible&&_player!=null)
        {
            Vector2 pos=_root.GetGlobalTransformWithCanvas().AffineInverse()*_player.GetGlobalTransformWithCanvas().Origin;
            float rise=_prefs.Current.ReducedMotion?0:Mathf.Clamp((float)(3-_itemTime)*8,0,20);
            Vector2 candidate=ClampHud(new Vector2(pos.X-140,pos.Y-78-rise),_itemToast.Size,104,88);
            // Keep the pickup readable when a nearby interaction or XP label occupies the same space.
            var rect=new Rect2(candidate,_itemToast.Size);
            if((_promptFrame.Visible&&rect.Intersects(_promptFrame.GetRect()))||
                (_xpToast.Visible&&rect.Intersects(_xpToast.GetRect()))||
                (_arrival.Visible&&rect.Intersects(_arrival.GetRect()))||
                (_questToast.Visible&&rect.Intersects(_questToast.GetRect())))
                candidate=ClampHud(new Vector2(180,150),_itemToast.Size,104,88);
            _itemToast.Position=candidate;
        }
        string cd(double remaining)=>remaining>0?System.Math.Ceiling(remaining).ToString():"✓";
        _skillStatus.Text=$"Q {(_quest.IsFlowRestored?cd(_combat.PulseCooldown):"–")}  R {(_quest.IsFlowRestored?cd(_combat.WardCooldown):"–")}  ⇧ {cd(_combat.DodgeCooldown)}";
        _skillStatus.Visible=canPlay&&_combatRegion&&!_prefs.Current.TouchControls;
        _chargeFrame.Visible=canPlay&&_combatRegion&&_combat.Charging&&!_promptFrame.Visible;
        if(_chargeFrame.Visible)
        {
            float fraction=(float)System.Math.Clamp(_combat.ChargeTime/CombatModel.ChargeDuration,0,1);
            _chargeFill.Size=new Vector2(Mathf.Round(104*fraction),4);
            _chargeFill.Color=new Color(fraction>=1?"FFF0D2":"E8B85D");
            _heldName.Hide();
        }
        bool showVitals=Mode!=GameplayHudMode.Minimal||_combatRegion||_combat.Health<CombatModel.MaxHealth;
        _vitals.Visible=showVitals;_root.GetNode<Panel>("VitalsFrame").Visible=showVitals;
    }

    public void SetHudMode(GameplayHudMode mode)
    {
        if(!System.Enum.IsDefined(mode))return;
        Mode=mode;_questIdle=0;_prefs.SetMeta("gameplay_hud_mode",(int)mode);
        _hotbarIdle=0;_dragToken=0;UpdatePresentation(0);
    }

    public void SetHotbarLocked(bool value)
    {
        _hotbarLocked=value;_prefs.SetMeta("gameplay_hotbar_locked",value);
        _dragToken=0;_hotbarIdle=0;
        Refresh();
    }

    public bool CycleHotbar(int direction)
    {
        if(direction is not (-1 or 1)||IsOpen||!CanDragInWorld()||CinematicActive)return false;
        int start=_selectedIndex<8?_selectedIndex:(direction>0?7:0);
        Select((start+direction+8)%8);return true;
    }

    public bool IsPointerOverHud(Vector2 viewportPosition)
    {
        if(_root==null||!_root.IsVisibleInTree())return false;
        Vector2 local=_root.GetGlobalTransformWithCanvas().AffineInverse()*viewportPosition;
        foreach(Control plate in _pointerPlates)
            if(plate.IsVisibleInTree()&&plate.GetRect().HasPoint(local))return true;
        return IsOpen&&_panel.GetRect().HasPoint(local);
    }

    public override void _UnhandledInput(InputEvent input)
    {
        if(_root==null)return;
        if(input is InputEventMouseButton pointer&&IsPointerOverHud(pointer.Position))
        {GetViewport().SetInputAsHandled();return;}
        if(IsOpen||!CanDragInWorld()||GetViewport().GuiIsDragging())return;
        if(input is InputEventKey key&&key.Pressed&&!key.Echo)
        {
            if(key.Keycode==Key.F4){if(Mode==GameplayHudMode.Cinematic)SetHudMode(_previousMode);else{_previousMode=Mode;_prefs.SetMeta("gameplay_hud_previous",(int)_previousMode);SetHudMode(GameplayHudMode.Cinematic);}GetViewport().SetInputAsHandled();}
            else if(key.Keycode==Key.F6){SetHudMode(Mode==GameplayHudMode.Minimal?GameplayHudMode.Standard:GameplayHudMode.Minimal);GetViewport().SetInputAsHandled();}
            else if(key.Keycode==Key.F7){SetHotbarLocked(!HotbarLocked);Notify(HotbarLocked?"Hotbar locked":"Hotbar unlocked");GetViewport().SetInputAsHandled();}
        }
        else if(input is InputEventMouseButton wheel&&wheel.Pressed&&(wheel.ButtonIndex==MouseButton.WheelUp||wheel.ButtonIndex==MouseButton.WheelDown))
        {
            if(CycleHotbar(wheel.ButtonIndex==MouseButton.WheelUp?-1:1))GetViewport().SetInputAsHandled();
        }
    }

    public void SetCalendar(FarmingModel farm)
    {
        string date=L.F("Year {0} | {1} {2}",farm.Year,L.T(farm.SeasonName),farm.DayOfSeason);
        if(_calendar.Text!=date){_calendar.Text=date;_calendar.TooltipText=date;}
    }

    public void SetCombatRegion(System.Func<bool> pulse=null,System.Func<bool> dodge=null,System.Func<bool> ward=null)
    {
        _vitals.SetCombatRegion(true);
        _combatRegion=true;
        if(pulse!=null&&_quickPulse==null)
        {
            _quickPulse=new Button{Name="QuickPulse",Position=new Vector2(8,116),Size=new Vector2(139,22),FocusMode=Control.FocusModeEnum.None};
            _quickPulse.AddThemeFontSizeOverride("font_size",11);_root.AddChild(_quickPulse);_quickPulse.Pressed+=()=>pulse();
        }
        if(dodge!=null&&_quickDodge==null)
        {
            _quickDodge=DefenseButton("QuickDodge",140,dodge);
            _quickWard=DefenseButton("QuickWard",164,ward);
        }
        UpdateQuickActions();
    }
    private Button DefenseButton(string name,int y,System.Func<bool> action)
    {
        var b=new Button{Name=name,Position=new Vector2(8,y),Size=new Vector2(139,22),FocusMode=Control.FocusModeEnum.None};
        b.AddThemeFontSizeOverride("font_size",11);_root.AddChild(b);b.Pressed+=()=>action?.Invoke();return b;
    }

    public void SetPrompt(string text,Vector2? anchor=null)
    {
        text??="";_promptAnchor=anchor;
        string next = IsOpen||_hubExpanded||_player?.InputLocked==true||GetTree().Paused ? "" : L.T(text);
        if(next.Length>0&&anchor.HasValue&&(text.StartsWith("E ")||text.StartsWith("E:"))) next="E / RMB  "+next.Substring(1).TrimStart(' ',':');
        _promptClick.Visible=next.Length>0&&(text.StartsWith("E ")||text.StartsWith("E:"));
        if (_prompt.Text != next){_prompt.Text=next;_promptClick.TooltipText=next;}
        _promptFrame.Visible=next.Length>0;
    }

    public bool TryEatSelected(CombatModel combat)
    {
        var result=CookingModel.Eat(_session.Bag,combat,SelectedItem?.Id,out int healed);
        Notify(result switch
        {
            FoodResult.Success=>L.F("Recovered {0} HP",healed),
            FoodResult.FullHealth=>"Health is already full.",
            FoodResult.MissingFood=>"No food remaining.",
            _=>"Select a cooked meal first."
        });
        return result==FoodResult.Success;
    }

    public void PlayTool(PixelFantasy.Player.ToolPose pose,Vector2 target)
    {
        _player?.GetNodeOrNull<PixelFantasy.Player.ToolAction>("ToolAction")?.Play(pose,target);
    }
    public void Notify(string text)
    {
        _feedback.Text = L.T(text);
        _feedbackFrame.Visible = _feedback.Text.Length > 0;
        _feedbackTime = 2.5;
    }

    public void Open(bool chest)
    {
        _dragToken=0;
        IsOpen = true;
        ChestOpen = chest;
        _hovered=null;
        _bagPage=_selectedIndex/PageSize;_chestPage=0;
        _categoryFilter.Select(0);
        _search.Text=""; _halfTransfer=false;
        _root.Show();
        PFMotion.Reveal(_panel);
        _chestArea.Visible = chest;
        SetPrompt("");
        Refresh();
        _bag[_selectedIndex%PageSize].Button.GrabFocus();
    }

    public void Close()
    {
        _dragToken=0;
        IsOpen = false;
        ChestOpen = false;
        _hovered=null;
        PFMotion.Dismiss(_panel);
        Refresh();
    }

    // Explicit equipment shortcut; never displace an occupied hotbar slot.
    private (int Source,int Target) ReadySlots(string id)
    {
        if(string.IsNullOrEmpty(id))return (-1,-1);
        int source=-1,free=-1;
        for(int i=0;i<_session.Bag.Capacity;i++)
        {
            var stack=_session.Bag.GetSlot(i);
            if(i<8&&stack==null&&free<0)free=i;
            if(stack?.Item.Id!=id)continue;
            if(i<8)return (i,i);
            if(source<0)source=i;
        }
        return (source,free);
    }
    public bool CanReadyCarriedItem(string id)
    {
        var (source,target)=ReadySlots(id);return source>=0&&target>=0;
    }
    public bool ReadyCarriedItem(string id)
    {
        var (source,target)=ReadySlots(id);
        if(source<0||target<0||(source!=target&&!_session.Bag.Swap(source,target)))return false;
        Select(target);return true;
    }

    public void Select(int index)
    {
        if (index < 0 || index >= _session.Bag.Capacity) return;
        _selectedIndex = index;
        _hotbarIdle=0;
        Refresh();
    }

    private Slot[] MakeGrid(Control parent, int x, int y, bool chest)
    {
        Slot[] slots = new Slot[PageSize];
        for (int i = 0; i < slots.Length; i++)
        {
            int index = i;
            slots[i] = MakeSlot(parent, new Vector2(x + i % 4 * 38, y + i / 4 * 32),
                () => OnSlotPressed(index+(chest?_chestPage:_bagPage)*PageSize, chest));
            slots[i].Button.FocusMode=Control.FocusModeEnum.All;
            slots[i].Button.TextureFocused=_selected;
            slots[i].Button.Name = (chest ? "ChestSlot" : "BagSlot") + i;
            WireDrag(slots[i],chest,()=>index+(chest?_chestPage:_bagPage)*PageSize);
        }
        return slots;
    }

    private void OnSlotPressed(int index, bool chest)
    {
        if (!IsOpen) return;
        if (!ChestOpen) { Select(index); return; }
        InventoryModel source = chest ? _session.Chest : _session.Bag;
        InventoryModel destination = chest ? _session.Bag : _session.Chest;
        if (source.GetSlot(index) is not ItemStack stack) return;
        int quantity = _halfTransfer ? (stack.Quantity+1)/2 : stack.Quantity;
        Notify(source.TryTransferTo(index, destination, quantity)
            ? L.F(chest?"Taken: {0} x{1}":"Stored: {0} x{1}",L.T(stack.Item.DisplayName),quantity)
            : "Destination is full");
    }

    private Button SmallButton(Control parent,string name,int x,int y,int width,string text,System.Action action)
    {
        var button=new Button{Name=name,Position=new Vector2(x,y),Size=new Vector2(width,26),Text=text,FocusMode=Control.FocusModeEnum.All};
        button.AddThemeFontSizeOverride("font_size",11);parent.AddChild(button);button.Pressed+=action;return button;
    }
    private void SortInventory(bool chest)
    {
        _dragToken=0;_hovered=null;
        var model=chest?_session.Chest:_session.Bag;
        string id=SelectedItem?.Id;
        if(!model.Sort(chest?0:8))return;
        if(!chest&&_selectedIndex>=8){for(int i=8;i<model.Capacity;i++)if(model.GetSlot(i)?.Item.Id==id){_bagPage=i/PageSize;Select(i);return;}_bagPage=0;Select(0);}
        Refresh();
    }
    public bool TurnPage(bool chest,int delta)
    {
        if(!IsOpen||(chest&&!ChestOpen)||delta is not (-1 or 1))return false;
        int current=chest?_chestPage:_bagPage,max=((chest?_session.Chest.Capacity:_session.Bag.Capacity)-1)/PageSize;
        int next=Mathf.Clamp(current+delta,0,max);if(next==current)return false;
        _hovered=null;_dragToken=0;
        if(chest)_chestPage=next;else _bagPage=next;Refresh();return true;
    }
    public bool MoveSelectedToHotbar(int slot)
    {
        if(_hotbarLocked||!IsOpen||ChestOpen||slot<0||slot>=8||_selectedIndex<8||_session.Bag.GetSlot(_selectedIndex)==null)return false;
        if(!_session.Bag.Swap(_selectedIndex,slot))return false;Select(slot);return true;
    }
    private void WireDrag(Slot slot,bool chest,System.Func<int> index,bool hotbar=false)
    {
        slot.Button.BeginDrag=()=>BeginSlotDrag(chest,index(),hotbar);
        slot.Button.CanDrop=token=>CanDropSlot(token,chest,index());
        slot.Button.Drop=token=>DropSlot(token,chest,index());
        slot.Button.DragIcon=()=>slot.Icon.Texture;
    }

    internal int BeginSlotDrag(bool chest,int index,bool hotbar=false)
    {
        _dragToken=0;
        if(!chest&&index<8&&_hotbarLocked)return 0;
        if(CinematicActive||GetTree().Paused)return 0;
        if((!IsOpen&&(!hotbar||chest||index<0||index>=8||!CanDragInWorld()))||(chest&&!ChestOpen))return 0;
        _hotbarDrag=!IsOpen;
        var source=chest?_session.Chest:_session.Bag;
        if(source.GetSlot(index) is not ItemStack stack)return 0;
        _dragChest=chest;_dragIndex=index;_dragStack=stack;
        _nextDragToken=_nextDragToken==int.MaxValue?1:_nextDragToken+1;
        return _dragToken=_nextDragToken;
    }

    private bool CanDragInWorld()=>_player?.InputLocked!=true&&!GetTree().Paused&&!GetNode<PixelFantasy.Core.SceneManager>("/root/SceneManager").IsTransitioning;

    internal bool CanDropSlot(int token,bool chest,int index)
    {
        if(CinematicActive||GetTree().Paused)return false;
        if(token==0||token!=_dragToken||((chest||_dragChest)&&!ChestOpen))return false;
        if(_hotbarLocked&&(!chest&&index<8||!_dragChest&&_dragIndex<8))return false;
        if(_hotbarDrag ? IsOpen||chest||index<0||index>=8||!CanDragInWorld() : !IsOpen)return false;
        var source=_dragChest?_session.Chest:_session.Bag;
        return source.GetSlot(_dragIndex)==_dragStack&&source.CanMoveToSlot(_dragIndex,chest?_session.Chest:_session.Bag,index);
    }

    internal bool DropSlot(int token,bool chest,int index)
    {
        if(!CanDropSlot(token,chest,index))return false;
        _dragToken=0;
        var source=_dragChest?_session.Chest:_session.Bag;
        if(!source.TryMoveToSlot(_dragIndex,chest?_session.Chest:_session.Bag,index))return false;
        if(!chest)Select(index);
        Notify("Stack moved.");
        return true;
    }

    private Slot MakeSlot(Control parent, Vector2 position, System.Action pressed)
    {
        InventorySlotButton button = new()
        {
            Position = position, Size = new Vector2(32, 32), TextureNormal = _normal,
            TextureHover = _hover, TexturePressed = _pressed, IgnoreTextureSize = true,
            StretchMode = TextureButton.StretchModeEnum.Scale, FocusMode = Control.FocusModeEnum.None
        };
        parent.AddChild(button);
        button.Pressed += pressed;
        TextureRect icon = new()
        {
            Position = new Vector2(5, 3), Size = new Vector2(22, 22),
            MouseFilter = Control.MouseFilterEnum.Ignore, ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered
        };
        button.AddChild(icon);
        Label count = MakeLabel(button, "", new Vector2(1, 14), new Vector2(29, 18), 11);
        count.HorizontalAlignment = HorizontalAlignment.Right;
        var mark = new ColorRect { Name="RarityMark",Position=new Vector2(5,5),Size=new Vector2(4,3),MouseFilter=Control.MouseFilterEnum.Ignore,Visible=false };
        button.AddChild(mark);
        var slot = new Slot { Button = button, Icon = icon, Count = count, Rarity=mark };
        button.FocusEntered += () => { _hovered=slot; RefreshInspector(); };
        button.FocusExited += () => { if(_hovered==slot){_hovered=null;RefreshInspector();} };
        button.MouseEntered += () => { _hovered=slot; RefreshInspector(); };
        button.MouseExited += () => { if(_hovered==slot){_hovered=null;RefreshInspector();} };
        return slot;
    }

    private void RefreshCategories()
    {
        if (_categoryLanguage == L.Language) return;
        _categoryLanguage = L.Language;
        int previous = Mathf.Max(0, _categoryFilter.Selected);
        _categoryFilter.Clear();
        _categoryFilter.AddItem(L.T("All items"));
        foreach (ItemCategory category in System.Enum.GetValues<ItemCategory>())
            _categoryFilter.AddItem(L.T(category.ToString()));
        _categoryFilter.Select(previous);
    }

    private bool MatchesCategory(ItemStack? stack)
        {
        string query = _search?.Text.Trim() ?? "";
        if (stack is not ItemStack item) return _categoryFilter.Selected <= 0 && query.Length == 0;
        bool category = _categoryFilter.Selected <= 0 || (int)ItemPresentation.Category(item.Item.Id) == _categoryFilter.Selected - 1;
        var compare = System.Globalization.CultureInfo.CurrentCulture.CompareInfo;
        var options = System.Globalization.CompareOptions.IgnoreCase | System.Globalization.CompareOptions.IgnoreNonSpace;
        return category && (query.Length == 0 || compare.IndexOf(L.T(item.Item.DisplayName),query,options)>=0 ||
            item.Item.Id.Contains(query,System.StringComparison.OrdinalIgnoreCase));
    }

    private void OnBagChanged()
    {
        CaptureBagReceipt();
        Refresh();
    }

    private void CaptureBagReceipt()
    {
        var totals=new System.Collections.Generic.Dictionary<string,int>();
        var names=new System.Collections.Generic.Dictionary<string,string>();
        for(int i=0;i<_session.Bag.Capacity;i++)
            if(_session.Bag.GetSlot(i) is ItemStack stack)
            {
                totals.TryGetValue(stack.Item.Id,out int count);
                totals[stack.Item.Id]=count+stack.Quantity;
                names[stack.Item.Id]=stack.Item.DisplayName;
            }
        if(_bagBaseline&&!IsOpen&&_itemToast!=null)
        {
            if(_itemTime<=0)_receiptGains.Clear();
            bool changed=false;
            foreach(var pair in totals)
            {
                _bagTotals.TryGetValue(pair.Key,out int old);
                if(pair.Value>old)
                {
                    _receiptGains.TryGetValue(pair.Key,out var prior);
                    _receiptGains[pair.Key]=(names[pair.Key],prior.Count+pair.Value-old);
                    changed=true;
                }
            }
            if(changed)
            {
                var gains=new System.Collections.Generic.List<string>();
                foreach(var entry in _receiptGains.Values)gains.Add($"+{entry.Count} {L.T(entry.Name)}");
                _itemToast.Text=string.Join(" · ",gains);_itemTime=3;
            }
        }
        _bagTotals.Clear();
        foreach(var pair in totals)_bagTotals[pair.Key]=pair.Value;
        _bagBaseline=true;
    }

    private void Refresh()
    {
        RefreshCategories();
        _search.PlaceholderText=L.T("Search items");
        _transferMode.Visible=ChestOpen;
        var use=_panel.GetNode<Button>("UseItem");use.Visible=!ChestOpen;use.Text=L.T("Use item");use.Disabled=!IsOpen||!CookingModel.Food(SelectedItem?.Id).HasValue||_combat.Health>=CombatModel.MaxHealth||_combat.NeedsRetreat;
        _panel.GetNode<Button>("StoreMatching").Visible=ChestOpen;
        _panel.GetNode<Button>("StoreMatching").Text=L.T("Store match");
        _transferMode.Text=L.T(_halfTransfer?"Transfer: half stack":"Transfer: full stack");
        for (int i = 0; i < _hotbar.Length; i++) Render(_hotbar[i], _session.Bag.GetSlot(i), i == _selectedIndex);
        for (int i = 0; i < _bag.Length; i++)
        {
            Render(_bag[i], _session.Bag.GetSlot(i+_bagPage*PageSize), i+_bagPage*PageSize == _selectedIndex);
            Render(_chest[i], _session.Chest.GetSlot(i+_chestPage*PageSize), false);
            // Keep real slot indices stable, including drag targets. Nonmatching stacks are dimmed.
            _bag[i].Button.Disabled=i+_bagPage*PageSize>=_session.Bag.Capacity;
            _chest[i].Button.Disabled=i+_chestPage*PageSize>=_session.Chest.Capacity;
            _bag[i].Button.Modulate = MatchesCategory(_session.Bag.GetSlot(i+_bagPage*PageSize)) ? Colors.White : new Color(1,1,1,.30f);
            _chest[i].Button.Modulate = MatchesCategory(_session.Chest.GetSlot(i+_chestPage*PageSize)) ? Colors.White : new Color(1,1,1,.30f);
        }
        _bagPageLabel.Text=$"{_bagPage+1}/{(_session.Bag.Capacity+PageSize-1)/PageSize}";_chestPageLabel.Text=$"{_chestPage+1}/{(_session.Chest.Capacity+PageSize-1)/PageSize}";
        _bagPrev.Disabled=_bagPage==0;_bagNext.Disabled=(_bagPage+1)*PageSize>=_session.Bag.Capacity;_chestPrev.Disabled=_chestPage==0;_chestNext.Disabled=(_chestPage+1)*PageSize>=_session.Chest.Capacity;
        _panel.GetNode<Button>("ToHotbar").Text=L.T("To hotbar");
        _panel.GetNode<Button>("SortBag").Text=L.T("Sort");
        _chestArea.GetNode<Button>("SortChest").Text=L.T("Sort");
        _panel.GetNode<Button>("ToHotbar").Disabled=_hotbarLocked||_selectedIndex<8||SelectedItem==null;
        ItemStack? selection = _session.Bag.GetSlot(_selectedIndex);
        _panel.GetNode<Button>("CloseBag").Position=ChestOpen?new Vector2(179,130):new Vector2(400,165);
        _panel.GetNode<Button>("CloseBag").Visible=true;
        _panel.GetNode<Button>("CloseBag").Text=L.T("Close");
        _panel.GetNode<Button>("ToHotbar").Visible=!ChestOpen&&_selectedIndex>=8&&SelectedItem!=null;
        int occupied=0;for(int i=0;i<_session.Bag.Capacity;i++)if(_session.Bag.GetSlot(i)!=null)occupied++;
        _capacity.Text=$"{occupied}/{_session.Bag.Capacity}";
        RefreshInspector();
        UpdateQuickActions();
        _detail.Text = ChestOpen ? L.T("Click to transfer · Drag to a slot · I / Esc: close.")
            : (selection is ItemStack stack ? L.T(stack.Item.DisplayName) + " x" + stack.Quantity : L.T("Empty slot")) + "   |   "+L.T("Drag to move · I / Esc: close");
    }

    private void Render(Slot slot, ItemStack? stack, bool selected)
    {
        slot.Button.TextureNormal = selected ? _selected : _normal;
        slot.Button.TextureHover = selected ? _selected : _hover;
        slot.Icon.Texture = stack is ItemStack displayed ? ItemPresentation.Icon(displayed.Item) : null;
        slot.Button.TooltipItem=stack;
        slot.Count.Text = stack?.Quantity.ToString() ?? "";
        slot.Button.TooltipText=ItemPresentation.Tooltip(stack);
        slot.Rarity.Visible=stack.HasValue;
        if(stack is ItemStack item)slot.Rarity.Color=ItemPresentation.ColorFor(ItemPresentation.Rarity(item.Item.Id));
    }

    private void UpdateQuickActions()
    {
        if(_quickEat==null)return;
        bool available=!IsOpen&&(_player==null||!_player.InputLocked)&&!GetTree().Paused;
        bool canAct=available&&!_hubExpanded;
        if(_movePad!=null)
        {
            _movePad.SetAvailable(available);
            if(_wateringCan.Visible==_prefs.Current.TouchControls)_wateringCan.Visible=!_prefs.Current.TouchControls;

        }
        var food=CookingModel.Food(SelectedItem?.Id);
        _interact.Visible=canAct&&(_promptFrame.Visible||_prefs.Current.TouchControls);
        _pack.Visible=available||IsOpen;
        if(!canAct)_promptFrame.Hide();
        _quickEat.Visible=canAct&&food.HasValue;
        _quickAttack.Visible=canAct&&_combatRegion&&_prefs.Current.TouchControls;
        _quickEat.Disabled=!food.HasValue||_combat.Health>=CombatModel.MaxHealth||_combat.NeedsRetreat;
        _quickAttack.Disabled=_combat.NeedsRetreat||_combat.AttackCooldown>0||_combat.DodgeRemaining>0;
        if(_quickPulse!=null)
        {
            bool unlocked=_quest.IsFlowRestored;
            _quickPulse.Visible=canAct&&_combatRegion&&_prefs.Current.TouchControls;
            _quickPulse.Disabled=!unlocked||!_combat.CanPulse;
            int seconds=(int)System.Math.Ceiling(_combat.PulseCooldown);
            if(L.Language!=_pulseLanguage||unlocked!=_pulseUnlocked||seconds!=_pulseSeconds)
            {
                _pulseLanguage=L.Language;_pulseUnlocked=unlocked;_pulseSeconds=seconds;_quickPulse.Text=unlocked?(seconds>0?L.F("Pulse (Q) · {0}s",seconds):L.T("Aether Pulse (Q)")):L.T("Pulse locked");
                _quickPulse.TooltipText=L.T(unlocked?"Face a nearby enemy to cast.":"Restore the ancient channel first.");
            }
        }
        if(_quickDodge!=null)
        {
            _quickDodge.Visible=_quickWard.Visible=canAct&&_combatRegion&&_prefs.Current.TouchControls;
            _quickDodge.Disabled=!_combat.CanDodge;_quickWard.Disabled=!_quest.IsFlowRestored||!_combat.CanWard;
            int ds=(int)System.Math.Ceiling(_combat.DodgeCooldown),ws=(int)System.Math.Ceiling(_combat.WardCooldown);
            if(_defenseLanguage!=L.Language||ds!=_dodgeSeconds||ws!=_wardSeconds||_wardUnlocked!=_quest.IsFlowRestored)
            {
                _defenseLanguage=L.Language;_dodgeSeconds=ds;_wardSeconds=ws;_wardUnlocked=_quest.IsFlowRestored;
                SetDefenseText(_quickDodge,L.T("Dodge (Shift)"),_combat.DodgeCooldown);
                SetDefenseText(_quickWard,L.T(_wardUnlocked?"Aether Ward (R)":"Ward locked"),_combat.WardCooldown);
            }
        }
        string state=(food?.Healing.ToString()??"-")+L.Language;
        if(_quickState!=state)
        {
            _quickState=state;
            _quickEat.Text=food.HasValue?L.F("Eat (F) +{0} HP",food.Value.Healing):L.T("Eat (F)");
            _quickEat.TooltipText=food.HasValue?L.T("Use selected food"):L.T("Select a cooked meal first.");
            _quickAttack.Text=L.T("Attack (LMB)");
        }
    }

    private static void SetDefenseText(Button button,string title,double cooldown)
    {
        string next=cooldown>0?L.F("{0} · {1}s",title,(int)System.Math.Ceiling(cooldown)):title;
        if(button.Text!=next)button.Text=next;
    }

    private void RefreshInspector()
    {
        if(_inspectPanel==null)return;
        _inspectPanel.Visible=!ChestOpen;
        ItemStack? stack=_session.Bag.GetSlot(_selectedIndex);
        if(_hovered!=null)
        {
            int index=System.Array.IndexOf(_bag,_hovered);
            int hot=System.Array.IndexOf(_hotbar,_hovered);
            if(index>=0)stack=_session.Bag.GetSlot(index+_bagPage*PageSize);
            else if(hot>=0)stack=_session.Bag.GetSlot(hot);
        }
        _inspectIcon.Texture=stack is ItemStack iconStack?ItemPresentation.Icon(iconStack.Item):null;
        _inspectName.Text=stack is ItemStack item?L.T(item.Item.DisplayName):L.T("Empty slot");
        _inspectName.Modulate=stack is ItemStack named?ItemPresentation.ColorFor(ItemPresentation.Rarity(named.Item.Id)):Colors.White;
        _inspectType.Text=stack is ItemStack typed?ItemPresentation.Summary(typed):"";
        _inspectDetail.Text=stack is ItemStack detail?ItemPresentation.Detail(detail)+"\n"+ItemPresentation.ValueLine(detail):L.T("Select or hover an item.");
    }

    private static Label MakeLabel(Control parent, string text, Vector2 position, Vector2 size, int fontSize, bool centered = false)
    {
        Label label = new()
        {
            Text = L.T(text), Position = position, Size = size,
            MouseFilter = Control.MouseFilterEnum.Ignore,
            HorizontalAlignment = centered ? HorizontalAlignment.Center : HorizontalAlignment.Left
        };
        label.AddThemeFontSizeOverride("font_size", fontSize);
        label.AddThemeColorOverride("font_outline_color", new Color(0.06f, 0.10f, 0.07f));
        label.AddThemeConstantOverride("outline_size", 3);
        parent.AddChild(label);
        return label;
    }
}
