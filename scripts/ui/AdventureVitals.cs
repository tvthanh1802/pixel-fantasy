using Godot;
using PixelFantasy.Systems;
using L = PixelFantasy.Systems.LocaleText;

namespace PixelFantasy.UI;

public partial class AdventureVitals : Control
{
    private CombatModel _combat;
    private PreferenceSession _prefs;
    private PixelMeter _health, _recovery;
    private Label _healthLabel, _attackLabel;
    private int _lastHealth = -1;
    private string _lastLanguage, _lastAttack;
    private bool _combatRegion;

    public void Configure(CombatModel combat, PreferenceSession prefs)
    {
        _combat = combat;
        _prefs = prefs;
        MouseFilter = MouseFilterEnum.Ignore;
        _healthLabel = Caption("HealthLabel", 0, 0, 100);
        _health = Meter("Health", 0, 14, 100, new Color("e78a76"), CombatModel.MaxHealth);
        _attackLabel = Caption("AttackLabel", 111, 0, 88);
        _recovery = Meter("AttackRecovery", 111, 14, 88, new Color("78d8ca"), 1);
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
        label.AddThemeFontSizeOverride("font_size",10);
        label.AddThemeColorOverride("font_color",new Color("fbe3a6"));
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
        }
        _health.SetFraction((float)_combat.Health / CombatModel.MaxHealth,snap);
        if (_combatRegion)
        {
            float readiness = (float)(1 - _combat.AttackCooldown / CombatModel.AttackInterval);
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
