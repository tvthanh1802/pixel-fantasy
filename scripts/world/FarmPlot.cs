using Godot;
using PixelFantasy.Systems;

namespace PixelFantasy.World;

public partial class FarmPlot : Node2D
{
    [Export] public int PlotIndex { get; set; }
    private Sprite2D _crop;
    private Sprite2D _soil;
    private static Texture2D _dry;
    private static Texture2D _wet;
    private static Texture2D _sprout;
    private static Texture2D _young;
    private static Texture2D _mature;
    private static readonly Texture2D[,] _varieties = new Texture2D[System.Enum.GetValues<CropKind>().Length-1,3];

    private bool _rendered;
    private PreferenceSession _prefs;
    private double _phase;
    private Vector2 _cropAnchor;
    private FarmPlotState _last;
    public int RenderUpdates { get; private set; }
    public static int TextureLoadCount { get; private set; }

    public override void _Ready()
    {
        _crop = GetNode<Sprite2D>("Crop");
        _prefs=GetNode<PreferenceSession>("/root/PreferenceSession");
        _phase=PlotIndex*.73;
        SetProcess(false);
        _soil = GetNode<Sprite2D>("Soil");
        if (_dry != null) return;
        TextureLoadCount++;
        Texture2D atlas = GD.Load<Texture2D>("res://assets/tilesets/greenhaven/greenhaven_terrain.png");
        _dry = new AtlasTexture { Atlas = atlas, Region = new Rect2(0, 48, 16, 16) };
        _wet = new AtlasTexture { Atlas = atlas, Region = new Rect2(16, 48, 16, 16) };
        _sprout = GD.Load<Texture2D>("res://assets/sprites/crops/moonroot/sprout.png");
        _young = GD.Load<Texture2D>("res://assets/sprites/crops/moonroot/young.png");
        _mature = GD.Load<Texture2D>("res://assets/sprites/crops/moonroot/mature.png");
        for (int i = 0; i < _varieties.GetLength(0); i++)
            for (int j = 0; j < 3; j++)
                _varieties[i,j] = GD.Load<Texture2D>($"res://assets/sprites/crops/{CropCatalog.Get((CropKind)(i+1)).Id}/{new[]{"sprout","young","mature"}[j]}.png");
    }

    public void Render(FarmPlotState state)
    {
        if (_rendered && _last == state) return;
        _rendered = true; _last = state; RenderUpdates++;
        _soil.Texture = state.Watered ? _wet : _dry;
        _crop.Texture = state.Kind != CropKind.Moonroot && state.Stage != CropStage.Empty ? _varieties[(int)state.Kind-1,(int)state.Stage-1] : state.Stage switch
        {
            CropStage.Sprout => _sprout,
            CropStage.Young => _young,
            CropStage.Mature => _mature,
            _ => null
        };
        _crop.Visible = _crop.Texture is not null;
        SetProcess(state.Stage==CropStage.Mature);
        if (_crop.Visible) _crop.Position = _cropAnchor = new Vector2(0, 7 - _crop.Texture.GetHeight() / 2.0f);
    }

    // Only sprite art sways. Plot state, ground and interaction anchors are unchanged.
    public override void _Process(double delta)
    {
        if(!_rendered||!_crop.IsVisibleInTree())return;
        if(_prefs.Current.ReducedMotion){_crop.Position=_cropAnchor;return;}
        _phase=(_phase+delta)%20;
        int sway=_last.Stage==CropStage.Mature?(int)Mathf.Round(Mathf.Sin((float)_phase*1.8f)):0;
        var next=_cropAnchor+new Vector2(sway,0);
        if(_crop.Position!=next)_crop.Position=next;
    }
}
