using Godot;
using PixelFantasy.Systems;
namespace PixelFantasy.World;
// Scene-local, bounded, non-interactive contact effect.
public partial class ImpactSpark : Node2D
{
    private float _age; private bool _reduced;
    public Vector2 Direction {get;set;}=Vector2.Zero;
    public override void _Ready(){ZIndex=5;_reduced=GetNode<PreferenceSession>("/root/PreferenceSession").Current.ReducedMotion;}
    public override void _Process(double delta){_age+=(float)delta;if(_age>=.22f)QueueFree();else QueueRedraw();}
    public override void _Draw()
    {
        float t=_age/.22f;
        for(int i=0;i<5;i++){float a=i*Mathf.Tau/5;Vector2 v=new(Mathf.Cos(a),Mathf.Sin(a));float d=_reduced?6:4+12*t;DrawRect(new Rect2((v*d+(_reduced?Vector2.Zero:Direction*7*t)).Round(),new Vector2(2,2)),new Color(1,.83f,.35f,1-t));}
    }
}
