using Godot;
using PixelFantasy.Systems;

namespace PixelFantasy.World;

// Scene-owned, bounded presentation. Static in reduced-motion mode.
public partial class AtmosphereOverlay : Node2D
{
    public Rect2I Bounds {get;set;}
    public bool Forest {get;set;}
    private FarmingModel _farm;
    private PreferenceSession _preferences;
    private double _elapsed, _phase;
    private (int Minute, int Season, WeatherKind Weather, bool Reduced)? _state;
    public int RedrawCount { get; private set; }
    public static float FogFor(double minute, int season, WeatherKind weather) =>
        weather == WeatherKind.Rainy ? 0 : FogAt(minute) * (season == 3 ? 1.25f : 1f);
    public static float FogAt(double minute) => Mathf.Clamp((float)(540-minute)/180f,0,1)*.16f;
    public static float SunAt(double minute,WeatherKind weather) =>
        weather==WeatherKind.Rainy?0:Mathf.Clamp(1-Mathf.Abs((float)(minute-480))/300f,0,1)*(weather==WeatherKind.Cloudy?.035f:.08f);
    public override void _Ready()
    {
        _farm=GetNode<FarmingSession>("/root/FarmingSession").Farm;
        _preferences=GetNode<PreferenceSession>("/root/PreferenceSession");
        Refresh(0);
    }
    public override void _Process(double delta) => Refresh(delta);

    private void Refresh(double delta)
    {
        var next = ((int)_farm.MinuteOfDay, _farm.SeasonIndex, _farm.Weather, _preferences.Current.ReducedMotion);
        bool changed = _state != next;
        _state = next;
        if (next.Item4)
        {
            if (!changed) return;
            _phase = _elapsed = 0;
        }
        else
        {
            _elapsed += delta;
            if (!changed && _elapsed < .125) return;
            _phase = (_phase + _elapsed) % 240;
            _elapsed = 0;
        }
        RedrawCount++;
        QueueRedraw();
    }
    public override void _Draw()
    {
        if(_farm==null||Bounds.Size.X<=0||Bounds.Size.Y<=0)return;
        float fog=FogFor(_farm.MinuteOfDay,_farm.SeasonIndex,_farm.Weather);
        float sun=Forest?SunAt(_farm.MinuteOfDay,_farm.Weather):0;
        float width=Bounds.Size.X,height=Bounds.Size.Y;
        Vector2 origin=Bounds.Position;
        for(int i=0;i<5;i++)
        {
            float y=(i*71+height*.3f)%height;
            float extent=Mathf.Min(width, Mathf.Max(32,width*.34f));
            float x=(i*137+19)%Mathf.Max(1,width-extent);
            float shift=_preferences.Current.ReducedMotion?0:Mathf.Round(Mathf.Sin((float)_phase*.15f+i)*8);
            x=Mathf.Clamp(x+shift,0,Mathf.Max(0,width-extent));
            DrawRect(new Rect2(origin+new Vector2(x,y),new Vector2(extent,Mathf.Min(12,height-y))),new Color(.83f,.94f,.88f,fog*.38f));
            DrawRect(new Rect2(origin+new Vector2(x,y+3),new Vector2(extent*.8f,Mathf.Max(0,Mathf.Min(6,height-y-3)))),new Color(.83f,.94f,.88f,fog*.45f));
        }
        if (sun <= 0) return;
        for(int i=0;i<4;i++)
        {
            float x=Mathf.Min(width*(i+.25f)/4,Mathf.Max(0,width-110));
            var p=origin+new Vector2(x,0);
            DrawColoredPolygon(new[]{p,p+new Vector2(17,0),p+new Vector2(110,height*.62f),p+new Vector2(45,height*.62f)},new Color(1,.89f,.57f,sun));
            DrawColoredPolygon(new[]{p+new Vector2(4,0),p+new Vector2(9,0),p+new Vector2(75,height*.50f),p+new Vector2(49,height*.50f)},new Color(1,.94f,.72f,sun*.65f));
        }
    }
}
