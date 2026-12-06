using Godot;
using PixelFantasy.Systems;
using PixelFantasy.Player;
namespace PixelFantasy.World;

// Integer-pixel idle frames, anchored to the authored sprite and independent of actor physics.
public partial class NpcIdlePose : Node
{
    private Sprite2D _sprite;
    private PreferenceSession _prefs;
    private Vector2 _anchor;
    private double _phase;
    public void Configure(Sprite2D sprite,double phase)
    {
        _sprite=sprite;_anchor=sprite.Position;_phase=phase;
        _prefs=GetNode<PreferenceSession>("/root/PreferenceSession");
        _prefs.Changed+=Apply;
        Apply();
    }
    private void Apply()
    {
        if(_prefs.Current.ReducedMotion){_sprite.Position=_anchor;SetProcess(false);}
        else SetProcess(true);
    }
    public static int BreathOffset(double phase)
    {
        double t = phase % 4;
        return (t >= .8 && t < 1.15) || (t >= 2.2 && t < 2.75) ? -1 : 0;
    }
    public override void _Process(double delta)
    {
        _phase=(_phase+delta)%4;
        var pos=_anchor+new Vector2(0,BreathOffset(_phase));
        if(_sprite.Position!=pos)_sprite.Position=pos;
    }
    public override void _ExitTree(){if(_prefs!=null)_prefs.Changed-=Apply;}
}
