using Godot;
using PixelFantasy.Systems;

namespace PixelFantasy.UI;

public enum DialogueExpression { Neutral, Happy, Concerned, Curious }

// Static portrait cells, not animation frames. World character sprites remain untouched.
public static class NpcDialoguePortrait
{
    // AI00 owns the artwork. AI04 selects semantic expressions; until AI00
    // provides concerned/curious art those states intentionally use neutral.
    public static string Path(FriendNpc npc, DialogueExpression expression=DialogueExpression.Neutral) =>
        "res://assets/sprites/npc/" + (npc switch
        {
            FriendNpc.Garrick => "garrick",
            FriendNpc.Lyra => "lyra",
            FriendNpc.Alden => "alden",
            _ => "elara"
        }) + (expression==DialogueExpression.Happy ? "/production_happy.png" : "/production_neutral.png");

    public static DialogueExpression ElaraExpression(FirstFlowStage stage, bool shopping) =>
        shopping ? DialogueExpression.Neutral : stage switch
        {
            FirstFlowStage.FlowRestored or FirstFlowStage.RewardClaimed => DialogueExpression.Happy,
            FirstFlowStage.ChannelDiscovered => DialogueExpression.Curious,
            _ => DialogueExpression.Concerned
        };

    public static DialogueExpression FriendshipExpression(FriendNpc npc, int day, FriendshipState state,
        FirstFlowStage stage, bool groveDelivered, bool taskComplete)
    {
        if (state.LastGiftDay == day || state.LastRequestDay == day || taskComplete)
            return DialogueExpression.Happy;
        if (npc == FriendNpc.Elara) return ElaraExpression(stage, false);
        bool restored = stage is FirstFlowStage.FlowRestored or FirstFlowStage.RewardClaimed;
        if (npc == FriendNpc.Lyra && restored && !groveDelivered) return DialogueExpression.Curious;
        return restored ? DialogueExpression.Happy : DialogueExpression.Neutral;
    }

    public static Texture2D Load(FriendNpc npc, DialogueExpression expression) =>
        GD.Load<Texture2D>(Path(npc,expression));
}
