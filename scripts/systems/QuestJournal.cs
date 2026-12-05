namespace PixelFantasy.Systems;

public sealed record JournalObjective(string Target, string Description);

public static class QuestJournal
{
    // Targets are actual entity names in the currently loaded region.
    public static JournalObjective Resolve(bool forest, FirstFlowStage stage, bool gardenGrown) => (forest,stage) switch
    {
        (false,FirstFlowStage.NotStarted) => new("Elara","Meet Elara at the research garden. Ask about the dry water trough."),
        (true,FirstFlowStage.NotStarted) => new("VillageExit","Return to Greenhaven and speak to Elara first."),
        (false,FirstFlowStage.InvestigateGreenwood or FirstFlowStage.ChannelDiscovered) => new("ForestGate","Enter Greenwood through the east gate to find the ancient channel."),
        (true,FirstFlowStage.InvestigateGreenwood) => new("AncientChannel","Inspect the ancient channel. You can avoid the Slime."),
        (true,FirstFlowStage.ChannelDiscovered) => new("AncientChannel","Inspect the channel again and align the three runes."),
        (true,_) => new("VillageExit","The channel flows. Return to Greenhaven."),
        (false,FirstFlowStage.FlowRestored) => new("Elara","Talk to Elara to claim your Moonroot seeds."),
        (false,FirstFlowStage.RewardClaimed) when !gardenGrown => new("Cottage","Rest at the cottage, then revisit the garden tomorrow."),
        _ => new("Elara","The First Flow is complete. Visit the recovering garden.")
    };
}
