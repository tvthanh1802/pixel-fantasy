using Godot;
using PixelFantasy.Systems;

namespace PixelFantasy.World;

public partial class ActionSparkles : Node2D
{
    public Color Tint { get; set; }
    private double _elapsed;
    public override void _Process(double delta)
    {
        _elapsed+=delta;
        if(_elapsed>=.45||GetNode<PreferenceSession>("/root/PreferenceSession").Current.ReducedMotion){QueueFree();return;}
        QueueRedraw();
    }
    public override void _Draw()
    {
        float t=(float)(_elapsed/.45);
        for(int i=0;i<5;i++)
        {
            float angle=i*Mathf.Tau/5;
            Vector2 pos=new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*(3+9*t)+new Vector2(0,-5*t);
            DrawRect(new Rect2(pos.Round(),new Vector2(2,2)),new Color(Tint.R,Tint.G,Tint.B,1-t));
        }
    }
}
