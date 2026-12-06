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
        foreach(string tool in new[]{"axe","stone","copper","aether","wand","blade","bow","staff","fishing"})
        {
            var clip=GD.Load<AudioStreamWav>($"res://assets/audio/world/v74_{tool}.wav");
            Check(clip!=null&&clip.GetLength()>=.29, "Tool Foley "+tool);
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
        Check(PixelFantasy.World.WorldAudio.GatheringFoley(GatherKind.Wood)=="axe" &&
            PixelFantasy.World.WorldAudio.GatheringFoley(GatherKind.Stone)=="stone" &&
            PixelFantasy.World.WorldAudio.GatheringFoley(GatherKind.Copper)=="copper" &&
            PixelFantasy.World.WorldAudio.GatheringFoley(GatherKind.Aether)=="aether","Gathering material Foley mapping");
        Check(PixelFantasy.World.WorldAudio.ResolveFoley(PixelFantasy.World.WorldCue.Water,true)=="wand" &&
            PixelFantasy.World.WorldAudio.ResolveFoley(PixelFantasy.World.WorldCue.Water,false)==null &&
            PixelFantasy.World.WorldAudio.ResolveFoley(PixelFantasy.World.WorldCue.Water,true,"fishing")=="fishing","Tool-specific cue and explicit override");
        Check(PixelFantasy.World.WorldAudio.WeaponFoley(AetherStyle.Blade)=="blade" &&
            PixelFantasy.World.WorldAudio.WeaponFoley(AetherStyle.Bow)=="bow" &&
            PixelFantasy.World.WorldAudio.WeaponFoley(AetherStyle.Staff)=="staff","Weapon launch Foley");
        var rainyNight=PixelFantasy.World.DayNightCycle.WeatherTint(PixelFantasy.World.DayNightCycle.TintAt(1300),WeatherKind.Rainy);
        Check(rainyNight.R>=.48f && rainyNight.G>=.52f && rainyNight.B>=.64f,"Night rain readability floor");
        Check(PixelFantasy.World.AtmosphereOverlay.FogFor(360,3,WeatherKind.Sunny)>
            PixelFantasy.World.AtmosphereOverlay.FogFor(360,0,WeatherKind.Sunny) &&
            PixelFantasy.World.AtmosphereOverlay.FogFor(360,3,WeatherKind.Rainy)==0,"Seasonal fog and rain exclusion");
        Check(PixelFantasy.World.SkyShadows.ShadowOpacity(780,WeatherKind.Rainy)==0,"No cloud shadow in rain");
        Check(PixelFantasy.World.SkyShadows.TreeShadowLength(360)>PixelFantasy.World.SkyShadows.TreeShadowLength(720)&&PixelFantasy.World.SkyShadows.TreeShadowLength(1200)==0,"Daytime tree shadow length");
        for(int page=0;page<3;page++)
        {
            var art=GD.Load<Texture2D>(PixelFantasy.UI.CharacterCreation.CinematicArtPath(page));
            Check(art!=null && art.GetSize()==new Vector2(640,208), "Cinematic panel "+page);
        }
        Check(PixelFantasy.UI.CharacterCreation.CinematicArtPath(-1)=="" &&
            PixelFantasy.UI.CharacterCreation.CinematicArtPath(3)=="","Cinematic page bounds");
        foreach(string key in System.Linq.Enumerable.Append(CozyScore.Tracks,"caravan"))
        {
            var licensed=GD.Load<AudioStreamMP3>(AudioManager.LicensedTrackPath(key));
            Check(licensed!=null && licensed.GetLength()>30, "Licensed music "+key);
        }
        Check(AudioManager.LicensedTrackPath("unknown")=="","Unknown track has no licensed override");
        Check(AudioManager.LicensedTrackPath("forest")!=AudioManager.LicensedTrackPath("forest_night") &&
            AudioManager.LicensedTrackPath("combat")!=AudioManager.LicensedTrackPath("mine"),"Distinct day/night and combat themes");
        Check(AudioManager.ShouldDeferRefresh(.4,false) && !AudioManager.ShouldDeferRefresh(AudioManager.FadeSeconds,false) &&
            !AudioManager.ShouldDeferRefresh(.4,true),"Rapid crossfade requests coalesced; headless state updates immediately");
        Check(PixelFantasy.World.WeatherPresentation.HasFlurries(3,WeatherKind.Cloudy) &&
            !PixelFantasy.World.WeatherPresentation.HasFlurries(3,WeatherKind.Rainy) &&
            !PixelFantasy.World.WeatherPresentation.HasFlurries(2,WeatherKind.Cloudy),"Cosmetic winter flurries only");
        Check(AudioServer.GetBusIndex("Music") >= 0, "Music bus");
        Check(AudioServer.GetBusIndex("UI") >= 0, "UI bus");
        Check(!(PlayerPreferences.Defaults with { UiVolume = -1 }).IsValid, "UI bounds");
        Check(!(PlayerPreferences.Defaults with { DialogueSpeed = 97 }).IsValid, "Text speed bounds");
        Check(! (PlayerPreferences.Defaults with { MusicVolume = 101 }).IsValid, "Music bounds");
        GetTree().Quit(failures == 0 ? 0 : 1);
    }
}
