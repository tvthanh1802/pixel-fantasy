using System.Collections.Generic;
using Godot;
using PixelFantasy.Player;
using PixelFantasy.Systems;

namespace PixelFantasy.World;

public enum WorldCue { Step, Pickup, Plant, Water, Harvest, Chest, Talk, Rest, Swing, Hit, Restore }

// Scene-owned presentation. No audio callback can mutate gameplay.
public partial class WorldAudio : Node2D
{
    private readonly Dictionary<WorldCue,AudioStream> _clips=new();
    private readonly AudioStreamPlayer[] _voices=new AudioStreamPlayer[3];
    private AudioStreamPlayer _ambience;
    private AudioStreamPlayer _releaseVoice, _impactVoice, _incomingVoice;
    private AudioStreamPlayer2D _flow;
    private PlayerController _player;
    private NpcModel _quest;
    private PreferenceSession _preferences;
    private double _stepTime;
    private TileMapLayer _ground;
    private bool _mine,_indoor;
    private readonly Dictionary<StepMaterial,AudioStreamWav> _steps=new();
    private AudioStreamPlayer _nature;
    private FarmingModel _farm;
    private bool? _natureNight;
    private AudioStreamWav _birds,_insects;
    private int _voice;
    private bool _restored;
    private Tween _flowFade;
    private InventoryModel _bag;
    public string LastFoleyId { get; private set; }
    public const string RestoredRiverPath = "res://assets/audio/world/v74_river_restored.ogg";
    public static string WeaponFoley(AetherStyle style) => style switch { AetherStyle.Bow => "bow", AetherStyle.Staff => "staff", _ => "blade" };
    public static string ResolveFoley(WorldCue cue, bool hasWand, string explicitId = null) => explicitId ?? (cue == WorldCue.Water && hasWand ? "wand" : cue == WorldCue.Swing ? "blade" : null);
    public static string GatheringFoley(GatherKind kind) => kind switch { GatherKind.Wood => "axe", GatherKind.Stone => "stone", GatherKind.Copper => "copper", _ => "aether" };
    public int CueCount { get; private set; }
    public int WeaponReleaseCount { get; private set; }
    public int WeaponImpactCount { get; private set; }
    public int IncomingHitCount { get; private set; }
    public WorldCue? LastCue { get; private set; }
    public bool FlowEnabled => _restored;
    public string AmbiencePath { get; private set; }

