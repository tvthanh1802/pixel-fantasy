using System;
using Godot;
using PixelFantasy.Player;
using PixelFantasy.Systems;
using PixelFantasy.World;
using L=PixelFantasy.Systems.LocaleText;

namespace PixelFantasy.UI;

public partial class CartographyPanel : Control
{
    private CartographyModel _model;
    private MemoryJournal _memory;
    private PixelFantasy.World.World _world;
    private PlayerController _player;
    private PreferenceSession _prefs;
    private Label _title,_status,_bearing,_forest,_mine,_hint;
    private Button _action,_close;
    private bool _withLyra;
    public bool WithLyra=>Visible&&_withLyra;
    public event Action Closed;

    public void Configure(NpcSession npc,PixelFantasy.World.World world,PlayerController player)
    {
        _model=npc.Cartography;_memory=npc.Memory;_world=world;_player=player;_prefs=GetNode<PreferenceSession>("/root/PreferenceSession");
        MouseFilter=MouseFilterEnum.Stop;SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        AddChild(new ColorRect{Size=new Vector2(640,360),Color=new Color("172d32"),MouseFilter=MouseFilterEnum.Stop});
        var art=new TextureRect{Position=new Vector2(24,24),Size=new Vector2(100,100),Texture=GD.Load<Texture2D>("res://assets/sprites/ui/cartography/compass.png"),ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,StretchMode=TextureRect.StretchModeEnum.KeepAspectCentered,TextureFilter=CanvasItem.TextureFilterEnum.Nearest,MouseFilter=MouseFilterEnum.Ignore};AddChild(art);
        _title=LabelAt("Title",140,18,480,28,20);
        _status=LabelAt("Status",140,52,480,26,15);
        _bearing=LabelAt("Bearing",140,82,480,44,16);
        _bearing.AutowrapMode=TextServer.AutowrapMode.WordSmart;
        _forest=LabelAt("ForestSurvey",24,144,590,30,16);
        _mine=LabelAt("MineSurvey",24,180,590,30,16);
        _hint=LabelAt("Hint",24,222,590,76,14);_hint.AutowrapMode=TextServer.AutowrapMode.WordSmart;
        _action=ButtonAt("Action",24,312,235,()=>TryAdvance());_close=ButtonAt("Close",506,312,116,()=>Closed?.Invoke());
        _model.Changed+=Refresh;_memory.Changed+=Refresh;_prefs.Changed+=Refresh;Hide();Refresh();
    }
    private Label LabelAt(string name,int x,int y,int w,int h,int size)
    {
        var l=new Label{Name=name,Position=new Vector2(x,y),Size=new Vector2(w,h),MouseFilter=MouseFilterEnum.Ignore};
        l.AddThemeFontSizeOverride("font_size",size);l.AddThemeColorOverride("font_color",new Color("fbe3a6"));AddChild(l);return l;
    }
    private Button ButtonAt(string name,int x,int y,int w,Action action)
    {
        var b=new Button{Name=name,Position=new Vector2(x,y),Size=new Vector2(w,32),FocusMode=FocusModeEnum.All};b.Pressed+=action;b.AddThemeFontSizeOverride("font_size",13);AddChild(b);return b;
    }
    public void Open(bool withLyra){_withLyra=withLyra;Show();Refresh();MenuAccess.FocusFirst(this);}
    public void Dismiss(){_withLyra=false;Hide();}
    public bool TryAdvance()
    {
        if(!WithLyra||_world is not GreenhavenWorld village||!village.NearLyra())return false;
        return !_model.Calibrated?_model.Calibrate(_memory):_model.Chart();
    }
    private void Refresh()
    {
        _title.Text=L.T("ECHO COMPASS / Cartography");
        _status.Text=L.T(_model.Charted?"Route chart completed":_model.Calibrated?"Compass calibrated":"Compass not calibrated");
        _forest.Text=L.T("Greenwood")+"  ·  "+L.T(_model.Surveyed(SurveySite.Greenwood)?"Survey recorded":"Not surveyed");
        _mine.Text=L.T("Ancient Mine")+"  ·  "+L.T(_model.Surveyed(SurveySite.AncientMine)?"Survey recorded":"Not surveyed");
        _bearing.Text=L.T("No active survey signal");
        if(_model.Calibrated&&_world.Entities.GetNodeOrNull<SurveyBeacon>("SurveyBeacon") is SurveyBeacon target&&!_model.Surveyed(target.Site))
        {
            Vector2 delta=target.GlobalPosition-_player.GlobalPosition;
            _bearing.Text=L.F("Signal: {0} · {1} tiles",L.T(CartographyModel.Direction(delta)),Mathf.CeilToInt(delta.Length()/16));
        }
        _hint.Text=L.T(_model.Charted?"Your chart is displayed at Lyra's research table.":!_model.Calibrated?"Interpret both Memory Journal records with Lyra to calibrate the compass.":"Follow the signal in Greenwood and the mine, then return to Lyra with both surveys.");
        _hint.AddThemeFontSizeOverride("font_size",_prefs.Current.LargeDialogue?16:14);
        _action.Text=L.T(!_model.Calibrated?"Calibrate compass":_model.Charted?"Chart complete":"Compile route chart");
        _action.Disabled=!_withLyra||(! _model.Calibrated?!_model.CanCalibrate(_memory):!_model.CanChart);
        _action.Visible=_withLyra;_close.Text=L.T("Close (Esc)");
    }
    public override void _ExitTree(){if(_model!=null)_model.Changed-=Refresh;if(_memory!=null)_memory.Changed-=Refresh;if(_prefs!=null)_prefs.Changed-=Refresh;}
}
