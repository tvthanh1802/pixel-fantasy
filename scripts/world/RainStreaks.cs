using Godot;

namespace PixelFantasy.World;

// Fixed deterministic particles, one canvas draw node, no physics.
public partial class RainStreaks : Control
{
    private double _time;
    public const int DropCount = 92;
    public override void _Process(double delta)
    {
        if (!Visible) return;
        _time=(_time+delta)%1000;
        QueueRedraw();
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
    }
}