    public void Configure(PlayerController player,NpcModel quest,bool forest,Vector2 flowPosition,bool mine=false,string ambientVariant=null,bool localFlow=true)
    {
        _player=player;_quest=quest;_mine=mine;
        _bag=GetNode<SessionInventory>("/root/SessionInventory").Bag;_indoor=ambientVariant=="cottage";
        _ground=GetParent().GetNodeOrNull<TileMapLayer>("Ground")??GetParent().GetNodeOrNull<TileMapLayer>("Environment/Ground");_preferences=GetNode<PreferenceSession>("/root/PreferenceSession");
        foreach(WorldCue cue in System.Enum.GetValues<WorldCue>())
            _clips[cue]=GD.Load<AudioStream>($"res://assets/audio/world/{cue.ToString().ToLowerInvariant()}.wav");
        for(int i=0;i<_voices.Length;i++)
        {
            _voices[i]=new AudioStreamPlayer{Name="Voice"+i,Bus="SFX",VolumeDb=-7};
            AddChild(_voices[i]);
        }
        _releaseVoice=CreateCombatVoice("WeaponRelease");
        _impactVoice=CreateCombatVoice("WeaponImpact");
        _incomingVoice=CreateCombatVoice("IncomingHit");
        if(mine)return; // Underground uses existing local SFX, no surface ambience or water channel.
        _farm=GetNode<FarmingSession>("/root/FarmingSession").Farm;
        if(ambientVariant!="cottage"){_nature=new AudioStreamPlayer{Name="NatureAmbience",Bus="Ambience",VolumeDb=-17};AddChild(_nature);RefreshNature();}
        AmbiencePath=$"res://assets/audio/world/{(ambientVariant??(forest?"forest":"village"))}_ambience.ogg";
        _ambience=new AudioStreamPlayer{Name="RegionAmbience",Bus="Ambience",VolumeDb=-12,Stream=Loop(AmbiencePath)};AddChild(_ambience);
        if(!localFlow){if(!Headless)_ambience.Play();return;}
        _flow=new AudioStreamPlayer2D{Name="FlowAmbience",Bus="Ambience",VolumeDb=-6,Stream=Loop(RestoredRiverPath),MaxDistance=140,Attenuation=1.4f};AddChild(_flow);_flow.GlobalPosition=flowPosition;
        _restored=quest.IsFlowRestored;
        if(!Headless){_ambience.Play();if(_restored)_flow.Play();}
        _quest.Changed+=OnQuestChanged;
    }
    private static bool Headless=>DisplayServer.GetName()=="headless";
    private static AudioStreamOggVorbis Loop(string path)
    {
        var stream=(AudioStreamOggVorbis)GD.Load<AudioStreamOggVorbis>(path).Duplicate();
        stream.Loop=true;return stream;
    }
    private void OnQuestChanged()
    {
        if(_restored==_quest.IsFlowRestored)return;
        _restored=_quest.IsFlowRestored;
        _flowFade?.Kill();
        if (_restored)
        {
            Emit(WorldCue.Restore,_flow.GlobalPosition);
            if (!Headless)
            {
                if (!_flow.Playing) { _flow.VolumeDb=-48; _flow.Play(); }
                _flowFade=CreateTween();
                _flowFade.TweenProperty(_flow,"volume_db",-6f,2.0);
            }
        }
        else if (_flow.Playing)
        {
            _flowFade=CreateTween();
            _flowFade.TweenProperty(_flow,"volume_db",-48f,.8);
            _flowFade.TweenCallback(Callable.From(_flow.Stop));
        }
    }
    private AudioStreamPlayer CreateCombatVoice(string name)
    {
        var voice=new AudioStreamPlayer{Name=name,Bus="SFX",VolumeDb=-7};
        AddChild(voice);return voice;
    }
    // Old input-time cues are deliberately ignored. Only committed presentation
    // markers (created by AI02's action callback) may emit attack audio.
    public void Emit(WorldCue cue,Vector2 position,string foley=null)
    {
        if(cue is WorldCue.Swing or WorldCue.Hit)return;
        EmitCore(cue,position,foley);
    }
    public void EmitWeaponRelease(AetherStyle style)
    {
        if(_releaseVoice==null)return;
        WeaponReleaseCount++;
        EmitCore(WorldCue.Swing,Vector2.Zero,WeaponFoley(style),_releaseVoice);
    }
    public void EmitWeaponImpact(AetherStyle style)
    {
        if(_impactVoice==null)return;
        WeaponImpactCount++;
        EmitCore(WorldCue.Hit,Vector2.Zero,null,_impactVoice);
    }
    public void EmitIncomingHit(Vector2 position)
    {
        if(_incomingVoice==null)return;
        IncomingHitCount++;
        EmitCore(WorldCue.Hit,position,null,_incomingVoice);
    }
    private void EmitCore(WorldCue cue,Vector2 position,string foley=null,AudioStreamPlayer dedicatedVoice=null)
    {
        if(!_clips.TryGetValue(cue,out var clip))return;
        CueCount++;LastCue=cue;
        foley=ResolveFoley(cue,_bag.Count(CraftingModel.WandId)>0,foley);
        LastFoleyId=foley;
        if(cue is WorldCue.Swing or WorldCue.Hit) GetNodeOrNull<AudioManager>("/root/AudioManager")?.CombatCue();
        if(!Headless)
        {
            var voice=dedicatedVoice??_voices[_voice++%_voices.Length];
            voice.Stream=foley!=null?(ToolClip(foley)??clip):cue==WorldCue.Step?Footstep(position):clip;voice.PitchScale=1;voice.VolumeDb=cue==WorldCue.Step?-18:-7;voice.Play();
        }
        if(!_preferences.Current.ReducedMotion && cue is WorldCue.Pickup or WorldCue.Plant or WorldCue.Harvest or WorldCue.Water or WorldCue.Restore)
        {
            var burst=new ActionSparkles{Name="ActionSparkles",ZIndex=4,Tint=cue==WorldCue.Water?new Color("a2e9ff"):new Color("ffde89")};
            AddChild(burst);burst.GlobalPosition=position+new Vector2(0,-10);
        }
    }
    private readonly Dictionary<string,AudioStream> _tools=new();
    private AudioStream ToolClip(string id)
    {
        if(!_tools.TryGetValue(id,out var clip))
        {
            string path=$"res://assets/audio/world/v74_{id}.wav";
            if (ResourceLoader.Exists(path)) _tools[id]=clip=GD.Load<AudioStream>(path);
        }
        return clip;
    }
    private AudioStreamWav Footstep(Vector2 position)
    {
        int row=_ground==null?1:_ground.GetCellAtlasCoords(_ground.LocalToMap(_ground.ToLocal(position))).Y;
        var material=FootstepScore.Surface(_mine,_indoor,row);
        if(!_steps.TryGetValue(material,out var stream))_steps[material]=stream=FootstepScore.Create(material);
        return stream;
    }
    private void RefreshNature()
    {
        if(_nature==null)return;
        if(_farm.Weather==WeatherKind.Rainy){if(_nature.Playing)_nature.Stop();_natureNight=null;return;}
        bool night=_farm.MinuteOfDay>=1140;
        if(_natureNight==night)return;
        _natureNight=night;
        if(!Headless){_nature.Stream=night?(_insects??=NatureScore.Create(true)):(_birds??=NatureScore.Create(false));_nature.Play();}
    }
    public override void _Process(double delta)
    {
        RefreshNature();
        if(_player is null||_player.InputLocked||_player.GetRealVelocity().LengthSquared()<4)
        { _stepTime=0;return; }
        _stepTime+=delta;
        if(_stepTime>=.32){_stepTime-=.32;Emit(WorldCue.Step,_player.GlobalPosition);}
    }
    public override void _ExitTree()
    {
        _flowFade?.Kill();
        if(_quest is not null)_quest.Changed-=OnQuestChanged;
        foreach(var voice in _voices)if(GodotObject.IsInstanceValid(voice))voice.Stop();
        foreach(var voice in new[]{_releaseVoice,_impactVoice,_incomingVoice})if(GodotObject.IsInstanceValid(voice))voice.Stop();
        if(GodotObject.IsInstanceValid(_ambience))_ambience.Stop();
        if(GodotObject.IsInstanceValid(_flow))_flow.Stop();
        if(GodotObject.IsInstanceValid(_nature))_nature.Stop();
    }
}
