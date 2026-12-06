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
        Check(AudioManager.SelectTrack("res://scenes/world/greenwood.tscn",1200,false)=="forest_night","Forest night");
        Check(AudioManager.SelectTrack("res://scenes/world/farm_island.tscn",1200,false)=="island_night","Island night");
        Check(PixelFantasy.World.AtmosphereOverlay.FogAt(360)>0 && PixelFantasy.World.AtmosphereOverlay.FogAt(720)==0,"Morning fog");
        Check(PixelFantasy.World.AtmosphereOverlay.SunAt(480,WeatherKind.Rainy)==0,"Rain suppresses rays");
        using(var birds=NatureScore.Create(false))using(var insects=NatureScore.Create(true))Check(birds.GetLength()==8 && insects.GetLength()==8 && !birds.Data.AsSpan().SequenceEqual(insects.Data),"Original nature loops");
        Check(FootstepScore.Surface(true,false,0)==StepMaterial.Stone && FootstepScore.Surface(false,true,0)==StepMaterial.Wood,"Material mapping");
        using(var grass=FootstepScore.Create(StepMaterial.Grass))using(var stone=FootstepScore.Create(StepMaterial.Stone))Check(!grass.Data.AsSpan().SequenceEqual(stone.Data),"Distinct Foley");
        Check(PixelFantasy.World.SkyShadows.ShadowOpacity(780,WeatherKind.Sunny)>PixelFantasy.World.SkyShadows.ShadowOpacity(1200,WeatherKind.Sunny),"Daylight shadows");
        Check(PixelFantasy.World.RainStreaks.WindFor(2)>PixelFantasy.World.RainStreaks.WindFor(0),"Seasonal wind");
        foreach(string tool in new[]{"axe","stone","copper","aether"})
        {
            var clip=GD.Load<AudioStreamWav>($"res://assets/audio/world/v74_{tool}.wav");
            Check(clip!=null&&clip.GetLength()>.3, "Tool Foley "+tool);
        }
        Check(GD.Load<AudioStreamOggVorbis>("res://assets/audio/world/v74_river_restored.ogg").GetLength()>7,"Restored river loop");
        foreach(string track in System.Linq.Enumerable.Append(CozyScore.Tracks,"caravan"))
        {
            var clip=GD.Load<AudioStreamOggVorbis>($"res://assets/audio/music/{track}.ogg");
            Check(clip!=null&&clip.GetLength()>25,"Original score asset "+track);
        }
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
