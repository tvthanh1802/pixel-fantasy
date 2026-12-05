using System;

namespace PixelFantasy.Systems;

// Session-only encounter. Numbers are playtest hypotheses.
public sealed class CombatModel
{
    public const int MaxHealth = 5;
    public const int SlimeMaxHealth = 3;
    public const double AttackInterval = 0.45;
    public const double HitInterval = 1.0;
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
        AttackCooldown = HitCooldown = 0;
    }

    public void Tick(double delta)
    {
        if (!double.IsFinite(delta) || delta <= 0) return;
        AttackCooldown = Math.Max(0, AttackCooldown - delta);
        HitCooldown = Math.Max(0, HitCooldown - delta);
    }

    public bool TryAttackAction()
    {
        if (NeedsRetreat || AttackCooldown > 0) return false;
        AttackCooldown = AttackInterval;return true;
    }
    public bool TrySwing(bool inReach)
    {
        if(!TryAttackAction())return false;
        if (inReach && !IsDefeated) SlimeHealth--;
        return true;
    }

    public bool TryContact()
    {
        if(IsDefeated)return false;return TryDamage();
    }
    public bool TryDamage()
    {
        if (NeedsRetreat || HitCooldown > 0) return false;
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
        AttackCooldown = 0;
    }
}
