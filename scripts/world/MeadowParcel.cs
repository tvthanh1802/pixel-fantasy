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
    private Label _status,_requirements;
    private Button _close;
    private TextureRect _preview;
    private Button _buy, _place, _rotate, _remove, _move;
    private OptionButton _slot, _kind, _destination;
    private Sprite2D _bird;
    private readonly Sprite2D[] _pollinators = new Sprite2D[4];
    private Texture2D _wing0, _wing1;
    private PreferenceSession _prefs;
    private double _elapsed;
    public bool IsOpen => _panel?.Visible == true;

    public void Configure(Node2D entities, PlayerController player, AwakeningModel model, InventoryModel bag, NpcModel npc, FarmingModel farm)
    {
        _model = model; _player = player; _bag = bag; _npc = npc; _farm = farm;
        _prefs = GetNode<PreferenceSession>("/root/PreferenceSession");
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
        _panel = new PanelContainer { Position = new Vector2(108,12), Size = new Vector2(424,336), Visible = false };
        layer.AddChild(_panel); PFTheme.Apply(_panel);
        var rows = new VBoxContainer(); _panel.AddChild(rows);
        var heading=new HBoxContainer();rows.AddChild(heading);
        heading.AddChild(new TextureRect{Texture=PFTheme.Icon(PFIcon.Leaf),CustomMinimumSize=new(16,16),ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize});
        heading.AddChild(new Label { Text = L.T("Meadow parcel"),ThemeTypeVariation="PFHeading" });
        var previewCard=new PanelContainer{MouseFilter=Control.MouseFilterEnum.Ignore};
        previewCard.AddThemeStyleboxOverride("panel",ManagementSkin.Frame("meadow_card"));
        rows.AddChild(previewCard);
        _preview=new TextureRect{Texture=_art[1],CustomMinimumSize=new(0,22),ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,StretchMode=TextureRect.StretchModeEnum.KeepAspectCentered};previewCard.AddChild(_preview);
        _status = new Label { AutowrapMode = TextServer.AutowrapMode.WordSmart, CustomMinimumSize = new Vector2(330,42) }; rows.AddChild(_status);
        _requirements=new Label{AutowrapMode=TextServer.AutowrapMode.WordSmart};_requirements.AddThemeFontSizeOverride("font_size",10);rows.AddChild(_requirements);
        _buy = Button(rows,"Buy meadow (45 coins, 3 planks, 2 fittings)", () => { bool ok = _model.BuyMeadow(_farm.FarmsteadUnlocked,_bag,_npc); Refresh(); if(!ok)_status.Text=L.T("Not enough materials or coins."); });
        var select = new HBoxContainer(); rows.AddChild(select);
        _slot = Options(select, new[]{"Pad 1","Pad 2","Pad 3","Pad 4"});
        _kind = Options(select, new[]{"Bench","Flower bed","Herb bed"});
        var actions=new HBoxContainer();rows.AddChild(actions);
        _place = Button(actions,"Place",()=>Action(_model.SetMeadow(_slot.Selected,_kind.Selected+1,Clear(_slot.Selected))));
        _rotate = Button(actions,"Rotate bench",()=>Action(_model.RotateMeadow(_slot.Selected,Clear(_slot.Selected))));
        var move = new HBoxContainer(); rows.AddChild(move);
        _destination = Options(move,new[]{"To 1","To 2","To 3","To 4"});
        _move = Button(move,"Move",()=>Action(_model.MoveMeadow(_slot.Selected,_destination.Selected,Clear(_destination.Selected))));
        var bottom=new HBoxContainer();rows.AddChild(bottom);
        _remove = Button(bottom,"Store",()=>Action(_model.SetMeadow(_slot.Selected,0,true)));
        Button(bottom,"Gather",()=>Action(_model.GatherMeadow(_farm,_bag,
            GD.Load<ItemDefinition>("res://resources/items/sunhoney.tres"),GD.Load<ItemDefinition>("res://resources/items/mistleaf.tres"))));
        _close=Button(bottom,"Close",Close);
        _slot.ItemSelected+=_=>Refresh();_kind.ItemSelected+=_=>Refresh();_destination.ItemSelected+=_=>Refresh();
        _model.Changed += Refresh;
        Refresh();
    }
    private static Button Button(Container parent,string title,System.Action callback)
    {
        var b = new Button { Text = L.T(title),SizeFlagsHorizontal=Control.SizeFlags.ExpandFill,CustomMinimumSize=new(0,24),TextOverrunBehavior=TextServer.OverrunBehavior.TrimEllipsis };b.AddThemeFontSizeOverride("font_size",11); parent.AddChild(b); b.Pressed += callback; return b;
    }
    private static OptionButton Options(Container parent,string[] labels)
    {
        var b = new OptionButton{SizeFlagsHorizontal=Control.SizeFlags.ExpandFill,CustomMinimumSize=new(0,24)};b.AddThemeFontSizeOverride("font_size",11); parent.AddChild(b); foreach(string label in labels)b.AddItem(L.T(label)); return b;
    }
    private bool Clear(int i) => i >= 0 && i < Pads.Length && !_player.GlobalPosition.IsEqualApprox(Pads[i]) &&
        (_player.GlobalPosition - Pads[i]).Length() > 26;
    private void Action(bool ok) { Refresh(); if(!ok)_status.Text=L.T("Blocked, unavailable or destination occupied."); }
    public void Open() { _player.InputLocked = true; PFMotion.Reveal(_panel); Refresh(); _close.GrabFocus(); }
    public void Close() { _panel.Hide(); _player.InputLocked = false; }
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
        int planks=_bag.Count("wooden_plank"),fittings=_bag.Count("stone_fitting");
        _requirements.Visible=!owned;
        _requirements.Text=L.F("Coins {0}/{1} · Planks {2}/3 · Fittings {3}/2",_npc.Coins,AwakeningModel.MeadowPrice,planks,fittings);
        _buy.Disabled=owned||!_farm.FarmsteadUnlocked||_npc.Coins<AwakeningModel.MeadowPrice||planks<3||fittings<2;
        _preview.Texture=_art[_kind.Selected+1];
        int current=_model.MeadowAt(_slot.Selected);
        _place.Disabled=!owned||current!=0||!Clear(_slot.Selected);
        _rotate.Disabled=!owned||current!=1||!Clear(_slot.Selected);
        _move.Disabled=!owned||current==0||_slot.Selected==_destination.Selected||_model.MeadowAt(_destination.Selected)!=0||!Clear(_destination.Selected);
        _remove.Disabled=!owned||current==0;
        for(int i=0;i<4;i++)
            _slot.SetItemText(i,L.F("Pad {0}: {1}",i+1,L.T(new[]{"Empty","Bench","Flowers","Herbs"}[_model.MeadowAt(i)])));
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
    public override void _ExitTree(){if(_model!=null)_model.Changed-=Refresh;}
}
