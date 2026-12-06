using Godot;
using PixelFantasy.Systems;
using PixelFantasy.Player;
using PixelFantasy.UI;
using L=PixelFantasy.Systems.LocaleText;

namespace PixelFantasy.World;

// The preview and all build pads are scene-owned. The permanent central corridor is never editable.
public partial class MeadowParcel : Node2D
{
    private const string Art = "res://assets/sprites/environment/meadow/";
    public static readonly Vector2[] Pads = { new(448, 350), new(510, 350), new(572, 350), new(634, 350) };
    public static readonly Vector2 BoardPosition = new(390, 350);
    private readonly Sprite2D[] _sprites = new Sprite2D[4];
    private readonly CollisionShape2D[] _shapes = new CollisionShape2D[4];
    private readonly Texture2D[] _art = new Texture2D[4];
    private AwakeningModel _model;
    private PlayerController _player;
    private InventoryModel _bag;
    private NpcModel _npc;
    private FarmingModel _farm;
    private PanelContainer _panel;
    private Label _status, _requirements, _title;
    private Button _gather, _close;
    private readonly Button[] _padButtons = new Button[4];
    private string _language;
    private Button _buy, _place, _rotate, _remove, _move;
    private OptionButton _slot, _kind, _destination;
    private Sprite2D _bird;
    private readonly Sprite2D[] _pollinators = new Sprite2D[4];
    private Texture2D _wing0, _wing1, _readyBadge, _missingBadge;
    private PreferenceSession _prefs;
    private double _elapsed;
    public bool IsOpen => _panel?.Visible == true;

