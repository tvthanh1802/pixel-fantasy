using Godot;
using PixelFantasy.Systems;

namespace PixelFantasy.UI;

public partial class TitleAtmosphere : Control
{
    private double _time, _redrawTime;
    private const double RedrawInterval = 1.0 / 30.0;
    private PreferenceSession _preferences;
    public override void _Ready()
    {
        MouseFilter = MouseFilterEnum.Ignore;
        _preferences = GetNode<PreferenceSession>("/root/PreferenceSession");
        _preferences.Changed += Refresh;
        Refresh();
    }
    private void Refresh()
    {
        SetProcess(!_preferences.Current.ReducedMotion);
        _time = 0;
        _redrawTime = 0;
        QueueRedraw();
    }
    public override void _ExitTree() => _preferences.Changed -= Refresh;
    public override void _Process(double delta)
    {
        _time += delta;
        _redrawTime += delta;
        if (_redrawTime < RedrawInterval) return;
        _redrawTime %= RedrawInterval;
        QueueRedraw();
    }
    public override void _Draw()
    {
        if (_preferences == null || _preferences.Current.ReducedMotion || Size.X <= 0 || Size.Y <= 0) return;
        // Warm, stepped light bands and drifting leaf silhouettes; no new raster assets.
        float day=(Mathf.Sin((float)_time/45f)+1)*.5f;
        DrawRect(new Rect2(Vector2.Zero,Size),new Color(.15f,.25f,.48f,.10f*(1-day)));
        float glow = 0.025f + 0.012f * Mathf.Sin((float)_time * 0.35f);
        for (int i = 0; i < 3; i++)
            DrawRect(new Rect2(0, i * 24, Size.X, 24), new Color(1, .82f, .48f, glow * (3-i)));
        for (int i = 0; i < 12; i++)
        {
            float x = (float)((i * 101 + _time * (9+i%3)) % Size.X);
            float y = (float)((i * 61 + _time * 5) % Size.Y);
            x += Mathf.Sin((float)_time + i) * 9;
            DrawRect(new Rect2(Mathf.Round(x), Mathf.Round(y), 3, 2), new Color("a9bc79"));
            DrawRect(new Rect2(Mathf.Round(x)+1, Mathf.Round(y)-1, 2, 1), new Color("e1d29a"));
        }
        for (int i = 0; i < 28; i++)
        {
            float x = (float)((i * 127 + _time * (4 + i % 5)) % Size.X);
            float y = (i * 53 % 340) + Mathf.Sin((float)_time * 0.7f + i) * 8;
            float alpha = 0.35f + 0.2f * Mathf.Sin((float)_time + i);
            DrawRect(new Rect2(x, y, 2, 2), new Color(1, 0.88f, 0.45f, alpha));
        }
    }
}
