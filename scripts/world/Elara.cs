using Godot;
using PixelFantasy.Systems;

namespace PixelFantasy.World;

public partial class Elara : StaticBody2D
{
    private Sprite2D _sprite;
    private Texture2D _front;
    private Texture2D _side;
    private Texture2D _back;
    private double _idleTime;
    private PreferenceSession _prefs;
    public Vector2 Facing { get; private set; } = Vector2.Down;

    public override void _Ready()
    {
        _sprite = GetNode<Sprite2D>("Sprite2D");
        _prefs=GetNode<PreferenceSession>("/root/PreferenceSession");
        _front = GD.Load<Texture2D>("res://assets/sprites/world_overhaul/elara_front.png");
        _side = GD.Load<Texture2D>("res://assets/sprites/world_overhaul/elara_side.png");
        _back = GD.Load<Texture2D>("res://assets/sprites/world_overhaul/elara_back.png");
        Face(Vector2.Down);
    }

    public void Face(Vector2 direction)
    {
        if (direction.IsZeroApprox()) return;
        Facing = Mathf.Abs(direction.X) > Mathf.Abs(direction.Y)
            ? (direction.X < 0 ? Vector2.Left : Vector2.Right)
            : (direction.Y < 0 ? Vector2.Up : Vector2.Down);
        _sprite.Texture = Facing == Vector2.Up ? _back : Facing == Vector2.Down ? _front : _side;
        _sprite.FlipH = Facing == Vector2.Right;
    }

    public override void _Process(double delta)
    {
        if(_prefs.Current.ReducedMotion){_sprite.Position=new Vector2(0,-16);return;}
        _idleTime = (_idleTime+delta)%4;
        var pose=new Vector2(0,-16-(_idleTime>=1.5&&_idleTime<2?1:0));
        if(_sprite.Position!=pose)_sprite.Position=pose;
    }
}
