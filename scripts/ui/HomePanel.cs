using Godot;
using PixelFantasy.Systems;
using L=PixelFantasy.Systems.LocaleText;

namespace PixelFantasy.UI;

// User edits four safe display anchors from the desk; all mutations go through HomeModel.
public partial class HomePanel : CanvasLayer
{
    private HomeModel _home;private MistwoodModel _mist;
    private InventoryModel _bag;
    private Control _root;private Panel _panel;
    private Label _feedback,_selection;
    private Button _rotate;
    private readonly Button[] _craft=new Button[5],_place=new Button[4],_store=new Button[4];
    private readonly Label[] _cost=new Label[5];
    private DecorKind _selected;
    public bool IsOpen=>_root?.Visible==true;
    public event System.Action Closed;
    public static string Art(DecorKind kind)=>"res://assets/sprites/environment/cottage/"+(kind switch
    {
        DecorKind.WovenRug=>"rug",DecorKind.HerbPot=>"herb_pot",DecorKind.BookShelf=>"bookshelf",
        DecorKind.AmberLantern=>"amber_lantern",DecorKind.MistbloomVase=>"mistbloom_vase",_=>"rug"
    })+".png";

    public void Configure(HomeModel home,MistwoodModel mist,InventoryModel bag)
    {
        _home=home;_mist=mist;_bag=bag;Layer=9;
        _root=new Control{Name="Root",MouseFilter=Control.MouseFilterEnum.Stop};AddChild(_root);_root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        _root.AddChild(new ColorRect{Size=new Vector2(640,360),Color=new Color(0,0,0,.55f)});
        _panel=new Panel{Name="Panel",Position=new Vector2(24,14),Size=new Vector2(592,332)};_root.AddChild(_panel);PFTheme.Apply(_panel);
        LabelAt("Title",L.T("HOME DESIGN"),16,8,400,25,20);
        ButtonAt("Close",L.T("Close (Esc)"),468,8,108,26,Close);
        for(int i=0;i<5;i++)
        {
            int index=i;DecorKind kind=(DecorKind)(i+1);int y=40+i*40;
            _panel.AddChild(new Panel{Name="Frame"+i,Position=new Vector2(10,y),Size=new Vector2(572,38),MouseFilter=Control.MouseFilterEnum.Ignore});
            _panel.AddChild(new TextureRect{Texture=GD.Load<Texture2D>(Art(kind)),Position=new Vector2(16,y+3),Size=new Vector2(34,32),ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,StretchMode=TextureRect.StretchModeEnum.KeepAspectCentered,MouseFilter=Control.MouseFilterEnum.Ignore});
            LabelAt("Name"+i,L.T(HomeModel.Name(kind)),57,y+1,215,19,14);
            _cost[i]=LabelAt("Cost"+i,"",57,y+20,390,17,11);
            _craft[i]=ButtonAt("Craft"+i,"",455,y+5,116,28,()=>CraftOrSelect((DecorKind)(index+1)));
        }
        _selection=LabelAt("Selection","",16,243,420,20,12);
        _rotate=ButtonAt("RotateRug",L.T("Rotate rug"),455,241,116,24,()=>TryRotateRug());
        for(int i=0;i<4;i++)
        {
            int slot=i,x=12+i*144;
            _place[i]=ButtonAt("Place"+i,"",x,265,137,28,()=>TryPlace(slot));
            _store[i]=ButtonAt("Store"+i,L.T("Store"),x,295,137,24,()=>TryStore(slot));
        }
        _feedback=LabelAt("Feedback","",240,8,224,25,11);_feedback.HorizontalAlignment=HorizontalAlignment.Right;
        _home.Changed+=Refresh;_mist.Changed+=Refresh;_bag.Changed+=Refresh;_root.Hide();Refresh();LegacyMenuFlow.Attach(_panel);
    }
    private Label LabelAt(string name,string text,int x,int y,int w,int h,int size)
    {
        var l=new Label{Name=name,Text=text,Position=new Vector2(x,y),Size=new Vector2(w,h),MouseFilter=Control.MouseFilterEnum.Ignore,TextOverrunBehavior=TextServer.OverrunBehavior.TrimEllipsis};l.AddThemeFontSizeOverride("font_size",size);_panel.AddChild(l);return l;
    }
    private Button ButtonAt(string name,string text,int x,int y,int w,int h,System.Action action)
    {
        var b=new Button{Name=name,Text=text,Position=new Vector2(x,y),Size=new Vector2(w,h),TextOverrunBehavior=TextServer.OverrunBehavior.TrimEllipsis,FocusMode=Control.FocusModeEnum.All};
        b.AddThemeFontSizeOverride("font_size",12);b.Pressed+=action;_panel.AddChild(b);return b;
    }
    public void Open(){_selected=DecorKind.Empty;_feedback.Text="";_root.Show();Refresh();MenuAccess.FocusFirst(_panel);_panel.GetNode<Button>("Close").GrabFocus();}
    public void Close(){if(!IsOpen)return;_root.Hide();Closed?.Invoke();}
    public bool CraftOrSelect(DecorKind kind)
    {
        if(!IsOpen||GetTree().Paused||!HomeModel.Known(kind))return false;
        if(!_home.Owns(kind)&&!_home.Craft(kind,_bag,_mist.Delivered)){_feedback.Text=L.T("Need materials");return false;}
        _selected=kind;_feedback.Text=L.T("Select a display slot");Refresh();return true;
    }
    public bool TryPlace(int slot)
    {
        if(!IsOpen||GetTree().Paused||!_home.Place(_selected,slot))return false;
        _feedback.Text=L.T("Decoration placed");Refresh();return true;
    }
    public bool TryRotateRug()
    {
        if(!IsOpen||GetTree().Paused||!_home.RotateRug())return false;
        Refresh();return true;
    }
    public bool TryStore(int slot)
    {
        if(!IsOpen||GetTree().Paused||!_home.Store(slot))return false;
        _feedback.Text=L.T("Decoration stored");return true;
    }
    private static string MaterialName(string id) =>
        L.T(GD.Load<ItemDefinition>($"res://resources/items/{id}.tres")?.DisplayName ?? id);
    private void Refresh()
    {
        for(int i=0;i<5;i++)
        {
            var kind=(DecorKind)(i+1);var c=HomeModel.Cost(kind);bool owned=_home.Owns(kind);
            _cost[i].Text=owned?L.T("Owned"):(kind==DecorKind.MistbloomVase&&!_mist.Delivered?L.T("Complete the Mistwood survey first"):MaterialRequirements.Describe(MaterialName(c.First),_bag.Count(c.First),c.FirstCount)+" | "+MaterialRequirements.Describe(MaterialName(c.Second),_bag.Count(c.Second),c.SecondCount));
            _cost[i].TooltipText=_cost[i].Text;_cost[i].MouseFilter=Control.MouseFilterEnum.Pass;
            _craft[i].TooltipText=_cost[i].Text;
            _craft[i].Text=L.T(owned?"Select":"Craft");
            _craft[i].Disabled=!owned&&!_home.CanCraft(kind,_bag,_mist.Delivered);
            _craft[i].ThemeTypeVariation=_selected==kind?AetherButtonSkin.Primary:AetherButtonSkin.Secondary;
        }
        _rotate.Disabled=!_home.Owns(DecorKind.WovenRug);
        _rotate.Text=L.T("Rotate rug")+" · "+(_home.RugRotation*90)+"°";
        _selection.Text=_selected==DecorKind.Empty?L.T("Craft or select furniture, then choose a display slot."):L.F("Selected: {0} · choose a slot",L.T(HomeModel.Name(_selected)));
        for(int i=0;i<4;i++)
        {
            var kind=_home.At(i);_place[i].Text=$"{i+1} · {L.T(HomeModel.Name(kind))}";
            _place[i].Disabled=_selected==DecorKind.Empty||kind==_selected;
            _store[i].Disabled=kind==DecorKind.Empty;
        }
    }
    public override void _ExitTree(){if(_home!=null)_home.Changed-=Refresh;if(_mist!=null)_mist.Changed-=Refresh;if(_bag!=null)_bag.Changed-=Refresh;}
}
