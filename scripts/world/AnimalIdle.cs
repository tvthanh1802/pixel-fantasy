using Godot;
namespace PixelFantasy.World;
// Cosmetic bounded idle loop, sprite retains its authored anchor, no movement/collision mutation.
public partial class AnimalIdle : Node
{
    private Sprite2D _sprite;private Vector2 _origin;private float _phase;
    public void Configure(Sprite2D sprite,float phase){_sprite=sprite;_origin=sprite.Position;_phase=phase;}
    public override void _Process(double delta)
    {
        if(_sprite==null||!_sprite.Visible)return;
        _phase=(_phase+(float)delta)%12;
        _sprite.Position=_origin+new Vector2(Mathf.Round(Mathf.Sin(_phase*1.55f)*3),Mathf.Round(-Mathf.Abs(Mathf.Sin(_phase*2.2f))*2));
        _sprite.FlipH=Mathf.Cos(_phase*1.55f)<0;
    }
}
