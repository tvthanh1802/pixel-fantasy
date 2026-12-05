using Godot;
using PixelFantasy.Player;

namespace PixelFantasy.World;

public partial class World : Node2D
{
    [Export] public PackedScene PlayerScene { get; set; }
    [Export] public Node2D Entities { get; set; }
    [Export] public Marker2D PlayerSpawn { get; set; }
    [Export] public Rect2I CameraBounds { get; set; } = new(0, 0, 640, 352);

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

        // Each World owns its own camera limits; the camera dies with the Player.
        Camera2D camera = player.GetNode<Camera2D>("Camera2D");
        camera.LimitLeft = CameraBounds.Position.X;
        camera.LimitTop = CameraBounds.Position.Y;
        camera.LimitRight = CameraBounds.End.X;
        camera.LimitBottom = CameraBounds.End.Y;
        camera.Enabled = true;
        camera.MakeCurrent();
        camera.ResetSmoothing();
        camera.ForceUpdateScroll();
    }
}
