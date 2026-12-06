using Godot;
using System;
namespace PixelFantasy.Systems;

public enum SlimeIntent { Rest, Pursue, Return, Patrol }

// Hysteresis prevents the slime oscillating between chasing and retreating at the detection edge.
public sealed class SlimeBehavior
{
    public const float DetectRadius=78,LeashRadius=110,ReleaseRadius=94;
    public const double Windup=.45, Recovery=.9;
    public const float StrikeRadius=18;
    private double _windup,_recovery,_recoveryDuration;
    public bool Telegraphing=>_windup>0;
    public bool Recovering=>_recovery>0;
    public double RecoveryProgress=>Recovering?Math.Clamp(1-_recovery/Math.Max(_recoveryDuration,.001),0,1):0;
    public float Charge=>Telegraphing?(float)(1-_windup/Windup):0;
    public bool TickStrike(double delta,float distance,bool pursuing)
    {
        if(!double.IsFinite(delta)||delta<=0)return false;
        if(!pursuing){_windup=0;_recovery=0;return false;}
        if(_windup>0)
        {
            _windup=Math.Max(0,_windup-delta);
            if(_windup>0)return false;
            _recovery=_recoveryDuration=Recovery;
            return distance<StrikeRadius;
        }
        _recovery=Math.Max(0,_recovery-delta);
        if(_recovery<=0&&distance<14)_windup=Windup;
        return false;
    }
    public void Interrupt(double recovery)
    {
        if (!double.IsFinite(recovery) || recovery <= 0) return;
        _windup=0;
        _recovery=Math.Max(_recovery,recovery);
        _recoveryDuration=_recovery;
    }
    private double _patrolClock;
    public Vector2 PatrolTarget(Vector2 home,Vector2 actor,Vector2 player,double delta,bool visible)
    {
        if(actor.DistanceTo(home)>=LeashRadius||Intent==SlimeIntent.Return&&actor.DistanceTo(home)>5)
        {Intent=SlimeIntent.Return;return home;}
        if(visible&&player.DistanceTo(home)<LeashRadius&&actor.DistanceTo(player)<(Intent==SlimeIntent.Pursue?ReleaseRadius:DetectRadius))
        {Intent=SlimeIntent.Pursue;return player;}
        if(Intent==SlimeIntent.Pursue||Intent==SlimeIntent.Return&&actor.DistanceTo(home)>4)
        {Intent=SlimeIntent.Return;return home;}
        Intent=SlimeIntent.Patrol;
        if(double.IsFinite(delta)&&delta>0)_patrolClock=(_patrolClock+delta)%8;
        return home+new Vector2((float)Math.Sin(_patrolClock*Math.PI/4)*18,0);
    }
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


