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
    private int _minute=-1;
    private WeatherKind? _weather;
    public static float FogAt(double minute) => Mathf.Clamp((float)(540-minute)/180f,0,1)*.16f;
    public static float SunAt(double minute,WeatherKind weather) =>
        weather==WeatherKind.Rainy?0:Mathf.Clamp(1-Mathf.Abs((float)(minute-480))/300f,0,1)*(weather==WeatherKind.Cloudy?.035f:.08f);
    public override void _Ready()
    {
        _farm=GetNode<FarmingSession>("/root/FarmingSession").Farm;
        _preferences=GetNode<PreferenceSession>("/root/PreferenceSession");
        QueueRedraw();
    }
    public override void _Process(double delta)
    {
        _elapsed+=delta;
        if(_elapsed<.125)return;
        if(!_preferences.Current.ReducedMotion)_phase+=_elapsed;
        _elapsed=0;
        int minute=(int)_farm.MinuteOfDay;
        if(_minute!=minute||_weather!=_farm.Weather||!_preferences.Current.ReducedMotion)
        { _minute=minute;_weather=_farm.Weather;QueueRedraw(); }
    }
    public override void _Draw()
    {
        if(_farm==null||Bounds.Size.X<=0||Bounds.Size.Y<=0)return;
        float fog=FogAt(_farm.MinuteOfDay)*(1+(_farm.SeasonIndex==3?.25f:0));
        float sun=Forest?SunAt(_farm.MinuteOfDay,_farm.Weather):0;
        float width=Bounds.Size.X,height=Bounds.Size.Y;
        Vector2 origin=Bounds.Position;
        for(int i=0;i<5;i++)
        {
            float y=(i*71+height*.3f)%height;
            float shift=_preferences.Current.ReducedMotion?0:Mathf.Sin((float)_phase*.15f+i)*12;
            DrawRect(new Rect2(origin+new Vector2(Mathf.Max(0,shift),y),new Vector2(width-Mathf.Abs(shift),12)),new Color(.83f,.94f,.88f,fog*.38f));
            DrawRect(new Rect2(origin+new Vector2(Mathf.Max(0,shift),y+3),new Vector2(width-Mathf.Abs(shift),6)),new Color(.83f,.94f,.88f,fog*.45f));
        }
        for(int i=0;i<4;i++)
        {
            float x=width*(i+.25f)/4;
            var p=origin+new Vector2(x,0);
            DrawColoredPolygon(new[]{p,p+new Vector2(17,0),p+new Vector2(110,height*.62f),p+new Vector2(45,height*.62f)},new Color(1,.89f,.57f,sun));
            DrawColoredPolygon(new[]{p+new Vector2(4,0),p+new Vector2(9,0),p+new Vector2(75,height*.50f),p+new Vector2(49,height*.50f)},new Color(1,.94f,.72f,sun*.65f));
        }
    }
}
