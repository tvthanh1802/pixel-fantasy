using System;
using System.Linq;
using Godot;

namespace PixelFantasy.Systems;

[Flags]
public enum GuideFlags { None=0, Chest=1, Plant=2, Water=4, Rest=8, Elara=16, Complete=31 }

public partial class ProfileSession : Node
{
    public const string DefaultName = "Wanderer";
    public const string DefaultOutfit = "classic";
    public string PlayerName { get; private set; } = DefaultName;
    public const string DefaultGender = "male";
    public string Gender { get; private set; } = DefaultGender;
    public static bool ValidGender(string gender) => gender is "male" or "female";
    public CharacterAppearance Appearance { get; private set; }
    public bool TrySetAppearance(CharacterAppearance value)
    { if(!value.IsValid||value==Appearance)return false; Appearance=value;Changed?.Invoke();return true; }
    public string Outfit { get; private set; } = DefaultOutfit;
    public GuideFlags Completed { get; private set; }
    public bool GuideHidden { get; private set; }
    public event Action Changed;
    public event Action Milestone;

    public static bool ValidName(string name) => name is not null && name.Length is >= 1 and <= 20 &&
        name == name.Trim() && name.Any(char.IsLetterOrDigit) &&
        name.All(c => char.IsLetterOrDigit(c) || c is ' ' or '-' or '\'' || char.GetUnicodeCategory(c) == System.Globalization.UnicodeCategory.NonSpacingMark);
    public static readonly string[] Outfits={"classic","azure","ember","violet","sunset"};
    public static readonly string[] OutfitNames={"Moss green","Azure blue","Forest cloak","Moon violet","Sun gold"};
    public static bool ValidOutfit(string outfit) => System.Array.IndexOf(Outfits,outfit)>=0;
    public bool TrySetOutfit(string outfit)
    {
        if(!ValidOutfit(outfit)||outfit==Outfit)return false;
        Outfit=outfit;Changed?.Invoke();return true;
    }
    public static bool ValidFlags(GuideFlags flags) => (flags & ~GuideFlags.Complete) == 0;
    public static SpriteFrames Frames(string outfit, string gender=DefaultGender, CharacterAppearance appearance=default) => AppearanceFrames.Apply(GD.Load<SpriteFrames>((outfit switch
    {
        "azure" => "res://resources/player/wanderer_azure_frames.tres",
        "ember" => "res://resources/player/wanderer_ember_frames.tres",
        "violet" => "res://resources/player/wanderer_violet_frames.tres",
        "sunset" => "res://resources/player/wanderer_sunset_frames.tres",
        _ => "res://resources/player/wanderer_frames.tres"
    }).Replace("/wanderer", gender=="female"?"/wanderer_female":"/wanderer")),outfit,gender,appearance);

    public void Restore(string name, string outfit, GuideFlags completed, bool hidden, string gender=DefaultGender, CharacterAppearance appearance=default)
    {
        Appearance=appearance.IsValid?appearance:default; PlayerName=name; Outfit=outfit; Gender=ValidGender(gender)?gender:DefaultGender; Completed=completed; GuideHidden=hidden; Changed?.Invoke();
    }

    public void Observe(GuideFlags action)
    {
        if (!ValidFlags(action) || (Completed & action)==action) return;
        Completed |= action;
        Changed?.Invoke();
        if (!GuideHidden) Milestone?.Invoke();
    }

    public void ToggleGuide() { GuideHidden=!GuideHidden; Changed?.Invoke(); }

    public string Hint => !Completed.HasFlag(GuideFlags.Chest) ? "E: Open the storage chest; click seeds to take them."
        : !Completed.HasFlag(GuideFlags.Plant) ? "E: Plant a Moonroot seed in an empty farm plot."
        : !Completed.HasFlag(GuideFlags.Water) ? "E: Water the planted Moonroot."
        : !Completed.HasFlag(GuideFlags.Rest) ? "E: Rest at the cottage to start a new day."
        : !Completed.HasFlag(GuideFlags.Elara) ? "E: Meet Elara by the research garden."
        : "You're ready! Follow Elara's First Flow quest.";
}
