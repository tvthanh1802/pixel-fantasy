using Godot;

namespace PixelFantasy.Player;

// Presentation only: physics retains ownership of movement and facing.
public partial class PlayerAnimation : AnimatedSprite2D
{
    public override void _Ready()
    {
        UpdatePose(Vector2.Down, false);
    }

    public static StringName ResolveAnimation(Vector2 facing, bool moving)
    {
        // Vertical wins exact diagonal ties, preventing ambiguous direction changes.
        string direction = Mathf.Abs(facing.X) > Mathf.Abs(facing.Y)
            ? (facing.X < 0.0f ? "left" : "right")
            : (facing.Y < 0.0f ? "up" : "down");
        return new StringName($"{(moving ? "walk" : "idle")}_{direction}");
    }

    public void UpdatePose(Vector2 facing, bool moving)
    {
        StringName next = ResolveAnimation(facing, moving);
        if (Animation != next || !IsPlaying())
        {
            Play(next);
        }
    }
}
