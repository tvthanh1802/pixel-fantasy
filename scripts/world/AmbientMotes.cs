using Godot;
using PixelFantasy.Systems;

namespace PixelFantasy.World;

// Seasonal outdoor flecks, using the authoritative farm calendar.
// Deterministic and capped; no individual particle nodes or gameplay RNG.
public partial class AmbientMotes : Node2D
{
    public Rect2I Bounds {get;set;}
    private double _time,_redrawTime;
    private PreferenceSession _preferences;
    private FarmingModel _farm;
    private (int Season,bool Night,WeatherKind Weather)? _state;
    public int RedrawCount {get;private set;}
    public int ParticleCount=>_state?.Weather==WeatherKind.Rainy?0:24;
    public int Season=>_state?.Season??0;
    public bool NightGlow=>_state?.Night??false;
    public override void _Ready()
    {
        _preferences=GetNode<PreferenceSession>("/root/PreferenceSession");
        _farm=GetNode<FarmingSession>("/root/FarmingSession").Farm;
        Refresh(0);
    }
    public override void _Process(double delta)=>Refresh(delta);
    private void Refresh(double delta)
    {
        var next=(_farm.SeasonIndex,_farm.Part is Daypart.Evening or Daypart.Night,_farm.Weather);
        bool visible=!_preferences.Current.ReducedMotion&&next.Item3!=WeatherKind.Rainy;
        if(Visible!=visible)Visible=visible;
        if(_state!=next){_state=next;_redrawTime=0;RedrawCount++;QueueRedraw();return;}
        if(!visible)return;
        _time+=delta;_redrawTime+=delta;
        if(_redrawTime>=.125){_redrawTime%=.125;RedrawCount++;QueueRedraw();}
    }
    public static Color Palette(int season,bool night)=>night?new Color("f7dfa4"):season switch
    {
        0=>new Color("f9d9d8"),1=>new Color("f9e8a6"),2=>new Color("df9e55"),_=>new Color("d9f0fa")
    };
    public override void _Draw()
    {
        if(Bounds.Size.X<=0||Bounds.Size.Y<=0||!Visible||_state==null)return;
        var tint=Palette(Season,NightGlow);
        for(int i=0;i<ParticleCount;i++)
        {
            float phase=(float)_time*.65f+i*1.79f;
            float wind=NightGlow?1:RainStreaks.WindFor(Season)*.18f;
            float x=Bounds.Position.X+(i*97+29+(float)(_time*wind)%Bounds.Size.X)%Bounds.Size.X+Mathf.Sin(phase)*4;
            float y=Bounds.Position.Y+(i*61+47)%Bounds.Size.Y+Mathf.Cos(phase)*4+(Season==2&&!NightGlow?(float)(_time*2%16):0);
            float alpha=.20f+.36f*Mathf.Pow(Mathf.Max(0,Mathf.Sin(phase)),2);
            Vector2 pos=new(Mathf.Round(Mathf.Clamp(x,Bounds.Position.X,Bounds.End.X-3)),Mathf.Round(Mathf.Clamp(y,Bounds.Position.Y,Bounds.End.Y-3)));
            if(NightGlow)DrawRect(new Rect2(pos-Vector2.One,new Vector2(3,3)),new Color(tint,.12f));
            if(Season==2&&!NightGlow)DrawRect(new Rect2(pos+Vector2.Right,new Vector2(1,2)),new Color(tint,alpha*.7f));
            DrawRect(new Rect2(pos,Vector2.One),new Color(tint,alpha));
        }
    }
}
