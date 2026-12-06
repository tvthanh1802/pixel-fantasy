using System;
using Godot;
using PixelFantasy.Systems;
using L=PixelFantasy.Systems.LocaleText;

namespace PixelFantasy.UI;
public partial class TeaGardenHud : CanvasLayer
{
    private TeaGardenModel _model;private FriendshipModel _friends;private InventoryModel _bag;private FarmingModel _farm;private PreferenceSession _prefs;
    private Control _root;private Panel _panel;private Label _title,_hint,_materials,_feedback,_elara,_garrick;private Button _build,_brew,_shareE,_shareG,_claim,_close;
    public bool IsOpen=>_root!=null&&_root.Visible;
    public event Action Closed;
    public void Configure(TeaGardenModel model,FriendshipModel friends,InventoryModel bag,FarmingModel farm)
    {
        _model=model;_friends=friends;_bag=bag;_farm=farm;_prefs=GetNode<PreferenceSession>("/root/PreferenceSession");Layer=8;
        _root=new Control{Name="Root",MouseFilter=Control.MouseFilterEnum.Stop};AddChild(_root);_root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        _root.AddChild(new ColorRect{Size=new Vector2(640,360),Color=new Color(0,0,0,.45f),MouseFilter=Control.MouseFilterEnum.Stop});
        _panel=new Panel{Name="Panel",Position=new Vector2(20,15),Size=new Vector2(600,330)};_panel.AddThemeStyleboxOverride("panel",new StyleBoxFlat{BgColor=new Color("263b32"),BorderColor=new Color("d5b077"),BorderWidthLeft=2,BorderWidthRight=2,BorderWidthTop=2,BorderWidthBottom=2});_root.AddChild(_panel);
        _title=LabelAt("Title",14,10,572,28,20);_hint=LabelAt("Hint",14,42,572,48,14);_hint.AutowrapMode=TextServer.AutowrapMode.WordSmart;
        _materials=LabelAt("Materials",14,94,410,24,13);_build=ButtonAt("Build",436,90,150,()=>Report(TryBuild().ToString()));
        _brew=ButtonAt("Brew",14,128,572,()=>Report(TryBrew().ToString()));
        _elara=LabelAt("Elara",14,174,370,24,15);_shareE=ButtonAt("ShareElara",392,170,194,()=>ReportShare(FriendNpc.Elara));
        _garrick=LabelAt("Garrick",14,211,370,24,15);_shareG=ButtonAt("ShareGarrick",392,207,194,()=>ReportShare(FriendNpc.Garrick));
        _claim=ButtonAt("Claim",14,251,310,()=>Report(TryClaim().ToString()));_close=ButtonAt("Close",470,251,116,Close);
        _feedback=LabelAt("Feedback",14,290,572,25,13);
        _model.Changed+=Refresh;_friends.Changed+=Refresh;_bag.Changed+=Refresh;_farm.Changed+=Refresh;_prefs.Changed+=Refresh;_root.Hide();Refresh();
        LegacyMenuFlow.Attach(_panel);
    }
    private Label LabelAt(string n,int x,int y,int w,int h,int font){var l=new Label{Name=n,Position=new Vector2(x,y),Size=new Vector2(w,h)};l.AddThemeFontSizeOverride("font_size",font);_panel.AddChild(l);return l;}
    private Button ButtonAt(string n,int x,int y,int w,Action a){var b=new Button{Name=n,Position=new Vector2(x,y),Size=new Vector2(w,30),FocusMode=Control.FocusModeEnum.All};b.AddThemeFontSizeOverride("font_size",13);b.Pressed+=a;_panel.AddChild(b);return b;}
    public void Open(){_feedback.Text="";_root.Show();Refresh();MenuAccess.FocusFirst(_root);}
    public void Close(){if(!IsOpen)return;_root.Hide();Closed?.Invoke();}
    private bool Active=>IsOpen&&!GetTree().Paused;
    public CareResult TryBuild()=>Active?_model.Build(_bag):CareResult.Unavailable;
    public CraftResult TryBrew()=>Active?_model.Brew(_bag):CraftResult.Unavailable;
    public CareResult TryClaim()=>Active?_model.Claim(_bag,_friends):CareResult.Unavailable;
    public FriendshipResult TryShare(FriendNpc npc,out int gained){gained=0;return Active?_model.Share(npc,_farm.Day,_bag,_friends,out gained):FriendshipResult.Unavailable;}
    private void Report(string result)=>_feedback.Text=L.T(result switch{"Success"=>"Garden updated","MissingMaterials"=>"Need materials","BackpackFull"=>"Backpack is full",_=>"Unavailable"});
    private void ReportShare(FriendNpc npc){var r=TryShare(npc,out int gained);_feedback.Text=r==FriendshipResult.Success?L.F("Friendship +{0}",gained):L.T(r==FriendshipResult.AlreadyToday?"Done today":r==FriendshipResult.MissingGift?"No gift in bag":"Unavailable");}
    private void Refresh()
    {
        _title.Text=L.T("JADELEAF TEA GARDEN");_hint.Text=L.T("Build a pavilion. Brew Jade tea and invite a friend for a cup; share with both to earn a garden charm.");
        _hint.AddThemeFontSizeOverride("font_size",_prefs.Current.LargeDialogue?16:14);
        _materials.Text=_model.Built?L.T("Tea pavilion complete"):L.F("Planks: {0}/3 | Fittings: {1}/1",_bag.Count("wooden_plank"),_bag.Count("stone_fitting"));
        _build.Text=L.T("Build pavilion");_build.Disabled=_model.Built||_bag.Count("wooden_plank")<3||_bag.Count("stone_fitting")<1;
        _brew.Text=L.F("Brew Jade tea (leaves {0}, wood {1})",_bag.Count("jadeleaf"),_bag.Count("wood"));_brew.Disabled=_model.Brew(_bag,false)!=CraftResult.Success;
        _elara.Text=L.F("Elara: {0}/100 | Cups: {1}",_friends.Get(FriendNpc.Elara).Points,_bag.Count("jade_tea"));
        _garrick.Text=L.F("Garrick: {0}/100 | Cups: {1}",_friends.Get(FriendNpc.Garrick).Points,_bag.Count("jade_tea"));
        _shareE.Text=_shareG.Text=L.T("Share tea (+6)");
        _shareE.Disabled=!_model.Built||_friends.PreviewTea(FriendNpc.Elara,_farm.Day,_bag)!=FriendshipResult.Success;
        _shareG.Disabled=!_model.Built||_friends.PreviewTea(FriendNpc.Garrick,_farm.Day,_bag)!=FriendshipResult.Success;
        _claim.Text=L.T(_model.CharmClaimed?"Garden charm earned":"Claim garden charm");_claim.Disabled=!_model.CanClaim(_friends);_close.Text=L.T("Close (Esc)");
    }
    public override void _ExitTree(){if(_model!=null)_model.Changed-=Refresh;if(_friends!=null)_friends.Changed-=Refresh;if(_bag!=null)_bag.Changed-=Refresh;if(_farm!=null)_farm.Changed-=Refresh;if(_prefs!=null)_prefs.Changed-=Refresh;}
}
