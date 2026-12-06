using Godot;
using PixelFantasy.Systems;
using L = PixelFantasy.Systems.LocaleText;

namespace PixelFantasy.UI;

public partial class AdventureVitals : Control
{
    private CombatModel _combat;
    private PreferenceSession _prefs;
    private PixelMeter _health, _recovery, _energy;
    private Label _healthLabel, _attackLabel;
    private int _lastHealth = -1;
    private string _lastLanguage, _lastAttack;
    private bool _combatRegion;

    public void Configure(CombatModel combat, PreferenceSession prefs)
    {
        _combat = combat;
        _prefs = prefs;
        MouseFilter = MouseFilterEnum.Ignore;
        _healthLabel = Caption("HealthLabel", 0, 0, 94);
        _health = Meter("Health", 0, 0, 94, new Color("e78a76"), CombatModel.MaxHealth);_health.Hearts=true;_health.Size=new Vector2(94,13);_healthLabel.Position=new Vector2(0,15);
        _energy = Meter("Energy",0,30,94,new Color("9bd77a"),1);
        _energy.TooltipText=L.T("Dodge energy (Shift)");
        _attackLabel = Caption("AttackLabel", 0, -23, 94);
        _recovery = Meter("AttackRecovery", 0, -9, 94, new Color("90be69"), 1);
        SetCombatRegion(false);
        Refresh(true);
    }

    public void SetCombatRegion(bool enabled)
    {
        _combatRegion = enabled;
        _attackLabel.Visible = _recovery.Visible = enabled;
        Refresh(true);
    }

    private Label Caption(string name, int x, int y, int width)
    {
        var label = new Label { Name = name, Position = new Vector2(x,y), Size = new Vector2(width,14),
            MouseFilter = MouseFilterEnum.Ignore, TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis };
        HubSkin.Caption(label,10);
        AddChild(label);
        return label;
    }

    private PixelMeter Meter(string name, int x, int y, int width, Color fill, int segments)
    {
        var meter = new PixelMeter { Name = name, Position = new Vector2(x,y), Size = new Vector2(width,8),
            Fill = fill, Segments = segments };
        AddChild(meter);
        return meter;
    }

    public override void _Process(double delta) => Refresh(false);

    public void Refresh(bool immediate)
    {
        if (_combat == null) return;
        bool snap = immediate || _prefs.Current.ReducedMotion;
        if (_lastHealth != _combat.Health || _lastLanguage != L.Language)
        {
            _lastHealth = _combat.Health;
            _healthLabel.Text = L.F("HP {0}/{1}",_combat.Health,CombatModel.MaxHealth);
            _healthLabel.AddThemeColorOverride("font_color",_combat.Health<=1?new Color("ff8975"):new Color("fbe3a6"));
        }
        _health.SetFraction((float)_combat.Health / CombatModel.MaxHealth,snap);
        _energy.TooltipText=_combat.EncounterStamina?L.T("Stamina"):L.T("Dodge energy (Shift)");
        _energy.SetFraction(!_combatRegion?1:_combat.NeedsRetreat?0:_combat.EncounterStamina?(float)(_combat.Stamina/CombatModel.MaxStamina):1-(float)(_combat.DodgeCooldown/CombatModel.DodgeInterval),true);
        if (_combatRegion)
        {
            float readiness = (float)(1 - _combat.AttackCooldown / _combat.LastAttackInterval);
            // The meter tracks authoritative cooldown directly, not an invented stamina resource.
            _recovery.SetFraction(_combat.NeedsRetreat ? 0 : readiness,true);
            string key = _combat.NeedsRetreat ? "Unavailable" : _combat.AttackCooldown > 0 ? "Recovering" : "Attack ready";
            if (_lastAttack != key || _lastLanguage != L.Language)
            {
                _lastAttack = key;
                _attackLabel.Text = L.T(key);
            }
        }
        _lastLanguage = L.Language;
    }
}

