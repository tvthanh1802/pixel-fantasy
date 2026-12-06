using Godot;

namespace PixelFantasy.Systems;

public partial class NpcSession : Node
{
    public AwakeningModel Awakening {get;}=new();
    public LanternFairModel LanternFair {get;}=new();
    public FrostArchiveModel FrostArchive {get;}=new();
    public HomeModel Home {get;}=new();
    public MistwoodModel Mistwood {get;}=new();
    public NpcModel State { get; } = new();
    public ExpeditionModel Expeditions {get;}=new();
    public IslandOrdersModel IslandOrders {get;}=new();
    public FishingModel Fishing {get;}=new();
    public LivestockModel Livestock {get;}=new();
    public OrchardModel Orchard {get;}=new();
    public FarmHelperModel FarmHelper {get;}=new();
    private FarmingModel _farm;
    public override void _Ready(){_farm=GetNode<FarmingSession>("/root/FarmingSession").Farm;_farm.DayAdvanced+=OnDawn;}
    private void OnDawn(){State.WaterFromRestoredChannel(_farm,Requests);FarmHelper.Dawn(_farm);Orchard.Dawn(_farm);}
    public override void _ExitTree(){if(_farm!=null)_farm.DayAdvanced-=OnDawn;}
    public TeaGardenModel TeaGarden {get;}=new();
    public SanctuaryModel Sanctuary {get;}=new();
    public CartographyModel Cartography { get; } = new();
    public MemoryJournal Memory { get; } = new();
    public CommunityRequests Requests { get; } = new();
    public PersonalQuests PersonalQuests {get;}=new();
    public FriendshipModel Friendship { get; } = new();
}
