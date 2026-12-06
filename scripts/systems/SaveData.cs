namespace PixelFantasy.Systems;

// Versioned save format. Only IDs and primitive gameplay values, never resource paths.
public sealed record SaveSlot(string Id, int Quantity);
public sealed class SaveData
{
    public string PlayerName { get; init; } = ProfileSession.DefaultName;
    public CharacterAppearance Appearance { get; init; }
    public string Gender { get; init; } = ProfileSession.DefaultGender;
    public string Outfit { get; init; } = ProfileSession.DefaultOutfit;
    public GuideFlags GuideCompleted { get; init; }
    public bool GuideHidden { get; init; }
    public long RecordedIncome {get;init;}
    public long RecordedExpenses {get;init;}
    public string[] FavoriteItems {get;init;}=System.Array.Empty<string>();
    public string[] VisitedRegions {get;init;}=System.Array.Empty<string>();
    public required int Schema { get; init; }
    public required string Region { get; init; }
    public required int Day { get; init; }
    public double? MinuteOfDay { get; init; }
    public LandTier Tier { get; init; } = LandTier.Homestead;
    public required FarmPlotState[] Plots { get; init; }
    public required SaveSlot[] Bag { get; init; }
    public required SaveSlot[] Chest { get; init; }
    // Optional extension of schema 3: older snapshots have no renewable stamps.
    public GatherStamp[] Gathered { get; init; } = System.Array.Empty<GatherStamp>();
    public required string[] Collected { get; init; }
    public required bool StarterSuppliesClaimed { get; init; }
    public IslandOrderProgress IslandOrders {get;init;}
    public bool TideShrineRestored {get;init;}
    public bool LighthouseSurveyed {get;init;}
    public bool LighthouseRestored {get;init;}
    public bool GreenhouseIrrigation {get;init;}
    public FishingProgress Fishing {get;init;}
    public LivestockProgress Livestock {get;init;}
    public OrchardProgress Orchard {get;init;}
    public bool IrrigationBuilt {get;init;}
    public bool IslandUnlocked {get;init;}
    public bool GreenhouseBuilt {get;init;}
    public FarmPlotState[] GreenhousePlots {get;init;}=System.Array.Empty<FarmPlotState>();
    public FarmPlotState[] IslandPlots {get;init;}=System.Array.Empty<FarmPlotState>();
    public ExpeditionProgress Expeditions {get;init;}
    public HelperProgress FarmHelper {get;init;}
    public TeaGardenProgress TeaGarden {get;init;}
    public SanctuaryProgress Sanctuary {get;init;}
    public ConstructProgress Construct {get;init;}
    public CartographyProgress Cartography { get; init; }
    public MemoryProgress Memories { get; init; }
    public RequestProgress Requests { get; init; }
    public FriendshipState ElaraFriendship { get; init; }
    public FriendshipState GarrickFriendship { get; init; }
    public FriendshipState LyraFriendship {get;init;}
    public FriendshipState AldenFriendship {get;init;}
    // Optional schema-3 extension: absent in pre-V7.5 saves.
    public int PersonalQuestMask {get;init;}=0;
    public required int Coins { get; init; }
    public required FirstFlowStage Quest { get; init; }
    public required int RestoredDay { get; init; }
    public required Rune[] Runes { get; init; }
    public int FieldGuideClaims {get;init;}
    public LanternFairProgress LanternFair {get;init;}
    public FrostArchiveProgress FrostArchive {get;init;}
    public HomeProgress Home {get;init;}
    private MistwoodProgress _mistwood;
    public MistwoodProgress Mistwood {get=>_mistwood;init=>_mistwood=value;}
    internal void MigrateV75()=>_mistwood=MistwoodModel.MigrateLegacy(_mistwood);
    public AwakeningProgress Awakening {get;init;}
    public MasteryProgress Mastery {get;init;}
    public required int Health { get; init; }
    public required int SlimeHealth { get; init; }
}
