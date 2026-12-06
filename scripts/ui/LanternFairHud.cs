using Godot;
using PixelFantasy.Systems;
using L=PixelFantasy.Systems.LocaleText;

namespace PixelFantasy.UI;

public partial class LanternFairHud : CanvasLayer
{
    private LanternFairModel _fair;private FrostArchiveModel _archive;private FarmingModel _farm;private NpcModel _npc;private InventoryModel _bag;
    private readonly System.Collections.Generic.Dictionary<string,ItemDefinition> _items=new();
    private Control _root;private Panel _panel;private Label _title,_summary,_feedback,_archiveStatus;
    private readonly Label[] _row=new Label[4],_cost=new Label[4];
    private readonly Button[] _offer=new Button[4];private Button _share;
    public bool IsOpen=>_root?.Visible==true;
    public event System.Action Closed;
    public event System.Action Rewarded;
    public void Configure(NpcSession npcs,FarmingModel farm,InventoryModel bag)
    {
        _fair=npcs.LanternFair;_archive=npcs.FrostArchive;_npc=npcs.State;_farm=farm;_bag=bag;Layer=9;
        _root=new Control{Name="Root",MouseFilter=Control.MouseFilterEnum.Stop};AddChild(_root);_root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        _root.AddChild(new ColorRect{Size=new Vector2(640,360),Color=new Color(0,0,0,.58f)});
        _panel=new Panel{Name="Panel",Position=new Vector2(22,12),Size=new Vector2(596,336)};_root.AddChild(_panel);
        _title=LabelAt("Title",16,8,436,26,20);ButtonAt("Close",464,8,116,27,()=>Close()).Text=L.T("Close (Esc)");
        _summary=LabelAt("Summary",16,38,560,22,12);
        for(int i=0;i<4;i++)
        {
            int index=i,y=65+i*48;
            var spec=LanternFairModel.Spec(i);foreach(string id in new[]{spec.First,spec.Second})if(!_items.ContainsKey(id))_items.Add(id,GD.Load<ItemDefinition>($"res://resources/items/{id}.tres"));
            _panel.AddChild(new Panel{Name="Row"+i,Position=new Vector2(10,y),Size=new Vector2(576,45),MouseFilter=Control.MouseFilterEnum.Ignore});
            _panel.AddChild(new TextureRect{Texture=GD.Load<Texture2D>($"res://assets/sprites/environment/fair/lantern{i}.png"),Position=new Vector2(18,y+7),Size=new Vector2(24,30),ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,StretchMode=TextureRect.StretchModeEnum.KeepAspectCentered,MouseFilter=Control.MouseFilterEnum.Ignore});
            _row[i]=LabelAt("Season"+i,53,y+2,358,20,14);_cost[i]=LabelAt("Cost"+i,53,y+22,358,18,11);
            _offer[i]=ButtonAt("Offer"+i,423,y+8,150,29,()=>Offer(index));
        }
        _archiveStatus=LabelAt("ArchiveStatus",16,261,388,24,12);
        _share=ButtonAt("ShareArchive",423,258,150,28,()=>ShareArchive());
        _feedback=LabelAt("Feedback",16,295,557,28,12);
        _fair.Changed+=Refresh;_archive.Changed+=Refresh;_bag.Changed+=Refresh;_root.Hide();Refresh();
        LegacyMenuFlow.Attach(_panel);
    }
    private Label LabelAt(string name,int x,int y,int w,int h,int font)
    {
        var l=new Label{Name=name,Position=new Vector2(x,y),Size=new Vector2(w,h),TextOverrunBehavior=TextServer.OverrunBehavior.TrimEllipsis,MouseFilter=Control.MouseFilterEnum.Ignore};l.AddThemeFontSizeOverride("font_size",font);_panel.AddChild(l);return l;
    }
    private Button ButtonAt(string name,int x,int y,int w,int h,System.Action action)
    {
        var b=new Button{Name=name,Position=new Vector2(x,y),Size=new Vector2(w,h),TextOverrunBehavior=TextServer.OverrunBehavior.TrimEllipsis};b.AddThemeFontSizeOverride("font_size",11);b.Pressed+=action;_panel.AddChild(b);return b;
    }
    public void Open(){_root.Show();_feedback.Text="";Refresh();MenuAccess.FocusFirst(_root);}
    public void Close(){if(!IsOpen)return;_root.Hide();Closed?.Invoke();}
    public RequestResult Offer(int index)
    {
        if(!IsOpen||GetTree().Paused||index!=_farm.SeasonIndex)return RequestResult.Unavailable;
        var result=_fair.Deliver(_farm,_npc,_bag);
        _feedback.Text=L.T(result==RequestResult.Success?"Lantern lit! Thank you for sharing.":result==RequestResult.MissingItems?"Need materials":"Unavailable");
        if(result==RequestResult.Success)Rewarded?.Invoke();Refresh();return result;
    }
    public bool ShareArchive()
    {
        if(!IsOpen||GetTree().Paused||!_archive.Deliver(_npc))return false;
        _feedback.Text=L.T("Archive shared with Greenhaven!");Rewarded?.Invoke();Refresh();return true;
    }
    private string ItemName(string id)=>L.T(_items[id].DisplayName);
    private void Refresh()
    {
        _title.Text=L.T("SPIRIT LANTERN FAIR");_summary.Text=LanternFairModel.IsCelebration(_farm)
            ? L.T("Celebration today! Bring an offering or enjoy the lanterns.")
            : L.F("Year {0} · {1} · Festival on day 14",_farm.Year,L.T(_farm.SeasonName));
        for(int i=0;i<4;i++)
        {
            var spec=LanternFairModel.Spec(i);bool current=i==_farm.SeasonIndex,paid=_fair.LastYear(i)==_farm.Year;
            _row[i].Text=L.T(spec.Title)+(_fair.Lit(i)?"  ◆":"");
            _row[i].Modulate=current?new Color("ffe0a0"):Colors.White;
            _cost[i].Text=L.F("{0} {1}/{2} · {3} {4}/{5}",ItemName(spec.First),_bag.Count(spec.First),spec.FirstCount,ItemName(spec.Second),_bag.Count(spec.Second),spec.SecondCount);
            _offer[i].Text=L.T(paid?"Offered this year":!current?"Other season":L.F("Offer · +{0} coins",spec.Coins));
            _offer[i].Disabled=paid||!current||!_npc.IsFlowRestored||_bag.Count(spec.First)<spec.FirstCount||_bag.Count(spec.Second)<spec.SecondCount;
            _offer[i].ThemeTypeVariation=current&&!paid?AetherButtonSkin.Primary:AetherButtonSkin.Secondary;
        }
        _archiveStatus.Text=L.T(_archive.Delivered?"Frostlands archive on display":_archive.Restored?"Share the restored Frostlands archive":"Explore Frostlands to find the archive");
        _share.Text=L.T(_archive.Delivered?"Shared":"Share · +24 coins");_share.Disabled=!_archive.Restored||_archive.Delivered;_share.ThemeTypeVariation=AetherButtonSkin.Primary;
    }
    public override void _ExitTree(){if(_fair!=null)_fair.Changed-=Refresh;if(_archive!=null)_archive.Changed-=Refresh;if(_bag!=null)_bag.Changed-=Refresh;}
}
