using System;
using Godot;
using PixelFantasy.Systems;
using L=PixelFantasy.Systems.LocaleText;
namespace PixelFantasy.UI;
public partial class ExpeditionHud : CanvasLayer
{
    private NpcSession _npc;private InventoryModel _bag;private FarmingModel _farm;private PreferenceSession _prefs;
    private Control _root;private Panel _panel;private Label _title,_hint,_status,_details,_feedback;private Button _first,_second,_collect,_close;
    public bool IsOpen=>_root!=null&&_root.Visible;
    public bool HelperMode{get;private set;}
    public event Action Closed;
    public void Configure(NpcSession npc,InventoryModel bag,FarmingModel farm)
    {
        _npc=npc;_bag=bag;_farm=farm;_prefs=GetNode<PreferenceSession>("/root/PreferenceSession");Layer=8;_root=new Control{Name="Root",MouseFilter=Control.MouseFilterEnum.Stop};AddChild(_root);_root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        _root.AddChild(new ColorRect{Size=new Vector2(640,360),Color=new Color(0,0,0,.45f),MouseFilter=Control.MouseFilterEnum.Stop});
        _panel=new Panel{Name="Panel",Position=new Vector2(20,18),Size=new Vector2(600,324)};_panel.AddThemeStyleboxOverride("panel",new StyleBoxFlat{BgColor=new Color("263b32"),BorderColor=new Color("d5b077"),BorderWidthLeft=2,BorderWidthRight=2,BorderWidthTop=2,BorderWidthBottom=2});_root.AddChild(_panel);
        _title=LabelAt("Title",14,10,570,30,20);_hint=LabelAt("Hint",14,48,570,52,14);_hint.AutowrapMode=TextServer.AutowrapMode.WordSmart;
        _status=LabelAt("Status",14,104,570,23,15);_details=LabelAt("Details",14,132,570,38,13);_details.AutowrapMode=TextServer.AutowrapMode.WordSmart;
        _first=ButtonAt("First",14,178,570,()=>Report(HelperMode?TryBuild():TryLaunch(ExpeditionRoute.Greenwood)));
        _second=ButtonAt("Second",14,216,570,()=>Report(HelperMode?TrySchedule():TryLaunch(ExpeditionRoute.AncientMine)));
        _collect=ButtonAt("Collect",14,254,320,()=>Report(TryCollect()));_close=ButtonAt("Close",470,254,114,Close);
        _feedback=LabelAt("Feedback",14,291,570,26,13);
        _npc.Expeditions.Changed+=Refresh;_npc.Cartography.Changed+=Refresh;_npc.FarmHelper.Changed+=Refresh;_bag.Changed+=Refresh;_farm.Changed+=Refresh;_prefs.Changed+=Refresh;
        _root.Hide();Refresh();
        LegacyMenuFlow.Attach(_panel);
    }
    private Label LabelAt(string n,int x,int y,int w,int h,int size){var l=new Label{Name=n,Position=new Vector2(x,y),Size=new Vector2(w,h)};l.AddThemeFontSizeOverride("font_size",size);_panel.AddChild(l);return l;}
    private Button ButtonAt(string n,int x,int y,int w,Action a){var b=new Button{Name=n,Position=new Vector2(x,y),Size=new Vector2(w,30),FocusMode=Control.FocusModeEnum.All};b.AddThemeFontSizeOverride("font_size",13);b.Pressed+=a;_panel.AddChild(b);return b;}
    public void Open(bool helper){HelperMode=helper;_feedback.Text="";_root.Show();Refresh();MenuAccess.FocusFirst(_root);}
    public void Close(){if(!IsOpen)return;_root.Hide();Closed?.Invoke();}
    private bool Active=>IsOpen&&!GetTree().Paused;
    public CareResult TryLaunch(ExpeditionRoute route)=>Active&&!HelperMode?_npc.Expeditions.Launch(route,_farm.Day,_bag,_npc.Cartography):CareResult.Unavailable;
    public CareResult TryCollect()=>Active&&!HelperMode?_npc.Expeditions.Collect(_farm.Day,_bag):CareResult.Unavailable;
    public CareResult TryBuild()=>Active&&HelperMode?_npc.FarmHelper.Build(_bag,_npc.Expeditions):CareResult.Unavailable;
    public CareResult TrySchedule()=>Active&&HelperMode?_npc.FarmHelper.Schedule(_farm.Day,_bag):CareResult.Unavailable;
    private void Report(CareResult r)=>_feedback.Text=L.T(r switch{CareResult.Success=>"Order completed",CareResult.MissingMaterials=>"Need materials",CareResult.BackpackFull=>"Backpack is full",CareResult.NotReady=>"Not ready yet",CareResult.AlreadyDone=>"Already scheduled",_=>"Unavailable"});
    private void Refresh()
    {
        var ex=_npc.Expeditions;var helper=_npc.FarmHelper;var p=helper.Capture();
        _title.Text=L.T(HelperMode?"SPROUTLING FARM HELPER":"EXPLORERS' DISPATCH");
        _hint.Text=L.T(HelperMode?"Build a station after an expedition. Assign one wheat to water up to three dry crops tomorrow. No automatic repeat.":"Finish Lyra's route chart to dispatch expeditions. Supply provisions, wait in game days, then collect the returned materials.");
        _hint.AddThemeFontSizeOverride("font_size",_prefs.Current.LargeDialogue?16:14);
        _close.Text=L.T("Close (Esc)");_collect.Visible=!HelperMode;
        if(HelperMode)
        {
            _status.Text=L.T(!helper.Built?"Helper station not built":p.ScheduledDay>0?"Watering scheduled for tomorrow":"Helper ready");
            _details.Text=L.F("Last watered: {0} plots | Day {1}",p.LastWatered,p.LastWorkedDay);
            _first.Text=L.F("Build: planks {0}/2 | waystone {1}/1",_bag.Count("wooden_plank"),_bag.Count("waystone_shard"));
            _first.Disabled=helper.Built||ex.Completed<1||_bag.Count("wooden_plank")<2||_bag.Count("waystone_shard")<1;
            _second.Text=L.F("Schedule watering: Goldenwheat {0}/1",_bag.Count("goldenwheat"));_second.Disabled=!helper.Built||p.ScheduledDay>0||_bag.Count("goldenwheat")<1;
        }
        else
        {
            _status.Text=!_npc.Cartography.Charted?L.T("Route chart required"):ex.Busy?L.F("{0}: {1}",L.T(ex.Capture().Route==ExpeditionRoute.Greenwood?"Greenwood":"Ancient Mine"),ex.Ready(_farm.Day)?L.T("Ready to collect"):L.F("{0} days remaining",ex.Remaining(_farm.Day))):L.T("Choose expedition");
            _details.Text=L.F("Completed expeditions: {0}",ex.Completed);
            _first.Text=L.F("Greenwood (2 days): bread {0}/1 + plank {1}/1",_bag.Count("hearth_bread"),_bag.Count("wooden_plank"));
            _second.Text=L.F("Mine (3 days): tea {0}/1 + ingot {1}/1",_bag.Count("jade_tea"),_bag.Count("copper_ingot"));
            bool locked=!_npc.Cartography.Charted||ex.Busy;
            _first.Disabled=locked||_bag.Count("hearth_bread")<1||_bag.Count("wooden_plank")<1;_second.Disabled=locked||_bag.Count("jade_tea")<1||_bag.Count("copper_ingot")<1;
            _collect.Text=L.T("Collect expedition reward");_collect.Disabled=!ex.Ready(_farm.Day);
        }
    }
    public override void _ExitTree(){if(_npc!=null){_npc.Expeditions.Changed-=Refresh;_npc.Cartography.Changed-=Refresh;_npc.FarmHelper.Changed-=Refresh;}_bag.Changed-=Refresh;_farm.Changed-=Refresh;_prefs.Changed-=Refresh;}
}
