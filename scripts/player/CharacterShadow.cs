using Godot;
namespace PixelFantasy.Player;

// Original pixel contact shadow under the authored sprite, independent of collision.
public partial class CharacterShadow : Node2D
{
    public override void _Draw()
    {
        DrawRect(new Rect2(-5,-2,10,4),new Color(.06f,.10f,.09f,.25f));
        DrawRect(new Rect2(-3,-3,6,6),new Color(.06f,.10f,.09f,.18f));
    }
}
