using Godot;
using PixelFantasy.Systems;

namespace PixelFantasy.World;

public partial class FarmPlot : Node2D
{
    [Export] public int PlotIndex { get; set; }
    private Sprite2D _crop;
    private Sprite2D _soil;
    private Texture2D _dry;
    private Texture2D _wet;
    private Texture2D _sprout;
    private Texture2D _young;
    private Texture2D _mature;

    public override void _Ready()
    {
        _crop = GetNode<Sprite2D>("Crop");
        _soil = GetNode<Sprite2D>("Soil");
        Texture2D atlas = GD.Load<Texture2D>("res://assets/tilesets/greenhaven/greenhaven_terrain.png");
        _dry = new AtlasTexture { Atlas = atlas, Region = new Rect2(0, 48, 16, 16) };
        _wet = new AtlasTexture { Atlas = atlas, Region = new Rect2(16, 48, 16, 16) };
        _sprout = GD.Load<Texture2D>("res://assets/sprites/crops/moonroot/sprout.png");
        _young = GD.Load<Texture2D>("res://assets/sprites/crops/moonroot/young.png");
        _mature = GD.Load<Texture2D>("res://assets/sprites/crops/moonroot/mature.png");
    }

    public void Render(FarmPlotState state)
    {
        _soil.Texture = state.Watered ? _wet : _dry;
        _crop.Texture = state.Stage switch
        {
            CropStage.Sprout => _sprout,
            CropStage.Young => _young,
            CropStage.Mature => _mature,
            _ => null
        };
        _crop.Visible = _crop.Texture is not null;
        if (_crop.Visible) _crop.Position = new Vector2(0, 7 - _crop.Texture.GetHeight() / 2.0f);
    }
}
