using Godot;
namespace PixelFantasy.Systems;

public enum SlimeIntent { Rest, Pursue, Return }

// Hysteresis prevents the slime oscillating between chasing and retreating at the detection edge.
public sealed class SlimeBehavior
{
    public const float DetectRadius=78,LeashRadius=110,ReleaseRadius=94;
    public SlimeIntent Intent {get;private set;}
    public Vector2 Target(Vector2 home,Vector2 actor,Vector2 player)
    {
        float distance=actor.DistanceTo(player),homeDistance=player.DistanceTo(home);
        if(homeDistance>=LeashRadius || actor.DistanceTo(home)>=LeashRadius)Intent=SlimeIntent.Return;
        else if(Intent==SlimeIntent.Return&&actor.DistanceTo(home)>5)Intent=SlimeIntent.Return;
        else if(distance<(Intent==SlimeIntent.Pursue?ReleaseRadius:DetectRadius))Intent=SlimeIntent.Pursue;
        else Intent=actor.DistanceTo(home)>4?SlimeIntent.Return:SlimeIntent.Rest;
        return Intent==SlimeIntent.Pursue?player:home;
    }
}
