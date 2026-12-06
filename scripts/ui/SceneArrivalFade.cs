using Godot;
using PixelFantasy.Systems;

namespace PixelFantasy.UI;

// Arrival-only visual: does not extend SceneManager's transition guard or capture input.
public partial class SceneArrivalFade : CanvasLayer
{
    private ColorRect _shade;
    private Label _loading, _tip;
    private PixelFantasy.Core.SceneManager _scenes;
    private PreferenceSession _prefs;
    private float _remaining;
    public const float Duration=.24f;
    public bool Active=>_remaining>0;
    public override void _Ready()
    {
        Layer=30;ProcessMode=ProcessModeEnum.Always;
        _shade=new ColorRect{Name="Shade",Color=new Color("503b2e00"),MouseFilter=Control.MouseFilterEnum.Ignore,Visible=false};
        AddChild(_shade);_shade.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        _loading=new Label{Name="LoadingCaption",HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center,MouseFilter=Control.MouseFilterEnum.Ignore};
        _loading.AddThemeFontSizeOverride("font_size",18);
        _shade.AddChild(_loading);_loading.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        _tip=new Label{Name="LoadingTip",HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center,MouseFilter=Control.MouseFilterEnum.Ignore};
        _tip.AddThemeFontSizeOverride("font_size",12);_shade.AddChild(_tip);
        _tip.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);_tip.OffsetTop=44;
        _scenes=GetParent<PixelFantasy.Core.SceneManager>();
        _scenes.SceneChanging+=ShowLoading;
        _scenes.SceneChangeFailed+=Failure;
        GetTree().SceneChanged+=Begin;
        SetProcess(false);
    }
    private void ShowLoading(string path)
    {
        _remaining=0;SetProcess(false);
        _loading.Text=LocaleText.T("Loading adventure…");
        _tip.Text=LocaleText.T("Explore at your own pace.");_tip.Show();_loading.Show();_shade.Show();_shade.Color=new Color("503b2e");
    }
    private void Failure(string path,Error error)
    {
        if(!_scenes.IsTransitioning)Reset();
    }
    public void Begin()
    {
        _loading.Hide();_tip.Hide();
        _prefs??=GetNodeOrNull<PreferenceSession>("/root/PreferenceSession");
        if(_prefs?.Current.ReducedMotion!=false){Reset();return;}
        _remaining=Duration;_shade.Show();_shade.Color=new Color(new Color("503b2e"),.7f);SetProcess(true);
    }
    private void Reset(){_remaining=0;_loading.Hide();_tip.Hide();_shade.Hide();SetProcess(false);}
    public override void _Process(double delta)
    {
        if(_prefs?.Current.ReducedMotion!=false){Reset();return;}
        _remaining=Mathf.Max(0,_remaining-(float)delta);
        if(_remaining<=0){Reset();return;}
        _shade.Color=new Color(new Color("503b2e"),.7f*_remaining/Duration);
    }
    public override void _ExitTree()
    {
        GetTree().SceneChanged-=Begin;
        _scenes.SceneChanging-=ShowLoading;
        _scenes.SceneChangeFailed-=Failure;
    }
}
