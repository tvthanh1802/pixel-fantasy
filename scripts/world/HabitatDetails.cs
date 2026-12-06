using System.Collections.Generic;
using Godot;
using PixelFantasy.Systems;

namespace PixelFantasy.World;

// Decorative habitat cues use existing world anchors; no collision, loot or save mutation.
public partial class HabitatDetails : Node2D
{
    private readonly List<Vector2> _flowers = new(), _trees = new(), _water = new();
    private FarmingModel _farm;
    private PreferenceSession _prefs;
    private NpcModel _npc;
    private double _phase, _elapsed;
    private (int Season, WeatherKind Weather, Daypart Part, bool Reduced, bool Restored)? _state;
    public int FlowerCount => _flowers.Count;
    public int TreeCount => _trees.Count;
    public int WaterCount => _water.Count;
    public int RedrawCount { get; private set; }
    public static bool Pollinators(int season, WeatherKind weather, Daypart part) =>
        season < 2 && weather != WeatherKind.Rainy && part is Daypart.Morning or Daypart.Afternoon;
    public void Configure(Node2D entities, TileMapLayer water)
    {
        _farm = GetNode<FarmingSession>("/root/FarmingSession").Farm;
        _prefs = GetNode<PreferenceSession>("/root/PreferenceSession");
        _npc = GetNode<NpcSession>("/root/NpcSession").State;
        foreach (Node child in entities.GetChildren())
        {
            if (child is not Node2D anchor) continue;
            string name = child.Name.ToString();
            if (_flowers.Count < 8 && (name.StartsWith("Flowers") || name.StartsWith("Mushroom")))
                _flowers.Add(ToLocal(anchor.GlobalPosition));
            if (_trees.Count < 8 && (name.StartsWith("Oak") || name.StartsWith("Pine")))
                _trees.Add(ToLocal(anchor.GlobalPosition));
        }
        foreach (Vector2I cell in water.GetUsedCells())
        {
            if (_water.Count >= 8) break;
            if (water.GetCellSourceId(cell + Vector2I.Left) < 0 || water.GetCellSourceId(cell + Vector2I.Right) < 0 ||
                water.GetCellSourceId(cell + Vector2I.Up) < 0 || water.GetCellSourceId(cell + Vector2I.Down) < 0) continue;
            _water.Add(ToLocal(water.ToGlobal(water.MapToLocal(cell))));
        }
        _Process(0);
    }
    public override void _Process(double delta)
    {
        if (_farm == null) return;
        var next = (_farm.SeasonIndex, _farm.Weather, _farm.Part, _prefs.Current.ReducedMotion, _npc.IsFlowRestored);
        bool changed = _state != next; _state = next;
        if (next.ReducedMotion) { _phase = _elapsed = 0; if (!changed) return; }
        else { _elapsed += delta; if (!changed && _elapsed < .2) return; _phase = (_phase + _elapsed) % 48; _elapsed = 0; }
        RedrawCount++; QueueRedraw();
    }
    public override void _Draw()
    {
        if (_state is not { } s) return;
        if (Pollinators(s.Season, s.Weather, s.Part))
            for (int i = 0; i < _flowers.Count; i++)
            {
                Vector2 p = _flowers[i] + new Vector2(Mathf.Round(Mathf.Sin((float)_phase + i)*5), -8);
                DrawRect(new Rect2(p, new Vector2(3,2)), new Color("E8B85D"));
                DrawRect(new Rect2(p + new Vector2(1,-1), new Vector2(1,3)), new Color("492C1F"));
                DrawRect(new Rect2(p + new Vector2(0,-2), new Vector2(2,1)), new Color("FFF0D2"));
            }
        if (s.Restored && s.Part is Daypart.Evening or Daypart.Night && s.Weather != WeatherKind.Rainy)
            foreach (Vector2 p in _trees)
            {
                Vector2 q = p + new Vector2(6, -6 + Mathf.Round(Mathf.Sin((float)_phase)*3));
                DrawRect(new Rect2(q,new Vector2(2,3)),new Color("A5D7CF"));
            }
        if (s.Season != 3 && s.Weather != WeatherKind.Rainy)
            foreach(Vector2 p in _water)
            {
                Vector2 q=p+new Vector2(Mathf.Round(Mathf.Sin((float)_phase)*4),0);
                DrawRect(new Rect2(q,new Vector2(4,2)),new Color("75B7B7"));
                DrawRect(new Rect2(q+new Vector2(-1,1),new Vector2(1,1)),new Color("A5D7CF"));
            }
    }
}
