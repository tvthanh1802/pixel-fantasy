using System;

namespace PixelFantasy.Systems;

// Session-only encounter. Numbers are playtest hypotheses.
public sealed class CombatModel
{
    public const int MaxHealth = 5;
    public const int SlimeMaxHealth = 3;
    public const double AttackInterval = 0.45;
    public const double WardBlockInterval = 0.5;
    public const double HitInterval = 1.0;
    public const double PulseInterval=3.0;
    public double PulseCooldown {get;private set;}
    public const double DodgeDuration=.20,DodgeInterval=2,WardInterval=6;
    public double DodgeRemaining {get;private set;}
    public double DodgeCooldown {get;private set;}
    public double WardRemaining {get;private set;}
    public double WardCooldown {get;private set;}
    public bool CanDodge=>!NeedsRetreat&&DodgeCooldown<=0;
    public bool CanWard=>!NeedsRetreat&&WardCooldown<=0;
    internal Func<int> WardBonus {get;set;}
    public bool TryDodge()
    {
        if(!CanDodge)return false;
        DodgeRemaining=DodgeDuration;DodgeCooldown=DodgeInterval;return true;
    }
    public bool TryWard()
    {
        if(!CanWard)return false;
        WardRemaining=2+.5*Math.Clamp(WardBonus?.Invoke()??0,0,2);WardCooldown=WardInterval;return true;
    }
    public void ClearDefense(){DodgeRemaining=WardRemaining=0;}
    private void ResetDefense(){ClearDefense();DodgeCooldown=WardCooldown=0;}
    public event Action HitLanded;
    public bool CanPulse=>!NeedsRetreat&&AttackCooldown<=0&&PulseCooldown<=0&&DodgeRemaining<=0;
    public int Health { get; private set; } = MaxHealth;
    public int SlimeHealth { get; private set; } = SlimeMaxHealth;
    public double AttackCooldown { get; private set; }
    public double HitCooldown { get; private set; }
    public bool IsDefeated => SlimeHealth == 0;
    public bool NeedsRetreat => Health == 0;

    internal void Restore(int health, int slimeHealth)
    {
        Health = health;
        SlimeHealth = slimeHealth;
        AttackCooldown = HitCooldown = PulseCooldown = 0;ResetDefense();
    }

    public void Tick(double delta)
    {
        if (!double.IsFinite(delta) || delta <= 0) return;
        AttackCooldown = Math.Max(0, AttackCooldown - delta);
        HitCooldown = Math.Max(0, HitCooldown - delta);
        PulseCooldown = Math.Max(0, PulseCooldown - delta);
        DodgeRemaining=Math.Max(0,DodgeRemaining-delta);DodgeCooldown=Math.Max(0,DodgeCooldown-delta);
        WardRemaining=Math.Max(0,WardRemaining-delta);WardCooldown=Math.Max(0,WardCooldown-delta);
    }

    public bool TryAttackAction(bool pulse=false)
    {
        if (NeedsRetreat || DodgeRemaining>0 || AttackCooldown > 0 || (pulse&&PulseCooldown>0)) return false;
        if(pulse)PulseCooldown=PulseInterval;
        AttackCooldown = AttackInterval;return true;
    }
    public bool TrySwing(bool inReach,bool pulse=false)
    {
        if(pulse&&(!inReach||IsDefeated))return false;
        if(!TryAttackAction(pulse))return false;
        if (inReach && !IsDefeated){SlimeHealth--;HitLanded?.Invoke();}
        return true;
    }

    public bool TryContact()
    {
        if(IsDefeated)return false;return TryDamage();
    }
    public bool TryDamage()
    {
        if (NeedsRetreat || HitCooldown > 0 || DodgeRemaining>0) return false;
        if(WardRemaining>0){WardRemaining=0;HitCooldown=WardBlockInterval;return false;}
        Health--;
        HitCooldown = HitInterval;
        return true;
    }

    internal int Heal(int amount)
    {
        if (NeedsRetreat || amount <= 0) return 0;
        int gained = Math.Min(MaxHealth - Health, amount);
        Health += gained;
        return gained;
    }

    public void Rest()
    {
        Health = MaxHealth;
        HitCooldown = 0;
        AttackCooldown = PulseCooldown = 0;ResetDefense();
    }
}
