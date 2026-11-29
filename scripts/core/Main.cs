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

        SceneManager sceneManager = GetNodeOrNull<SceneManager>("/root/SceneManager");
        if (sceneManager is null)
        {
            GD.PushError($"[{GameInfo.Name}] SceneManager Autoload is missing.");
            return;
        }

        if (!manager.StartGame())
        {
            GD.PushError($"[{GameInfo.Name}] Bootstrap failed from state {manager.CurrentState}.");
            return;
        }

        Error result = sceneManager.ChangeScene("res://scenes/world/world.tscn");
        if (result != Error.Ok)
        {
            GD.PushError($"[{GameInfo.Name}] World bootstrap rejected: {result}.");
            return;
        }

        GD.Print($"[{GameInfo.Name}] Bootstrap ready.");
    }
}
