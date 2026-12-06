using Godot;
using PixelFantasy.Systems;
using L=PixelFantasy.Systems.LocaleText;
namespace PixelFantasy.UI;
// Read-only management overview; actual actions remain in their owning gameplay panels.
public partial class ManagementPanel : Control
{
    private VBoxContainer _body;
    private Label _heading,_header;
    private ScrollContainer _scroll;
    private readonly Button[] _navigation=new Button[10];
    private Button _overview;
    private bool _isOverview;
    private static readonly string[] Categories={"Calendar","Economy","Land & buildings","Spirit creatures","Aether discoveries","Community requests","NPC schedule","Recipes","Trade prices","Skills"};
    private static readonly PFIcon[] Icons={PFIcon.Sun,PFIcon.Coin,PFIcon.Home,PFIcon.Heart,PFIcon.Crystal,PFIcon.Book,PFIcon.Person,PFIcon.Hammer,PFIcon.Chest,PFIcon.Star};
    private OptionButton _tab;
    private readonly System.Collections.Generic.List<(PanelContainer Card, TextureRect Icon, Label Text)> _rows = new();
    private CraftingModel _craft;
    public event System.Action Closed;
    public void Configure()
    {
        var panel=new Panel{Name="Panel",Position=new(52,13),Size=new(536,334),MouseFilter=MouseFilterEnum.Stop};AddChild(panel);PFTheme.Apply(panel);panel.AddThemeStyleboxOverride("panel",ManagementSkin.Frame("frame_wood"));
        _header=ManagementSkin.Header(panel,"ManagementHeader",L.T("Management"),PFIcon.Home,new(12,8),new(315,27));
        var nav=new Panel{Name="Navigation",Position=new(12,39),Size=new(166,283),MouseFilter=MouseFilterEnum.Ignore};panel.AddChild(nav);nav.AddThemeStyleboxOverride("panel",ManagementSkin.Frame("frame_moss"));
        _tab=new OptionButton{Name="Category",Visible=false};panel.AddChild(_tab);_tab.ItemSelected+=_=>{_isOverview=false;Refresh();};
        for(int i=0;i<Categories.Length;i++)
        {
            int index=i;var button=new Button{Name="Nav"+i,Position=new(8,5+i*27),Size=new(150,25),Icon=PFTheme.Icon(Icons[i]),Alignment=HorizontalAlignment.Left,TextOverrunBehavior=TextServer.OverrunBehavior.TrimEllipsis,FocusMode=FocusModeEnum.All};
            button.AddThemeFontSizeOverride("font_size",10);nav.AddChild(button);_navigation[i]=button;button.Pressed+=()=>{_isOverview=false;_tab.Select(index);Refresh();};
        }
        _overview=new Button{Name="Overview",Position=new(332,12),Size=new(106,27),Icon=PFTheme.Icon(PFIcon.Home)};_overview.AddThemeFontSizeOverride("font_size",10);panel.AddChild(_overview);_overview.Pressed+=()=>{_isOverview=true;Refresh();};
        var close=new Button{Name="Close",Position=new(444,12),Size=new(78,28),Icon=PFTheme.Icon(PFIcon.Close)};close.AddThemeFontSizeOverride("font_size",10);panel.AddChild(close);close.Pressed+=()=>Closed?.Invoke();
        _heading=new Label{Name="Heading",Position=new(192,39),Size=new(248,26),ThemeTypeVariation="PFHeading"};panel.AddChild(_heading);
        _scroll=new ScrollContainer{Name="Rows",Position=new(190,69),Size=new(332,253),HorizontalScrollMode=ScrollContainer.ScrollMode.Disabled};panel.AddChild(_scroll);
        _body=new VBoxContainer{SizeFlagsHorizontal=SizeFlags.ExpandFill};_body.AddThemeConstantOverride("separation",6);_scroll.AddChild(_body);Hide();
    }
    public void Open()
    {
        _header.Text=L.T("Management");
        _tab.Clear();for(int i=0;i<Categories.Length;i++){_tab.AddItem(L.T(Categories[i]));_navigation[i].Text=L.T(Categories[i]);_navigation[i].TooltipText=L.T(Categories[i]);}
        _isOverview=MenuMemory.Read(this,"management_overview",true).AsBool();_overview.Text=L.T("Overview");_tab.Select(Mathf.Clamp(MenuMemory.Read(this,"management_tab",0).AsInt32(),0,Categories.Length-1));GetNode<Button>("Panel/Close").Text=L.T("Close");Refresh();PFMotion.Reveal(this);MenuAccess.FocusFirst(this);if(_isOverview)_overview.GrabFocus();else _navigation[_tab.Selected].GrabFocus();
    }
    private void Refresh()
    {
        var npc=GetNode<NpcSession>("/root/NpcSession");var farm=GetNode<FarmingSession>("/root/FarmingSession").Farm;
        var lines=new System.Collections.Generic.List<string>();
        if(_isOverview){lines.Add(L.F("Year {0} | {1} {2}",farm.Year,L.T(farm.SeasonName),farm.DayOfSeason));lines.Add(L.F("Balance: {0} coins",npc.State.Coins));lines.Add(L.F("Recorded income: {0}",npc.State.Income));lines.Add(L.F("Farm plots: {0}",farm.ActivePlotCount));}
        else switch(_tab.Selected)
        {
            case 0:
                lines.Add(L.F("Year {0} | {1} {2}",farm.Year,L.T(farm.SeasonName),farm.DayOfSeason));
                lines.Add(L.F("Lantern Fair: day {0}",LanternFairModel.CelebrationDay));
                foreach(var birthday in System.Linq.Enumerable.OrderBy(FieldCatalog.Birthdays,b=>FieldCatalog.DaysUntil(b.Season,b.Day,farm.SeasonIndex,farm.DayOfSeason)))
                {
                    int days=FieldCatalog.DaysUntil(birthday.Season,birthday.Day,farm.SeasonIndex,farm.DayOfSeason);
                    lines.Add(L.F("Birthday: {0} — {1} {2}",birthday.Name,L.T(FieldCatalog.Seasons[birthday.Season]),birthday.Day)+" · "+(days==0?L.T("Today"):L.F("In {0} days",days)));
                }
                foreach(CropKind kind in System.Enum.GetValues<CropKind>()){var crop=CropCatalog.Get(kind);if(crop.Suitable(farm.SeasonIndex))lines.Add(L.T(crop.Name)+" · "+L.F("Watered days: {0}",crop.Days));}
                break;
            case 1:
                lines.Add(L.F("Balance: {0} coins",npc.State.Coins));lines.Add(L.F("Recorded income: {0}",npc.State.Income));lines.Add(L.F("Recorded expenses: {0}",npc.State.Expenses));lines.Add(L.T("Totals recorded since this feature was enabled."));break;
            case 2:
                lines.Add(L.T(farm.Tier.ToString()));lines.Add(L.F("Farm plots: {0}",farm.ActivePlotCount));lines.Add(L.T("Greenhouse")+" · "+L.T(farm.GreenhouseBuilt?"Built":"Not built"));lines.Add(L.T("Living sanctuary")+" · "+L.T(npc.Sanctuary.Built?"Built":"Not built"));break;
            case 3:
                foreach(SanctuaryKind kind in System.Enum.GetValues<SanctuaryKind>()){var care=npc.Sanctuary.Get(kind);lines.Add(L.T(SanctuaryModel.Name(kind))+" · "+L.T(care.Adopted?"Adopted":care.Observed?"Observed":"Unknown"));if(care.Observed)lines.Add(L.F("Trust: {0}/{1}",care.Trust,SanctuaryModel.MaxTrust));}break;
            case 4:
                foreach(LeylineKind kind in System.Enum.GetValues<LeylineKind>())
                {
                    var leyline=LeylineProgress.Get(npc,kind);
                    lines.Add(L.T(kind.ToString())+" · "+L.T(leyline.Restored?"Leyline restored":"Leyline dormant")+" — "+L.T(leyline.Restored?leyline.Benefit:leyline.Next));
                }
                for(int i=0;i<MemoryJournal.Count;i++){var spec=MemoryJournal.Spec(i);lines.Add(npc.Memory.Found(spec.Id)?L.T(spec.Title)+" · "+L.T(npc.Memory.Reviewed(spec.Id)?"Reviewed":"Discovered"):L.T("Unknown discovery"));}break;
            case 5:
                for(int i=0;i<CommunityRequests.Count;i++)lines.Add(L.T(CommunityRequests.Spec(i).Title)+" · "+L.T(npc.Requests.Status(i).ToString()));break;
            case 6:
                lines.Add(L.T(PixelFantasy.World.ElaraSchedule.Activity(farm.Part,farm.Weather,npc.State.IsFlowRestored)));
                lines.Add(L.T(PixelFantasy.World.ElaraSchedule.GarrickActivity(farm)));
                if(npc.State.IsFlowRestored)lines.Add(L.T(PixelFantasy.World.ElaraSchedule.LyraActivity(farm,true)));break;
            case 7:
                var inv=GetNode<SessionInventory>("/root/SessionInventory");var craft=_craft??=new CraftingModel(inv.Bag,inv.Chest,GetNode<SaveSession>("/root/SaveSession").Mastery);
                for(int i=0;i<CraftingModel.RecipeCount;i++){var output=craft.Output(i);var costs=System.Array.ConvertAll(craft.Costs(i),c=>L.T(c.Item.DisplayName)+" ×"+c.Quantity);lines.Add(L.T(output.Item.DisplayName)+" — "+string.Join(", ",costs));}break;
            case 8:
                foreach(CropKind kind in System.Enum.GetValues<CropKind>()){var crop=CropCatalog.Get(kind);lines.Add(L.T(crop.Name)+" · "+L.F("Buy {0} / Sell {1}",crop.SeedPrice,crop.SellPrice));}break;
            case 9:
                var mastery=GetNode<SaveSession>("/root/SaveSession").Mastery;
                foreach(MasteryKind kind in System.Enum.GetValues<MasteryKind>())lines.Add(L.F("{0}  |  Lv {1}  |  {2} XP",L.T(kind.ToString()),mastery.Level(kind),mastery.Xp(kind)));break;
        }
        int selected=_tab.Selected;
        MenuMemory.Write(this,"management_tab",selected);
        MenuMemory.Write(this,"management_overview",_isOverview);
        _heading.Text=L.T(_isOverview?"Overview":Categories[selected]);
        for(int i=0;i<_navigation.Length;i++)_navigation[i].ThemeTypeVariation=!_isOverview&&i==selected?AetherButtonSkin.Selected:AetherButtonSkin.Secondary;
        _overview.ThemeTypeVariation=_isOverview?AetherButtonSkin.Selected:AetherButtonSkin.Secondary;
        // Reuse controls on tab changes instead of churning native Godot refs and pending frees.
        while(_rows.Count<lines.Count)
        {
            var card=new PanelContainer{SizeFlagsHorizontal=SizeFlags.ExpandFill,MouseFilter=MouseFilterEnum.Ignore};
            card.AddThemeStyleboxOverride("panel",ManagementSkin.Frame("card_moss"));
            var row=new HBoxContainer();card.AddChild(row);row.AddThemeConstantOverride("separation",8);
            var icon=new TextureRect{CustomMinimumSize=new(20,20),ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,StretchMode=TextureRect.StretchModeEnum.KeepAspectCentered,MouseFilter=MouseFilterEnum.Ignore};
            row.AddChild(icon);
            var label=new Label{AutowrapMode=TextServer.AutowrapMode.WordSmart,SizeFlagsHorizontal=SizeFlags.ExpandFill};
            label.AddThemeFontSizeOverride("font_size",12);row.AddChild(label);_body.AddChild(card);
            _rows.Add((card,icon,label));
        }
        for(int i=0;i<_rows.Count;i++)
        {
            var row=_rows[i];
            row.Card.Visible=i<lines.Count;
            if(i>=lines.Count)continue;
            row.Icon.Texture=PFTheme.Icon(_isOverview?PFIcon.Home:Icons[selected]);row.Text.Text=lines[i];
        }
        _scroll.ScrollVertical=0;
    }
}
