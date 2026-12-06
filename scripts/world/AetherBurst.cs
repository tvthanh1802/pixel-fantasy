using Godot;
using PixelFantasy.Systems;

namespace PixelFantasy.World;

public partial class AetherBurst : Node2D
{
    public const float Lifetime=.65f;
    private float _age;
    private PreferenceSession _prefs;
    public override void _Ready(){ZIndex=5;_prefs=GetNode<PreferenceSession>("/root/PreferenceSession");}
    public override void _Process(double delta){_age+=(float)delta;if(_age>=Lifetime)QueueFree();else QueueRedraw();}
    public override void _Draw()
    {
        float t=_age/Lifetime;
        float radius=_prefs?.Current.ReducedMotion==true?12:6+24*t;
        Color color=new(.42f,.94f,.82f,1-t);
        for(int i=0;i<12;i++)
        {
            float a=i*Mathf.Tau/12;
            Vector2 p=(new Vector2(Mathf.Cos(a),Mathf.Sin(a))*radius).Round();
            DrawRect(new Rect2(p,new Vector2(2,2)),color);
            if(i%3==0)DrawRect(new Rect2(p-Vector2.One,new Vector2(4,1)),color);
        }
    }
}
