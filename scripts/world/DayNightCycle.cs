using Godot;
using PixelFantasy.Core;
using PixelFantasy.Player;
using PixelFantasy.Systems;
using PixelFantasy.UI;
using L=PixelFantasy.Systems.LocaleText;

namespace PixelFantasy.World;

// Scene-owned rendering; FarmingModel is the only authoritative clock.
public partial class DayNightCycle : Node2D
{
    private FarmingModel _farm;
    private GameManager _game;
    private SceneManager _scenes;
    private PlayerController _player;
    private InventoryHud _hud;
    private CanvasModulate _tint;
    private Label _clock,_clockTime;
    private readonly System.Collections.Generic.List<PointLight2D> _lights = new();
    private int _lastDay;
    private int _displayMinute=-1,_displayDay=-1;
    private string _displayLanguage;
    private int _lightMinute=-1;
    private WeatherKind? _lightWeather;
    public int LightUpdates {get;private set;}
    private bool _forest,_mine,_indoor;
    private Label _forestDate;
    public Color WorldTint => _tint.Color;
    public int LanternCount => _lights.Count;
    public float LanternEnergy => _lights.Count==0?0:_lights[0].Energy;

    public void Configure(PlayerController player,InventoryHud hud,bool forest,bool mine=false,bool indoor=false)
    {
        _player=player;_hud=hud;_forest=forest;_mine=mine;_indoor=indoor;
        _game=GetNode<GameManager>("/root/GameManager");
        _scenes=GetNode<SceneManager>("/root/SceneManager");
        _farm=GetNode<FarmingSession>("/root/FarmingSession").Farm;
        _lastDay=_farm.Day;
        _tint=new CanvasModulate{Name="WorldTint"};AddChild(_tint);
        _clock=new Label{Name="Clock",Position=new Vector2(518,10),Size=new Vector2(106,23),
            HorizontalAlignment=HorizontalAlignment.Right,MouseFilter=Control.MouseFilterEnum.Ignore};
        if(forest)
        {
            _forestDate=new Label{Name="ForestDate",Position=new Vector2(458,35),Size=new Vector2(120,17),HorizontalAlignment=HorizontalAlignment.Left,MouseFilter=Control.MouseFilterEnum.Ignore};
            _forestDate.AddThemeFontSizeOverride("font_size",11);hud.GetNode<Control>("HUD").AddChild(_forestDate);
        }
        _clock.AutowrapMode=TextServer.AutowrapMode.WordSmart;HubSkin.Caption(_clock,10);
        _clockTime=new Label{Name="ClockTime",Position=new Vector2(459,9),Size=new Vector2(59,25),MouseFilter=Control.MouseFilterEnum.Ignore};
        HubSkin.Caption(_clockTime,17);hud.GetNode<Control>("HUD").AddChild(_clockTime);
        _clock.AddThemeColorOverride("font_color",new Color("fbe3a6"));
        hud.GetNode<Control>("HUD").AddChild(_clock);
        if(!forest)
        {
            var texture=GD.Load<Texture2D>("res://assets/sprites/environment/greenhaven/garden_lantern.png");
            var gradient=new Gradient();
            gradient.SetColor(0,Colors.White);gradient.SetColor(1,new Color(1,1,1,0));
            var glow=new GradientTexture2D{Gradient=gradient,Width=96,Height=96,Fill=GradientTexture2D.FillEnum.Radial,
                FillFrom=new Vector2(.5f,.5f),FillTo=new Vector2(1,.5f)};
            AddLantern("CottageLantern",new Vector2(199,232),texture,glow);
            AddLantern("GardenLantern",new Vector2(468,146),texture,glow);
        }
        Render();
    }

    private void AddLantern(string name,Vector2 position,Texture2D texture,Texture2D glow)
    {
        var post=new Node2D{Name=name,Position=position};
        // Parent under the y-sorted entity container to maintain depth order.
        GetParent<World>().Entities.AddChild(post);
        post.AddChild(new Sprite2D{Name="Post",Texture=texture,Position=new Vector2(0,-20)});
        var light=new PointLight2D{Name="Glow",Texture=glow,Position=new Vector2(6,-22),Color=new Color("ffd391"),ShadowEnabled=false};
        post.AddChild(light);_lights.Add(light);
    }

    public void Tick(double delta)
    {
        int before=_farm.Day;
        if(_game.IsPlaying && !GetTree().Paused && !_scenes.IsTransitioning && !_player.InputLocked)
            _farm.AdvanceTime(delta);
        if(_farm.Day!=before)_hud.Notify("A new day begins.");
        if(_farm.Day!=_lastDay)
        {
            _lastDay=_farm.Day;
            if(!_forest)_hud.SetCalendar(_farm);
        }
        Render();
    }

    private void Render()
    {
        int lightingMinute=(int)_farm.MinuteOfDay;
        if(_lightMinute!=lightingMinute||_lightWeather!=_farm.Weather)
        {
        _lightMinute=lightingMinute;_lightWeather=_farm.Weather;LightUpdates++;
        _tint.Color=_indoor?new Color("f5f1db"):_mine?new Color("8e99b0"):WeatherTint(TintAt(_farm.MinuteOfDay),_farm.Weather);
        float energy=Mathf.Clamp((float)(_farm.MinuteOfDay-1020)/120f,0,1)*.95f;
        foreach(var light in _lights)
        {
            light.Energy=energy;
            light.Enabled=energy>.001f;
        }
        }
        int minute=(int)_farm.MinuteOfDay;
        if(minute==_displayMinute&&_farm.Day==_displayDay&&_displayLanguage==L.Language)return;
        _displayMinute=minute;_displayDay=_farm.Day;_displayLanguage=L.Language;
        string text=$"{L.T(FarmingModel.PartName(_farm.Part))} · {L.T(_indoor?"Indoors":_mine?"Underground":WeatherCalendar.Name(_farm.Weather))}";
        _clockTime.Text=_farm.ClockText;
        if(_clock.Text!=text)_clock.Text=text;
        if(_forest) { string date=L.F("Year {0} | {1} {2}",_farm.Year,L.T(_farm.SeasonName),_farm.DayOfSeason); if(_forestDate.Text!=date)_forestDate.Text=date; }
    }

    public static Color WeatherTint(Color tint,WeatherKind weather) => tint * (weather switch
    {
        WeatherKind.Cloudy => new Color("c7d3dc"),
        WeatherKind.Rainy => new Color("9fb6ce"),
        _ => Colors.White
    });

    public static float AmbientLanternEnergy(double minute)
    {
        if (minute < 480) return Mathf.Clamp((float)(480 - minute) / 120f, 0, 1) * .95f;
        return Mathf.Clamp((float)(minute - 1020) / 120f, 0, 1) * .95f;
    }

    public static Color TintAt(double minute)
    {
        Color dawn=new("e4bd91"), noon=Colors.White, sunset=new("e6a879"), night=new("6477a5");
        if(minute<480)return dawn.Lerp(noon,Mathf.Clamp((float)(minute-360)/120,0,1));
        if(minute<960)return noon;
        if(minute<1080)return noon.Lerp(sunset,(float)(minute-960)/120);
        if(minute<1200)return sunset.Lerp(night,(float)(minute-1080)/120);
        return night;
    }
}
