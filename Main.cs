using Godot;

namespace PixelFantasy;

public partial class Main : Node2D
{
    public override void _Ready()
    {
        GD.Print("================================");
        GD.Print("PixelFantasy - Game Initialized");
        GD.Print("Version: 0.0.1-dev");
        GD.Print("================================");
    }
}
