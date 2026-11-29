using Godot;
using PixelFantasy.Core;

namespace PixelFantasy.UI;

public partial class SceneDebugButton : Button
{
    [Export(PropertyHint.File, "*.tscn")]
    public string TargetScenePath { get; set; } = string.Empty;

    public override void _Pressed()
    {
        GetNode<SceneManager>("/root/SceneManager").ChangeScene(TargetScenePath);
    }
}
