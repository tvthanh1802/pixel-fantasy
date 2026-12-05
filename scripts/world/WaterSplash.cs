using Godot;
namespace PixelFantasy.World;
// Short scene-local particles with no gameplay state, no per-frame allocations.
public partial class WaterSplash : Node2D
{
    private float _time;
    public override void _Ready(){ZIndex=4;}
    public override void _Process(double delta){_time+=(float)delta;if(_time>=.5f){QueueFree();return;}QueueRedraw();}
    public override void _Draw()
    {
        float t=_time/.5f;
        for(int i=0;i<6;i++){float a=i*Mathf.Tau/6;Vector2 p=new(Mathf.Cos(a)*t*12,Mathf.Sin(a)*t*5-10*t*(1-t));DrawRect(new Rect2(p,new Vector2(2,3)),new Color(.35f,.85f,1,1-t));}
    }
}
