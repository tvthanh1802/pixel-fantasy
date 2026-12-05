using Godot;

namespace PixelFantasy.Systems;

public partial class CombatSession : Node
{
    public CombatModel State { get; } = new();
}
