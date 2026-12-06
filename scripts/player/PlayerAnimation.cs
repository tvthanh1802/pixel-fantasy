using Godot;

namespace PixelFantasy.Player;

// Presentation only: physics retains ownership of movement and facing.
public partial class PlayerAnimation : AnimatedSprite2D
{
    private PixelFantasy.Systems.PreferenceSession _prefs;
    private Vector2 _anchor;
    private float _actionTime;
    private Vector2 _actionDirection;
    // Intern the sixteen animation names once, not on every physics tick.
    private static readonly StringName[] IdleNames = CreateNames("idle");
    private static readonly StringName[] WalkNames = CreateNames("walk");

    private static StringName[] CreateNames(string mode)
    {
        string[] directions = { "down", "left", "right", "up", "down_left", "down_right", "up_left", "up_right" };
        var names = new StringName[directions.Length];
        for (int i = 0; i < names.Length; i++) names[i] = new StringName(mode + "_" + directions[i]);
        return names;
    }
    public override void _Ready()
    {
        _anchor=Position;_prefs=GetNodeOrNull<PixelFantasy.Systems.PreferenceSession>("/root/PreferenceSession");
        UpdatePose(Vector2.Down, false);
    }

    public void PlayAction(Vector2 direction)
    {
        _actionTime=.16f;
        _actionDirection=direction;
        Position=_prefs?.Current.ReducedMotion==true?_anchor:_anchor+direction.Round();
    }
    public override void _Process(double delta)
    {
        if(_actionTime<=0)return;
        _actionTime=Mathf.Max(0,_actionTime-(float)delta);
        if(_actionTime<=0||_prefs?.Current.ReducedMotion==true)Position=_anchor;
        else Position=_anchor+(_actionDirection*2*Mathf.Sin(Mathf.Pi*_actionTime/.16f)).Round();
    }

    public static StringName ResolveAnimation(Vector2 facing, bool moving)
    {
        float x=Mathf.Abs(facing.X), y=Mathf.Abs(facing.Y);
        int direction;
        if (x > 0.001f && y > 0.001f && Mathf.Min(x,y) >= Mathf.Max(x,y)*0.41421356f)
            direction = (facing.Y < 0 ? 6 : 4) + (facing.X < 0 ? 0 : 1);
        else
            direction = x > y ? (facing.X < 0 ? 1 : 2) : (facing.Y < 0 ? 3 : 0);
        return (moving ? WalkNames : IdleNames)[direction];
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
