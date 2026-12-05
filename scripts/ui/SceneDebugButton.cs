using Godot;
using PixelFantasy.Core;

namespace PixelFantasy.UI;

public partial class SceneDebugButton : Button
{
    [Export(PropertyHint.File, "*.tscn")]
    public string TargetScenePath { get; set; } = string.Empty;

    public override void _Pressed()
    {
        if (GetTree().CurrentScene is PixelFantasy.World.GreenhavenWorld village &&
            (GetTree().Paused || village.GetNode<PixelFantasy.Player.PlayerController>("Entities/Player").InputLocked)) return;
        GetNode<SceneManager>("/root/SceneManager").ChangeScene(TargetScenePath);
    }
}
