using Godot;

namespace PixelFantasy.Systems;

// Persistent music only; existing scene-owned ambience and gameplay cues remain authoritative.
public partial class AudioManager : Node
{
    private readonly AudioStreamPlayer[] _players = new AudioStreamPlayer[2];
    private int _active;
    private readonly MusicCrossfade _fade = new();
    private float _outStart;
    private double _poll;
    private readonly System.Collections.Generic.Dictionary<string,AudioStream> _scoreCache=new();
    private FarmingSession _farm;
    private double _combatTime, _restoreTime;
    private NpcSession _npc;
    public void CombatCue() => _combatTime=8;
    private void RestorationCue() => _restoreTime=12;
    public string CurrentTrack => _fade.Track;
    public string CurrentMusicSource => _fade.Source;
    public const string DefaultTrack = "menu";
    public const double FadeSeconds = MusicCrossfade.FadeSeconds;

    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Always;
        _farm = GetNode<FarmingSession>("/root/FarmingSession");
        _npc=GetNode<NpcSession>("/root/NpcSession");
        _npc.State.FlowRestored+=RestorationCue;
        for (int i = 0; i < 2; i++)
        {
            _players[i] = new AudioStreamPlayer { Name = "Music" + i, Bus = "Music", VolumeDb = -80 };
            AddChild(_players[i]);
        }
        GetTree().SceneChanged += Refresh;
        Callable.From(Refresh).CallDeferred();
    }

    public static string SelectTrack(string path, double minute, bool rain)
    {
        string name = (path ?? "").GetFile().GetBaseName().ToLowerInvariant();
        return name switch
        {
            "title_menu" or "character_creation" => "menu",
            "cottage_interior" or "greenhouse_interior" or "seed_study" or "village_archive" or "council_lodge" => "cottage",
            "forge_interior" or "mill_interior" => "village",
            "ancient_mine" => "mine",
            "greenwood" => minute>=1140?"forest_night":"forest",
            "mistwood" => minute>=1140?"forest_night":"mistwood",
            "frostlands" => "frostlands",
            "farm_island" => minute>=1140?"island_night":"island",
            "aethervault" or "lostcity" or "sunscar" or "skylands" => "ancient",
            "greenhaven" or "farmstead" => rain ? "rain" : minute >= 1140 ? "evening" : name == "farmstead" ? "farm" : "village",
            _ => DefaultTrack
        };
    }

    // Intentional shared themes for the beta; the original OGGs remain emergency fallbacks.
    public static string LicensedTrackPath(string track) => track switch
    {
        "village" or "farm" or "cottage" => "res://assets/audio/music/licensed/loops/town_theme.ogg",
        "caravan" or "festival" => "res://assets/audio/music/licensed/loops/bards_tale.ogg",
        "forest" or "mistwood" or "island" => "res://assets/audio/music/licensed/loops/medieval_exploration.ogg",
        "menu" or "evening" or "rain" or "forest_night" or "island_night" or "frostlands" or "restore" => "res://assets/audio/music/licensed/loops/at_home.ogg",
        "mine" or "ancient" => "res://assets/audio/music/licensed/loops/cave_theme.ogg",
        "combat" => "res://assets/audio/music/licensed/loops/medieval_battle.ogg",
        _ => ""
    };

    public static bool ShouldDeferRefresh(double elapsed, bool headless) =>
        !headless && elapsed < FadeSeconds;

    private string ResolveSource(string track)
    {
        string licensed = LicensedTrackPath(track);
        if (licensed.Length > 0 && ResourceLoader.Exists(licensed))
        {
            if (!_scoreCache.ContainsKey(licensed) && GD.Load<AudioStreamOggVorbis>(licensed) is AudioStreamOggVorbis loop)
            {
                loop.Loop = true;
                loop.LoopOffset = 0;
                _scoreCache[licensed] = loop;
            }
            if (_scoreCache.ContainsKey(licensed)) return licensed;
        }
        string fallback = $"res://assets/audio/music/{track}.ogg";
        if (!_scoreCache.ContainsKey(fallback) && ResourceLoader.Exists(fallback) &&
            GD.Load<AudioStreamOggVorbis>(fallback) is AudioStreamOggVorbis backup)
        {
            backup.Loop = true;
            _scoreCache[fallback] = backup;
        }
        if (_scoreCache.ContainsKey(fallback)) return fallback;
        // Procedural emergency fallback is explicitly not final music.
        string synth = "synth:" + track;
        if (!_scoreCache.ContainsKey(synth)) _scoreCache[synth] = CozyScore.Create(track);
        return synth;
    }

    public void Refresh()
    {
        var scene = GetTree().CurrentScene;
        // Godot briefly clears CurrentScene during scene changes. Preserve the
        // latest valid request/playing deck rather than inserting menu music.
        if (scene == null && CurrentTrack.Length > 0) return;
        var farm = _farm.Farm;
        string track = SelectTrack(scene?.SceneFilePath ?? "", farm.MinuteOfDay, farm.Weather == WeatherKind.Rainy);
        if (scene is PixelFantasy.UI.CharacterCreation creator && creator.IsPrologue) track = "caravan";
        if (track != "menu" && track != "caravan")
        {
            if (_combatTime > 0 && track is "forest" or "forest_night" or "mine" or "ancient" or "mistwood" or "frostlands") track = "combat";
            else if (_restoreTime > 0) track = "restore";
            else if (track is "village" or "evening" or "rain" && _npc.State.IsFlowRestored && LanternFairModel.IsCelebration(farm)) track = "festival";
        }
        bool headless = DisplayServer.GetName() == "headless";
        // Headless keeps deterministic context selection without decoding audio.
        string source = headless ? LicensedTrackPath(track) : ResolveSource(track);
        if (_fade.Request(track, source, headless)) StartDeck();
    }

    private void StartDeck()
    {
        int previous = _active;
        _active = 1 - _active;
        var incoming = _players[_active];
        var outgoing = _players[previous];
        // The deck is idle: it can only be reused after the preceding fade ends.
        incoming.Stop();
        incoming.Stream = _scoreCache[_fade.Source];
        _outStart = outgoing.Playing ? Mathf.DbToLinear(outgoing.VolumeDb) : 0;
        incoming.VolumeDb = -80;
        incoming.Play();
    }

    public override void _Process(double delta)
    {
        _combatTime = System.Math.Max(0, _combatTime - delta);
        _restoreTime = System.Math.Max(0, _restoreTime - delta);
        _poll += delta;
        if (_poll >= .5) { _poll = 0; Refresh(); }
        if (!_fade.Fading) return;
        bool finished = _fade.Advance(delta);
        var gains = _fade.Gains(_outStart);
        if (_players[_active].Playing)
            _players[_active].VolumeDb = Mathf.LinearToDb(Mathf.Max(.0001f, gains.Incoming));
        var outgoing = _players[1-_active];
        outgoing.VolumeDb = Mathf.LinearToDb(Mathf.Max(.0001f, gains.Outgoing));
        if (!finished) return;
        outgoing.Stop();
        outgoing.Stream = null;
        // Scene may have changed several times while fading. Re-read the
        // authoritative scene now; same-source requests keep the playhead.
        Refresh();
    }

    public override void _ExitTree()
    {
        GetTree().SceneChanged -= Refresh;
        _scoreCache.Clear();
        _npc.State.FlowRestored-=RestorationCue;
        foreach (var player in _players) if (GodotObject.IsInstanceValid(player)) player.Stop();
    }
}
