using Godot;

namespace PixelFantasy.World;

// Fixed deterministic particles, one canvas draw node, no physics.
public partial class RainStreaks : Control
{
    private double _time,_redraw;
    public int RedrawCount {get;private set;}
    public const int DropCount = 92;
    public override void _Process(double delta)
    {
        if (!Visible) return;
        _time=(_time+delta)%1000;
        _redraw+=delta;if(_redraw<1.0/30)return;_redraw%=1.0/30;RedrawCount++;QueueRedraw();
    }

    public override void _Draw()
    {
        if (!Visible || Size.X<1 || Size.Y<1) return;
        for(int i=0;i<DropCount;i++)
        {
            float speed=80+i%5*15;
            float y=(float)((i*73+_time*speed)%(Size.Y+12))-6;
            float x=(float)((i*137+_time*23)%(Size.X+12))-6;
            DrawLine(new Vector2(x,y),new Vector2(x-2,y+7),new Color(.66f,.82f,.98f,.42f),1);
        }
        // Small screen-space splashes complement streaks; fixed count.
        for(int i=0;i<12;i++)
        {
            float phase=(float)((_time*1.8+i*.137)%1);
            float x=(i*83+19)%Size.X,y=(i*47+29)%Size.Y;
            int r=1+(int)(phase*3);var c=new Color(.72f,.88f,1,.3f*(1-phase));
            DrawRect(new Rect2(x-r,y,1,1),c);DrawRect(new Rect2(x+r,y,1,1),c);
        }
    }
}
