using Godot;
using PixelFantasy.Player;
using PixelFantasy.Systems;
using L = PixelFantasy.Systems.LocaleText;

namespace PixelFantasy.UI;

public partial class GuideHud : CanvasLayer
{
    private ProfileSession _profile;
    private FarmingModel _farm;
    private PlayerController _player;
    private Control _root;
    private Label _hint;
    private ColorRect _back;
    private Button _toggle;
    private static AudioStream _sharedChime;
    private AudioStreamPlayer _chime;

    public void Configure(PlayerController player)
    {
        _player=player;
        _profile=GetNode<ProfileSession>("/root/ProfileSession");
        _farm=GetNode<FarmingSession>("/root/FarmingSession").Farm;
        _farm.Changed+=Refresh;
        Layer=5;
        _root=new Control{Name="Root",MouseFilter=Control.MouseFilterEnum.Ignore};AddChild(_root);
        _root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        _back=new ColorRect{Name="HintBackground",Color=new Color(0.035f,0.10f,0.08f,0.87f),Position=new Vector2(8,77),Size=new Vector2(624,25),MouseFilter=Control.MouseFilterEnum.Ignore};
        _root.AddChild(_back);
        _hint=new Label{Name="Hint",Position=new Vector2(15,79),Size=new Vector2(610,23),MouseFilter=Control.MouseFilterEnum.Ignore};
        _hint.AddThemeFontSizeOverride("font_size",12);_hint.AddThemeColorOverride("font_color",new Color("fbe3a6"));_root.AddChild(_hint);
        _toggle=new Button{Name="Toggle",Position=new Vector2(493,326),Size=new Vector2(139,25),FocusMode=Control.FocusModeEnum.None};
        _toggle.AddThemeFontSizeOverride("font_size",11);_toggle.Pressed+=_profile.ToggleGuide;_root.AddChild(_toggle);
        _chime=new AudioStreamPlayer{Name="MilestoneChime",Stream=_sharedChime??=GD.Load<AudioStream>("res://assets/audio/guide_chime.wav"),VolumeDb=-13,Bus="SFX"};AddChild(_chime);
        _profile.Changed+=Refresh;_profile.Milestone+=PlayCue;Refresh();
    }
    public override void _Process(double delta) => _root.Visible=!_player.InputLocked;
    public override void _ExitTree()
    {
        if(_profile is null)return;
        _chime.Stop();
        _profile.Changed-=Refresh;
        _farm.Changed-=Refresh;_profile.Milestone-=PlayCue;
    }
    private void PlayCue()
    {
        if(DisplayServer.GetName()!="headless")_chime.Play();
    }
    private void Refresh()
    {
        _back.Visible=_hint.Visible=!_profile.GuideHidden;
        string hint=_profile.Hint;
        if(_farm.Weather==WeatherKind.Rainy && hint=="E: Water the planted Moonroot.")hint="Rain waters Moonroot today. Rest at the cottage or explore.";
        _hint.Text=L.F("GUIDE  /  {0}",L.T(hint));
        _toggle.Text=L.T(_profile.GuideHidden?"Show guide":"Hide guide");
    }
}
