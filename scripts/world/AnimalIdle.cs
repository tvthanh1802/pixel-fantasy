using Godot;
namespace PixelFantasy.World;
// Cosmetic bounded idle loop, sprite retains its authored anchor, no movement/collision mutation.
public partial class AnimalIdle : Node
{
    private PixelFantasy.Systems.PreferenceSession _prefs;
    private PixelFantasy.Systems.FarmingModel _farm;
    public bool DayOnly{get;set;}
    public override void _Ready(){_prefs=GetNode<PixelFantasy.Systems.PreferenceSession>("/root/PreferenceSession");_farm=GetNode<PixelFantasy.Systems.FarmingSession>("/root/FarmingSession").Farm;}
    private Sprite2D _sprite;private Vector2 _origin;private float _phase;
    public void Configure(Sprite2D sprite,float phase){_sprite=sprite;_origin=sprite.Position;_phase=phase;}
    public static Vector2 PoseAt(float phase)
    {
        float step = Mathf.PosMod(phase, 4f);
        // Rest, anticipatory lean, quick hop, settle at an adjacent pixel.
        if (step < 1.5f) return Vector2.Zero;
        if (step < 1.75f) return new Vector2(1, 0);
        if (step < 2.05f) return new Vector2(2, -2);
        if (step < 2.35f) return new Vector2(3, -1);
        if (step < 3.5f) return new Vector2(3, 0);
        return new Vector2(1, -1);
    }
    public override void _Process(double delta)
    {
        if(_sprite==null||!_sprite.Visible)return;
        if(_prefs.Current.ReducedMotion||(DayOnly&&_farm.Part==PixelFantasy.Systems.Daypart.Night)){_sprite.Position=_origin;_sprite.FlipH=false;return;}
        _phase=(_phase+(float)delta)%12;
        Vector2 pose=PoseAt(_phase);
        bool left=((int)(_phase/4))%2!=0;
        _sprite.Position=_origin+new Vector2(left?-pose.X:pose.X,pose.Y);
        _sprite.FlipH=left;
    }
}
