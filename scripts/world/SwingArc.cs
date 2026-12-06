using Godot;
using PixelFantasy.Systems;

namespace PixelFantasy.World;

// Three pixel strokes follow the committed swing; no hit detection or physics here.
public partial class SwingArc : Node2D
{
    public Vector2 Facing { get; set; }=Vector2.Down;
    public int ComboStep {get;set;}=1;
    private float _age;
    private PreferenceSession _prefs;
    public const float Lifetime=.16f;
    public override void _Ready(){ZIndex=4;_prefs=GetNode<PreferenceSession>("/root/PreferenceSession");}
    public override void _Process(double delta){_age+=(float)delta;if(_age>=Lifetime)QueueFree();else QueueRedraw();}
    public override void _Draw()
    {
        float t=_age/Lifetime;
        float sign=ComboStep==2?-1:1;
        float start=Facing.Angle()-.9f+(_prefs?.Current.ReducedMotion==true?0:sign*t*.75f);
        for(int i=0;i<7;i++)
        {
            float a=start+i*.19f;
            Vector2 p=(new Vector2(Mathf.Cos(a),Mathf.Sin(a))*(ComboStep==3?21:17)).Round();
            DrawRect(new Rect2(p,new Vector2(2,2)),new Color(.99f,.91f,.66f,(1-t)*.85f));
        }
    }
}
