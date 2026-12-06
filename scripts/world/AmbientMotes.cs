using Godot;

namespace PixelFantasy.World;

// Sparse, non-interactive pixel glints. Deterministic placement; no gameplay RNG.
public partial class AmbientMotes : Node2D
{
    public Rect2I Bounds { get; set; }
    private double _time;
    private double _redrawTime;
    private PixelFantasy.Systems.PreferenceSession _preferences;
    public override void _Ready()=>_preferences=GetNode<PixelFantasy.Systems.PreferenceSession>("/root/PreferenceSession");
    public override void _Process(double delta) { Visible=!_preferences.Current.ReducedMotion; if(!Visible)return; _time+=delta; _redrawTime+=delta;if(_redrawTime>=1.0/15){_redrawTime%=1.0/15;QueueRedraw();} }
    public override void _Draw()
    {
        if(Bounds.Size.X<=0 || Bounds.Size.Y<=0)return;
        for(int i=0;i<36;i++)
        {
            float phase=(float)_time*0.6f+i*1.79f;
            float x=Bounds.Position.X+(i*97+29)%Bounds.Size.X+Mathf.Sin(phase)*3;
            float y=Bounds.Position.Y+(i*61+47)%Bounds.Size.Y+Mathf.Cos(phase)*4;
            float alpha=0.18f+0.34f*Mathf.Pow(Mathf.Max(0,Mathf.Sin(phase)),2);
            DrawRect(new Rect2(Mathf.Round(x),Mathf.Round(y),1,1),new Color(1f,0.91f,0.62f,alpha));
        }
    }
}
