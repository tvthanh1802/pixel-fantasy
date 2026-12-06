using Godot;
using PixelFantasy.Systems;

namespace PixelFantasy.Player;

// Small integer-pixel lead via camera position (not Offset, which bypasses camera limits).
public partial class CameraLookAhead : Node
{
    private Camera2D _camera;
    private PlayerController _player;
    private PreferenceSession _prefs;
    private Vector2 _lead;
    private CombatModel _combat;
    private int _lastHealth;
    private float _hitTime;
    public const float HitDuration=.18f;
    public static Vector2 HitKick(float remaining)=>new(0,-2*Mathf.Clamp(remaining/HitDuration,0,1));
    public const float MaxLead=8;
    public static Vector2 EaseLead(Vector2 current, Vector2 target, double delta) =>
        current.Lerp(target, 1f-Mathf.Exp(-9f*(float)System.Math.Max(0,delta)));
    public Vector2 Lead => _camera?.Position??Vector2.Zero;
    public override void _Ready()
    {
        _camera=GetParent<Camera2D>();
        _player=_camera.GetParent<PlayerController>();
        _prefs=GetNode<PreferenceSession>("/root/PreferenceSession");
        _combat=GetNodeOrNull<CombatSession>("/root/CombatSession")?.State;
        _lastHealth=_combat?.Health??0;
    }
    public override void _PhysicsProcess(double delta)
    {
        if(_combat!=null){if(_combat.Health<_lastHealth)_hitTime=HitDuration;_lastHealth=_combat.Health;}
        if(_prefs.Current.ReducedMotion){_hitTime=0;_lead=Vector2.Zero;_camera.Position=Vector2.Zero;return;}
        Vector2 velocity=_player.GetRealVelocity();
        Vector2 target=!_player.InputLocked&&velocity.LengthSquared()>4?velocity.Normalized()*(_player.IsDodging?MaxLead*.5f:MaxLead):Vector2.Zero;
        _lead=EaseLead(_lead,target,delta);
        if(target.IsZeroApprox()&&_lead.LengthSquared()<.25f)_lead=Vector2.Zero;
        _hitTime=Mathf.Max(0,_hitTime-(float)delta);
        _camera.Position=(_lead+HitKick(_hitTime)).LimitLength(MaxLead).Round();
    }
}
