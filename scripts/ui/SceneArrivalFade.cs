using Godot;
using PixelFantasy.Systems;

namespace PixelFantasy.UI;

// Arrival-only visual: does not extend SceneManager's transition guard or capture input.
public partial class SceneArrivalFade : CanvasLayer
{
    private ColorRect _shade;
    private PreferenceSession _prefs;
    private float _remaining;
    public const float Duration=.24f;
    public bool Active=>_remaining>0;
    public override void _Ready()
    {
        Layer=30;ProcessMode=ProcessModeEnum.Always;
        _shade=new ColorRect{Name="Shade",Color=new Color("503b2e00"),MouseFilter=Control.MouseFilterEnum.Ignore,Visible=false};
        AddChild(_shade);_shade.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        GetTree().SceneChanged+=Begin;
        SetProcess(false);
    }
    public void Begin()
    {
        _prefs??=GetNodeOrNull<PreferenceSession>("/root/PreferenceSession");
        if(_prefs?.Current.ReducedMotion!=false){Reset();return;}
        _remaining=Duration;_shade.Show();_shade.Color=new Color(new Color("503b2e"),.7f);SetProcess(true);
    }
    private void Reset(){_remaining=0;_shade.Hide();SetProcess(false);}
    public override void _Process(double delta)
    {
        if(_prefs?.Current.ReducedMotion!=false){Reset();return;}
        _remaining=Mathf.Max(0,_remaining-(float)delta);
        if(_remaining<=0){Reset();return;}
        _shade.Color=new Color(new Color("503b2e"),.7f*_remaining/Duration);
    }
    public override void _ExitTree()=>GetTree().SceneChanged-=Begin;
}
