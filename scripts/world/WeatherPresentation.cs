using Godot;
using PixelFantasy.Systems;
using PixelFantasy.UI;

namespace PixelFantasy.World;

// Decorative only. HUD stays above rain and all gameplay stays in FarmingModel.
public partial class WeatherPresentation : Node2D
{
    private FarmingModel _farm;
    private PreferenceSession _prefs;
    private InventoryHud _hud;
    private Node2D _puddles;
    private RainStreaks _streaks;
    private AudioStreamPlayer _rain;
    private Tween _rainFade;
    private WeatherKind? _previous;
    public bool RainAudioEnabled => _previous == WeatherKind.Rainy;
    public bool RainMotionVisible => _streaks.Visible && !_streaks.Snow;
    public bool SnowMotionVisible => _streaks.Visible && _streaks.Snow;
    // Cosmetic winter flurries on cloudy days; does not affect crop watering or the calendar.
    public static bool HasFlurries(int season, WeatherKind weather) => season == 3 && weather == WeatherKind.Cloudy;
    public bool PuddlesVisible => _puddles.Visible;
    public int PuddleCount => _puddles.GetChildCount();

    public void Configure(World world, InventoryHud hud, bool forest)
    {
        _farm=GetNode<FarmingSession>("/root/FarmingSession").Farm;
        _prefs=GetNode<PreferenceSession>("/root/PreferenceSession");
        _hud=hud;
        _puddles=new Node2D{Name="Puddles",ZIndex=-1};
        AddChild(_puddles);
        var texture=GD.Load<Texture2D>("res://assets/sprites/environment/greenhaven/rain_puddle.png");
        // Decorative decals on existing dry terrain; no collision or interaction.
        Vector2[] positions=forest?new[]{new Vector2(160,216),new Vector2(340,220),new Vector2(590,250)}
            :new[]{new Vector2(320,174),new Vector2(360,175),new Vector2(490,193)};
        foreach(var position in positions)
            _puddles.AddChild(new Sprite2D{Texture=texture,Position=position,Modulate=new Color(1,1,1,.76f)});
        var layer=new CanvasLayer{Name="RainCanvas",Layer=2};
        AddChild(layer);
        _streaks=new RainStreaks{Name="RainStreaks",MouseFilter=Control.MouseFilterEnum.Ignore};
        layer.AddChild(_streaks);_streaks.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        var clip=(AudioStreamOggVorbis)GD.Load<AudioStreamOggVorbis>("res://assets/audio/world/rain_ambience.ogg").Duplicate();
        clip.Loop=true;
        _rain=new AudioStreamPlayer{Name="RainAmbience",Bus="Ambience",Stream=clip,VolumeDb=-12};
        AddChild(_rain);
        Refresh();
    }

    public override void _Process(double delta) => Refresh();

    public void Refresh()
    {
        bool rainy=_farm.Weather==WeatherKind.Rainy;
        _streaks.SeasonIndex=_farm.SeasonIndex;
        bool snow=HasFlurries(_farm.SeasonIndex,_farm.Weather);
        _streaks.Snow=snow;
        bool moving=(rainy||snow)&&!_prefs.Current.ReducedMotion;
        if(_streaks.Visible!=moving)_streaks.Visible=moving;
        if(_streaks.IsProcessing()!=moving)_streaks.SetProcess(moving);
        _puddles.Visible=rainy;
        if(_previous==_farm.Weather)return;
        if(rainy)
        {
            if(DisplayServer.GetName()!="headless")
            {
                _rainFade?.Kill();
                if (!_rain.Playing) { _rain.VolumeDb=-48; _rain.Play(); }
                _rainFade=CreateTween();_rainFade.TweenProperty(_rain,"volume_db",-12f,1.0);
            }
            if(_previous.HasValue)_hud.Notify("Rain waters the garden.");
        }
        else if (_rain.Playing)
        {
            _rainFade?.Kill();
            _rainFade=CreateTween();_rainFade.TweenProperty(_rain,"volume_db",-48f,.8);
            _rainFade.TweenCallback(Callable.From(_rain.Stop));
        }
        _previous=_farm.Weather;
    }
}
