using Godot;
using PixelFantasy.Core;
using PixelFantasy.Systems;

namespace PixelFantasy.Player;

public partial class PlayerController : CharacterBody2D
{
    private PlayerAnimation _animation;
    private ProfileSession _profile;
    private string _outfit, _gender;
    private CharacterAppearance _appearance;
    private double _dodgeTime;
    private Vector2 _dodgeDirection;
    public bool IsDodging=>_dodgeTime>0;
    public double DodgeRemaining=>_dodgeTime;
    public void BeginDodge()
    {
        _dodgeDirection=(MoveDirection.IsZeroApprox()?FacingDirection:MoveDirection).Normalized();
        _dodgeTime=CombatModel.DodgeDuration;
    }
    private float _moveSpeed = 80.0f;

    [Export(PropertyHint.Range, "0,400,1,or_greater")]
    public float MoveSpeed
    {
        get => _moveSpeed;
        set
        {
            if (float.IsFinite(value) && value >= 0.0f)
            {
                _moveSpeed = value;
            }
        }
    }

    public Vector2 MoveDirection { get; private set; }
    public Vector2 FacingDirection { get; private set; } = Vector2.Down;
    private bool _inputLocked;
    public Vector2 TouchDirection {get;private set;}
    public bool InputLocked
    {
        get=>_inputLocked;
        set{_inputLocked=value;if(value)TouchDirection=Vector2.Zero;}
    }
    public void SetTouchDirection(Vector2 direction)
    {
        TouchDirection=!_inputLocked&&!GetTree().Paused&&direction.IsFinite()?direction.LimitLength():Vector2.Zero;
    }
    public bool IsMoving => !MoveDirection.IsZeroApprox();

    public override void _Ready()
    {
        _animation = GetNode<PlayerAnimation>("AnimatedSprite2D");
        _profile=GetNodeOrNull<ProfileSession>("/root/ProfileSession");
        if(_profile!=null){_outfit=_profile.Outfit;_gender=_profile.Gender;_appearance=_profile.Appearance;_animation.SpriteFrames=ProfileSession.Frames(_outfit,_gender,_appearance);_profile.Changed+=RefreshOutfit;}
    }

    private void RefreshOutfit()
    {
        if(_outfit==_profile.Outfit&&_gender==_profile.Gender&&_appearance==_profile.Appearance)return;
        _outfit=_profile.Outfit;_gender=_profile.Gender;_appearance=_profile.Appearance;_animation.SpriteFrames=ProfileSession.Frames(_outfit,_gender,_appearance);_animation.UpdatePose(FacingDirection,IsMoving);
    }
    public override void _ExitTree(){if(_profile!=null)_profile.Changed-=RefreshOutfit;}

    public override void _PhysicsProcess(double delta)
    {
        if(InputLocked)_dodgeTime=0;
        bool dodging=IsDodging;
        MoveDirection = dodging?_dodgeDirection:InputLocked ? Vector2.Zero : Input.GetVector(
            InputActions.MoveLeft, InputActions.MoveRight,
            InputActions.MoveUp, InputActions.MoveDown);
        if(!dodging&&!InputLocked)MoveDirection=(MoveDirection+TouchDirection).LimitLength();

        if (IsMoving)
        {
            FacingDirection = MoveDirection;
        }

        Velocity = MoveDirection * (dodging?190:MoveSpeed);
        if(dodging)_dodgeTime=System.Math.Max(0,_dodgeTime-delta);
        MoveAndSlide();
        _animation.UpdatePose(FacingDirection, GetRealVelocity().LengthSquared() > 0.01f);
    }

    public override void _Notification(int what)
    {
        if (what == NotificationPaused)
        {
            TouchDirection=Vector2.Zero;
            MoveDirection = Vector2.Zero;
            Velocity = Vector2.Zero;
        }
    }
}
