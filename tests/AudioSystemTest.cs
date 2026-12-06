using System;
using Godot;
using PixelFantasy.Systems;

namespace PixelFantasy.Tests;

public partial class AudioSystemTest : Node
{
    public override void _Ready()
    {
        int failures = 0, checks = 0;
        void Check(bool ok, string name) { GD.Print($"TC-AUDIO-{++checks:D2}: {(ok ? "PASS" : "FAIL")} ({name})"); if (!ok) failures++; }
        Check(AudioManager.SelectTrack("res://scenes/main/title_menu.tscn", 360, false) == "menu", "Menu");
        Check(AudioManager.SelectTrack("res://scenes/world/greenhaven.tscn", 360, false) == "village", "Village");
        Check(AudioManager.SelectTrack("res://scenes/world/greenhaven.tscn", 1200, false) == "evening", "Night");
        Check(AudioManager.SelectTrack("res://scenes/world/greenhaven.tscn", 400, true) == "rain", "Rain");
        Check(AudioManager.SelectTrack("res://scenes/world/ancient_mine.tscn", 400, true) == "mine", "Mine");
        Check(AudioManager.SelectTrack("", 400, false) == "", "Unknown");
        foreach (string track in CozyScore.Tracks)
        {
            using AudioStreamWav clip = CozyScore.Create(track);
            Check(clip.GetLength() > 9 && clip.LoopMode == AudioStreamWav.LoopModeEnum.Forward &&
                clip.Data.Length == clip.LoopEnd * 2 && Array.Exists(clip.Data, x => x != 0), track);
        }
        Check(AudioServer.GetBusIndex("Music") >= 0, "Music bus");
        Check(AudioServer.GetBusIndex("UI") >= 0, "UI bus");
        Check(!(PlayerPreferences.Defaults with { UiVolume = -1 }).IsValid, "UI bounds");
        Check(!(PlayerPreferences.Defaults with { DialogueSpeed = 97 }).IsValid, "Text speed bounds");
        Check(! (PlayerPreferences.Defaults with { MusicVolume = 101 }).IsValid, "Music bounds");
        GetTree().Quit(failures == 0 ? 0 : 1);
    }
}
