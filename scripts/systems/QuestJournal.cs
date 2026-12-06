namespace PixelFantasy.Systems;

public sealed record JournalObjective(string Target, string Description);

public static class QuestJournal
{
    // Guidance derives from durable gameplay state; no additional save flags are required.
    public static string VillageGuide(GuideFlags flags, FarmingModel farm, NpcModel quest)
    {
        if (!flags.HasFlag(GuideFlags.Chest)) return "E: Open the storage chest; click seeds to take them.";
        if (!flags.HasFlag(GuideFlags.Plant)) return "E: Plant a Moonroot seed in an empty farm plot.";
        if (!flags.HasFlag(GuideFlags.Water)) return "E: Water the planted Moonroot.";
        if (quest.Quest == FirstFlowStage.NotStarted) return "E: Meet Elara by the research garden.";
        if (quest.Quest == FirstFlowStage.FlowRestored) return "Return to Elara for three Moonroot seeds.";
        if (quest.Quest != FirstFlowStage.RewardClaimed) return "Explore Greenwood; follow the First Flow journal.";
        if (!quest.HasNewGarden(farm.Day)) return "Rest at the cottage, then revisit the garden tomorrow.";
        for (int i = 0; i < farm.ActivePlotCount; i++)
            if (farm.GetPlot(i).Stage == CropStage.Mature) return "E: Harvest your mature crops.";
        for (int i = 0; i < farm.ActivePlotCount; i++)
        {
            var plot = farm.GetPlot(i);
            if (plot.Stage is CropStage.Sprout or CropStage.Young && !plot.Watered)
                return "Visit Elara's garden; water your crops again.";
        }
        return "Visit the restored garden or explore at your own pace.";
    }

    public static string MorningMessage(FarmingModel farm,NpcModel quest,bool saved)
    {
        if (!saved) return LocaleText.T("Morning arrived. Recovery save failed; save manually.");
        if (quest.RestoredDay == farm.Day-1 && quest.IsFlowRestored)
            return LocaleText.T("Good morning! Visit Elara's recovering garden.");
        if(quest.IsFlowRestored && LanternFairModel.IsCelebration(farm)) return LocaleText.T("Celebration today! Bring an offering or enjoy the lanterns.");
        return LocaleText.F("Good morning! {0} {1}",LocaleText.T(farm.SeasonName),farm.DayOfSeason);
    }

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
        _ => new("Elara","The First Flow is complete. The channel waters one dry farm plot each morning.")
    };
}
