using Godot;

namespace PixelFantasy.World;

// Tiny animated highlights over the restored water, not a new terrain or collision layer.
public partial class WaterGlints : Node2D
{
    private double _phase;
    private bool _static;
    private int _lastPixel=-1;
    private PixelFantasy.Systems.PreferenceSession _preferences;
    public override void _Ready()=>_preferences=GetNode<PixelFantasy.Systems.PreferenceSession>("/root/PreferenceSession");
    [Export] public float Length { get; set; } = 22;
    public override void _Process(double delta)
    {
        if(!IsVisibleInTree() || Length < 6)return;
        if(_preferences.Current.ReducedMotion)
        {
            if(!_static){_static=true;_phase=0;_lastPixel=-1;QueueRedraw();}
            return;
        }
        _static=false;
        _phase = (_phase + delta * 12) % Length;
        int pixel=(int)_phase;
        if(pixel!=_lastPixel){_lastPixel=pixel;QueueRedraw();}
    }
    public override void _Draw()
    {
        if (Length < 6) return;
        for(int i=0;i<3;i++)
        {
            float x=Mathf.Clamp((float)((_phase+i*Length/3)%Length)-Length/2,-Length/2+2,Length/2-3);
            DrawRect(new Rect2(Mathf.Floor(x),i%2*2,3,1),new Color("DDF5EA"));
            DrawRect(new Rect2(Mathf.Floor(x)-2,i%2*2+1,2,1),new Color("75B7B7"));
        }
    }
}
