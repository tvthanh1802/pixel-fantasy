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
    private CombatSpriteSheet _projectileFrames; private PreferenceSession _prefs;
    public override void _Ready(){_projectileFrames=CombatSpriteSheet.Load("res://assets/sprites/combat/projectile_frames.png",32,4);_prefs=GetNode<PreferenceSession>("/root/PreferenceSession");_chargedOrb=RuntimeTextureCache.Load("res://assets/sprites/combat/charged_orb.svg");_chargedArrow=RuntimeTextureCache.Load("res://assets/sprites/combat/charged_arrow.svg");TextureFilter=TextureFilterEnum.Nearest;_orb=RuntimeTextureCache.Load("res://assets/sprites/combat/aether_orb.svg");_arrow=RuntimeTextureCache.Load("res://assets/sprites/combat/arrow.svg");}
    private float _progress;
    private Action _hit;
    private Color _color;
    private bool _charged;
    private Node2D _target;
    private PlayerController _shooter;
    private const float TargetRadius=8;
    public static bool SweptHit(Vector2 from,Vector2 to,Vector2 target,float radius)
    {
        return TrySweptContact(from,to,target,radius,out _);
    }
    // Earliest intersection, not merely end-of-tick overlap.
    public static bool TrySweptContact(Vector2 from,Vector2 to,Vector2 target,float radius,out Vector2 contact)
    {
        contact=from;
        Vector2 segment=to-from, offset=from-target;
        float c=offset.LengthSquared()-radius*radius;
        if(c<=0)return true;
        float a=segment.LengthSquared();if(a<=0)return false;
        float b=offset.Dot(segment), disc=b*b-a*c;
        if(disc<0)return false;
        float t=(-b-Mathf.Sqrt(disc))/a;
        if(t<0||t>1)return false;
        contact=from+segment*t;return true;
    }
    public bool InFlight=>_hit!=null;
    public void Launch(Vector2 from,Vector2 to,Color color,Action hit,bool charged=false)
    {
        _target=null;_shooter=null;_charged=charged;_from=from;_to=to;_color=color;_hit=hit;_progress=0;GlobalPosition=from;Show();QueueRedraw();
        if(InFlight)GetParent()?.GetNodeOrNull<WorldAudio>("WorldAudio")?.EmitWeaponRelease(color.R>color.B?AetherStyle.Bow:AetherStyle.Staff);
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
            Vector2 limit=next;bool blocked=false;
            if(previous.DistanceSquaredTo(next)>.0001f)
            {
                var wall=GetWorld2D().DirectSpaceState.IntersectRay(PhysicsRayQueryParameters2D.Create(previous,next,1,exclude));
                if(wall.Count>0){limit=(Vector2)wall["position"];blocked=true;}
            }
            // A target in front of a wall may be hit; anything behind it may not.
            if(TrySweptContact(previous,limit,_target.GlobalPosition+new Vector2(0,-8),TargetRadius,out Vector2 contact)
                && (!blocked||contact.DistanceSquaredTo(limit)>.001f))
            {GlobalPosition=contact;var hit=_hit;Cancel();hit();return;}
            if(blocked){Cancel();return;}
            if(_progress>=1){Cancel();return;}
        }
        GlobalPosition=next;QueueRedraw();
        if(_progress>=1){var hit=_hit;Cancel();hit();}
    }
    public override void _Draw()
    {
        if(_projectileFrames!=null)
        {
            bool bow=_color.R>_color.B;
            int row=bow?(_charged?1:0):(_charged?3:2);
            int frame=CombatSpriteSheet.ProgressFrame(_progress,_prefs.Current.ReducedMotion,0);
            if(bow)DrawSetTransform(Vector2.Zero,(_to-_from).Angle(),Vector2.One);
            DrawTexture(_projectileFrames.GetFrame(row,frame),new Vector2(-16,-16));
            if(bow)DrawSetTransform(Vector2.Zero,0,Vector2.One);
            return;
        }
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
