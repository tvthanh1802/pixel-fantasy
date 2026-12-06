using System;
using Godot;
namespace PixelFantasy.World;

// One reusable projectile; its hit is resolved only on arrival, never when launched.
public partial class AetherBolt : Node2D
{
    private Vector2 _from,_to;
    private float _progress;
    private Action _hit;
    private Color _color;
    public bool InFlight=>_hit!=null;
    public void Launch(Vector2 from,Vector2 to,Color color,Action hit)
    {
        _from=from;_to=to;_color=color;_hit=hit;_progress=0;GlobalPosition=from;Show();QueueRedraw();
    }
    public void Cancel(){_hit=null;Hide();}
    public void Advance(double delta)
    {
        if(!InFlight)return;
        _progress=Mathf.Min(1,_progress+(float)delta*250/Mathf.Max(8,_from.DistanceTo(_to)));
        GlobalPosition=_from.Lerp(_to,_progress);QueueRedraw();
        if(_progress>=1){var hit=_hit;Cancel();hit();}
    }
    public override void _Draw()
    {
        var trail=(_from-_to).Normalized()*9;
        DrawLine(trail,Vector2.Zero,_color,2);
        DrawCircle(Vector2.Zero,4,_color);DrawCircle(Vector2.Zero,2,Colors.White);
    }
}
