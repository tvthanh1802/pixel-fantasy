using System;
using Godot;
using PixelFantasy.Systems;

namespace PixelFantasy.UI;

public enum DialogueExpression { Neutral, Happy, Concerned, Curious }

// Static portrait cells, not animation frames. World character sprites remain untouched.
// AI00 owns canonical appearance; AI04 selects story expressions for every shared UI surface.
public static class NpcDialoguePortrait
{
    public static string Path(FriendNpc npc, DialogueExpression expression=DialogueExpression.Neutral) =>
        ResolvePath(npc, expression, path => ResourceLoader.Exists(path));

    // Exposed as a small resolver seam so regression tests can simulate a missing expression file.
    public static string ResolvePath(FriendNpc npc, DialogueExpression expression, Func<string, bool> exists)
    {
        string requested = AssetPath(npc, expression);
        if (exists(requested)) return requested;
        return AssetPath(npc, DialogueExpression.Neutral);
    }

    private static string AssetPath(FriendNpc npc, DialogueExpression expression)
    {
        string folder = npc switch
        {
            FriendNpc.Garrick => "garrick",
            FriendNpc.Lyra => "lyra",
            FriendNpc.Alden => "alden",
            _ => "elara"
        };
        string file = expression switch
        {
            DialogueExpression.Happy => "production_happy.png",
            DialogueExpression.Concerned => "production_concerned.png",
            DialogueExpression.Curious => "production_curious.png",
            _ => "production_neutral.png"
        };
        return $"res://assets/sprites/npc/{folder}/{file}";
    }

    public static Texture2D Load(FriendNpc npc, DialogueExpression expression) =>
        Load(npc, expression, TryLoad);

    internal static Texture2D Load(FriendNpc npc, DialogueExpression expression, Func<string, Texture2D> loader)
    {
        string requested = AssetPath(npc, expression);
        Texture2D texture = loader(requested);
        if (texture != null) return texture;

        // Missing/corrupt expression art falls back to the canonical neutral portrait.
        // If neutral is also unavailable, return null so the UI can remain usable without art.
        string neutral = AssetPath(npc, DialogueExpression.Neutral);
        return requested == neutral ? null : loader(neutral);
    }

    private static Texture2D TryLoad(string path)
    {
        if (!ResourceLoader.Exists(path)) return null;
        try { return PixelFantasy.World.RuntimeTextureCache.Load(path); }
        catch (Exception) { return null; }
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
}
