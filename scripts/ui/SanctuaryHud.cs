using System;
using Godot;
using PixelFantasy.Systems;
using L=PixelFantasy.Systems.LocaleText;

namespace PixelFantasy.UI;
public partial class SanctuaryHud : CanvasLayer
{
    private SanctuaryModel _model;
    private InventoryModel _bag;
    private FarmingModel _farm;
    private PreferenceSession _prefs;
    private Panel _panel;
    private Control _root;
    private Label _title,_hint,_materials,_feedback;
    private Button _build,_weave,_close;
    private readonly Label[] _names=new Label[2],_info=new Label[2];
    private readonly Button[,] _actions=new Button[2,4];
    public bool IsOpen=>_root!=null&&_root.Visible;
    public event Action Closed;
    public void Configure(SanctuaryModel model,InventoryModel bag,FarmingModel farm)
    {
        _model=model;_bag=bag;_farm=farm;_prefs=GetNode<PreferenceSession>("/root/PreferenceSession");
        Layer=8;_root=new Control{Name="Root",MouseFilter=Control.MouseFilterEnum.Stop};AddChild(_root);_root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        _root.AddChild(new ColorRect{Size=new Vector2(640,360),Color=new Color(0,0,0,.45f),MouseFilter=Control.MouseFilterEnum.Stop});
        _panel=new Panel{Name="Panel",Position=new Vector2(14,12),Size=new Vector2(612,336)};_panel.AddThemeStyleboxOverride("panel",new StyleBoxFlat{BgColor=new Color("263b32"),BorderColor=new Color("d5b077"),BorderWidthLeft=2,BorderWidthRight=2,BorderWidthTop=2,BorderWidthBottom=2});_root.AddChild(_panel);
        _title=LabelAt("Title",14,8,580,27,20);_hint=LabelAt("Hint",14,36,580,42,13);_hint.AutowrapMode=TextServer.AutowrapMode.WordSmart;
        _materials=LabelAt("Materials",14,79,400,24,13);_build=ButtonAt("Build",436,76,160,()=>Report(TryBuild()));
        for(int i=0;i<2;i++)
        {
            int y=116+i*78;var k=(SanctuaryKind)i;
            _panel.AddChild(new TextureRect{Name="Art"+i,Texture=GD.Load<Texture2D>("res://assets/sprites/creatures/"+(i==0?"moonhare":"fernfinch")+"_awake.png"),Position=new Vector2(14,y),Size=new Vector2(45,45),ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,StretchMode=TextureRect.StretchModeEnum.KeepAspectCentered,TextureFilter=CanvasItem.TextureFilterEnum.Nearest,MouseFilter=Control.MouseFilterEnum.Ignore});
            _names[i]=LabelAt("Name"+i,65,y,530,22,15);_info[i]=LabelAt("Info"+i,65,y+22,530,20,12);
            for(int j=0;j<4;j++){int action=j;_actions[i,j]=ButtonAt("Care"+i+"_"+j,65+j*132,y+42,125,()=>Report(TryCare(k,action)));}
        }
        _weave=ButtonAt("Weave",14,278,285,()=>{_feedback.Text=L.T(TryWeave()==CraftResult.Success?"Woven: Aether thread":"Cannot weave: check materials and bag");});
        _close=ButtonAt("Close",480,278,116,Close);
        _feedback=LabelAt("Feedback",14,309,580,22,12);
        _model.Changed+=Refresh;_bag.Changed+=Refresh;_farm.Changed+=Refresh;_prefs.Changed+=Refresh;_root.Hide();Refresh();
        LegacyMenuFlow.Attach(_panel);
    }
    private Label LabelAt(string name,int x,int y,int w,int h,int font)
    {var l=new Label{Name=name,Position=new Vector2(x,y),Size=new Vector2(w,h),MouseFilter=Control.MouseFilterEnum.Ignore};l.AddThemeFontSizeOverride("font_size",font);_panel.AddChild(l);return l;}
    private Button ButtonAt(string name,int x,int y,int w,Action action)
    {var b=new Button{Name=name,Position=new Vector2(x,y),Size=new Vector2(w,28),FocusMode=Control.FocusModeEnum.All};b.AddThemeFontSizeOverride("font_size",12);b.Pressed+=action;_panel.AddChild(b);return b;}
    public void Open(){_feedback.Text="";_root.Show();Refresh();MenuAccess.FocusFirst(_root);}
    public void Close(){if(!IsOpen)return;_root.Hide();Closed?.Invoke();}
    private bool Active=>IsOpen&&!GetTree().Paused;
    public CareResult TryBuild()=>Active?_model.Build(_bag):CareResult.Unavailable;
    public CareResult TryCare(SanctuaryKind k,int action)
    {
        if(!Active)return CareResult.Unavailable;
        return action switch{0=>_model.Invite(k)?CareResult.Success:CareResult.Unavailable,1=>_model.Pet(k,_farm.Day),2=>_model.Feed(k,_farm.Day,_bag),3=>_model.Collect(k,_farm.Day,_bag),_=>CareResult.Unavailable};
    }
    public CraftResult TryWeave()=>Active?_model.Weave(_bag):CraftResult.Unavailable;
    private void Report(CareResult r)=>_feedback.Text=L.T(r switch{CareResult.Success=>"Sanctuary updated",CareResult.AlreadyDone=>"Care already given today",CareResult.MissingMaterials=>"Need materials",CareResult.NotReady=>"Gift not ready yet",CareResult.BackpackFull=>"Backpack is full",_=>"Unavailable"});
    private void Refresh()
    {
        _title.Text=L.T("LIVING SANCTUARY");_hint.Text=L.T("Observe creatures in Greenwood, build a refuge, then invite them. Pet and feed daily; gifts ripen tomorrow. No missed-day penalty.");
        _hint.AddThemeFontSizeOverride("font_size",_prefs.Current.LargeDialogue?14:12);
        _materials.Text=_model.Built?L.T("Sanctuary built"):L.F("Planks: {0}/4 | Fittings: {1}/2",_bag.Count("wooden_plank"),_bag.Count("stone_fitting"));
        _build.Text=L.T("Build shelter");_build.Disabled=_model.Built||_bag.Count("wooden_plank")<4||_bag.Count("stone_fitting")<2;
        for(int i=0;i<2;i++)
        {
            var k=(SanctuaryKind)i;var c=_model.Get(k);int day=_farm.Day;
            _names[i].Text=L.T(SanctuaryModel.Name(k))+"  ·  "+L.T(c.Adopted?"Resident":c.Observed?"Observed":"Find in Greenwood");
            _info[i].Text=L.F("Trust {0}/10 | Food: {1} ({2}) | {3}",c.Trust,L.T(i==0?"Moonroot":"Goldenwheat"),_bag.Count(SanctuaryModel.FeedId(k)),L.T(_model.Ready(k,day)?"Gift ready":c.PendingDay>0?"Gift tomorrow":"No gift"));
            var labels=new[]{"Invite","Pet","Feed","Collect gift"};
            for(int j=0;j<4;j++)_actions[i,j].Text=L.T(labels[j]);
            _actions[i,0].Disabled=!_model.Built||!c.Observed||c.Adopted;
            _actions[i,1].Disabled=!c.Adopted||c.LastPetDay==day;
            _actions[i,2].Disabled=!c.Adopted||c.LastFeedDay==day||_bag.Count(SanctuaryModel.FeedId(k))==0;
            _actions[i,3].Disabled=!_model.Ready(k,day);
        }
        _weave.Text=L.F("Weave thread (fluff {0}, feather {1})",_bag.Count("moon_fluff"),_bag.Count("fern_feather"));_weave.Disabled=_model.Weave(_bag,false)!=CraftResult.Success;
        _close.Text=L.T("Close (Esc)");
    }
    public override void _ExitTree(){if(_model!=null)_model.Changed-=Refresh;if(_bag!=null)_bag.Changed-=Refresh;if(_farm!=null)_farm.Changed-=Refresh;if(_prefs!=null)_prefs.Changed-=Refresh;}
}
