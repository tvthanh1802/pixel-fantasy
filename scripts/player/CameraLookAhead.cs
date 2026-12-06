using Godot;
using PixelFantasy.Systems;

namespace PixelFantasy.Player;

// World-space pixel camera: only rendering moves in integer pixels; physics stays continuous.
// Never use Camera2D.Offset for look-ahead because it bypasses camera limits.
public partial class CameraLookAhead : Node
{
    private Camera2D _camera;
    private PlayerController _player;
    private PreferenceSession _prefs;
    private Vector2 _lead, _appliedLead;
    private CombatModel _combat;
    private int _lastHealth;
    private float _hitTime;
    public const float HitDuration=.18f;
    public static Vector2 HitKick(float remaining)=>new(0,-2*Mathf.Clamp(remaining/HitDuration,0,1));
    public const float MaxLead=8;
    public static Vector2 EaseLead(Vector2 current, Vector2 target, double delta) =>
        current.Lerp(target, 1f-Mathf.Exp(-9f*(float)System.Math.Max(0,delta)));
    public Vector2 Lead => _appliedLead;
    public static Vector2 SnapPosition(Vector2 playerPosition, Vector2 lead) => (playerPosition + lead).Round();
    public static Vector2 PixelTarget(Vector2 playerPosition, Vector2 lead) => SnapPosition(playerPosition, lead);
    public override void _Ready()
    {
        _camera=GetParent<Camera2D>();
        _player=_camera.GetParent<PlayerController>();
        _prefs=GetNode<PreferenceSession>("/root/PreferenceSession");
        _combat=GetNodeOrNull<CombatSession>("/root/CombatSession")?.State;
        _lastHealth=_combat?.Health??0;
        // Run after MoveAndSlide; top-level prevents fractional parent motion from
        // affecting the camera between physics ticks. Initialize before enabling it.
        StopSmoothing();
        ProcessPhysicsPriority=_player.ProcessPhysicsPriority+1;
        SyncCamera();
    }
    public override void _PhysicsProcess(double delta)
    {
        if(_combat!=null){if(_combat.Health<_lastHealth)_hitTime=HitDuration;_lastHealth=_combat.Health;}
        if(_prefs.Current.ReducedMotion){_hitTime=0;_lead=_appliedLead=Vector2.Zero;SyncCamera();return;}
        Vector2 velocity=_player.GetRealVelocity();
        Vector2 target=!_player.InputLocked&&velocity.LengthSquared()>4?velocity.Normalized()*(_player.IsDodging?MaxLead*.5f:MaxLead):Vector2.Zero;
        _lead=EaseLead(_lead,target,delta);
        if(target.IsZeroApprox()&&_lead.LengthSquared()<.25f)_lead=Vector2.Zero;
        _hitTime=Mathf.Max(0,_hitTime-(float)delta);
        _appliedLead=(_lead+HitKick(_hitTime)).LimitLength(MaxLead);
        SyncCamera();
    }
    private void StopSmoothing()
    {
        _camera.TopLevel=true;
        _camera.ProcessCallback=Camera2D.Camera2DProcessCallback.Physics;
        _camera.PositionSmoothingEnabled=false;
        _camera.Offset=Vector2.Zero;
    }

    // Also used immediately after a scripted teleport, before rendering.
    public void SyncCamera()
    {
        _camera.GlobalPosition=SnapPosition(_player.GlobalPosition,_appliedLead);
        if(_camera.Enabled) _camera.ForceUpdateScroll();
    }
}
