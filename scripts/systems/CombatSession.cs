using Godot;

namespace PixelFantasy.Systems;

public partial class CombatSession : Node
{
    public ConstructModel Construct {get;}=new();
    public CombatModel State { get; } = new();
}
