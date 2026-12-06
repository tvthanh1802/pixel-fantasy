using Godot;
using PixelFantasy.Systems;
namespace PixelFantasy.Player;

// Presentation only: shield exactly follows the authoritative ward timer.
public partial class CombatWardVisual : Node2D
{
    private CombatModel _combat;
    private PreferenceSession _prefs;
    private Texture2D _texture,_chargeRune,_hurt,_dodge;
    private int _lastHealth;
    private float _hurtTime;
    private bool _wasActive;
    private float _phase;
    public override void _Ready()
    {
        _combat=GetNode<CombatSession>("/root/CombatSession").State;
        _prefs=GetNode<PreferenceSession>("/root/PreferenceSession");
        _texture=GD.Load<Texture2D>("res://assets/sprites/combat/ward.svg");
        _chargeRune=GD.Load<Texture2D>("res://assets/sprites/combat/charge_rune.svg");
        _hurt=GD.Load<Texture2D>("res://assets/sprites/combat/hurt_feedback.svg");
        _dodge=GD.Load<Texture2D>("res://assets/sprites/combat/dodge_trail.svg");
        _lastHealth=_combat.Health;
        TextureFilter=TextureFilterEnum.Nearest;
        ZIndex=2;
    }
    public override void _Process(double delta)
    {
        if(_combat.Health<_lastHealth)_hurtTime=.35f;
        _lastHealth=_combat.Health;
        bool active=_combat.WardRemaining>0||_combat.Charging||_combat.DodgeRemaining>0||_hurtTime>0;
        _hurtTime=Mathf.Max(0,_hurtTime-(float)delta);
        if(active)_phase=_prefs.Current.ReducedMotion?0:(_phase+(float)delta)%2;
        if(active||_wasActive)QueueRedraw();
        _wasActive=active;
    }
    public override void _Draw()
    {
        bool reduced=_prefs.Current.ReducedMotion;
        if(_combat.Charging&&_chargeRune!=null)
        {
            float progress=(float)(_combat.ChargeTime/_combat.RequiredCharge);
            DrawTextureRect(_chargeRune,new Rect2(-16,-24,32,32),false,new Color(1,1,1,.4f+.6f*progress));
        }
        if(_hurtTime>0&&_hurt!=null)DrawTextureRect(_hurt,new Rect2(-12,-25,24,24),false,new Color(1,1,1,reduced?1:_hurtTime/.35f));
        if(!reduced&&_combat.DodgeRemaining>0&&_dodge!=null)
        {
            var direction=GetParent<PlayerController>().FacingDirection;
            DrawSetTransform(-direction*9,direction.Angle(),Vector2.One);
            DrawTextureRect(_dodge,new Rect2(-24,-8,32,16),false);
            DrawSetTransform(Vector2.Zero,0,Vector2.One);
        }
        if(_combat.WardRemaining<=0||_texture==null)return;
        float alpha=_prefs.Current.ReducedMotion?.85f:.82f+.12f*Mathf.Sin(_phase*Mathf.Pi);
        DrawTextureRect(_texture,new Rect2(-23,-34,46,46),false,new Color(1,1,1,alpha));
    }
}
