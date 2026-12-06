using System;

namespace PixelFantasy.Systems;

// Session-only encounter. Numbers are playtest hypotheses.
public sealed class CombatModel
{
    public const int MaxHealth = 5;
    public CombatActionClock Action { get; } = new();
    public AetherStyle FieldStyle { get; private set; }
    public bool SetFieldStyle(AetherStyle style)
    {
        if(!Enum.IsDefined(style)||Action.Active)return false;
        CancelCharge();ResetCombo();FieldStyle=style;return true;
    }
    public const double MaxStamina=100;
    public double Stamina {get;private set;}=MaxStamina;
    public bool EncounterStamina {get;private set;}
    public void SetEncounterStamina(bool enabled){EncounterStamina=enabled;Stamina=MaxStamina;}
    public static double AttackCost(AetherStyle style,bool charged)=> (style switch{AetherStyle.Bow=>12,AetherStyle.Staff=>22,_=>10})+(charged?12:0);
    private bool Spend(double amount){if(!EncounterStamina)return true;if(Stamina<amount)return false;Stamina-=amount;return true;}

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
    public bool CanDodge=>!NeedsRetreat&&DodgeCooldown<=0&&(!EncounterStamina||Stamina>=20);
    public bool CanWard=>!NeedsRetreat&&WardCooldown<=0&&(!EncounterStamina||Stamina>=18);
    internal Func<int> WardBonus {get;set;}
    public bool TryDodge()
    {
        if(!CanDodge||!Spend(20))return false;
        Action.Cancel();CancelCharge();ResetCombo();DodgeRemaining=DodgeDuration;DodgeCooldown=DodgeInterval;return true;
    }
    public bool TryWard()
    {
        if(!CanWard||!Spend(18))return false;
        WardRemaining=2+.5*Math.Clamp(WardBonus?.Invoke()??0,0,2);WardCooldown=WardInterval;return true;
    }
    public void ClearDefense(){Action.Cancel();DodgeRemaining=WardRemaining=0;CancelCharge();ResetCombo();}
    private void ResetDefense(){ClearDefense();DodgeCooldown=WardCooldown=0;}
    public event System.Action HitLanded;
    public bool CanPulse=>!Action.Active&&(!EncounterStamina||Stamina>=AttackCost(AetherStyle.Staff,false))&&!Charging&&!NeedsRetreat&&AttackCooldown<=0&&PulseCooldown<=0&&DodgeRemaining<=0;
    public int Health { get; private set; } = MaxHealth;
    public int SlimeHealth { get; private set; } = SlimeMaxHealth;
    public double AttackCooldown { get; private set; }
    public double LastAttackInterval { get; private set; } = AttackInterval;
    public int ComboStep { get; private set; }
    public const double ComboWindow=.85;
    public const double ChargeDuration=.65;
    public AetherStyle ChargeStyle {get;private set;}
    public double RequiredCharge=>ChargeStyle switch{AetherStyle.Bow=>.8,AetherStyle.Staff=>1.0,_=>ChargeDuration};
    public double ChargeTime {get;private set;}
    public bool Charging {get;private set;}
    public bool BeginCharge(AetherStyle style=AetherStyle.Blade){if(!Enum.IsDefined(style)||Action.Active||(EncounterStamina&&Stamina<AttackCost(style,true))||NeedsRetreat||DodgeRemaining>0||AttackCooldown>0||Charging||(style==AetherStyle.Staff&&PulseCooldown>0))return false;ChargeStyle=style;Charging=true;ChargeTime=0;return true;}
    public void CancelCharge(){Charging=false;ChargeTime=0;}
    public bool ReleaseCharge(){bool ready=Charging&&ChargeTime>=RequiredCharge;CancelCharge();return ready;}
    private double _comboRemaining;
    private AetherStyle _comboStyle;
    public void ResetCombo(){ComboStep=0;_comboRemaining=0;}
    public double HitCooldown { get; private set; }
    public bool IsDefeated => SlimeHealth == 0;
    public bool NeedsRetreat => Health == 0;

    internal void Restore(int health, int slimeHealth)
    {
        Stamina=MaxStamina;FieldStyle=AetherStyle.Blade;
        Health = health;
        SlimeHealth = slimeHealth;
        AttackCooldown = HitCooldown = PulseCooldown = 0;ResetDefense();
    }

    public void Tick(double delta)
    {
        if (!double.IsFinite(delta) || delta <= 0) return;
        if(EncounterStamina&&!Charging)Stamina=Math.Min(MaxStamina,Stamina+18*Math.Max(0,delta-Math.Max(AttackCooldown,DodgeRemaining)));
        AttackCooldown = Math.Max(0, AttackCooldown - delta);
        if(Charging)ChargeTime=Math.Min(RequiredCharge,ChargeTime+delta);
        _comboRemaining=Math.Max(0,_comboRemaining-delta);
        if(_comboRemaining<=0)ResetCombo();
        HitCooldown = Math.Max(0, HitCooldown - delta);
        PulseCooldown = Math.Max(0, PulseCooldown - delta);
        DodgeRemaining=Math.Max(0,DodgeRemaining-delta);DodgeCooldown=Math.Max(0,DodgeCooldown-delta);
        WardRemaining=Math.Max(0,WardRemaining-delta);WardCooldown=Math.Max(0,WardCooldown-delta);
    }

    public bool TryAttackAction(bool pulse=false,AetherStyle style=AetherStyle.Blade,bool charged=false)
    {
        if (!Enum.IsDefined(style) || Action.Active || Charging || NeedsRetreat || DodgeRemaining>0 || AttackCooldown > 0 || (pulse&&PulseCooldown>0)) return false;
        if(!Spend(AttackCost(style,charged)))return false;
        if(pulse||style==AetherStyle.Staff)
        {
            ResetCombo();
            if(pulse)PulseCooldown=PulseInterval;
        }
        else
        {
            int max=style==AetherStyle.Bow?2:3;
            ComboStep=_comboRemaining>0&&_comboStyle==style?ComboStep%max+1:1;
            _comboStyle=style;_comboRemaining=ComboWindow;
        }
        // A short middle strike rewards timing; the finisher returns to baseline.
        AttackCooldown = style==AetherStyle.Blade&&ComboStep==2?.40:EncounterStamina&&style==AetherStyle.Bow?.60:AttackInterval;
        if(charged){AttackCooldown=style==AetherStyle.Staff?1.0:.75;ResetCombo();}LastAttackInterval=AttackCooldown;return true;
    }
    public bool TrySwing(bool inReach,bool pulse=false,bool charged=false)
    {
        if(pulse&&(!inReach||IsDefeated))return false;
        if(!TryAttackAction(pulse,AetherStyle.Blade,charged&&!pulse))return false;
        if (inReach && !IsDefeated) ResolveSlimeHit(charged&&!pulse?2:1);
        else ResetCombo();
        return true;
    }

    // Damage resolution separated from action authorization for animation contact and projectile arrival.
    public bool ResolveSlimeHit(int damage)
    {
        if (damage <= 0 || IsDefeated || NeedsRetreat) return false;
        SlimeHealth = Math.Max(0, SlimeHealth - damage);
        HitLanded?.Invoke();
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
        Action.Cancel();CancelCharge();ResetCombo();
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
        Stamina=MaxStamina;
        HitCooldown = 0;
        AttackCooldown = PulseCooldown = 0;ResetDefense();
    }
}

