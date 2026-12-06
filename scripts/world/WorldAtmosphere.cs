using System.Collections.Generic;
using Godot;
using PixelFantasy.Systems;

namespace PixelFantasy.World;

// Local, bounded, non-interactive effects; never overlays the HUD or modifies weather.
public partial class WorldAtmosphere : Node2D
{
    private readonly List<Vector2> _anchors = new();
    private FarmingModel _farm;
    private PreferenceSession _prefs;
    private NpcModel _quest;
    private Texture2D _mote, _detail;
    private bool _forest;
    private double _phase, _elapsed;
    private (int Season, WeatherKind Weather, Daypart Part, bool Reduced, bool Restored)? _state;
    public int AnchorCount => _anchors.Count;
    public int RedrawCount { get; private set; }
    public float FogOpacity => _state is { } s ? FogFor(s.Season, s.Weather, s.Part, _forest) : 0;
    public static float FogFor(int season, WeatherKind weather, Daypart part, bool forest)
    {
        if (weather == WeatherKind.Rainy || part == Daypart.Night) return 0;
        if (part != Daypart.Morning && weather != WeatherKind.Cloudy) return 0;
        return (forest ? .12f : .065f) + (season == 3 ? .035f : 0);
    }
    public void Configure(TileMapLayer ground, TileMapLayer water, bool forest)
    {
        _forest = forest;
        _farm = GetNode<FarmingSession>("/root/FarmingSession").Farm;
        _prefs = GetNode<PreferenceSession>("/root/PreferenceSession");
        _quest = GetNode<NpcSession>("/root/NpcSession").State;
        _mote = GD.Load<Texture2D>("res://assets/sprites/living_seasons/aether_mote.png");
        _detail = GD.Load<Texture2D>("res://assets/sprites/living_seasons/" + (forest ? "forest_moss.png" : "garden_petals.png"));
        foreach (Vector2I cell in ground.GetUsedCells())
        {
            if (_anchors.Count >= 48) break;
            int hash = unchecked(cell.X * 73856093 ^ cell.Y * 19349663) & int.MaxValue;
            if (hash % 23 != 0 || ground.GetCellAtlasCoords(cell).Y != 0 || water.GetCellSourceId(cell) >= 0) continue;
            _anchors.Add(ToLocal(ground.ToGlobal(ground.MapToLocal(cell))).Round());
        }
        _Process(0);
    }
    public override void _Process(double delta)
    {
        if (_farm == null) return;
        var next = (_farm.SeasonIndex, _farm.Weather, _farm.Part, _prefs.Current.ReducedMotion, _quest.IsFlowRestored);
        bool changed = _state != next;
        _state = next;
        if (next.ReducedMotion)
        {
            _phase = _elapsed = 0;
            if (!changed) return;
        }
        else
        {
            _elapsed += delta;
            if (!changed && _elapsed < .2) return;
            _phase = (_phase + _elapsed) % 48;
            _elapsed = 0;
        }
        RedrawCount++;
        QueueRedraw();
    }
    public override void _Draw()
    {
        if (_state is not { } s) return;
        for (int i = 0; i < _anchors.Count; i++)
        {
            Vector2 p = _anchors[i];
            if (_forest || s.Season < 2) DrawTexture(_detail, p - new Vector2(8, 8));
            if (FogOpacity > 0 && i % 3 == 0)
            {
                float offset = s.Reduced ? 0 : Mathf.Round(Mathf.Sin((float)_phase * .3f + i) * 5);
                Color fog = new Color("DDF5EA"); fog.A = FogOpacity;
                // Stepped horizontal wisps, entirely behind y-sorted entities.
                DrawRect(new Rect2(p + new Vector2(-18 + offset, -4), new Vector2(36, 3)), fog);
                DrawRect(new Rect2(p + new Vector2(-12 + offset, -7), new Vector2(24, 3)), fog);
            }
            if (_forest && s.Restored && s.Weather != WeatherKind.Rainy && i % 8 == 0)
            {
                Vector2 drift = s.Reduced ? Vector2.Zero : new Vector2(Mathf.Round(Mathf.Sin((float)_phase + i) * 4), Mathf.Round(Mathf.Cos((float)_phase + i) * 3));
                DrawTexture(_mote, p + drift - new Vector2(8, 12));
            }
        }
    }
}
