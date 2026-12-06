using Godot;
using PixelFantasy.Player;
using PixelFantasy.Systems;
using L = PixelFantasy.Systems.LocaleText;

namespace PixelFantasy.UI;

public partial class GuideHud : CanvasLayer
{
    private ProfileSession _profile;
    private FarmingModel _farm;
    private NpcModel _quest;
    private PlayerController _player;
    private Control _root;
    private Label _hint, _progress;
    private Panel _back;
    private Button _toggle;
    private static AudioStream _sharedChime;
    private AudioStreamPlayer _chime;

    public void Configure(PlayerController player)
    {
        _player=player;
        _profile=GetNode<ProfileSession>("/root/ProfileSession");
        _farm=GetNode<FarmingSession>("/root/FarmingSession").Farm;
        _farm.Changed+=Refresh;
        _quest=GetNode<NpcSession>("/root/NpcSession").State;
        _quest.Changed+=Refresh;
        Layer=5;
        _root=new Control{Name="Root",MouseFilter=Control.MouseFilterEnum.Ignore};AddChild(_root);
        _root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        _back=new Panel{Name="HintBackground",Position=new Vector2(8,78),Size=new Vector2(198,48),MouseFilter=Control.MouseFilterEnum.Ignore};
        _back.AddThemeStyleboxOverride("panel",HubSkin.Frame("sky"));_root.AddChild(_back);
        _hint=new Label{Name="Hint",Position=new Vector2(15,92),Size=new Vector2(184,31),AutowrapMode=TextServer.AutowrapMode.WordSmart,MouseFilter=Control.MouseFilterEnum.Ignore};
        HubSkin.Caption(_hint,11);_hint.TextOverrunBehavior=TextServer.OverrunBehavior.TrimEllipsis;_root.AddChild(_hint);
        _progress=new Label{Name="GuideProgress",Position=new Vector2(15,79),Size=new Vector2(184,13),MouseFilter=Control.MouseFilterEnum.Ignore};
        HubSkin.Caption(_progress,10);_root.AddChild(_progress);
        _toggle=new Button{Name="Toggle",Position=new Vector2(344,210),Size=new Vector2(139,22),Visible=false,FocusMode=Control.FocusModeEnum.None};
        _toggle.AddThemeFontSizeOverride("font_size",11);_toggle.Pressed+=_profile.ToggleGuide;_root.AddChild(_toggle);
        _chime=new AudioStreamPlayer{Name="MilestoneChime",Stream=_sharedChime??=GD.Load<AudioStream>("res://assets/audio/guide_chime.wav"),VolumeDb=-13,Bus="SFX"};AddChild(_chime);
        _profile.Changed+=Refresh;_profile.Milestone+=PlayCue;Refresh();
    }
    public void SetHubExpanded(bool expanded)=>_toggle.Visible=expanded;
    public override void _Process(double delta) => _root.Visible=!_player.InputLocked&&!(GetParent().GetNodeOrNull<InventoryHud>("InventoryHud")?.CinematicActive??false);
    public override void _ExitTree()
    {
        if(_profile is null)return;
        _chime.Stop();
        _profile.Changed-=Refresh;
        _farm.Changed-=Refresh;_quest.Changed-=Refresh;_profile.Milestone-=PlayCue;
    }
    private void PlayCue()
    {
        if(DisplayServer.GetName()!="headless")_chime.Play();
    }
    private void Refresh()
    {
        _back.Visible=_hint.Visible=_progress.Visible=!_profile.GuideHidden;
        int complete=System.Numerics.BitOperations.PopCount((uint)_profile.Completed);
        _progress.Text=L.F("First steps: {0}/5",complete);
        string hint=QuestJournal.VillageGuide(_profile.Completed,_farm,_quest);
        if(_farm.Weather==WeatherKind.Rainy && hint=="E: Water the planted Moonroot.")hint="Rain waters Moonroot today. Rest at the cottage or explore.";
        _hint.Text=L.F("GUIDE  /  {0}",L.T(hint));_hint.TooltipText=_hint.Text;
        _toggle.Text=L.T(_profile.GuideHidden?"Show guide":"Hide guide");
    }
}
