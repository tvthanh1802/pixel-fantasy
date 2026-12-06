using Godot;
using PixelFantasy.Systems;
using L=PixelFantasy.Systems.LocaleText;
namespace PixelFantasy.UI;

public partial class FrostArchiveHud : CanvasLayer
{
    private FrostArchiveModel _archive;private Control _root;private Panel _panel;private Label _title,_feedback;
    private readonly Label[] _pages=new Label[3];private readonly Button[] _runes=new Button[3];
    private PixelMeter _meter;private bool _atCore;
    private static readonly string[] Pages={"Moon: the last light protects the resting valley.","Sun: dawn wakes the ancient channel.","River: water follows the sun and precedes the moon."};
    private static readonly string[] RuneNames={"Moon rune","Sun rune","River rune"};
    public bool IsOpen=>_root?.Visible==true;
    public event System.Action Closed;
    public event System.Action Restored;
    public void Configure(FrostArchiveModel model)
    {
        _archive=model;Layer=9;_root=new Control{Name="Root",MouseFilter=Control.MouseFilterEnum.Stop};AddChild(_root);_root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        _root.AddChild(new ColorRect{Size=new Vector2(640,360),Color=new Color(0,0,0,.6f)});
        _panel=new Panel{Name="Panel",Position=new Vector2(42,22),Size=new Vector2(556,316)};_root.AddChild(_panel);
        _title=LabelAt("Title",16,10,410,26,19);
        ButtonAt("Close",432,10,110,28,L.T("Close (Esc)"),Close);
        for(int i=0;i<3;i++)
        {
            int y=53+i*53;
            _panel.AddChild(new Panel{Name="PageFrame"+i,Position=new Vector2(12,y),Size=new Vector2(532,49),MouseFilter=Control.MouseFilterEnum.Ignore});
            _pages[i]=LabelAt("Page"+i,22,y+3,510,42,13);_pages[i].AutowrapMode=TextServer.AutowrapMode.WordSmart;
        }
        _meter=new PixelMeter{Name="SequenceProgress",Position=new Vector2(16,220),Size=new Vector2(524,10),Segments=3,Fill=new Color("93e3f0")};_panel.AddChild(_meter);
        for(int i=0;i<3;i++){int index=i;_runes[i]=ButtonAt("Rune"+i,16+i*176,241,166,29,L.T(RuneNames[i]),()=>Choose(index));}
        _feedback=LabelAt("Feedback",16,278,526,30,12);
        _archive.Changed+=Refresh;_root.Hide();Refresh();
        LegacyMenuFlow.Attach(_panel);
    }
    private Label LabelAt(string n,int x,int y,int w,int h,int fs){var l=new Label{Name=n,Position=new Vector2(x,y),Size=new Vector2(w,h),MouseFilter=Control.MouseFilterEnum.Ignore};l.AddThemeFontSizeOverride("font_size",fs);_panel.AddChild(l);return l;}
    private Button ButtonAt(string n,int x,int y,int w,int h,string t,System.Action cb){var b=new Button{Name=n,Position=new Vector2(x,y),Size=new Vector2(w,h),Text=t,TextOverrunBehavior=TextServer.OverrunBehavior.TrimEllipsis,ThemeTypeVariation=AetherButtonSkin.Primary};b.Pressed+=cb;_panel.AddChild(b);return b;}
    public void Open(bool atCore){_atCore=atCore;_root.Show();_feedback.Text=L.T(_archive.Restored?"The archive is restored.":atCore?"Read all pages, then align the runes.":"Align the runes at the archive core.");Refresh();MenuAccess.FocusFirst(_root);}
    public void Close(){if(!IsOpen)return;_root.Hide();Closed?.Invoke();}
    public ArchiveResult Choose(int i)
    {
        if(!IsOpen||!_atCore||GetTree().Paused)return ArchiveResult.Unavailable;
        var result=_archive.Choose(i);
        _feedback.Text=L.T(result==ArchiveResult.Wrong?"The pattern reset. Try again.":result==ArchiveResult.Restored?"The archive is restored.":result==ArchiveResult.Correct?"The rune resonates.":"Read all three pages first.");
        if(result==ArchiveResult.Restored)Restored?.Invoke();Refresh();return result;
    }
    private void Refresh()
    {
        _title.Text=L.F("FROST ARCHIVE · {0}/3",_archive.PageCount);
        for(int i=0;i<3;i++){_pages[i].Text=L.T(_archive.Found(i)?Pages[i]:"An unread page awaits.");_runes[i].Disabled=!_atCore||_archive.PageCount!=3||_archive.Restored;}
        _meter.SetFraction(_archive.Sequence/3f,true);
    }
    public override void _ExitTree(){if(_archive!=null)_archive.Changed-=Refresh;}
}
