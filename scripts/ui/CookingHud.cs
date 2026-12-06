using System;
using System.Linq;
using Godot;
using PixelFantasy.Systems;
using L=PixelFantasy.Systems.LocaleText;

namespace PixelFantasy.UI;

public partial class CookingHud : CanvasLayer
{
    private static Texture2D _hearthArt;
    private InventoryModel _bag;
    private CookingModel _model;
    private PreferenceSession _prefs;
    private Control _root;
    private Button _quantityButton;
    private int _quantity = 1;
    private Panel _panel;
    private Label _title,_hint,_feedback,_ready;
    private Label[] _names,_costs;
    private Button[] _cook;
    private Button _close,_pageButton,_prevButton;private int _page;private TextureRect[] _icons;
    public bool IsOpen => _root is not null && _root.Visible;
    public event Action Closed;
    public event Action Cooked;

    public void Configure(InventoryModel bag)
    {
        _bag=bag;_model=new CookingModel(bag);_prefs=GetNode<PreferenceSession>("/root/PreferenceSession");
        Layer=8;
        _root=new Control{Name="Root",MouseFilter=Control.MouseFilterEnum.Stop};AddChild(_root);
        _root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        _root.AddChild(new ColorRect{Size=new Vector2(640,360),Color=new Color(.12f,.20f,.15f,.28f),MouseFilter=Control.MouseFilterEnum.Stop});
        _panel=new Panel{Name="Panel",Position=new Vector2(28,25),Size=new Vector2(584,310)};
        _root.AddChild(_panel);
        _panel.AddThemeStyleboxOverride("panel", HubSkin.Frame("sky"));
        HubSkin.Plate(_panel,"PortraitPlate",new Vector2(8,8),new Vector2(86,84)).AddThemeStyleboxOverride("panel", HubSkin.Frame("wood"));
        HubSkin.Plate(_panel,"TitlePlate",new Vector2(96,6),new Vector2(296,32)).AddThemeStyleboxOverride("panel", HubSkin.Frame("moss"));
        HubSkin.Plate(_panel,"SummaryPlate",new Vector2(393,6),new Vector2(182,32)).AddThemeStyleboxOverride("panel",HubSkin.Frame("moss"));
        _panel.AddChild(new TextureRect{Name="Hearth",Position=new Vector2(13,10),Size=new Vector2(77,77),Texture=_hearthArt??=GD.Load<Texture2D>("res://assets/sprites/environment/homestead/cooking_hearth.png"),ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,StretchMode=TextureRect.StretchModeEnum.KeepAspectCentered,TextureFilter=CanvasItem.TextureFilterEnum.Nearest,MouseFilter=Control.MouseFilterEnum.Ignore});
        _title=LabelAt("Title",104,10,205,26,17);
        HubSkin.Caption(_title,19);
        _title.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
        _hint=LabelAt("Hint",102,40,460,52,14);_hint.AutowrapMode=TextServer.AutowrapMode.WordSmart;
        _icons=new TextureRect[CookingModel.RecipeCount];_names=new Label[CookingModel.RecipeCount];_costs=new Label[CookingModel.RecipeCount];_cook=new Button[CookingModel.RecipeCount];
        for(int i=0;i<CookingModel.RecipeCount;i++)
        {
            int idx=i,y=89+(i%4)*45;
            HubSkin.Plate(_panel,"RecipeFrame"+i,new Vector2(8,y-1),new Vector2(568,44)).AddThemeStyleboxOverride("panel",HubSkin.Frame("moss"));
            _icons[i]=new TextureRect{Name="Icon"+i,Position=new Vector2(14,y+3),Size=new Vector2(33,33),Texture=_model.Output(i).Item.Icon,ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,StretchMode=TextureRect.StretchModeEnum.KeepAspectCentered,TextureFilter=CanvasItem.TextureFilterEnum.Nearest,MouseFilter=Control.MouseFilterEnum.Ignore};_panel.AddChild(_icons[i]);
            _names[i]=LabelAt("Recipe"+i,65,y,390,22,15);
            _costs[i]=LabelAt("Costs"+i,65,y+19,395,21,12);
            _names[i].TextOverrunBehavior=TextServer.OverrunBehavior.TrimEllipsis;
            _costs[i].TextOverrunBehavior=TextServer.OverrunBehavior.TrimEllipsis;
            _cook[i]=ButtonAt("Cook"+i,465,y+3,104,()=>TryCook(idx,_quantity));
        }
        _quantityButton=ButtonAt("Quantity",310,8,82,()=>{_quantity=_quantity switch{1=>5,5=>10,_=>1};Refresh();});
        _ready=LabelAt("ReadyCount",397,10,165,26,12);_ready.HorizontalAlignment=HorizontalAlignment.Right;
        HubSkin.Caption(_ready,12);
        _pageButton=ButtonAt("Page",14,269,136,()=>{if(IsOpen){_page=(_page+1)%3;Refresh();}});
        _prevButton=ButtonAt("Previous",158,269,90,()=>{if(IsOpen){_page=(_page+2)%3;Refresh();}});
        _feedback=LabelAt("Feedback",254,273,204,30,12);_feedback.AddThemeColorOverride("font_color",new Color("f7dc93"));
        _feedback.TextOverrunBehavior=TextServer.OverrunBehavior.TrimEllipsis;
        _close=ButtonAt("Close",465,269,104,Close);
        _bag.Changed+=Refresh;_prefs.Changed+=Refresh;
        _root.Hide();Refresh();
        LegacyMenuFlow.Attach(_panel);
    }

