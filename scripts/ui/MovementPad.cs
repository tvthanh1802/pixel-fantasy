using Godot;
using PixelFantasy.Player;
using PixelFantasy.Systems;

namespace PixelFantasy.UI;

// One owned pointer: no synthetic movement key presses, so releasing the pad
// cannot release a real keyboard or joypad input.
public partial class MovementPad : Control
{
    private PlayerController _player;
    private PreferenceSession _prefs;
    private bool _allowed,_mouse;
    private int _finger=-1;
    private Vector2 _direction;
    public Vector2 Direction=>_direction;
    public void Configure(PlayerController player,PreferenceSession prefs)
    {
        _player=player;_prefs=prefs;
        ProcessMode=ProcessModeEnum.Always;
        MouseFilter=MouseFilterEnum.Stop;
        Refresh();
    }
    public void SetAvailable(bool available)
    {
        if(_allowed==available)return;_allowed=available;Refresh();
    }
    private void Refresh()
    {
        bool enabled=_player!=null&&_allowed&&_prefs.Current.TouchControls&&!_player.InputLocked&&!GetTree().Paused;
        if(!enabled)Release();
        if(Visible!=enabled)Visible=enabled;
    }
    public override void _Process(double delta)=>Refresh();
    internal static Vector2 Resolve(Vector2 at,Vector2 center,float radius)
    {
        Vector2 offset=(at-center)/radius;
        float length=offset.Length();
        const float deadzone=.18f;
        return length<=deadzone?Vector2.Zero:offset.Normalized()*Mathf.Clamp((length-deadzone)/(1-deadzone),0,1);
    }
    internal void Steer(Vector2 local)
    {
        if(!Visible)return;
        _direction=Resolve(local,Size/2,34);_player.SetTouchDirection(_direction);QueueRedraw();
    }
    internal void Release()
    {
        _finger=-1;_mouse=false;
        if(_direction!=Vector2.Zero){_direction=Vector2.Zero;QueueRedraw();}
        if(GodotObject.IsInstanceValid(_player)&&_player.IsInsideTree()&&_player.TouchDirection!=Vector2.Zero)_player.SetTouchDirection(Vector2.Zero);
    }
    public override void _Input(InputEvent input)
    {
        if(!Visible)return;
        // Native screen touch supports a second finger on other HUD controls.
        if(input is InputEventScreenTouch t)
        {
            Vector2 local=GetGlobalTransformWithCanvas().AffineInverse()*t.Position;
            if(t.Pressed&&_finger<0&&!_mouse&&new Rect2(Vector2.Zero,Size).HasPoint(local))
            { _finger=t.Index;Steer(local);GetViewport().SetInputAsHandled(); }
            else if(!t.Pressed&&t.Index==_finger)
            {Release();GetViewport().SetInputAsHandled();}
        }
        else if(input is InputEventScreenDrag d&&d.Index==_finger)
        {Steer(GetGlobalTransformWithCanvas().AffineInverse()*d.Position);GetViewport().SetInputAsHandled();}
    }
    public override void _GuiInput(InputEvent input)
    {
        if(!Visible||_finger>=0)return;
        if(input is InputEventMouseButton b&&b.ButtonIndex==MouseButton.Left)
        {
            if(b.Pressed){_mouse=true;Steer(b.Position);}else Release();
            AcceptEvent();
        }
        else if(input is InputEventMouseMotion motion&&_mouse)
        {if((motion.ButtonMask&MouseButtonMask.Left)==0)Release();else Steer(motion.Position);AcceptEvent();}
    }
    public override void _Notification(int what)
    {
        if(what==NotificationPaused||what==NotificationApplicationFocusOut)Release();
    }
    public override void _ExitTree()=>Release();
    public override void _Draw()
    {
        Vector2 c=Size/2;
        DrawRect(new Rect2(Vector2.Zero,Size),new Color("#9db9a3"));
        DrawRect(new Rect2(new Vector2(2,2),Size-new Vector2(4,4)),new Color("#1d3034d9"));
        DrawRect(new Rect2(c-new Vector2(8,34),new Vector2(16,68)),new Color("#63796a"));
        DrawRect(new Rect2(c-new Vector2(34,8),new Vector2(68,16)),new Color("#63796a"));
        Vector2 knob=(c+_direction*25).Round();
        DrawRect(new Rect2(knob-new Vector2(13,13),new Vector2(26,26)),new Color("#d5b988"));
        DrawRect(new Rect2(knob-new Vector2(10,10),new Vector2(20,20)),new Color("#657f72"));
    }
}
