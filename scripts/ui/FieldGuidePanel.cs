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
    public event System.Action Closed;
    public int Page=>_page;
    public void Configure(SaveSession save,string region)
    {
        _save=save;_region=region;MouseFilter=MouseFilterEnum.Stop;
        AddChild(new ColorRect{Size=new Vector2(640,360),Color=new Color(0,0,0,.6f)});
        _panel=new Panel{Name="Panel",Position=new Vector2(32,10),Size=new Vector2(576,340)};AddChild(_panel);
        _title=LabelAt("Title",16,8,420,26,20);
        _summary=LabelAt("Summary",16,36,380,20,12);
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
    public void Open(){PFMotion.Reveal(this);Refresh();}
    public bool SetPage(int page){if(!Visible||page<0||page>1||page==_page)return false;_page=page;Refresh();return true;}
    public bool ClaimRow(int row)
    {
        if(!Visible||row<0||row>=6||!_save.TryClaimFieldAchievement(_page*6+row,_region))return false;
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
