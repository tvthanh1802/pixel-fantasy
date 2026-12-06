using Godot;
using PixelFantasy.Systems;

namespace PixelFantasy.UI;

// Session-only presentation state, scoped to the active save slot. No save schema changes.
internal static class MenuMemory
{
    private static string Key(Node owner, string key) =>
        "v72_" + (owner.GetNodeOrNull<SaveSession>("/root/SaveSession")?.ActiveSlot ?? 0) + "_" + key;

    public static Variant Read(Node owner, string key, Variant fallback) =>
        owner.GetNode<PreferenceSession>("/root/PreferenceSession").GetMeta(Key(owner, key), fallback);

    public static void Write(Node owner, string key, Variant value) =>
        owner.GetNode<PreferenceSession>("/root/PreferenceSession").SetMeta(Key(owner, key), value);
}
