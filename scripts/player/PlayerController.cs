using Godot;
using PixelFantasy.Core;

namespace PixelFantasy.Player;

public partial class PlayerController : CharacterBody2D
{
    private PlayerAnimation _animation;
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
    public bool InputLocked { get; set; }
    public bool IsMoving => !MoveDirection.IsZeroApprox();

    public override void _Ready()
    {
        _animation = GetNode<PlayerAnimation>("AnimatedSprite2D");
    }

    public override void _PhysicsProcess(double delta)
    {
        MoveDirection = InputLocked ? Vector2.Zero : Input.GetVector(
            InputActions.MoveLeft, InputActions.MoveRight,
            InputActions.MoveUp, InputActions.MoveDown);

        if (IsMoving)
        {
            FacingDirection = MoveDirection;
        }

        Velocity = MoveDirection * MoveSpeed;
        MoveAndSlide();
        _animation.UpdatePose(FacingDirection, GetRealVelocity().LengthSquared() > 0.01f);
    }

    public override void _Notification(int what)
    {
        if (what == NotificationPaused)
        {
            MoveDirection = Vector2.Zero;
            Velocity = Vector2.Zero;
        }
    }
}
