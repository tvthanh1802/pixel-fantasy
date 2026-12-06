using Godot;

namespace PixelFantasy.World;

// Fixed deterministic particles, one canvas draw node, no physics.
public partial class RainStreaks : Control
{
    private double _time,_redraw;
    public int RedrawCount {get;private set;}
    public const int DropCount = 92;
    public int SeasonIndex {get;set;}
    public bool Snow {get;set;}
    public static float WindFor(int season)=>season switch {0=>14,1=>23,2=>34,_=>18};
    public override void _Process(double delta)
    {
        if (!Visible) return;
        _time=(_time+delta)%1000;
        _redraw+=delta;if(_redraw<1.0/30)return;_redraw%=1.0/30;RedrawCount++;QueueRedraw();
    }

    public override void _Draw()
    {
        if (!Visible || Size.X<1 || Size.Y<1) return;
        if (Snow)
        {
            // Sparse, low-speed pixel clusters; no full-screen flash or collision.
            for (int i=0;i<36;i++)
            {
                float y=Mathf.Floor((float)((i*73+_time*(11+i%4*3))%(Size.Y+4))-2);
                float x=Mathf.Floor((float)((i*137+_time*5)%(Size.X+4))-2 + Mathf.Sin((float)_time*.6f+i)*2);
                DrawRect(new Rect2(x,y,i%5==0?2:1,1),new Color(.94f,.98f,1f,.64f));
            }
            return;
        }
        for(int i=0;i<DropCount;i++)
        {
            float speed=80+i%5*15;
            float y=(float)((i*73+_time*speed)%(Size.Y+12))-6;
            float x=Mathf.Floor((float)((i*137+_time*WindFor(SeasonIndex))%(Size.X+12))-6);
            y=Mathf.Floor(y);
            DrawLine(new Vector2(x,y),new Vector2(x+Mathf.Round(WindFor(SeasonIndex)/9),y+7),new Color(.66f,.82f,.98f,.42f),1);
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
