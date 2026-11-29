using Godot;

namespace PixelFantasy.Core;

public partial class Main : Node2D
{
    private const string Version = "0.0.2-dev";

    public override void _Ready()
    {
        GD.Print("[PixelFantasy] Game initialized.");
        GD.Print($"[PixelFantasy] Version: {Version}");
        GD.Print("[PixelFantasy] Bootstrap ready.");
    }
}
