using Godot;
using PixelFantasy.Systems;

namespace PixelFantasy.World;

// Resource swap only: identical atlas coordinates and physics polygons in every season.
public partial class SeasonalTerrain : Node2D
{
    private readonly TileSet[] _tiles = new TileSet[4];
    private TileMapLayer _ground;
    private FarmingModel _farm;
    public int AppliedSeason { get; private set; } = -1;
    public void Configure(TileMapLayer ground, TileMapLayer water, bool forest)
    {
        _ground = ground;
        _farm = GetNode<FarmingSession>("/root/FarmingSession").Farm;
        string region = forest ? "woodland" : "village";
        string[] seasons = { "spring", "summer", "autumn", "winter" };
        for (int i = 0; i < 4; i++)
            _tiles[i] = GD.Load<TileSet>($"res://resources/tilesets/season_{region}_{seasons[i]}.tres");
        Refresh();
    }

    public override void _Process(double delta) => Refresh();

    private void Refresh()
    {
        if (_farm == null || AppliedSeason == _farm.SeasonIndex) return;
        AppliedSeason = _farm.SeasonIndex;
        if (_tiles[AppliedSeason] == null) return;
        _ground.TileSet = _tiles[AppliedSeason];
        // Water uses the unchanged atlas row; retain its original TileSet and collision.
    }
}
