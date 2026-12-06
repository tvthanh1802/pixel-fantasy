using Godot;
using PixelFantasy.Systems;

namespace PixelFantasy.World;

// Low-cost drifting cloud shadows above terrain, below actors; no gameplay effects.
public partial class SkyShadows : Node2D
{
    public Rect2I Bounds {get;set;}
    private FarmingModel _farm;
    private PreferenceSession _prefs;
    private double _elapsed,_phase;
    private WeatherKind? _last;
    private bool _reduced;
    private int _lastMinute=-1;
    public int RedrawCount {get;private set;}
    public override void _Ready()
    {
        _farm=GetNode<FarmingSession>("/root/FarmingSession").Farm;
        _prefs=GetNode<PreferenceSession>("/root/PreferenceSession");
        Refresh(0);
    }
    public override void _Process(double delta)=>Refresh(delta);
    private void Refresh(double delta)
    {
        bool reduced=_prefs.Current.ReducedMotion;
        var weather=_farm.Weather;
        int minute=(int)_farm.MinuteOfDay/30;
        if(_last!=weather||_reduced!=reduced||_lastMinute!=minute)
        {
            _last=weather;_reduced=reduced;_lastMinute=minute;_elapsed=0;if(reduced)_phase=0;
            Visible=weather!=WeatherKind.Rainy;
            RedrawCount++;QueueRedraw();return;
        }
        if(!Visible||reduced)return;
        _elapsed+=delta;
        if(_elapsed<.1)return;
        _phase=(_phase+_elapsed*6)%Mathf.Max(1,Bounds.Size.X+160);
        _elapsed=0;RedrawCount++;QueueRedraw();
    }
    public static float ShadowOpacity(double minute,WeatherKind weather)=>weather==WeatherKind.Rainy?0:Mathf.Clamp(1-Mathf.Abs((float)(minute-780))/540f,0,1)*(weather==WeatherKind.Cloudy?.13f:.075f);
    public override void _Draw()
    {
        if(Bounds.Size.X<=0||Bounds.Size.Y<=0||!Visible)return;
        var color=new Color(.14f,.22f,.25f,ShadowOpacity(_farm.MinuteOfDay,_last??WeatherKind.Sunny));
        for(int i=0;i<5;i++)
        {
            float x=Bounds.Position.X+Mathf.Floor((float)((i*173+_phase)%(Bounds.Size.X+160))-80);
            float y=Bounds.Position.Y+((i*113+57)%Bounds.Size.Y);
            DrawRect(new Rect2(x,y,66,13),color);
            DrawRect(new Rect2(x+9,y-6,46,6),color);
            DrawRect(new Rect2(x+12,y+13,38,6),color);
        }
    }
}
