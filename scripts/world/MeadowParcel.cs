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
    private Label _status;
    private Button _buy, _place, _rotate, _remove, _move, _undo;
    private Sprite2D _ghost;
    private readonly Button[] _cells=new Button[AwakeningModel.MeadowCells];
    private readonly Godot.Collections.Array<Rid> _padRids=new();
    private PanelContainer _gridPanel;
    public bool GridPreviewVisible=>_gridPanel?.Visible==true;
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
        _art[1] = GD.Load<Texture2D>(PolishArt+"bench.png");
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
        _wing0=GD.Load<Texture2D>("res://assets/sprites/environment/living_world/butterfly_0.png");
        _wing1=GD.Load<Texture2D>("res://assets/sprites/environment/living_world/butterfly_1.png");
        for(int i=0;i<Pads.Length;i++){_pollinators[i]=new Sprite2D{ZIndex=3,Visible=false};AddChild(_pollinators[i]);}
        _bird = new Sprite2D { Texture = GD.Load<Texture2D>(Art+"bird.png"), ZIndex = 3 };
        AddChild(_bird);
        var layer = new CanvasLayer { Layer = 20 }; AddChild(layer);
        _panel = new PanelContainer { Position = new Vector2(8,18), Size = new Vector2(320,290), Visible = false };
        layer.AddChild(_panel); PFTheme.Apply(_panel);
        var rows = new VBoxContainer(); _panel.AddChild(rows);
        rows.AddChild(new Label { Text = L.T("Meadow parcel") });
        _status = new Label { AutowrapMode = TextServer.AutowrapMode.WordSmart, CustomMinimumSize = new Vector2(310,38) }; rows.AddChild(_status);
        _buy = Button(rows,"Buy meadow (45 coins, 3 planks, 2 fittings)", () => { bool ok = _model.BuyMeadow(_farm.FarmsteadUnlocked,_bag,_npc); Action(ok); if(!ok)_status.Text=L.T("Not enough materials or coins."); });
        var select = new HBoxContainer(); rows.AddChild(select);
        _slot = Options(select, System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Select(System.Linq.Enumerable.Range(1,Pads.Length),i=>"Pad "+i)));
        _kind = Options(select, new[]{"Bench","Flower bed","Herb bed"});
        _place = Button(rows,"Place",()=>Action(_model.SetMeadow(_slot.Selected,_kind.Selected+1,PlacementClear(_slot.Selected))));
        _rotate = Button(rows,"Rotate bench",()=>Action(_model.RotateMeadow(_slot.Selected,PlacementClear(_slot.Selected))));
        var move = new HBoxContainer(); rows.AddChild(move);
        _destination = Options(move,System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Select(System.Linq.Enumerable.Range(1,Pads.Length),i=>"To "+i)));
        _move = Button(move,"Move",()=>Action(_model.MoveMeadow(_slot.Selected,_destination.Selected,PlacementClear(_destination.Selected))));
        _remove = Button(rows,"Store",()=>Action(_model.SetMeadow(_slot.Selected,0,true)));
        Button(rows,"Gather",()=>Action(_model.GatherMeadow(_farm,_bag,
            GD.Load<ItemDefinition>("res://resources/items/sunhoney.tres"),GD.Load<ItemDefinition>("res://resources/items/mistleaf.tres"))));
        _undo=Button(rows,"Undo / Hoàn tác",()=>Action(_model.UndoMeadow(PlacementClear)));
        Button(rows,"Save & close / Lưu và đóng",()=>{
            if(GetNode<SaveSession>("/root/SaveSession").TrySave("farmstead",out string message)){_dirty=false;Close();}
            else _status.Text=message;
        });
        Button(rows,"Close",Close);
        _gridPanel=new PanelContainer{Position=new Vector2(365,90),Size=new Vector2(262,160),Name="PlacementGrid",Visible=false};layer.AddChild(_gridPanel);PFTheme.Apply(_gridPanel);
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
        _model.Changed += Refresh;
        _farm.Changed += RefreshSeason;
        Refresh();
    }
    private static Button Button(Container parent,string title,System.Action callback)
    {
        var b = new Button { Text = L.T(title) }; parent.AddChild(b); b.Pressed += callback; return b;
    }
    private static OptionButton Options(Container parent,string[] labels)
    {
        var b = new OptionButton(); parent.AddChild(b); foreach(string label in labels)b.AddItem(L.T(label)); return b;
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
        _previewStatus.Text=valid?L.T("Place")+" ✓":L.T("Blocked, unavailable or destination occupied.");
    }
    public void Open() { _player.InputLocked = true; _panel.Show();_gridPanel.Show();Refresh(); }
    public void Close()
    {
        if(_dirty)
        {
            if(!GetNode<SaveSession>("/root/SaveSession").TrySave("farmstead",out string message)){_status.Text=message;return;}
            _dirty=false;
        }
        _panel.Hide();_gridPanel.Hide();_player.InputLocked=false;Preview();
    }
    private void LoadSeasonArt()
    {
        _artSeason = _farm.SeasonIndex;
        string suffix = _artSeason switch { 1 => "_summer", 2 => "_autumn", 3 => "_winter", _ => "" };
        _art[2] = GD.Load<Texture2D>(PolishArt+"flower_bed"+suffix+".png");
        _art[3] = GD.Load<Texture2D>(PolishArt+"herb_bed"+suffix+".png");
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
        _undo.Disabled=!_model.CanUndoMeadow; _buy.Disabled=owned; _place.Disabled=_rotate.Disabled=_move.Disabled=_remove.Disabled=!owned;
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
    public override void _ExitTree(){if(_model!=null)_model.Changed-=Refresh;if(_farm!=null)_farm.Changed-=RefreshSeason;}
}
