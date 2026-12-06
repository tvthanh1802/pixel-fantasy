using Godot;
using PixelFantasy.Systems;

namespace PixelFantasy.UI;

public enum DialogueExpression { Neutral, Happy, Concerned, Curious }

// Static portrait cells, not animation frames. World character sprites remain untouched.
public static class NpcDialoguePortrait
{
    public const int CellSize = 128;

    public static string Path(FriendNpc npc) => "res://assets/illustrations/npc_v75/" + (npc switch
    {
        FriendNpc.Garrick => "garrick",
        FriendNpc.Lyra => "lyra",
        FriendNpc.Alden => "alden",
        _ => "elara"
    }) + "_expressions.png";

    public static Rect2 Region(DialogueExpression expression)
    {
        int index = (int)expression;
        if (index < 0 || index > 3) index = 0;
        return new Rect2(index % 2 * CellSize, index / 2 * CellSize, CellSize, CellSize);
    }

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
        new AtlasTexture { Atlas = GD.Load<Texture2D>(Path(npc)), Region = Region(expression), FilterClip = true };
}
