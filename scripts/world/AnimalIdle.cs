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
    public override void _Process(double delta)
    {
        if(_sprite==null||!_sprite.Visible)return;
        if(_prefs.Current.ReducedMotion||(DayOnly&&_farm.Part==PixelFantasy.Systems.Daypart.Night)){_sprite.Position=_origin;_sprite.FlipH=false;return;}
        _phase=(_phase+(float)delta)%12;
        _sprite.Position=_origin+new Vector2(Mathf.Round(Mathf.Sin(_phase*1.55f)*3),Mathf.Round(-Mathf.Abs(Mathf.Sin(_phase*2.2f))*2));
        _sprite.FlipH=Mathf.Cos(_phase*1.55f)<0;
    }
}
