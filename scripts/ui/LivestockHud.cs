using System;
using Godot;
using PixelFantasy.Systems;
using L=PixelFantasy.Systems.LocaleText;
namespace PixelFantasy.UI;

public partial class LivestockHud : CanvasLayer
{
    private FishingModel _fishing;private LivestockModel _model;private FarmingModel _farm;private InventoryModel _bag;private NpcModel _npc;private PreferenceSession _prefs;
    private Control _root;private Label _title,_hint,_status,_feedback;private Button _build,_adopt,_pet,_feed,_collect,_close;
    private LivestockKind _kind;
    public bool IsOpen=>_root!=null&&_root.Visible;
    public event Action Closed;
    public void Configure(LivestockModel model,FarmingModel farm,InventoryModel bag,NpcModel npc,FishingModel fishing=null)
    {
        _fishing=fishing;_model=model;_farm=farm;_bag=bag;_npc=npc;_prefs=GetNode<PreferenceSession>("/root/PreferenceSession");Layer=8;
        _root=new Control{Name="Root",MouseFilter=Control.MouseFilterEnum.Stop};AddChild(_root);_root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        _root.AddChild(new ColorRect{Size=new Vector2(640,360),Color=new Color(0,0,0,.45f),MouseFilter=Control.MouseFilterEnum.Stop});
        var panel=new Panel{Name="Panel",Position=new Vector2(20,20),Size=new Vector2(600,320)};panel.AddThemeStyleboxOverride("panel",new StyleBoxFlat{BgColor=new Color("29372a"),BorderColor=new Color("d5b077"),BorderWidthTop=2,BorderWidthBottom=2,BorderWidthLeft=2,BorderWidthRight=2});_root.AddChild(panel);
        _title=LabelAt(panel,"Title",14,12,572,30,19);
        _hint=LabelAt(panel,"Hint",14,50,572,66,14);_hint.AutowrapMode=TextServer.AutowrapMode.WordSmart;
        _status=LabelAt(panel,"Status",14,118,572,28,14);
        _build=ButtonAt(panel,"Build",14,155,572,()=>Report(TryBuild()));
        _adopt=ButtonAt(panel,"Adopt",14,193,278,()=>Report(TryAdopt()));
        _pet=ButtonAt(panel,"Pet",308,193,278,()=>Report(TryPet()));
        _feed=ButtonAt(panel,"Feed",14,231,278,()=>Report(TryFeed()));
        _collect=ButtonAt(panel,"Collect",308,231,278,()=>Report(TryCollect()));
        _feedback=LabelAt(panel,"Feedback",14,275,430,30,13);_close=ButtonAt(panel,"Close",460,275,126,Close);
        _model.Changed+=Refresh;_farm.Changed+=Refresh;_bag.Changed+=Refresh;_npc.Changed+=Refresh;_prefs.Changed+=Refresh;
        _root.Hide();Refresh();LegacyMenuFlow.Attach(panel);
    }
    private static Label LabelAt(Control panel,string name,int x,int y,int w,int h,int size){var l=new Label{Name=name,Position=new Vector2(x,y),Size=new Vector2(w,h),MouseFilter=Control.MouseFilterEnum.Ignore};l.AddThemeFontSizeOverride("font_size",size);panel.AddChild(l);return l;}
    private static Button ButtonAt(Control panel,string name,int x,int y,int w,Action cb){var b=new Button{Name=name,Position=new Vector2(x,y),Size=new Vector2(w,30),FocusMode=Control.FocusModeEnum.All};b.AddThemeFontSizeOverride("font_size",13);b.Pressed+=cb;panel.AddChild(b);return b;}
    public void Open(LivestockKind kind){if(!LivestockModel.Known(kind))return;_kind=kind;_feedback.Text="";_root.Show();Refresh();MenuAccess.FocusFirst(_root);}
    public void Close(){if(!IsOpen)return;_root.Hide();Closed?.Invoke();}
    private bool Active=>IsOpen&&!GetTree().Paused;
    public CareResult TryBuild()=>Active?_model.Build(_kind,_farm,_bag,_fishing):CareResult.Unavailable;
    public TradeResult TryAdopt()=>Active?_model.Adopt(_kind,_farm,_npc):TradeResult.Unavailable;
    public CareResult TryPet()=>Active?_model.Pet(_kind,_farm):CareResult.Unavailable;
    public CareResult TryFeed()=>Active?_model.Feed(_kind,_farm,_bag):CareResult.Unavailable;
    public CareResult TryCollect()=>Active?_model.Collect(_kind,_farm,_bag):CareResult.Unavailable;
    private void Report(TradeResult r)=>_feedback.Text=L.T(r==TradeResult.Success?"Order completed":r==TradeResult.InsufficientCoins?"Not enough coins.":"Unavailable");
    private void Report(CareResult r)=>_feedback.Text=L.T(r switch{CareResult.Success=>"Order completed",CareResult.MissingMaterials=>"Need materials",CareResult.AlreadyDone=>"Done today",CareResult.NotReady=>"Not ready yet",CareResult.BackpackFull=>"Backpack is full",_=>"Unavailable"});
    private void Refresh()
    {
        var a=_model.Get(_kind);int day=_farm.Day;string feed=LivestockModel.FeedId(_kind);string product=LivestockModel.ProductId(_kind);
        _title.Text=L.F("WILLOW ISLE / {0}",L.T(LivestockModel.Name(_kind)));
        _hint.Text=L.T("Build a shelter and adopt an animal. Pet and feed it each day. Collect products the next morning; trust 3+ doubles the next feed reward. Missed days do not harm animals.");
        if(_kind==LivestockKind.Duck&&!LivestockModel.SiteAvailable(_kind,_farm,_fishing))_hint.Text=L.T("Build the fishpond before raising Reed ducks.");
        _hint.AddThemeFontSizeOverride("font_size",_prefs.Current.LargeDialogue?16:14);
        _status.Text=a.Adopted?L.F("Trust: {0}/5 | {1}",a.Trust,L.T(a.Pending==0?"Ready to feed":_model.Ready(_kind,day)?"Product ready":"Product tomorrow")):L.T(a.Built?"Ready to adopt":"Shelter not built");
        _build.Text=L.F("Build: planks {0}/{1} + fittings {2}/{3}",_bag.Count("wooden_plank"),LivestockModel.Planks(_kind),_bag.Count("stone_fitting"),LivestockModel.Fittings(_kind));
        _adopt.Text=L.F("Adopt: {0}c (have {1})",LivestockModel.AdoptionCoins(_kind),_npc.Coins);
        _pet.Text=L.T("Pet animal");_feed.Text=L.F("Feed {0} ({1}/1)",L.T(GD.Load<ItemDefinition>($"res://resources/items/{feed}.tres").DisplayName),_bag.Count(feed));
        _collect.Text=L.F("Collect {0} x{1}",L.T(GD.Load<ItemDefinition>($"res://resources/items/{product}.tres").DisplayName),a.Pending);
        _build.Disabled=a.Built||!LivestockModel.SiteAvailable(_kind,_farm,_fishing)||_bag.Count("wooden_plank")<LivestockModel.Planks(_kind)||_bag.Count("stone_fitting")<LivestockModel.Fittings(_kind);
        _adopt.Disabled=!a.Built||a.Adopted||_npc.Coins<LivestockModel.AdoptionCoins(_kind);_pet.Disabled=!a.Adopted||a.LastPetDay==day;
        _feed.Disabled=!a.Adopted||a.Pending>0||a.LastFeedDay==day||_bag.Count(feed)<1||day==int.MaxValue;_collect.Disabled=!_model.Ready(_kind,day);_close.Text=L.T("Close (Esc)");
    }
    public override void _ExitTree(){if(_model!=null){_model.Changed-=Refresh;_farm.Changed-=Refresh;_bag.Changed-=Refresh;_npc.Changed-=Refresh;_prefs.Changed-=Refresh;}}
}
