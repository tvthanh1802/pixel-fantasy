using Godot;

namespace PixelFantasy.Systems;

[GlobalClass]
public partial class ItemDefinition : Resource
{
    [Export] public string Id { get; set; } = string.Empty;
    [Export] public string DisplayName { get; set; } = string.Empty;
    [Export] public Texture2D Icon { get; set; }
    [Export(PropertyHint.Range, "1,999,1")] public int MaxStack { get; set; } = 99;
}
