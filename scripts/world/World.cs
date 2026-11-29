using Godot;
using PixelFantasy.Player;

namespace PixelFantasy.World;

public partial class World : Node2D
{
    [Export] public PackedScene PlayerScene { get; set; }
    [Export] public Node2D Entities { get; set; }
    [Export] public Marker2D PlayerSpawn { get; set; }

    public override void _Ready()
    {
        if (Entities is null || PlayerSpawn is null)
        {
            GD.PushError("[World] Configure Entities and the PlayerSpawn marker.");
            return;
        }

        if (PlayerScene is null || !PlayerScene.CanInstantiate())
        {
            GD.PushError("[World] Configure a valid PlayerScene.");
            return;
        }

        Node instance = PlayerScene.Instantiate();
        if (instance is not PlayerController player)
        {
            instance?.Free();
            GD.PushError("[World] PlayerScene must have a PlayerController root.");
            return;
        }

        player.Position = Entities.ToLocal(PlayerSpawn.GlobalPosition);
        Entities.AddChild(player);
    }
}
