using System.Collections.Generic;
using Godot;
using PixelFantasy.Systems;

namespace PixelFantasy.World;

// Bounded, scene-owned draw layer. It reads existing calendar/weather but never changes gameplay.
public partial class SeasonalEcosystem : Node2D
{
    private const string Art = "res://assets/sprites/environment/living_world/";
    private const int MaxShore = 24, MaxMeadow = 32, MaxInsects = 6;
    private readonly List<Vector2> _shore = new();
    private readonly List<Vector2> _meadow = new();
    private Texture2D _ripple, _leaf, _snow, _rainRipple;
    private readonly Texture2D[] _wings = new Texture2D[2];
    private FarmingModel _farm;
    private PreferenceSession _prefs;
    private double _phase, _elapsed;
    private (int Season, WeatherKind Weather, Daypart Part, bool Reduced)? _state;
    public int ShoreCount => _shore.Count;
    public int MeadowCount => _meadow.Count;
    public int RedrawCount { get; private set; }
    public int InsectCount => _state is { } s && !s.Reduced && s.Weather != WeatherKind.Rainy &&
        s.Part is Daypart.Morning or Daypart.Afternoon && s.Season < 2 ? Mathf.Min(MaxInsects, _meadow.Count) : 0;

    public void Configure(TileMapLayer ground, TileMapLayer water)
    {
        _farm = GetNode<FarmingSession>("/root/FarmingSession").Farm;
        _prefs = GetNode<PreferenceSession>("/root/PreferenceSession");
        _ripple = GD.Load<Texture2D>(Art + "pond_ripple.png");
        _rainRipple = GD.Load<Texture2D>("res://assets/sprites/living_seasons/water_rain.png");
        _leaf = GD.Load<Texture2D>(Art + "fallen_leaf.png");
        _snow = GD.Load<Texture2D>(Art + "snow_patch.png");
        for (int i = 0; i < 2; i++)
            _wings[i] = GD.Load<Texture2D>(Art + "butterfly_" + i + ".png");

        foreach (Vector2I cell in water.GetUsedCells())
        {
            if (_shore.Count >= MaxShore) break;
            int hash = Hash(cell);
            if (hash % 3 != 0) continue;
            if (water.GetCellSourceId(cell + Vector2I.Left) >= 0 &&
                water.GetCellSourceId(cell + Vector2I.Right) >= 0 &&
                water.GetCellSourceId(cell + Vector2I.Up) >= 0 &&
                water.GetCellSourceId(cell + Vector2I.Down) >= 0) continue;
            _shore.Add(ToLocal(water.ToGlobal(water.MapToLocal(cell))).Round());
        }

        foreach (Vector2I cell in ground.GetUsedCells())
        {
            if (_meadow.Count >= MaxMeadow) break;
            if (Hash(cell) % 19 != 0 || ground.GetCellAtlasCoords(cell).Y != 0 ||
                water.GetCellSourceId(cell) >= 0) continue;
            _meadow.Add(ToLocal(ground.ToGlobal(ground.MapToLocal(cell))).Round());
        }
        Refresh(0);
    }

    private static int Hash(Vector2I cell) => unchecked(cell.X * 73856093 ^ cell.Y * 19349663) & int.MaxValue;
    public override void _Process(double delta) => Refresh(delta);

    private void Refresh(double delta)
    {
        if (_farm == null) return;
        var next = (_farm.SeasonIndex, _farm.Weather, _farm.Part, _prefs.Current.ReducedMotion);
        bool changed = _state != next;
        _state = next;
        if (next.ReducedMotion)
        {
            if (changed) { _phase = 0; Redraw(); }
            return;
        }
        _elapsed += delta;
        if (!changed && _elapsed < .125) return;
        _phase = (_phase + _elapsed) % 48;
        _elapsed = 0;
        Redraw();
    }

    private void Redraw() { RedrawCount++; QueueRedraw(); }

    public override void _Draw()
    {
        if (_state is not { } state) return;
        for (int i = 0; i < _shore.Count; i++)
        {
            float t = ((float)_phase * .4f + i * .31f) % 1;
            Vector2 p = _shore[i] - _ripple.GetSize() / 2;
            float opacity = state.Reduced ? .45f : .25f + .45f * Mathf.Sin(t * Mathf.Pi);
            DrawTexture(state.Weather == WeatherKind.Rainy ? _rainRipple : _ripple, p, new Color(1, 1, 1, opacity));
        }

        if (state.Season >= 2)
            foreach (Vector2 p in _meadow)
                { var texture = state.Season == 2 ? _leaf : _snow; DrawTexture(texture, p - texture.GetSize() / 2); }

        for (int i = 0; i < InsectCount; i++)
        {
            float t = (float)_phase + i * 1.7f;
            Vector2 p = _meadow[i * _meadow.Count / InsectCount] +
                new Vector2(Mathf.Round(Mathf.Sin(t) * 5), Mathf.Round(Mathf.Cos(t * 2) * 3 - 5));
            DrawTexture(_wings[(int)(_phase * 8 + i) % 2], p - _wings[0].GetSize() / 2);
        }
    }
}
