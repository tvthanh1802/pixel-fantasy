using System;
using Godot;
using PixelFantasy.Systems;
using L=PixelFantasy.Systems.LocaleText;

namespace PixelFantasy.UI;

// Two pages, six clear rows; rewards derive from real permanent milestones, not UI clicks.
public partial class FieldGuidePanel : Control
{
    private SaveSession _save;
    private string _region;
    private Panel _panel;
    private Label _title,_summary,_pageLabel;
    private Button _previous,_next;
    private PixelMeter _meter;
    private readonly Label[] _names=new Label[6],_hints=new Label[6];
    private readonly Button[] _claims=new Button[6];
    private int _page;
    private Panel _catalog;
    private VBoxContainer _catalogRows;
    private ScrollContainer _catalogScroll;
    private Label _catalogTitle;
    private Button _catalogBack,_plants,_creatures,_browse;
    public event System.Action Closed;
    public int Page=>_page;
    public void Configure(SaveSession save,string region)
    {
        _save=save;_region=region;MouseFilter=MouseFilterEnum.Stop;
        AddChild(new ColorRect{Size=new Vector2(640,360),Color=new Color(0,0,0,.6f)});
        _panel=new Panel{Name="Panel",Position=new Vector2(32,10),Size=new Vector2(576,340)};AddChild(_panel);
        _title=LabelAt("Title",16,8,420,26,20);
        _summary=LabelAt("Summary",16,36,260,20,12);
        _browse=ButtonAt("Catalog",280,35,112,23,L.T("Nature catalog"),()=>OpenCatalog(false));
        _meter=new PixelMeter{Name="Progress",Position=new Vector2(399,39),Size=new Vector2(159,10),Segments=12,Fill=new Color("d8bb71")};_panel.AddChild(_meter);
        ButtonAt("Close",440,8,118,25,L.T("Close (Esc)"),()=>Closed?.Invoke());
        for(int i=0;i<6;i++)
        {
            int row=i,y=59+i*40;
            _panel.AddChild(new Panel{Name="Row"+i,Position=new Vector2(12,y),Size=new Vector2(552,37),MouseFilter=MouseFilterEnum.Ignore});
            _names[i]=LabelAt("Name"+i,22,y+1,350,18,13);
            _hints[i]=LabelAt("Hint"+i,22,y+18,375,16,11);
            _claims[i]=ButtonAt("Claim"+i,405,y+5,150,27,"",()=>ClaimRow(row));
        }
        _previous=ButtonAt("Previous",12,306,112,24,L.T("Previous"),()=>SetPage(_page-1));
        _next=ButtonAt("Next",452,306,112,24,L.T("Next"),()=>SetPage(_page+1));
        _pageLabel=LabelAt("Page",160,306,256,24,12);_pageLabel.HorizontalAlignment=HorizontalAlignment.Center;
        BuildCatalog();
        Hide();
    }
    private Label LabelAt(string name,int x,int y,int w,int h,int fs)
    {
        var l=new Label{Name=name,Position=new Vector2(x,y),Size=new Vector2(w,h),TextOverrunBehavior=TextServer.OverrunBehavior.TrimEllipsis,MouseFilter=MouseFilterEnum.Ignore};l.AddThemeFontSizeOverride("font_size",fs);_panel.AddChild(l);return l;
    }
    private Button ButtonAt(string name,int x,int y,int w,int h,string text,System.Action action)
    {
        var b=new Button{Name=name,Text=text,Position=new Vector2(x,y),Size=new Vector2(w,h),TextOverrunBehavior=TextServer.OverrunBehavior.TrimEllipsis};b.AddThemeFontSizeOverride("font_size",11);b.Pressed+=action;_panel.AddChild(b);return b;
    }
    public void Open(){_catalog.Hide();_panel.Show();_browse.Text=L.T("Nature catalog");PFMotion.Reveal(this);Refresh();MenuAccess.FocusFirst(this);_browse.GrabFocus();}
    private void BuildCatalog()
    {
        _catalog=new Panel{Name="NatureCatalog",Position=new(32,10),Size=new(576,340)};AddChild(_catalog);
        _catalog.AddThemeStyleboxOverride("panel",ManagementSkin.Frame("frame_wood"));
        _catalogTitle=ManagementSkin.Header(_catalog,"CatalogHeader","",PFIcon.Leaf,new(12,7),new(300,27));
        Button AddButton(string name,Vector2 pos,Vector2 size,Action pressed)
        {
            var b=new Button{Name=name,Position=pos,Size=size,TextOverrunBehavior=TextServer.OverrunBehavior.TrimEllipsis};
            b.AddThemeFontSizeOverride("font_size",12);_catalog.AddChild(b);b.Pressed+=pressed;return b;
        }
        _catalogBack=AddButton("Back",new(420,8),new(144,26),()=>{_catalog.Hide();_panel.Show();_browse.GrabFocus();});
        _plants=AddButton("Plants",new(12,40),new(267,27),()=>OpenCatalog(false));
        _creatures=AddButton("Creatures",new(290,40),new(274,27),()=>OpenCatalog(true));
        _plants.Icon=PFTheme.Icon(PFIcon.Leaf);_creatures.Icon=PFTheme.Icon(PFIcon.Heart);
        _catalogScroll=new ScrollContainer{Name="CatalogScroll",Position=new(12,74),Size=new(552,254),HorizontalScrollMode=ScrollContainer.ScrollMode.Disabled,FollowFocus=true};_catalog.AddChild(_catalogScroll);
        _catalogRows=new VBoxContainer{Name="CatalogRows",SizeFlagsHorizontal=SizeFlags.ExpandFill};_catalogRows.AddThemeConstantOverride("separation",5);_catalogScroll.AddChild(_catalogRows);
        _catalog.Hide();
    }
    public void OpenCatalog(bool creatures)
    {
        if(!Visible)return;
        _panel.Hide();_catalog.Show();
        _catalogTitle.Text=L.T("Nature catalog");_catalogBack.Text=L.T("Back to milestones");_plants.Text=L.T("Plants");_creatures.Text=L.T("Creatures");
        _plants.ThemeTypeVariation=creatures?AetherButtonSkin.Secondary:AetherButtonSkin.Selected;
        _creatures.ThemeTypeVariation=creatures?AetherButtonSkin.Selected:AetherButtonSkin.Secondary;
        foreach(Node child in _catalogRows.GetChildren()){_catalogRows.RemoveChild(child);child.QueueFree();}
        if(!creatures)
        {
            foreach(CropKind kind in Enum.GetValues<CropKind>())
            {
                var crop=CropCatalog.Get(kind);var item=GD.Load<ItemDefinition>($"res://resources/items/{crop.Id}.tres");
                AddCatalogRow(item.Icon,L.T(crop.Name),FieldCatalog.CropSeasons(crop)+" · "+L.F("Watered days: {0}",crop.Days)+" · "+L.F("Buy {0} / Sell {1}",crop.SeedPrice,crop.SellPrice));
            }
        }
        else
        {
            var sanctuary=GetNode<NpcSession>("/root/NpcSession").Sanctuary;
            foreach(SanctuaryKind kind in Enum.GetValues<SanctuaryKind>())
            {
                var care=sanctuary.Get(kind);
                if(!care.Observed){AddCatalogRow(PFTheme.Icon(PFIcon.Lock),L.T("Unknown creature"),L.T("Observe a creature in the wild to unlock its entry."));continue;}
                var icon=GD.Load<Texture2D>($"res://assets/sprites/creatures/{kind.ToString().ToLowerInvariant()}_awake.png");
                var food=GD.Load<ItemDefinition>($"res://resources/items/{SanctuaryModel.FeedId(kind)}.tres");
                var product=GD.Load<ItemDefinition>($"res://resources/items/{SanctuaryModel.ProductId(kind)}.tres");
                AddCatalogRow(icon,L.T(SanctuaryModel.Name(kind)),L.T(care.Adopted?"Adopted":"Observed")+" · "+L.F("Trust: {0}/{1}",care.Trust,SanctuaryModel.MaxTrust)+"\n"+L.F("Food: {0} · Gift: {1}",L.T(food.DisplayName),L.T(product.DisplayName)));
            }
        }
        _catalogScroll.ScrollVertical=0;MenuAccess.FocusFirst(this);(creatures?_creatures:_plants).GrabFocus();
    }
    private void AddCatalogRow(Texture2D icon,string title,string detail)
    {
        var card=new PanelContainer{FocusMode=FocusModeEnum.All,SizeFlagsHorizontal=SizeFlags.ExpandFill,CustomMinimumSize=new(0,56)};
        card.AddThemeStyleboxOverride("panel",ManagementSkin.Frame("card_moss"));_catalogRows.AddChild(card);
        var row=new HBoxContainer();row.AddThemeConstantOverride("separation",8);card.AddChild(row);
        row.AddChild(new TextureRect{Texture=icon,CustomMinimumSize=new(32,32),ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,StretchMode=TextureRect.StretchModeEnum.KeepAspectCentered,TextureFilter=TextureFilterEnum.Nearest});
        var text=new VBoxContainer{SizeFlagsHorizontal=SizeFlags.ExpandFill};row.AddChild(text);
        var name=new Label{Text=title};name.AddThemeFontSizeOverride("font_size",14);text.AddChild(name);
        var description=new Label{Text=detail,AutowrapMode=TextServer.AutowrapMode.WordSmart};description.AddThemeFontSizeOverride("font_size",11);text.AddChild(description);
        card.TooltipText=title+"\n"+detail;
    }
    public bool SetPage(int page){if(!Visible||MouseBehaviorRecursive==MouseBehaviorRecursiveEnum.Disabled||_catalog.Visible||page<0||page>1||page==_page)return false;_page=page;Refresh();return true;}
    public bool ClaimRow(int row)
    {
        if(!Visible||MouseBehaviorRecursive==MouseBehaviorRecursiveEnum.Disabled||_catalog.Visible||row<0||row>=6||!_save.TryClaimFieldAchievement(_page*6+row,_region))return false;
        Refresh();return true;
    }
    private void Refresh()
    {
        var s=_save.Capture(_region);int completed=0,claimed=0;
        for(int i=0;i<FieldGuideModel.Count;i++){if(FieldGuideModel.Completed(i,s))completed++;if(_save.FieldGuide.Claimed(i))claimed++;}
        _title.Text=L.T("Field guide / Milestones");_summary.Text=L.F("{0}/12 discovered · {1}/12 rewards",completed,claimed);
        _meter.SetFraction(completed/12f,true);
        for(int row=0;row<6;row++)
        {
            int i=_page*6+row;var spec=FieldGuideModel.Spec(i);bool done=FieldGuideModel.Completed(i,s),paid=_save.FieldGuide.Claimed(i);
            _names[row].Text=L.F("{0}. {1}",i+1,L.T(spec.Title));_hints[row].Text=L.T(spec.Hint);
            _names[row].Modulate=done?new Color("b7e4aa"):Colors.White;
            _claims[row].Text=paid?L.T("Claimed"):done?L.F("Claim +{0} coins",spec.Coins):L.T("Not complete");
            _claims[row].Disabled=paid||!done;_claims[row].ThemeTypeVariation=done&&!paid?AetherButtonSkin.Primary:AetherButtonSkin.Secondary;
        }
        _previous.Disabled=_page==0;_next.Disabled=_page==1;_pageLabel.Text=L.F("Page {0}/2",_page+1);
    }
}
