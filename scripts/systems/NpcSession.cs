using Godot;

namespace PixelFantasy.Systems;

public partial class NpcSession : Node
{
    public NpcModel State { get; } = new();
    public TeaGardenModel TeaGarden {get;}=new();
    public SanctuaryModel Sanctuary {get;}=new();
    public CartographyModel Cartography { get; } = new();
    public MemoryJournal Memory { get; } = new();
    public CommunityRequests Requests { get; } = new();
    public FriendshipModel Friendship { get; } = new();
}
