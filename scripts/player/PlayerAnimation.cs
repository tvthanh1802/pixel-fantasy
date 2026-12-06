using Godot;

namespace PixelFantasy.Player;

// Presentation only: physics retains ownership of movement and facing.
public partial class PlayerAnimation : AnimatedSprite2D
{
    private PixelFantasy.Systems.PreferenceSession _prefs;
    private Vector2 _anchor;
    private float _actionTime;
    public override void _Ready()
    {
        _anchor=Position;_prefs=GetNodeOrNull<PixelFantasy.Systems.PreferenceSession>("/root/PreferenceSession");
        UpdatePose(Vector2.Down, false);
    }

    public void PlayAction(Vector2 direction)
    {
        _actionTime=.16f;
        Position=_prefs?.Current.ReducedMotion==true?_anchor:_anchor+direction.Round();
    }
    public override void _Process(double delta)
    {
        if(_actionTime<=0)return;
        _actionTime=Mathf.Max(0,_actionTime-(float)delta);
        if(_actionTime<=0||_prefs?.Current.ReducedMotion==true)Position=_anchor;
    }

    public static StringName ResolveAnimation(Vector2 facing, bool moving)
    {
        float x=Mathf.Abs(facing.X), y=Mathf.Abs(facing.Y);
        string direction;
        if(x>0.001f&&y>0.001f&&Mathf.Min(x,y)>=Mathf.Max(x,y)*0.41421356f)
            direction=(facing.Y<0?"up":"down")+"_"+(facing.X<0?"left":"right");
        else direction=x>y?(facing.X<0?"left":"right"):(facing.Y<0?"up":"down");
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
