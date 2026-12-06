using Godot;
using PixelFantasy.Systems;
namespace PixelFantasy.World;
// Scene-local, bounded, non-interactive contact effect.
public partial class ImpactSpark : Node2D
{
    private float _age; private PreferenceSession _prefs;
    public Vector2 Direction {get;set;}=Vector2.Zero;
    public override void _Ready(){ZIndex=5;_prefs=GetNode<PreferenceSession>("/root/PreferenceSession");}
    public override void _Process(double delta){_age+=(float)delta;if(_age>=.22f)QueueFree();else QueueRedraw();}
    public override void _Draw()
    {
        float t=_age/.22f;
        bool _reduced=_prefs.Current.ReducedMotion;
        float opacity=1-t;
        DrawRect(new Rect2(-4,-1,9,3),new Color(.22f,.20f,.15f,opacity));
        DrawRect(new Rect2(-1,-4,3,9),new Color(.22f,.20f,.15f,opacity));
        DrawRect(new Rect2(-3,0,7,1),new Color(1,.94f,.70f,opacity));
        DrawRect(new Rect2(0,-3,1,7),new Color(1,.94f,.70f,opacity));
        for(int i=0;i<(_reduced?3:5);i++){float a=i*Mathf.Tau/5;Vector2 v=new(Mathf.Cos(a),Mathf.Sin(a));float d=_reduced?6:4+12*t;DrawRect(new Rect2((v*d+(_reduced?Vector2.Zero:Direction*7*t)).Round(),new Vector2(2,2)),new Color(1,.83f,.35f,1-t));}
    }
}
