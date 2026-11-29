using Godot;

namespace PixelFantasy.Core;

public partial class Main : Node2D
{
    public override void _Ready()
    {
        GameManager manager = GetNodeOrNull<GameManager>("/root/GameManager");
        if (manager is null)
        {
            GD.PushError($"[{GameInfo.Name}] GameManager Autoload is missing.");
            return;
        }

        if (!manager.StartGame())
        {
            GD.PushError($"[{GameInfo.Name}] Bootstrap failed from state {manager.CurrentState}.");
            return;
        }

        GD.Print($"[{GameInfo.Name}] Bootstrap ready.");
    }
}
