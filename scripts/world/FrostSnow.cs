using Godot;
using PixelFantasy.Systems;
namespace PixelFantasy.World;

// Pixel flakes are presentation only. Cap redraw to 8 Hz and respect reduced motion.
public partial class FrostSnow : Control
{
    private PreferenceSession _prefs;
    private double _time,_pending;
    public int RedrawCount{get;private set;}
    public override void _Ready(){_prefs=GetNode<PreferenceSession>("/root/PreferenceSession");}
    public override void _Process(double delta)
    {
        bool active=!_prefs.Current.ReducedMotion;
        Visible=active;if(!active)return;
        _time=(_time+delta)%180;_pending+=delta;
        if(_pending<.125)return;_pending%=.125;RedrawCount++;QueueRedraw();
    }
    public override void _Draw()
    {
        if(!Visible)return;
        for(int i=0;i<28;i++)
        {
            float x=(float)((i*197+_time*8+i*i*13)%640),y=(float)((i*91+_time*(10+i%3*3))%360);
            DrawRect(new Rect2(Mathf.Floor(x),Mathf.Floor(y),i%4==0?2:1,1),new Color(.9f,.98f,1,.65f));
        }
    }
}