    public void Configure(Node2D entities, PlayerController player, AwakeningModel model, InventoryModel bag, NpcModel npc, FarmingModel farm)
    {
        _model = model; _player = player; _bag = bag; _npc = npc; _farm = farm;
        _prefs = GetNode<PreferenceSession>("/root/PreferenceSession");
        _readyBadge=GD.Load<Texture2D>("res://assets/sprites/ui/v72/requirement_ready.png");
        _missingBadge=GD.Load<Texture2D>("res://assets/sprites/ui/v72/requirement_missing.png");
        for (int i = 1; i <= 3; i++) _art[i] = GD.Load<Texture2D>(Art + new[]{"", "bench", "flower_bed", "herb_bed"}[i] + ".png");
        for (int i = 0; i < Pads.Length; i++)
        {
            var body = new StaticBody2D { Name = "MeadowPad" + i, Position = Pads[i], CollisionMask = 0 };
            entities.AddChild(body);
            _sprites[i] = new Sprite2D { Position = new Vector2(0,-8) }; body.AddChild(_sprites[i]);
            _shapes[i] = new CollisionShape2D { Shape = new RectangleShape2D { Size = new Vector2(30,14) }, Disabled = true };
            body.AddChild(_shapes[i]);
        }
        _wing0=GD.Load<Texture2D>("res://assets/sprites/environment/living_world/butterfly_0.png");
        _wing1=GD.Load<Texture2D>("res://assets/sprites/environment/living_world/butterfly_1.png");
        for(int i=0;i<4;i++){_pollinators[i]=new Sprite2D{ZIndex=3,Visible=false};AddChild(_pollinators[i]);}
        _bird = new Sprite2D { Texture = GD.Load<Texture2D>(Art+"bird.png"), ZIndex = 3 };
        AddChild(_bird);
        var layer = new CanvasLayer { Layer = 20 }; AddChild(layer);
        _panel = new PanelContainer { Name="MeadowPanel", Position = new Vector2(88,10), Size = new Vector2(464,340), Visible = false, MouseFilter=Control.MouseFilterEnum.Stop };
        layer.AddChild(_panel); PFTheme.Apply(_panel);
        var scroll = new ScrollContainer { HorizontalScrollMode=ScrollContainer.ScrollMode.Disabled, FollowFocus=true };
        _panel.AddChild(scroll);
        var rows = new VBoxContainer { SizeFlagsHorizontal=Control.SizeFlags.ExpandFill }; scroll.AddChild(rows);
        rows.AddThemeConstantOverride("separation",4);
        var heading=new HBoxContainer();rows.AddChild(heading);
        _title= new Label { ThemeTypeVariation="PFHeading",SizeFlagsHorizontal=Control.SizeFlags.ExpandFill }; heading.AddChild(_title);
        _close=Button(heading,"Close",Close);_close.SizeFlagsHorizontal=Control.SizeFlags.ShrinkEnd;
        _status = new Label { AutowrapMode = TextServer.AutowrapMode.WordSmart, CustomMinimumSize = new Vector2(0,34) }; rows.AddChild(_status);
        _requirements = new Label { Name="Requirements", AutowrapMode=TextServer.AutowrapMode.WordSmart };
        _requirements.AddThemeFontSizeOverride("font_size",12); rows.AddChild(_requirements);
        _buy = Button(rows,"Purchase meadow", () => { if(!IsOpen)return; bool ok = _model.BuyMeadow(_farm.FarmsteadUnlocked,_bag,_npc); Refresh(); if(!ok)_status.Text=L.T("Not enough materials or coins."); });
        var previews=new HBoxContainer();
        var card=new PanelContainer();card.AddThemeStyleboxOverride("panel",ManagementSkin.Frame("meadow_card"));rows.AddChild(card);card.AddChild(previews);
        for(int i=0;i<4;i++)
        {
            int pad=i;
            _padButtons[i]=Button(previews,"",()=>{_slot.Select(pad);Refresh();});
            _padButtons[i].CustomMinimumSize=new Vector2(0,46);
            _padButtons[i].ExpandIcon=true;
        }
        var select = new HBoxContainer(); rows.AddChild(select);
        _slot = Options(select, new[]{"Pad 1","Pad 2","Pad 3","Pad 4"});
        _kind = Options(select, new[]{"Bench","Flower bed","Herb bed"});
        var actions=new HBoxContainer();rows.AddChild(actions);
        _place = Button(actions,"Place",()=>{if(IsOpen)Action(_model.SetMeadow(_slot.Selected,_kind.Selected+1,Clear(_slot.Selected)));});
        _rotate = Button(actions,"Rotate bench",()=>{if(IsOpen)Action(_model.RotateMeadow(_slot.Selected,Clear(_slot.Selected)));});
        _remove = Button(actions,"Store",()=>{if(IsOpen)Action(_model.SetMeadow(_slot.Selected,0,true));});
        var move = new HBoxContainer(); rows.AddChild(move);
        _destination = Options(move,new[]{"To 1","To 2","To 3","To 4"});
        _move = Button(move,"Move",()=>{if(IsOpen)Action(_model.MoveMeadow(_slot.Selected,_destination.Selected,Clear(_destination.Selected)));});
        var footer=new HBoxContainer();rows.AddChild(footer);
        _gather=Button(footer,"Gather",()=>{if(IsOpen)Action(_model.GatherMeadow(_farm,_bag,
            GD.Load<ItemDefinition>("res://resources/items/sunhoney.tres"),GD.Load<ItemDefinition>("res://resources/items/mistleaf.tres")));});

        _slot.ItemSelected+=_=>Refresh();_destination.ItemSelected+=_=>Refresh();
        _model.Changed += Refresh;_bag.Changed+=Refresh;_npc.Changed+=Refresh;_farm.Changed+=Refresh;_prefs.Changed+=Refresh;
        Refresh();
    }
    private static Button Button(Container parent,string title,System.Action callback)
    {
        var b = PFComponents.PFButton(L.T(title),pressed:callback);
        b.CustomMinimumSize=new Vector2(0,28);b.SizeFlagsHorizontal=Control.SizeFlags.ExpandFill;
        parent.AddChild(b);return b;
    }
    private static OptionButton Options(Container parent,string[] labels)
    {
        var b = new OptionButton{CustomMinimumSize=new Vector2(0,28),SizeFlagsHorizontal=Control.SizeFlags.ExpandFill};
        parent.AddChild(b); foreach(string label in labels)b.AddItem(L.T(label)); return b;
    }
    private bool Clear(int i) => i >= 0 && i < Pads.Length && !_player.GlobalPosition.IsEqualApprox(Pads[i]) &&
        (_player.GlobalPosition - Pads[i]).Length() > 26;
    private void Action(bool ok) { Refresh(); if(!ok)_status.Text=L.T("Blocked, unavailable or destination occupied."); }
    public void Open() {
        if(IsOpen)return;
        _player.InputLocked = true;
        _slot.Select(Mathf.Clamp(MenuMemory.Read(this,"meadow_pad",0).AsInt32(),0,3));
        _kind.Select(Mathf.Clamp(MenuMemory.Read(this,"meadow_kind",0).AsInt32(),0,2));
        _destination.Select(Mathf.Clamp(MenuMemory.Read(this,"meadow_destination",0).AsInt32(),0,3));
        PFMotion.Reveal(_panel); Refresh(); if(!_buy.Disabled&&_buy.Visible)_buy.GrabFocus();else _close.GrabFocus();
    }
    public void Close() {
        if(!IsOpen)return;
        MenuMemory.Write(this,"meadow_pad",_slot.Selected);
        MenuMemory.Write(this,"meadow_kind",_kind.Selected);
        MenuMemory.Write(this,"meadow_destination",_destination.Selected);
        PFMotion.Dismiss(_panel); _player.InputLocked = false;
    }
    private void Refresh()
    {
        bool owned = _model.State.MeadowOwned;
        int flowers=0, herbs=0;
        for(int i=0;i<4;i++)
        {
            int kind=_model.MeadowAt(i); if(kind==2)flowers++; if(kind==3)herbs++;
            _sprites[i].Texture=_art[kind]; _sprites[i].Rotation=_model.MeadowFacing(i)*Mathf.Pi/2;
            _shapes[i].Rotation=_sprites[i].Rotation;
            _shapes[i].SetDeferred("disabled",kind==0);
        }
        if(_language!=L.Language)
        {
            _language=L.Language;_title.Text=L.T("Meadow parcel");
            _buy.Text=L.T("Purchase meadow");_place.Text=L.T("Place");_rotate.Text=L.T("Rotate bench");
            _remove.Text=L.T("Store");_move.Text=L.T("Move");_gather.Text=L.T("Gather");_close.Text=L.T("Close");
            for(int i=0;i<3;i++)_kind.SetItemText(i,L.T(new[]{"Bench","Flower bed","Herb bed"}[i]));
            for(int i=0;i<4;i++)_destination.SetItemText(i,L.T("To "+(i+1)));
        }
        int planks=_bag.Count("wooden_plank"), fittings=_bag.Count("stone_fitting");
        bool affordable=MaterialRequirements.MeadowAffordable(_farm.FarmsteadUnlocked,_npc.Coins,planks,fittings);
        _requirements.Visible=!owned;
        _requirements.Text=MaterialRequirements.Describe(L.T("Coins"),_npc.Coins,AwakeningModel.MeadowPrice)+"  |  "+
            MaterialRequirements.Describe(L.T("Planks"),planks,3)+"  |  "+MaterialRequirements.Describe(L.T("Fittings"),fittings,2)+"\n"+
            L.T(!_farm.FarmsteadUnlocked?"Requires Farmstead":affordable?"Ready to purchase":"Need materials");
        _buy.Visible=!owned;_buy.Disabled=owned||!affordable;_buy.Icon=affordable?_readyBadge:_missingBadge;
        int selected=_slot.Selected,destination=_destination.Selected,kindAt=_model.MeadowAt(selected);
        _slot.Disabled=_kind.Disabled=_destination.Disabled=!owned;
        _place.Disabled=!owned||kindAt!=0||!Clear(selected);
        _rotate.Disabled=!owned||kindAt!=1||!Clear(selected);
        _move.Disabled=!owned||kindAt==0||selected==destination||_model.MeadowAt(destination)!=0||!Clear(destination);
        _remove.Disabled=!owned||kindAt==0;
        _gather.Disabled=!owned||_farm.Day<=_model.State.MeadowRewardDay||_farm.SeasonIndex==3||_farm.Weather==WeatherKind.Rainy||(flowers<2&&herbs<2);
        for(int i=0;i<4;i++)
        {
            int kind=_model.MeadowAt(i);
            string caption=L.F("Pad {0}: {1}",i+1,L.T(new[]{"Empty","Bench","Flowers","Herbs"}[kind]));
            _slot.SetItemText(i,caption);
            _padButtons[i].Text=(i+1).ToString();
            _padButtons[i].Icon=kind==0?PFTheme.Icon(PFIcon.Home):_art[kind];
            _padButtons[i].TooltipText=caption;
            _padButtons[i].Disabled=!owned;
            _padButtons[i].ThemeTypeVariation=i==selected?AetherButtonSkin.Selected:AetherButtonSkin.Secondary;
        }
        _status.Text=owned?L.F("Wildflowers {0} / Herbs {1}. 2 matching beds: daily harvest in dry, non-winter weather.",flowers,herbs): L.T("Preview: four pads, permanent walkway. Farmstead required.");
        QueueRedraw();
    }
    public override void _Process(double delta)
    {
        if(_model==null)return;
        _elapsed += delta;
        _bird.Visible=_model.State.MeadowOwned && _farm.SeasonIndex!=3 && _farm.Weather!=WeatherKind.Rainy &&
            _farm.Part is Daypart.Morning or Daypart.Afternoon;
        for(int i=0;i<4;i++)
        {
            var insect=_pollinators[i];
            insect.Visible=_model.MeadowAt(i)==2 && HabitatDetails.Pollinators(_farm.SeasonIndex,_farm.Weather,_farm.Part);
            if(!insect.Visible)continue;
            float phase=_prefs.Current.ReducedMotion?0:(float)_elapsed+i;
            insect.Texture=(int)(phase*4)%2==0?_wing0:_wing1;
            insect.Position=Pads[i]+new Vector2(Mathf.Round(Mathf.Sin(phase)*12),-24+Mathf.Round(Mathf.Cos(phase)*3));
        }
        if(_bird.Visible) _bird.Position=new Vector2(540,322)+new Vector2(_prefs.Current.ReducedMotion?0:Mathf.Round(Mathf.Sin((float)_elapsed)*22),0);
    }
    public override void _Draw()
    {
        if(_model==null)return;
        var color=_model.State.MeadowOwned?new Color("849d5b"):new Color("d1b87b");
        DrawRect(new Rect2(414,324,244,52),color,false,1);
        for(int i=0;i<4;i++)DrawRect(new Rect2(Pads[i]-new Vector2(20,18),new Vector2(40,36)),new Color(color.R,color.G,color.B,.3f),false,1);
    }
    public override void _ExitTree(){
        if(_model!=null)_model.Changed-=Refresh;
        if(_bag!=null)_bag.Changed-=Refresh;
        if(_npc!=null)_npc.Changed-=Refresh;
        if(_farm!=null)_farm.Changed-=Refresh;
        if(_prefs!=null)_prefs.Changed-=Refresh;
    }
}
