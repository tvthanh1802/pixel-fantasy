namespace PixelFantasy.Systems;

// Journal art is a read-only projection of the existing quest; no save migration.
public static class FirstFlowIllustration
{
    public static int Scene(FirstFlowStage stage, bool forest, bool gardenGrown, GuideFlags guide) => stage switch
    {
        FirstFlowStage.NotStarted => guide.HasFlag(GuideFlags.Water) ? 2 : 1,
        FirstFlowStage.InvestigateGreenwood => forest ? 3 : 2,
        FirstFlowStage.ChannelDiscovered => forest ? 4 : 3,
        FirstFlowStage.FlowRestored => forest ? 4 : 5,
        FirstFlowStage.RewardClaimed => gardenGrown ? 6 : 5,
        _ => 1
    };

    public static int WoodScene(bool awakened) => awakened ? 8 : 7;

    public static string Path(int scene) => "res://assets/illustrations/first_flow/" + (scene switch
    {
        2 => "02_elara_dry_garden",
        3 => "03_greenwood_edge",
        4 => "04_water_ruins",
        5 => "05_return_greenhaven",
        6 => "06_next_morning",
        7 => "07_wood_dormant",
        8 => "08_wood_awakened",
        _ => "01_morning_home"
    }) + ".png";
}
