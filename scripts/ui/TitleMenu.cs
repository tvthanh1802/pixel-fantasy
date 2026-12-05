using Godot;
using PixelFantasy.Core;
using PixelFantasy.Systems;
using PixelFantasy.World;

namespace PixelFantasy.UI;

public partial class TitleMenu : Control
{
    private SaveSession _save;
    private SceneManager _scenes;
    private Label _status;
    private Button _continue;
    private bool _starting;
    private SettingsPanel _settings;

    public override void _Ready()
    {
        _save=GetNode<SaveSession>("/root/SaveSession");
        _scenes=GetNode<SceneManager>("/root/SceneManager");
        GameManager game=GetNode<GameManager>("/root/GameManager");
        if(!game.IsPlaying)game.StartGame();
        TextureRect background=new() { Name="Background",Texture=GD.Load<Texture2D>("res://assets/sprites/ui/title_background.png"),ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,StretchMode=TextureRect.StretchModeEnum.KeepAspectCovered,MouseFilter=MouseFilterEnum.Ignore };
        AddChild(background);background.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        ColorRect shade=new(){Color=new Color(0.025f,0.07f,0.06f,0.83f),Position=new Vector2(14,14),Size=new Vector2(292,332),MouseFilter=MouseFilterEnum.Ignore};
        AddChild(shade);
        AddLabel("Title","PIXELFANTASY",28,30,268,36,28,new Color("fbe3a6"));
        AddLabel("Subtitle","Echoes of Aetheria",29,66,268,26,18,new Color("bdedcf"));
        AddLabel("Chapter","THE FIRST FLOW  /  VERTICAL SLICE",29,98,268,20,11,new Color("c3d6bf"));
        _continue=AddButton("Continue","Continue adventure",29,137,260,38,()=>ContinueGame());
        AddButton("NewGame","New adventure",29,183,260,38,()=>StartNew());
        AddButton("Settings","Settings",29,229,126,38,()=>_settings.Open());
        AddButton("Quit","Quit",163,229,126,38,()=>GetTree().Quit());
        _status=AddLabel("Status","",29,276,260,45,13,new Color("fbe3a6"));
        _status.AutowrapMode=TextServer.AutowrapMode.WordSmart;
        AddLabel("Version",GameInfo.Version,29,321,260,18,11,new Color("b9cebd"));
        _settings=new SettingsPanel{Name="SettingsPanel"};AddChild(_settings);
        Refresh();
    }

    private Label AddLabel(string name,string value,int x,int y,int w,int h,int font,Color color)
    {
        Label label=new(){Name=name,Text=value,Position=new Vector2(x,y),Size=new Vector2(w,h),MouseFilter=MouseFilterEnum.Ignore};
        label.AddThemeFontSizeOverride("font_size",font);label.AddThemeColorOverride("font_color",color);AddChild(label);return label;
    }
    private Button AddButton(string name,string value,int x,int y,int w,int h,System.Action action)
    {
        Button button=new(){Name=name,Text=value,Position=new Vector2(x,y),Size=new Vector2(w,h),FocusMode=FocusModeEnum.None};
        button.AddThemeFontSizeOverride("font_size",16);button.Pressed+=action;AddChild(button);return button;
    }
    private void Refresh()
    {
        _continue.Disabled=!_save.TryRead(out _,out string message,_save.ActivePath);
        _status.Text=message+(_continue.Disabled?"":"\nNew adventure preserves the save until you save again.");
    }
    public override void _Input(InputEvent input)
    {
        if(input is not InputEventKey key || !key.Pressed || key.Echo || _starting || _settings is null)return;
        if(_settings.Visible && key.Keycode is Key.Escape or Key.F1)
        { _settings.Cancel();GetViewport().SetInputAsHandled(); }
        else if(!_settings.Visible && key.Keycode==Key.F1)
        { _settings.Open();GetViewport().SetInputAsHandled(); }
    }
    public bool StartNew()
    {
        if(_starting || _scenes.IsTransitioning || _settings.Visible)return false;
        _starting=_scenes.ChangeScene(CharacterCreation.Path)==Error.Ok;
        return _starting;
    }
    public bool ContinueGame()
    {
        if(_starting || _scenes.IsTransitioning || _settings.Visible)return false;
        if(!_save.TryRead(out SaveData data,out string message,_save.ActivePath)){_status.Text=message;return false;}
        if(!_save.TryRestore(data)){_status.Text="Unable to restore save.";return false;}
        _starting=_scenes.ChangeScene(SaveSession.RegionPath(data.Region))==Error.Ok;
        return _starting;
    }
}
