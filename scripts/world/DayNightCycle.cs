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
    private TextureRect _weatherIcon;
    private ColorRect _dayMarker;
    private Control _dayStrip;
    private string _weatherIconKind;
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
        _clock=new Label{Name="Clock",Position=new Vector2(532,8),Size=new Vector2(92,24),
            HorizontalAlignment=HorizontalAlignment.Right,MouseFilter=Control.MouseFilterEnum.Ignore};
        if(forest)
        {
            _forestDate=new Label{Name="ForestDate",Position=new Vector2(458,31),Size=new Vector2(112,17),HorizontalAlignment=HorizontalAlignment.Left,MouseFilter=Control.MouseFilterEnum.Ignore};
            HubSkin.Caption(_forestDate,10);_forestDate.TextOverrunBehavior=TextServer.OverrunBehavior.TrimEllipsis;hud.GetNode<Control>("HUD").AddChild(_forestDate);
        }
        _clock.AutowrapMode=TextServer.AutowrapMode.Off;HubSkin.Caption(_clock,9);_clock.TextOverrunBehavior=TextServer.OverrunBehavior.TrimEllipsis;
        _clockTime=new Label{Name="ClockTime",Position=new Vector2(473,9),Size=new Vector2(59,23),MouseFilter=Control.MouseFilterEnum.Ignore};
        HubSkin.Caption(_clockTime,17);hud.GetNode<Control>("HUD").AddChild(_clockTime);
        var root=hud.GetNode<Control>("HUD");
        root.AddChild(_clock);
        _weatherIcon=new TextureRect{Name="WeatherIcon",Position=new Vector2(459,14),Size=new Vector2(12,12),ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,MouseFilter=Control.MouseFilterEnum.Ignore};
        root.AddChild(_weatherIcon);
        _dayStrip=new Control{Name="DayProgress",Position=new Vector2(458,50),Size=new Vector2(166,5),MouseFilter=Control.MouseFilterEnum.Ignore};
        root.AddChild(_dayStrip);
        _dayStrip.AddChild(new ColorRect{Name="Track",Size=_dayStrip.Size,Color=new Color("244236"),MouseFilter=Control.MouseFilterEnum.Ignore});
        // Daypart widths track simulation time: 06:00, noon, 17:00, 19:00, midnight.
        int[] boundaries={FarmingModel.MorningMinute,720,1020,1140,FarmingModel.MidnightMinute};
        Color[] colors={new("f8d481"),new("8fd2df"),new("ec975e"),new("54769f")};
        for(int i=0;i<colors.Length;i++)
        {
            float x=1+164*(boundaries[i]-FarmingModel.MorningMinute)/(float)(FarmingModel.MidnightMinute-FarmingModel.MorningMinute);
            float end=1+164*(boundaries[i+1]-FarmingModel.MorningMinute)/(float)(FarmingModel.MidnightMinute-FarmingModel.MorningMinute);
            _dayStrip.AddChild(new ColorRect{Name="Part"+i,Position=new Vector2(Mathf.Round(x),1),Size=new Vector2(Mathf.Round(end)-Mathf.Round(x),3),Color=colors[i],MouseFilter=Control.MouseFilterEnum.Ignore});
        }
        _dayMarker=new ColorRect{Name="DayMarker",Size=new Vector2(3,7),Color=new Color("fffef0"),MouseFilter=Control.MouseFilterEnum.Ignore};
        _dayStrip.AddChild(_dayMarker);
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

    private WeatherKind? _displayWeather;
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
        if(minute==_displayMinute&&_farm.Day==_displayDay&&_displayLanguage==L.Language&&_displayWeather==_farm.Weather)return;
        _displayWeather=_farm.Weather;_displayMinute=minute;_displayDay=_farm.Day;_displayLanguage=L.Language;
        string text=$"{L.T(FarmingModel.PartName(_farm.Part))} · {L.T(_indoor?"Indoors":_mine?"Underground":WeatherCalendar.Name(_farm.Weather))}";
        _clockTime.Text=_farm.ClockText;
        if(_clock.Text!=text)_clock.Text=text;
        _clock.TooltipText=text;
        string weather=_farm.Weather switch{WeatherKind.Rainy=>"rain",WeatherKind.Cloudy=>"cloud",_=>_farm.Part==Daypart.Night?"moon":"sun"};
        if(_weatherIconKind!=weather){_weatherIconKind=weather;_weatherIcon.Texture=HubSkin.Icon(weather);}
        _dayMarker.Position=new Vector2(Mathf.Round(Mathf.Clamp((minute-FarmingModel.MorningMinute)/(float)(FarmingModel.MidnightMinute-FarmingModel.MorningMinute),0f,1f)*163),-1);
        if(_forest)
        {
            string date=L.F("Year {0} | {1} {2}",_farm.Year,L.T(_farm.SeasonName),_farm.DayOfSeason);
            if(_forestDate.Text!=date){_forestDate.Text=date;_forestDate.TooltipText=date;}
        }
        else _hud.SetCalendar(_farm);
    }

    public static Color WeatherTint(Color tint, WeatherKind weather)
    {
        Color result = tint * (weather switch
        {
            WeatherKind.Cloudy => new Color("d5e0e7"),
            WeatherKind.Rainy => new Color("b0c5dc"),
            _ => Colors.White
        });
        // Night and weather stack, but must never hide paths and silhouettes.
        return new Color(Mathf.Max(.48f, result.R), Mathf.Max(.52f, result.G),
            Mathf.Max(.64f, result.B), result.A);
    }

    public static float AmbientLanternEnergy(double minute)
    {
        if (minute < 480) return Mathf.Clamp((float)(480 - minute) / 120f, 0, 1) * .95f;
        return Mathf.Clamp((float)(minute - 1020) / 120f, 0, 1) * .95f;
    }

    public static Color TintAt(double minute)
    {
        Color dawn=new("f0cc9d"), noon=Colors.White, sunset=new("efad87"), night=new("8495bd");
        if(minute<480)return dawn.Lerp(noon,Mathf.Clamp((float)(minute-360)/120,0,1));
        if(minute<960)return noon;
        if(minute<1080)return noon.Lerp(sunset,(float)(minute-960)/120);
        if(minute<1200)return sunset.Lerp(night,(float)(minute-1080)/120);
        return night;
    }
}
