namespace PixelFantasy.Systems;

// Read-only presentation snapshot; never restores live gameplay.
public enum AdventureSlotState { Empty, Ready, Recoverable, Damaged }

public sealed record AdventureSlotPreview(int Slot, AdventureSlotState State, SaveData Data)
{
    public string Summary => Data is null ? LocaleText.T(State == AdventureSlotState.Empty ? "Empty adventure" : "Save unreadable")
        : LocaleText.F("{0} · Day {1} · {2} · {3}", Data.Schema == 1 ? LocaleText.T(ProfileSession.DefaultName) : Data.PlayerName,
            Data.Day, Data.Region == "greenhaven" ? "Greenhaven" : "Greenwood", FarmingModel.FormatTime(Data.Schema>=3?Data.MinuteOfDay.Value:FarmingModel.MorningMinute));

    public string Milestone => LocaleText.T(State switch
    {
        AdventureSlotState.Empty => "Start a new adventure",
        AdventureSlotState.Damaged => "No valid backup",
        AdventureSlotState.Recoverable => "Backup available",
        _ => Data.Quest switch
        {
            FirstFlowStage.NotStarted => "New arrival",
            FirstFlowStage.InvestigateGreenwood => "Exploring Greenwood",
            FirstFlowStage.ChannelDiscovered => "Channel discovered",
            FirstFlowStage.FlowRestored => "Flow restored",
            FirstFlowStage.RewardClaimed => "The First Flow complete",
            _ => "Adventure"
        }
    });
}
