using System;
using Godot;
using PixelFantasy.Player;
using PixelFantasy.Systems;
namespace PixelFantasy.World;

// One reusable projectile; its hit is resolved only on arrival, never when launched.
public partial class AetherBolt : Node2D
{
    private Vector2 _from,_to;
    private Texture2D _orb,_arrow,_chargedOrb,_chargedArrow;
    public override void _Ready(){_chargedOrb=GD.Load<Texture2D>("res://assets/sprites/combat/charged_orb.svg");_chargedArrow=GD.Load<Texture2D>("res://assets/sprites/combat/charged_arrow.svg");TextureFilter=TextureFilterEnum.Nearest;_orb=GD.Load<Texture2D>("res://assets/sprites/combat/aether_orb.svg");_arrow=GD.Load<Texture2D>("res://assets/sprites/combat/arrow.svg");}
    private float _progress;
    private Action _hit;
    private Color _color;
    private bool _charged;
    private Node2D _target;
    private PlayerController _shooter;
    private const float TargetRadius=8;
    public static bool SweptHit(Vector2 from,Vector2 to,Vector2 target,float radius)
    {
        Vector2 segment=to-from;
        float length=segment.LengthSquared();
        float t=length<=0?0:Mathf.Clamp((target-from).Dot(segment)/length,0,1);
        return (from+segment*t).DistanceSquaredTo(target)<=radius*radius;
    }
    public bool InFlight=>_hit!=null;
    public void Launch(Vector2 from,Vector2 to,Color color,Action hit,bool charged=false)
    {
        _target=null;_shooter=null;_charged=charged;_from=from;_to=to;_color=color;_hit=hit;_progress=0;GlobalPosition=from;Show();QueueRedraw();
    }
    public void LaunchAt(PlayerController shooter,Node2D target,AetherStyle style,Action hit,bool charged=false)
    {
        var offset=new Vector2(0,-8);
        Launch(shooter.GlobalPosition+offset,target.GlobalPosition+offset,
            style==AetherStyle.Bow?new Color("F6D889"):new Color("75B7B7"),hit,charged);
        _target=target;_shooter=shooter;
    }
    public void Cancel(){_hit=null;_target=null;_shooter=null;Hide();}
    public void Advance(double delta)
    {
        if(!InFlight||!double.IsFinite(delta)||delta<=0)return;
        _progress=Mathf.Min(1,_progress+(float)delta*(_color.R>_color.B?320:220)/Mathf.Max(8,_from.DistanceTo(_to)));
        Vector2 previous=GlobalPosition;
        Vector2 next=_from.Lerp(_to,_progress);
        if(_target!=null)
        {
            if(!GodotObject.IsInstanceValid(_target)||!GodotObject.IsInstanceValid(_shooter)){Cancel();return;}
            var exclude=new Godot.Collections.Array<Rid>{_shooter.GetRid()};
            if(_target is CollisionObject2D collider)exclude.Add(collider.GetRid());
            if(previous.DistanceSquaredTo(next)>.0001f &&
                GetWorld2D().DirectSpaceState.IntersectRay(PhysicsRayQueryParameters2D.Create(previous,next,1,exclude)).Count>0)
            {Cancel();return;}
            // The collision centre travels with the creature. Sweep each segment; no teleport or homing.
            if(SweptHit(previous,next,_target.GlobalPosition+new Vector2(0,-8),TargetRadius))
            {GlobalPosition=next;var hit=_hit;Cancel();hit();return;}
            if(_progress>=1){Cancel();return;}
        }
        GlobalPosition=next;QueueRedraw();
        if(_progress>=1){var hit=_hit;Cancel();hit();}
    }
    public override void _Draw()
    {
        var trail=(_from-_to).Normalized()*9;
        DrawLine(trail,Vector2.Zero,_color,_charged?4:2);
        if(_charged)DrawArc(Vector2.Zero,8,0,Mathf.Tau,16,_color,1,false);
        if(_color.R>_color.B&&_arrow!=null)
        {
            DrawSetTransform(Vector2.Zero,(_to-_from).Angle(),Vector2.One);
            DrawTextureRect(_charged?_chargedArrow:_arrow,_charged?new Rect2(-21,-6,24,12):new Rect2(-12,-4,16,8),false);
            DrawSetTransform(Vector2.Zero,0,Vector2.One);
        }
        else if(_orb!=null)DrawTextureRect(_charged?_chargedOrb:_orb,_charged?new Rect2(-10,-10,20,20):new Rect2(-6,-6,12,12),false,Colors.White);
    }
}

