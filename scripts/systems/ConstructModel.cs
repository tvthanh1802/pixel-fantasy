using System;
using Godot;
namespace PixelFantasy.Systems;

public readonly record struct ConstructProgress(int Hits,bool Claimed);

// Ancient sentinel training encounter. Awakening and pulse timing are scene-local.
public sealed class ConstructModel
{
    public const int MaxHealth=4;
    public const double Windup=.9, Recovery=1.1;
    private ConstructProgress _progress;
    public int Health=>MaxHealth-_progress.Hits;
    public bool Defeated=>Health==0;
    public bool Recovering => _recovery > 0;
    public double RecoveryProgress=>Recovering?Math.Clamp(1-_recovery/Math.Max(_recoveryDuration,.001),0,1):0;
    public bool Claimed=>_progress.Claimed;
    public bool Awake{get;private set;}
    public double Charge{get;private set;}
    private double _recovery,_recoveryDuration;
    public event Action Changed;
    public event Action HitLanded;
    public ConstructProgress Capture()=>_progress;
    public static bool Valid(ConstructProgress p)=>p.Hits>=0&&p.Hits<=MaxHealth&&(!p.Claimed||p.Hits==MaxHealth);
    public bool Awaken(){if(Awake||Defeated)return false;Awake=true;Charge=0;_recovery=0;Changed?.Invoke();return true;}
    public void Sleep(){Awake=false;Charge=0;_recovery=0;Changed?.Invoke();}
    public bool Strike(CombatModel combat,bool inReach,bool pulse=false)
    {
        if(!Awake||Defeated||(pulse&&!inReach)||!combat.TryAttackAction(pulse))return false;
        if(inReach)ResolveStrike(1);
        return true;
    }
    public bool ResolveStrike(int damage, double interrupt = 0)
    {
        if (!Awake || Defeated || damage <= 0) return false;
        _progress = _progress with { Hits=Math.Min(MaxHealth,_progress.Hits+damage) };
        if (interrupt>0) { Charge=0; _recovery=Math.Max(_recovery,interrupt); _recoveryDuration=_recovery; }
        HitLanded?.Invoke();
        if(Defeated)Sleep();else Changed?.Invoke();
        return true;
    }
    public bool Tick(double dt,bool near,CombatModel combat)
    {
        if(!Awake||Defeated||!double.IsFinite(dt)||dt<=0)return false;
        if(_recovery>0){_recovery=Math.Max(0,_recovery-dt);return false;}
        if(Charge>0){Charge=Math.Max(0,Charge-dt);if(Charge==0){_recovery=_recoveryDuration=Recovery;return near&&combat.TryDamage();}return false;}
        if(near)Charge=Windup;
        return false;
    }
    public bool Claim(InventoryModel bag)
    {
        if(!Defeated||Claimed||bag==null)return false;
        var item=GD.Load<ItemDefinition>("res://resources/items/ancient_core.tres");
        var before=_progress;_progress=_progress with{Claimed=true};
        if(!bag.TryAdd(item,1)){_progress=before;return false;}
        Changed?.Invoke();return true;
    }
    internal void Restore(ConstructProgress p){_progress=p;Sleep();}
}