    private Label LabelAt(string name,int x,int y,int w,int h,int font)
    {
        var label=new Label{Name=name,Position=new Vector2(x,y),Size=new Vector2(w,h),MouseFilter=Control.MouseFilterEnum.Ignore};
        label.AddThemeFontSizeOverride("font_size",font);_panel.AddChild(label);return label;
    }
    private Button ButtonAt(string name,int x,int y,int w,Action action)
    {
        var b=new Button{Name=name,Position=new Vector2(x,y),Size=new Vector2(w,32),FocusMode=Control.FocusModeEnum.All};
        b.AddThemeFontSizeOverride("font_size",13);b.Pressed+=action;_panel.AddChild(b);return b;
    }
    public void Open(){_page=Math.Clamp(MenuMemory.Read(this,"cook_page",0).AsInt32(),0,2);_quantity=MenuMemory.Read(this,"cook_quantity",1).AsInt32();_feedback.Text="";_root.Show();PFMotion.Reveal(_panel);Refresh();MenuAccess.FocusFirst(_panel);_close.GrabFocus();}
    public void Close(){if(!IsOpen)return;MenuMemory.Write(this,"cook_page",_page);MenuMemory.Write(this,"cook_quantity",_quantity);PFMotion.Dismiss(_panel);_root.Hide();Closed?.Invoke();}
    public CraftResult TryCook(int index,int quantity=1)
    {
        if(!IsOpen||GetTree().Paused||index<0||index>=CookingModel.RecipeCount||index/4!=_page)return CraftResult.Unavailable;
        var result=_model.Cook(index,quantity);
        _feedback.Text=result==CraftResult.Success?L.F("Produced: {0} ×{1}",L.T(_model.Output(index).Item.DisplayName),quantity):L.T(Status(result));
        if(result==CraftResult.Success)Cooked?.Invoke();
        _feedback.TooltipText=_feedback.Text;
        Refresh();return result;
    }
    private static string Status(CraftResult result)=>result switch
    {
        CraftResult.Success=>"Cook",
        CraftResult.MissingMaterials=>"Need materials",
        CraftResult.BackpackFull=>"Bag full",
        _=>"Unavailable"
    };
    private void Refresh()
    {
        _title.Text=L.T("GREEN MEADOW  /  Cooking");
        _hint.Text=L.T("Cook crops into meals. Select food in your bag or hotbar and press F to recover HP.");
        _hint.AddThemeFontSizeOverride("font_size",_prefs.Current.LargeDialogue?16:14);
        _close.Text=L.T("Close (Esc)");_prevButton.Text=L.T("Previous");_pageButton.Text=L.T(_page==0?"Animal foods (2/3)":_page==1?"Artisan foods (3/3)":"Meals (1/3)");
        _quantityButton.Text=L.F("Qty ×{0}",_quantity);
        _quantityButton.TooltipText=L.T("Change quantity: 1, 5, 10");
        int ready=0,visibleCount=0;
        for(int i=0;i<CookingModel.RecipeCount;i++)
        {
            bool visible=i/4==_page;_icons[i].Visible=_names[i].Visible=_costs[i].Visible=_cook[i].Visible=visible;
            _panel.GetNode<Panel>("RecipeFrame"+i).Visible=visible;
            var item=_model.Output(i).Item;
            _names[i].Text=L.F("{0}  (+{1} HP)",L.T(item.DisplayName),CookingModel.Food(item.Id).Value.Healing);
            _costs[i].Text=string.Join("  |  ",_model.Costs(i).Select(c=>MaterialRequirements.Describe(L.T(c.Item.DisplayName),_bag.Count(c.Item.Id),c.Quantity*_quantity)));
            var result=_model.Preview(i,_quantity);_cook[i].Text=L.T(Status(result))+(result==CraftResult.Success&&_quantity>1?$" ×{_quantity}":"");_cook[i].Disabled=result!=CraftResult.Success;
            _cook[i].ThemeTypeVariation=AetherButtonSkin.Primary;
            _names[i].AddThemeColorOverride("font_color",ItemPresentation.ColorFor(ItemPresentation.Rarity(item.Id)));
            _costs[i].AddThemeColorOverride("font_color",result==CraftResult.MissingMaterials?new Color("f2ab91"):new Color("c4e7b8"));
            _cook[i].TooltipText=ItemPresentation.Tooltip(_model.Output(i))+"\n"+_costs[i].Text+"\n"+L.T(Status(result));
            if(visible){visibleCount++;if(result==CraftResult.Success)ready++;}

        }
        _ready.Text=L.F("Ready: {0}/{1}",ready,visibleCount);
    }
    public override void _ExitTree()
    {
        if(_bag!=null)_bag.Changed-=Refresh;
        if(_prefs!=null)_prefs.Changed-=Refresh;
    }
}
