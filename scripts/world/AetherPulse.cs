using Godot;
using PixelFantasy.Player;
using PixelFantasy.Systems;
namespace PixelFantasy.World;

// Directional, range-limited spell; terrain blocks the pulse. Presentation node has no hit logic.
public partial class AetherPulse : Node2D
{
    public const float Reach=62,Duration=.36f;
    public Vector2 End {get;set;}
    private float _age;
    private bool _reduced;
    private Texture2D _impact;
    public override void _Ready(){ZIndex=6;TextureFilter=TextureFilterEnum.Nearest;_impact=GD.Load<Texture2D>("res://assets/sprites/combat/aether_impact.svg");_reduced=GetNode<PreferenceSession>("/root/PreferenceSession").Current.ReducedMotion;}
    public static bool CanReach(PlayerController player,Node2D target)
    {
        return CanReach(player,target,Reach);
    }
    public static bool CanReach(PlayerController player,Node2D target,float range,bool directional=true)
    {
        Vector2 offset=target.GlobalPosition-player.GlobalPosition;
        if(offset.Length()>range||(directional&&!offset.IsZeroApprox()&&player.FacingDirection.Dot(offset.Normalized())<.35f))return false;
        if(offset.IsZeroApprox())return true;
        var exclude=new Godot.Collections.Array<Rid>{player.GetRid()};
        if(target is CollisionObject2D collider)exclude.Add(collider.GetRid());
        var query=PhysicsRayQueryParameters2D.Create(player.GlobalPosition,target.GlobalPosition,1,exclude);
        return player.GetWorld2D().DirectSpaceState.IntersectRay(query).Count==0;
    }
    public override void _Process(double delta){_age+=(float)delta;if(_age>=Duration)QueueFree();else QueueRedraw();}
    public override void _Draw()
    {
        float t=_age/Duration;var c=new Color(.45f,.94f,.92f,1-t);
        DrawLine(Vector2.Zero,End,new Color(.20f,.45f,.47f,(1-t)*.7f),5);
        DrawLine(Vector2.Zero,End,c,3);
        DrawLine(Vector2.Zero,End,new Color(.87f,.96f,.92f,1-t),1);
        if(_impact!=null)DrawTextureRect(_impact,new Rect2(End-new Vector2(12,12),new Vector2(24,24)),false,new Color(1,1,1,1-t));
        for(int i=0;i<8;i++)
        {
            float a=Mathf.Tau*i/8;Vector2 p=End+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*(_reduced?7:5+12*t);
            DrawRect(new Rect2(p.Round(),new Vector2(2,2)),c);
        }
    }
}
