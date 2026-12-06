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
    public static readonly Vector2[] Pads = { new(448, 350), new(510, 350), new(572, 350), new(634, 350), new(448, 400), new(510, 400), new(572, 400), new(634, 400) };
    public static readonly Vector2 BoardPosition = new(390, 350);
    private readonly Sprite2D[] _sprites = new Sprite2D[AwakeningModel.MeadowCells];
    private readonly CollisionShape2D[] _shapes = new CollisionShape2D[AwakeningModel.MeadowCells];
    private readonly Texture2D[] _art = new Texture2D[4];
    private AwakeningModel _model;
    private PlayerController _player;
    private InventoryModel _bag;
    private NpcModel _npc;
    private FarmingModel _farm;
    private PanelContainer _panel;
    private Label _status, _requirements, _title;
    private Button _gather;
    private readonly System.Collections.Generic.Dictionary<Button,string> _captions = new();
    private Button _buy, _place, _rotate, _remove, _move, _undo;
    private Sprite2D _ghost;
    private readonly Button[] _cells=new Button[AwakeningModel.MeadowCells];
    private readonly Godot.Collections.Array<Rid> _padRids=new();
    private PanelContainer _gridPanel;
    public bool GridPreviewVisible=>_gridPanel?.IsVisibleInTree()==true;
    private OptionButton _mode;
    private Label _previewStatus;
    private bool _dirty;
    private OptionButton _slot, _kind, _destination;
    private Sprite2D _bird;
    private readonly Sprite2D[] _pollinators = new Sprite2D[AwakeningModel.MeadowCells];
    private Texture2D _wing0, _wing1;
    private PreferenceSession _prefs;
    private double _elapsed;
    private int _artSeason = -1;
    private const string PolishArt = "res://assets/sprites/environment/v76/polish/";
    public bool IsOpen => _panel?.Visible == true;

    public void Configure(Node2D entities, PlayerController player, AwakeningModel model, InventoryModel bag, NpcModel npc, FarmingModel farm)
    {
        _model = model; _player = player; _bag = bag; _npc = npc; _farm = farm;
        _prefs = GetNode<PreferenceSession>("/root/PreferenceSession");
        _art[1] = RuntimeTextureCache.Load(PolishArt+"bench.png");
        LoadSeasonArt();
        for (int i = 0; i < Pads.Length; i++)
        {
            var body = new StaticBody2D { Name = "MeadowPad" + i, Position = Pads[i], CollisionMask = 0 };
            entities.AddChild(body);
            _padRids.Add(body.GetRid());
            _sprites[i] = new Sprite2D { Name="Sprite2D", Position = new Vector2(0,-8) }; body.AddChild(_sprites[i]);
            _shapes[i] = new CollisionShape2D { Name="Collider", Shape = new RectangleShape2D { Size = new Vector2(30,14) }, Disabled = true };
            body.AddChild(_shapes[i]);
        }
        _wing0=RuntimeTextureCache.Load("res://assets/sprites/environment/living_world/butterfly_0.png");
        _wing1=RuntimeTextureCache.Load("res://assets/sprites/environment/living_world/butterfly_1.png");
        for(int i=0;i<Pads.Length;i++){_pollinators[i]=new Sprite2D{ZIndex=3,Visible=false};AddChild(_pollinators[i]);}
        _bird = new Sprite2D { Texture = RuntimeTextureCache.Load(Art+"bird.png"), ZIndex = 3 };
        AddChild(_bird);
        var layer = new CanvasLayer { Layer = 20 }; AddChild(layer);
        _panel = new PanelContainer { Name="MeadowPanel", Position = new Vector2(8,10), Size = new Vector2(330,340), Visible = false, MouseFilter=Control.MouseFilterEnum.Stop };
        layer.AddChild(_panel); PFTheme.Apply(_panel);
        var scroll = new ScrollContainer { HorizontalScrollMode=ScrollContainer.ScrollMode.Disabled, FollowFocus=true }; _panel.AddChild(scroll);
        var rows = new VBoxContainer { SizeFlagsHorizontal=Control.SizeFlags.ExpandFill }; scroll.AddChild(rows);
        _title = new Label { ThemeTypeVariation="PFHeading" }; rows.AddChild(_title);
        _status = new Label { AutowrapMode = TextServer.AutowrapMode.WordSmart, CustomMinimumSize = new Vector2(0,38) }; rows.AddChild(_status);
        _requirements = new Label { Name="Requirements", AutowrapMode=TextServer.AutowrapMode.WordSmart }; rows.AddChild(_requirements);
        _buy = Button(rows,"Purchase meadow", () => { bool ok = _model.BuyMeadow(_farm.FarmsteadUnlocked,_bag,_npc); Action(ok); if(!ok)_status.Text=L.T("Not enough materials or coins."); });
        var select = new VBoxContainer(); rows.AddChild(select);
        _slot = Options(select, System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Select(System.Linq.Enumerable.Range(1,Pads.Length),i=>"Pad "+i)));
        _kind = Options(select, new[]{"Bench","Flower bed","Herb bed"});
        _place = Button(rows,"Place",()=>Action(_model.SetMeadow(_slot.Selected,_kind.Selected+1,PlacementClear(_slot.Selected))));
        _rotate = Button(rows,"Rotate bench",()=>Action(_model.RotateMeadow(_slot.Selected,PlacementClear(_slot.Selected))));
        var move = new VBoxContainer(); rows.AddChild(move);
        _destination = Options(move,System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Select(System.Linq.Enumerable.Range(1,Pads.Length),i=>"To "+i)));
        _move = Button(move,"Move",()=>Action(_model.MoveMeadow(_slot.Selected,_destination.Selected,PlacementClear(_destination.Selected))));
        _remove = Button(rows,"Store",()=>Action(_model.SetMeadow(_slot.Selected,0,true)));
        _gather=Button(rows,"Gather",()=>Action(_model.GatherMeadow(_farm,_bag,
            GD.Load<ItemDefinition>("res://resources/items/sunhoney.tres"),GD.Load<ItemDefinition>("res://resources/items/mistleaf.tres"))));
        _undo=Button(rows,"Undo",()=>Action(_model.UndoMeadow(PlacementClear)));
        Button(rows,"Save & close",()=>{
            if(GetNode<SaveSession>("/root/SaveSession").TrySave("farmstead",out string message)){_dirty=false;Close();}
            else _status.Text=message;
        });
        Button(rows,"Close",Close);
        _gridPanel=new PanelContainer{Name="PlacementGrid"};rows.AddChild(_gridPanel);rows.MoveChild(_gridPanel,3);PFTheme.Apply(_gridPanel);
        var previewRows=new VBoxContainer();_gridPanel.AddChild(previewRows);
        _mode=Options(previewRows,new[]{"Place","Move","Rotate bench"});
        var grid=new GridContainer{Columns=4};previewRows.AddChild(grid);
        for(int i=0;i<Pads.Length;i++)
        {
            int index=i;var cell=new Button{CustomMinimumSize=new Vector2(57,38),ExpandIcon=true};grid.AddChild(cell);_cells[i]=cell;
            cell.Pressed+=()=>{if(_mode.Selected==1)_destination.Select(index);else _slot.Select(index);Preview();};
        }
        _previewStatus=new Label{AutowrapMode=TextServer.AutowrapMode.WordSmart,CustomMinimumSize=new Vector2(240,28)};previewRows.AddChild(_previewStatus);
        _mode.ItemSelected+=_=>Preview();
        _ghost=new Sprite2D{Name="PlacementPreview",ZIndex=6,Visible=false};AddChild(_ghost);
        _slot.ItemSelected+=_=>Preview();_kind.ItemSelected+=_=>Preview();_destination.ItemSelected+=_=>Preview();
        _model.Changed += Refresh; _bag.Changed += Refresh; _npc.Changed += Refresh; _prefs.Changed += Refresh; _farm.Changed += Refresh;
        _farm.Changed += RefreshSeason;
        Refresh();
    }
    private Button Button(Container parent,string title,System.Action callback)
    {
        var b = PFComponents.PFButton(L.T(title),pressed:()=>{if(IsOpen)callback();}); b.CustomMinimumSize=new Vector2(0,32); b.SizeFlagsHorizontal=Control.SizeFlags.ExpandFill; parent.AddChild(b); _captions[b]=title; return b;
    }
    private static OptionButton Options(Container parent,string[] labels)
    {
        var b = new OptionButton { CustomMinimumSize=new Vector2(0,32), SizeFlagsHorizontal=Control.SizeFlags.ExpandFill }; parent.AddChild(b); foreach(string label in labels)b.AddItem(L.T(label)); return b;
    }
    public bool PlacementClear(int i)
    {
        if(i<0||i>=Pads.Length||_player.GlobalPosition.DistanceTo(Pads[i])<=26)return false;
        var query=new PhysicsShapeQueryParameters2D{Shape=new RectangleShape2D{Size=new Vector2(32,32)},
            Transform=new Transform2D(0,Pads[i]),CollisionMask=1,Exclude=_padRids,CollideWithAreas=false,CollideWithBodies=true};
        return GetWorld2D().DirectSpaceState.IntersectShape(query,1).Count==0;
    }
    private void Action(bool ok)
    {
        Refresh();
        if(!ok){_status.Text=L.T("Blocked, unavailable or destination occupied.");return;}
        _dirty=true;
        if(!GetNode<SaveSession>("/root/SaveSession").TrySaveRecovery("farmstead",out string message))
            _status.Text=message;
    }
    private void Preview()
    {
        if(_ghost==null)return;
        if(!IsOpen){_ghost.Hide();return;}
        int from=_slot.Selected, mode=_mode.Selected, slot=mode==1?_destination.Selected:from;
        int kind=mode==0?_kind.Selected+1:_model.MeadowAt(from);
        int rotation=mode==0?0:mode==2?1-_model.MeadowFacing(from):_model.MeadowFacing(from);
        bool valid=mode==0?_model.CanPlaceMeadow(slot,kind,PlacementClear(slot)):
            mode==1?_model.State.MeadowOwned&&from!=slot&&kind!=0&&_model.MeadowAt(slot)==0&&PlacementClear(slot):
            _model.State.MeadowOwned&&kind==1&&PlacementClear(slot);
        _ghost.Visible=IsOpen&&slot>=0&&slot<Pads.Length&&kind!=0;
        if(_ghost.Visible)
        {
            _ghost.Texture=_art[kind];_ghost.Position=Pads[slot]+new Vector2(0,-8);
            _ghost.Rotation=rotation*Mathf.Pi/2;
            _ghost.Modulate=valid?new Color(.7f,1f,.7f,.65f):new Color(1f,.45f,.35f,.6f);
        }
        for(int i=0;i<_cells.Length;i++)
        {
            var cell=_cells[i];int occupied=_model.MeadowAt(i);
            cell.Icon=i==slot&&kind!=0?_art[kind]:_art[occupied];
            cell.Text=(i+1).ToString()+(i==slot?(valid?" +":" ×"):"");
            cell.Modulate=i==slot?(valid?new Color("B5C66B"):new Color("F0A16A")):Colors.White;
        }
        _previewStatus.Text=valid?L.T("Valid placement")+" ✓":L.T("Blocked, unavailable or destination occupied.");
        bool owned=_model.State.MeadowOwned;
        _place.Disabled=!_model.CanPlaceMeadow(from,_kind.Selected+1,PlacementClear(from));
        _rotate.Disabled=!owned||_model.MeadowAt(from)!=1||!PlacementClear(from);
        _move.Disabled=!owned||_model.MeadowAt(from)==0||from==_destination.Selected||_model.MeadowAt(_destination.Selected)!=0||!PlacementClear(_destination.Selected);
        _remove.Disabled=!owned||_model.MeadowAt(from)==0;
    }
    public void Open()
    {
        if(IsOpen)return;
        _player.InputLocked = true;
        _slot.Select(Mathf.Clamp(MenuMemory.Read(this,"meadow_pad",0).AsInt32(),0,Pads.Length-1));
        _kind.Select(Mathf.Clamp(MenuMemory.Read(this,"meadow_kind",0).AsInt32(),0,2));
        _destination.Select(Mathf.Clamp(MenuMemory.Read(this,"meadow_destination",0).AsInt32(),0,Pads.Length-1));
        PFMotion.Reveal(_panel); Refresh(); MenuAccess.FocusFirst(_panel);
    }
    public void Close()
    {
        if(_dirty)
        {
            if(!GetNode<SaveSession>("/root/SaveSession").TrySave("farmstead",out string message)){_status.Text=message;return;}
            _dirty=false;
        }
        MenuMemory.Write(this,"meadow_pad",_slot.Selected); MenuMemory.Write(this,"meadow_kind",_kind.Selected); MenuMemory.Write(this,"meadow_destination",_destination.Selected);
        PFMotion.Dismiss(_panel);_player.InputLocked=false;Preview();
    }
    private void LoadSeasonArt()
    {
        _artSeason = _farm.SeasonIndex;
        string suffix = _artSeason switch { 1 => "_summer", 2 => "_autumn", 3 => "_winter", _ => "" };
        _art[2] = RuntimeTextureCache.Load(PolishArt+"flower_bed"+suffix+".png");
        _art[3] = RuntimeTextureCache.Load(PolishArt+"herb_bed"+suffix+".png");
    }
    private void RefreshSeason()
    {
        if (_farm.SeasonIndex == _artSeason) return;
        LoadSeasonArt();
        Refresh();
    }
    private void Refresh()
    {
        bool owned = _model.State.MeadowOwned;
        int flowers=0, herbs=0;
        for(int i=0;i<Pads.Length;i++)
        {
            int kind=_model.MeadowAt(i); if(kind==2)flowers++; if(kind==3)herbs++;
            _sprites[i].Texture=_art[kind]; _sprites[i].Rotation=_model.MeadowFacing(i)*Mathf.Pi/2;
            _shapes[i].Rotation=_sprites[i].Rotation;
            _shapes[i].SetDeferred("disabled",kind==0);
        }
        _title.Text=L.T("Meadow parcel");
        foreach(var pair in _captions)pair.Key.Text=L.T(pair.Value);
        int planks=_bag.Count("wooden_plank"),fittings=_bag.Count("stone_fitting");
        bool affordable=MaterialRequirements.MeadowAffordable(_farm.FarmsteadUnlocked,_npc.Coins,planks,fittings);
        _buy.Visible=!owned; _buy.Disabled=owned||!affordable;
        _buy.Icon=RuntimeTextureCache.Load(affordable?"res://assets/sprites/ui/v72/requirement_ready.png":"res://assets/sprites/ui/v72/requirement_missing.png");
        _requirements.Visible=!owned;
        _requirements.Text=MaterialRequirements.Describe(L.T("Coins"),_npc.Coins,AwakeningModel.MeadowPrice)+"\n"+
            MaterialRequirements.Describe(L.T("Planks"),planks,3)+"\n"+MaterialRequirements.Describe(L.T("Fittings"),fittings,2)+"\n"+
            L.T(!_farm.FarmsteadUnlocked?"Requires Farmstead":affordable?"Ready to purchase":"Need materials");
        _undo.Disabled=!_model.CanUndoMeadow;
        _slot.Disabled=_kind.Disabled=_destination.Disabled=_mode.Disabled=!owned;
        foreach(var cell in _cells)cell.Disabled=!owned;
        _gather.Disabled=!owned||_farm.Day<=_model.State.MeadowRewardDay||_farm.SeasonIndex==3||_farm.Weather==WeatherKind.Rainy||(flowers<2&&herbs<2);
        for(int i=0;i<3;i++){_kind.SetItemText(i,L.T(new[]{"Bench","Flower bed","Herb bed"}[i]));_mode.SetItemText(i,L.T(new[]{"Place","Move","Rotate bench"}[i]));}
        for(int i=0;i<Pads.Length;i++)_destination.SetItemText(i,L.F("To pad {0}",i+1));
        for(int i=0;i<Pads.Length;i++)
            _slot.SetItemText(i,L.F("Pad {0}: {1}",i+1,L.T(new[]{"Empty","Bench","Flowers","Herbs"}[_model.MeadowAt(i)])));
        _status.Text=owned?L.F("Wildflowers {0} / Herbs {1}. 2 matching beds: daily harvest in dry, non-winter weather.",flowers,herbs): L.T("Preview: eight cells, four objects maximum. Farmstead required.");
        Preview(); QueueRedraw();
    }
    public override void _Process(double delta)
    {
        if(_model==null)return;
        _elapsed += delta;
        _bird.Visible=_model.State.MeadowOwned && _farm.SeasonIndex!=3 && _farm.Weather!=WeatherKind.Rainy &&
            _farm.Part is Daypart.Morning or Daypart.Afternoon;
        for(int i=0;i<Pads.Length;i++)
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
        DrawRect(new Rect2(414,324,244,100),color,false,1);
        for(int i=0;i<Pads.Length;i++)DrawRect(new Rect2(Pads[i]-new Vector2(20,18),new Vector2(40,36)),new Color(color.R,color.G,color.B,.3f),false,1);
    }
    public override void _ExitTree(){if(_model!=null)_model.Changed-=Refresh;if(_farm!=null){_farm.Changed-=RefreshSeason;_farm.Changed-=Refresh;}if(_bag!=null)_bag.Changed-=Refresh;if(_npc!=null)_npc.Changed-=Refresh;if(_prefs!=null)_prefs.Changed-=Refresh;}
}
