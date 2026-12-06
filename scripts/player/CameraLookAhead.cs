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
    public const float MaxLead=8;
    public static Vector2 EaseLead(Vector2 current, Vector2 target, double delta) =>
        current.Lerp(target, 1f-Mathf.Exp(-9f*(float)System.Math.Max(0,delta)));
    public Vector2 Lead => _camera?.Position??Vector2.Zero;
    public override void _Ready()
    {
        _camera=GetParent<Camera2D>();
        _player=_camera.GetParent<PlayerController>();
        _prefs=GetNode<PreferenceSession>("/root/PreferenceSession");
    }
    public override void _PhysicsProcess(double delta)
    {
        if(_prefs.Current.ReducedMotion){_lead=Vector2.Zero;_camera.Position=Vector2.Zero;return;}
        Vector2 velocity=_player.GetRealVelocity();
        Vector2 target=!_player.InputLocked&&velocity.LengthSquared()>4?velocity.Normalized()*(_player.IsDodging?MaxLead*.5f:MaxLead):Vector2.Zero;
        _lead=EaseLead(_lead,target,delta);
        if(target.IsZeroApprox()&&_lead.LengthSquared()<.25f)_lead=Vector2.Zero;
        _camera.Position=_lead.Round();
    }
}
