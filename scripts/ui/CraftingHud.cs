using System;
using System.Linq;
using Godot;
using PixelFantasy.Systems;
using L=PixelFantasy.Systems.LocaleText;

namespace PixelFantasy.UI;

public partial class CraftingHud : CanvasLayer
{
    private InventoryModel _bag,_chest;
    private CraftingModel _model;
    private Control _root;
    private Button _quantityButton;
    private int _quantity = 1;
    private Panel _panel;
    private Label _title,_hint,_feedback;
    private Label[] _names,_requirements;
    private Button[] _craft;
    private Button _close,_pageButton,_prevButton;
    private Label _ready;
    private int _page;
    public int Page=>_page;
    private PreferenceSession _prefs;
    public bool IsOpen => _root is not null && _root.Visible;
    public event Action Closed;
    public event Action Crafted;
    public void Configure(InventoryModel bag,InventoryModel chest)
    {
        _bag=bag;_chest=chest;_model=new CraftingModel(bag,chest,GetNode<SaveSession>("/root/SaveSession").Mastery);
        _prefs=GetNode<PreferenceSession>("/root/PreferenceSession");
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
        _panel.AddChild(new TextureRect{Name="Portrait",Position=new Vector2(12,12),Size=new Vector2(77,77),Texture=GD.Load<Texture2D>("res://assets/sprites/npc/garrick/production_neutral.png"),ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,StretchMode=TextureRect.StretchModeEnum.KeepAspectCentered,TextureFilter=CanvasItem.TextureFilterEnum.Nearest,MouseFilter=Control.MouseFilterEnum.Ignore});
        _title=LabelAt("Title",104,10,205,26,17);
        HubSkin.Caption(_title,19);
        _title.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
        _hint=LabelAt("Hint",102,40,460,52,14);_hint.AutowrapMode=TextServer.AutowrapMode.WordSmart;
        _names=new Label[CraftingModel.RecipeCount];_requirements=new Label[CraftingModel.RecipeCount];_craft=new Button[CraftingModel.RecipeCount];
        for(int i=0;i<CraftingModel.RecipeCount;i++)
        {
            int idx=i,y=96+(i%3)*58;
            HubSkin.Plate(_panel,"RecipeFrame"+i,new Vector2(8,y-2),new Vector2(568,54)).AddThemeStyleboxOverride("panel",HubSkin.Frame("moss"));
            _panel.AddChild(new TextureRect{Name="Icon"+i,Position=new Vector2(14,y+3),Size=new Vector2(38,38),Texture=_model.Output(i).Item.Icon,ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,StretchMode=TextureRect.StretchModeEnum.KeepAspectCentered,TextureFilter=CanvasItem.TextureFilterEnum.Nearest,MouseFilter=Control.MouseFilterEnum.Ignore});
            _names[i]=LabelAt("Recipe"+i,65,y,390,22,15);
            _requirements[i]=LabelAt("Costs"+i,65,y+20,390,32,11);
            _names[i].TextOverrunBehavior=TextServer.OverrunBehavior.TrimEllipsis;
            _requirements[i].AutowrapMode=TextServer.AutowrapMode.WordSmart;
            _requirements[i].MouseFilter=Control.MouseFilterEnum.Pass;
            _craft[i]=ButtonAt("Craft"+i,465,y+6,104,()=>TryCraft(idx,_quantity));
        }
        _quantityButton=ButtonAt("Quantity",310,8,82,()=>{_quantity=_quantity switch{1=>5,5=>10,_=>1};Refresh();});
        _ready=LabelAt("ReadyCount",397,10,165,26,12);_ready.HorizontalAlignment=HorizontalAlignment.Right;
        HubSkin.Caption(_ready,12);
        _feedback=LabelAt("Feedback",14,273,205,30,12);_feedback.AddThemeColorOverride("font_color",new Color("f7dc93"));
        _pageButton=ButtonAt("Page",319,269,140,()=>SetPage((_page+1)%3));
        _prevButton=ButtonAt("Previous",225,269,88,()=>SetPage((_page+2)%3));
        _feedback.TextOverrunBehavior=TextServer.OverrunBehavior.TrimEllipsis;
        _close=ButtonAt("Close",465,269,104,Close);
        _bag.Changed+=Refresh;_chest.Changed+=Refresh;_prefs.Changed+=Refresh;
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
    public void Open(int page=-1){_page=Math.Clamp(page<0?MenuMemory.Read(this,"craft_page",0).AsInt32():page,0,2);_quantity=MenuMemory.Read(this,"craft_quantity",1).AsInt32();_feedback.Text="";_panel.GetNode<TextureRect>("Portrait").Texture=GD.Load<Texture2D>("res://assets/sprites/npc/garrick/production_neutral.png");_root.Show();PFMotion.Reveal(_panel);Refresh();MenuAccess.FocusFirst(_panel);_close.GrabFocus();}
    public void SetPage(int page){if(!IsOpen||page<0||page>2)return;_page=page;_feedback.Text="";Refresh();}
    public void Close(){if(!IsOpen)return;MenuMemory.Write(this,"craft_page",_page);MenuMemory.Write(this,"craft_quantity",_quantity);PFMotion.Dismiss(_panel);_root.Hide();Closed?.Invoke();}
    public CraftResult TryCraft(int index,int quantity=1)
    {
        if(!IsOpen||GetTree().Paused||index<0||index>=CraftingModel.RecipeCount||index/3!=_page)return CraftResult.Unavailable;
        var result=_model.Craft(index,quantity);
        _feedback.Text=result==CraftResult.Success?L.F("Produced: {0} ×{1}",L.T(_model.Output(index).Item.DisplayName),quantity):L.T(Status(result));
        _panel.GetNode<TextureRect>("Portrait").Texture=GD.Load<Texture2D>(result==CraftResult.Success?"res://assets/sprites/npc/garrick/production_happy.png":"res://assets/sprites/npc/garrick/production_neutral.png");
        if(result==CraftResult.Success)Crafted?.Invoke();
        _feedback.TooltipText=_feedback.Text;
        Refresh();return result;
    }
    private static string Status(CraftResult result)=>result switch
    {
        CraftResult.Success=>"Craft",
        CraftResult.MissingMaterials=>"Need materials",
        CraftResult.BackpackFull=>"Bag full",
        CraftResult.AlreadyOwned=>"Already owned",
        _=>"Unavailable"
    };
    private void Refresh()
    {
        _title.Text=L.T("GARRICK  /  Workshop");
        _hint.Text=L.T(_page==0?"Old tools, new hands. Keep a watering wand in your bag to water nearby plots together.":_page==1?"Carry gathering tools for triple yield. Craft a lantern from mine materials.":_model.EfficientRefining?"Gathering mastery: refine copper without wood fuel.":"Refine copper with wood fuel. Carry a copper pickaxe for four minerals per vein.");
        _pageButton.Text=L.T(_page==0?"Tools (2/3)":_page==1?"Forge (3/3)":"Recipes (1/3)");
        _hint.AddThemeFontSizeOverride("font_size",_prefs.Current.LargeDialogue?16:14);
        _close.Text=L.T("Close (Esc)");_prevButton.Text=L.T("Previous");
        _quantityButton.Text=L.F("Qty ×{0}",_quantity);
        _quantityButton.TooltipText=L.T("Change quantity: 1, 5, 10");
        int ready=0,visibleCount=0;
        for(int i=0;i<CraftingModel.RecipeCount;i++)
        {
            bool visible=i/3==_page;
            _names[i].Visible=_requirements[i].Visible=_craft[i].Visible=visible;
            _panel.GetNode<TextureRect>("Icon"+i).Visible=visible;
            _panel.GetNode<Panel>("RecipeFrame"+i).Visible=visible;
            _names[i].Text=L.T(_model.Output(i).Item.DisplayName);
            _requirements[i].Text=string.Join("  |  ",_model.Costs(i).Select(c=>MaterialRequirements.Describe(L.T(c.Item.DisplayName),_bag.Count(c.Item.Id),c.Quantity*_quantity)));
            var result=_model.Preview(i,_quantity);_craft[i].Text=L.T(Status(result))+(result==CraftResult.Success&&_quantity>1?$" ×{_quantity}":"");_craft[i].Disabled=result!=CraftResult.Success;_craft[i].TooltipText=L.T(_model.Output(i).Item.DisplayName)+" ×"+(_model.Output(i).Quantity*_quantity)+"\n"+_requirements[i].Text+"\n"+L.F("Maximum craftable: {0}",_model.MaximumCraftable(i));
            _requirements[i].TooltipText=_requirements[i].Text;_names[i].TooltipText=_names[i].Text;
            _craft[i].ThemeTypeVariation=AetherButtonSkin.Primary;
            _names[i].AddThemeColorOverride("font_color",ItemPresentation.ColorFor(ItemPresentation.Rarity(_model.Output(i).Item.Id)));
            _requirements[i].AddThemeColorOverride("font_color",result==CraftResult.MissingMaterials?new Color("f2ab91"):new Color("c4e7b8"));
            _craft[i].TooltipText=ItemPresentation.Tooltip(_model.Output(i))+"\n"+_requirements[i].Text+"\n"+L.T(Status(result))+"\n"+L.F("Maximum craftable: {0}",_model.MaximumCraftable(i));
            if(visible){visibleCount++;if(result==CraftResult.Success)ready++;}

        }
        _ready.Text=L.F("Ready: {0}/{1}",ready,visibleCount);
    }
    public override void _ExitTree()
    {
        if(_bag!=null)_bag.Changed-=Refresh;
        if(_chest!=null)_chest.Changed-=Refresh;
        if(_prefs!=null)_prefs.Changed-=Refresh;
    }
}
