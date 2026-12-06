using System;
using Godot;
using PixelFantasy.Systems;
using L=PixelFantasy.Systems.LocaleText;
namespace PixelFantasy.UI;

public partial class IslandOrdersHud : CanvasLayer
{
    private IslandOrdersModel _model;private FarmingModel _farm;private InventoryModel _bag;private NpcModel _npc;private PreferenceSession _prefs;
    private Control _root;private Panel _panel;private Label _title,_rank,_hint,_feedback;
    private readonly Label[] _orders=new Label[IslandOrdersModel.Count];private readonly Button[] _deliver=new Button[IslandOrdersModel.Count];
    private readonly System.Collections.Generic.Dictionary<string,ItemDefinition> _items=new();
    private Button _close;
    public bool IsOpen=>_root!=null&&_root.Visible;
    public event Action Closed;
    public void Configure(IslandOrdersModel m,FarmingModel farm,InventoryModel bag,NpcModel npc)
    {
        _model=m;_farm=farm;_bag=bag;_npc=npc;_prefs=GetNode<PreferenceSession>("/root/PreferenceSession");Layer=8;
        _root=new Control{Name="Root",MouseFilter=Control.MouseFilterEnum.Stop};AddChild(_root);_root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        _root.AddChild(new ColorRect{Size=new Vector2(640,360),Color=new Color(0,0,0,.45f),MouseFilter=Control.MouseFilterEnum.Stop});
        _panel=new Panel{Name="Panel",Position=new Vector2(24,24),Size=new Vector2(592,312)};_panel.AddThemeStyleboxOverride("panel",new StyleBoxFlat{BgColor=new Color("29372a"),BorderColor=new Color("d5b077"),BorderWidthTop=2,BorderWidthBottom=2,BorderWidthLeft=2,BorderWidthRight=2});_root.AddChild(_panel);
        _title=LabelAt("Title",14,12,550,28,19);_rank=LabelAt("Rank",14,43,550,24,15);_hint=LabelAt("Hint",14,72,550,44,13);_hint.AutowrapMode=TextServer.AutowrapMode.WordSmart;
        for(int i=0;i<IslandOrdersModel.Count;i++){int idx=i;var spec=IslandOrdersModel.Spec(i);_orders[i]=LabelAt("Order"+i,14,119+i*42,430,35,14);_deliver[i]=ButtonAt("Deliver"+i,450,119+i*42,128,()=>Report(TryDeliver(idx)));}
        _feedback=LabelAt("Feedback",14,266,420,30,13);_close=ButtonAt("Close",450,266,128,Close);
        _root.Hide();_model.Changed+=Refresh;_farm.Changed+=Refresh;_bag.Changed+=Refresh;_npc.Changed+=Refresh;_prefs.Changed+=Refresh;Refresh();
        LegacyMenuFlow.Attach(_panel);
    }
    private Label LabelAt(string name,int x,int y,int w,int h,int size){var l=new Label{Name=name,Position=new Vector2(x,y),Size=new Vector2(w,h),MouseFilter=Control.MouseFilterEnum.Ignore};l.AddThemeFontSizeOverride("font_size",size);_panel.AddChild(l);return l;}
    private Button ButtonAt(string name,int x,int y,int w,Action cb){var b=new Button{Name=name,Position=new Vector2(x,y),Size=new Vector2(w,31),FocusMode=Control.FocusModeEnum.All};b.AddThemeFontSizeOverride("font_size",13);b.Pressed+=cb;_panel.AddChild(b);return b;}
    public void Open(){_root.Show();_feedback.Text="";Refresh();MenuAccess.FocusFirst(_root);}
    public void Close(){if(!IsOpen)return;_root.Hide();Closed?.Invoke();}
    public RequestResult TryDeliver(int index)=>IsOpen&&!GetTree().Paused?_model.Deliver(index,_farm,_bag,_npc):RequestResult.Unavailable;
    private void Report(RequestResult r)=>_feedback.Text=L.T(r==RequestResult.Success?"Order completed":r==RequestResult.MissingItems?"Need materials":"Unavailable");
    private void Refresh()
    {
        _title.Text=L.T("WILLOW ISLE / Deliveries");
        _rank.Text=L.F("Week {0} | Reputation {1}/3 | Delivered {2}",IslandOrdersModel.Week(_farm.Day),_model.Rank,_model.Completed);
        _hint.Text=L.T("Three orders renew every seven game days with alternating menus. Reputation rises at 3, 6 and 12 deliveries; each rank adds 3 coins.");
        for(int i=0;i<IslandOrdersModel.Count;i++){var s=_model.CurrentSpec(i,_farm.Day);if(!_items.TryGetValue(s.Item,out var item)){item=GD.Load<ItemDefinition>($"res://resources/items/{s.Item}.tres");_items.Add(s.Item,item);}_orders[i].Text=L.F("{0}: {1} {2}/{3} | +{4}c",L.T(s.Title),L.T(item.DisplayName),_bag.Count(s.Item),s.Quantity,_model.Reward(i,_farm.Day));bool done=_model.Delivered(i,_farm.Day);_deliver[i].Text=L.T(done?"Delivered":"Deliver");_deliver[i].Disabled=done||_bag.Count(s.Item)<s.Quantity||!_npc.CanCredit(_model.Reward(i,_farm.Day));}
        _close.Text=L.T("Close (Esc)");
    }
    public override void _ExitTree(){if(_model!=null){_model.Changed-=Refresh;_farm.Changed-=Refresh;_bag.Changed-=Refresh;_npc.Changed-=Refresh;_prefs.Changed-=Refresh;}}
}
