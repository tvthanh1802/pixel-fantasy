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
        if(_last!=weather||_reduced!=reduced)
        {
            _last=weather;_reduced=reduced;_elapsed=0;
            Visible=weather!=WeatherKind.Rainy;
            RedrawCount++;QueueRedraw();return;
        }
        if(!Visible||reduced)return;
        _elapsed+=delta;
        if(_elapsed<.1)return;
        _phase=(_phase+_elapsed*6)%Mathf.Max(1,Bounds.Size.X+160);
        _elapsed=0;RedrawCount++;QueueRedraw();
    }
    public override void _Draw()
    {
        if(Bounds.Size.X<=0||Bounds.Size.Y<=0||!Visible)return;
        var color=new Color(.14f,.22f,.25f,_last==WeatherKind.Cloudy?.12f:.045f);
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
