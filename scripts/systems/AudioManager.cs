using Godot;

namespace PixelFantasy.Systems;

// Persistent music only; existing scene-owned ambience and gameplay cues remain authoritative.
public partial class AudioManager : Node
{
    private readonly AudioStreamPlayer[] _players = new AudioStreamPlayer[2];
    private int _active;
    private double _elapsed=FadeSeconds;
    private float _outStart;
    private float _inStart;
    private double _poll;
    private readonly System.Collections.Generic.Dictionary<string,AudioStream> _scoreCache=new();
    private FarmingSession _farm;
    private double _combatTime, _restoreTime;
    private NpcSession _npc;
    public void CombatCue() => _combatTime=8;
    private void RestorationCue() => _restoreTime=12;
    public string CurrentTrack { get; private set; } = "";
    public const double FadeSeconds = 1.5;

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
        string name = path.GetFile().GetBaseName();
        return name switch
        {
            "title_menu" or "character_creation" => "menu",
            "cottage_interior" or "greenhouse_interior" => "cottage",
            "ancient_mine" => "mine",
            "greenwood" => minute>=1140?"forest_night":"forest",
            "mistwood" => minute>=1140?"forest_night":"mistwood",
            "frostlands" => "frostlands",
            "farm_island" => minute>=1140?"island_night":"island",
            "aethervault" or "lostcity" or "sunscar" or "skylands" => "ancient",
            "greenhaven" or "farmstead" => rain ? "rain" : minute >= 1140 ? "evening" : name == "farmstead" ? "farm" : "village",
            _ => ""
        };
    }

    // Intentional shared themes for the beta; the original OGGs remain emergency fallbacks.
    public static string LicensedTrackPath(string track) => track switch
    {
        "village" or "farm" or "cottage" => "res://assets/audio/music/licensed/town_theme.mp3",
        "caravan" or "festival" => "res://assets/audio/music/licensed/bards_tale.mp3",
        "forest" or "mistwood" or "island" => "res://assets/audio/music/licensed/medieval_exploration.mp3",
        "menu" or "evening" or "rain" or "forest_night" or "island_night" or "frostlands" or "restore" => "res://assets/audio/music/licensed/at_home.mp3",
        "mine" or "ancient" => "res://assets/audio/music/licensed/cave_theme.mp3",
        "combat" => "res://assets/audio/music/licensed/medieval_battle.mp3",
        _ => ""
    };

    public static bool ShouldDeferRefresh(double elapsed, bool headless) =>
        !headless && elapsed < FadeSeconds;

    public void Refresh()
    {
        var farm = _farm.Farm;
        string track = SelectTrack(GetTree().CurrentScene?.SceneFilePath ?? "", farm.MinuteOfDay, farm.Weather == WeatherKind.Rainy);
        if(GetTree().CurrentScene is PixelFantasy.UI.CharacterCreation creator && creator.IsPrologue)track="caravan";
        if (track != "" && track != "menu" && track != "caravan")
        {
            if (_combatTime>0 && track is "forest" or "forest_night" or "mine" or "ancient" or "mistwood" or "frostlands") track="combat";
            else if (_restoreTime>0) track="restore";
            else if (track is "village" or "evening" or "rain" && _npc.State.IsFlowRestored && LanternFairModel.IsCelebration(farm)) track="festival";
        }
        if (track == CurrentTrack) return;
        // Do not interrupt either side of an active fade, including a fade to silence.
        // Refresh polls again after the fade, so the latest authoritative state wins.
        bool headless = DisplayServer.GetName() == "headless";
        if (ShouldDeferRefresh(_elapsed, headless)) return;
        CurrentTrack = track;
        if (headless) return;
        string licensed = LicensedTrackPath(track);
        // Adjacent contexts can share a licensed theme: keep playback position.
        if (licensed.Length > 0 && _players[_active].Playing &&
            _players[_active].Stream?.ResourcePath == licensed) return;
        int previous = _active;
        _active = 1 - _active;
        var incoming = _players[_active];
        incoming.Stop();
        incoming.Stream = null;
        _outStart = _players[previous].Playing ? Mathf.DbToLinear(_players[previous].VolumeDb) : 0;
        _inStart = 0;
        if (track.Length > 0)
        {
            string path = $"res://assets/audio/music/{track}.ogg";
            if (licensed.Length>0 && ResourceLoader.Exists(licensed) && GD.Load<AudioStreamMP3>(licensed) is AudioStreamMP3 music)
            {
                music.Loop=true;
                incoming.Stream=music;
            }
            else if (ResourceLoader.Exists(path) && GD.Load<AudioStreamOggVorbis>(path) is AudioStreamOggVorbis clip)
            {
                clip.Loop = true;
                incoming.Stream = clip;
            }
            else
            {
                if(!_scoreCache.TryGetValue(track,out var score))_scoreCache[track]=score=CozyScore.Create(track);
                incoming.Stream=score;
            }
            incoming.VolumeDb = -80;
            incoming.Play();
        }
        _elapsed = 0;
    }

    public override void _Process(double delta)
    {
        _combatTime=System.Math.Max(0,_combatTime-delta);
        _restoreTime=System.Math.Max(0,_restoreTime-delta);
        _poll += delta;
        if (_poll >= .5) { _poll = 0; Refresh(); }
        if (_elapsed >= FadeSeconds) return;
        _elapsed = System.Math.Min(FadeSeconds, _elapsed + delta);
        float t = (float)(_elapsed / FadeSeconds);
        if (_players[_active].Playing)
            _players[_active].VolumeDb = Mathf.LinearToDb(Mathf.Max(.0001f, Mathf.Lerp(_inStart, .40f, Mathf.Sin(t*Mathf.Pi/2))));
        var outgoing = _players[1-_active];
        outgoing.VolumeDb = Mathf.LinearToDb(Mathf.Max(.0001f, _outStart * Mathf.Cos(t*Mathf.Pi/2)));
        if (t >= 1) { outgoing.Stop(); outgoing.Stream = null; }
    }

    public override void _ExitTree()
    {
        GetTree().SceneChanged -= Refresh;
        _scoreCache.Clear();
        _npc.State.FlowRestored-=RestorationCue;
        foreach (var player in _players) if (GodotObject.IsInstanceValid(player)) player.Stop();
    }
}
