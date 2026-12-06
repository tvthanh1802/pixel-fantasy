using Godot;
using PixelFantasy.Systems;
using L=PixelFantasy.Systems.LocaleText;
namespace PixelFantasy.UI;
// Read-only management overview; actual actions remain in their owning gameplay panels.
public partial class ManagementPanel : Control
{
    private Label _body;
    private OptionButton _tab;
    public event System.Action Closed;
    public void Configure()
    {
        var panel=new Panel{Name="Panel",Position=new(82,30),Size=new(476,300),MouseFilter=MouseFilterEnum.Stop};AddChild(panel);PFTheme.Apply(panel);
        _tab=new OptionButton{Name="Category",Position=new(14,12),Size=new(260,30)};panel.AddChild(_tab);_tab.ItemSelected+=_=>Refresh();
        var close=new Button{Name="Close",Position=new(350,12),Size=new(112,30)};panel.AddChild(close);close.Pressed+=()=>Closed?.Invoke();
        var scroll=new ScrollContainer{Position=new(14,50),Size=new(448,236),HorizontalScrollMode=ScrollContainer.ScrollMode.Disabled};panel.AddChild(scroll);
        _body=new Label{CustomMinimumSize=new(425,0),AutowrapMode=TextServer.AutowrapMode.WordSmart};scroll.AddChild(_body);Hide();
    }
    public void Open()
    {
        _tab.Clear();foreach(string title in new[]{"Calendar","Economy","Land & buildings","Spirit creatures","Aether discoveries","Community requests","NPC schedule","Recipes","Trade prices","Skills"})_tab.AddItem(L.T(title));
        _tab.Select(0);GetNode<Button>("Panel/Close").Text=L.T("Close");Refresh();PFMotion.Reveal(this);_tab.GrabFocus();
    }
    private void Refresh()
    {
        var npc=GetNode<NpcSession>("/root/NpcSession");var farm=GetNode<FarmingSession>("/root/FarmingSession").Farm;
        var lines=new System.Collections.Generic.List<string>();
        switch(_tab.Selected)
        {
            case 0:
                lines.Add(L.F("Year {0} | {1} {2}",farm.Year,L.T(farm.SeasonName),farm.DayOfSeason));
                lines.Add(L.F("Lantern Fair: day {0}",LanternFairModel.CelebrationDay));
                foreach(CropKind kind in System.Enum.GetValues<CropKind>()){var crop=CropCatalog.Get(kind);if(crop.Suitable(farm.SeasonIndex))lines.Add(L.T(crop.Name)+" · "+L.F("Watered days: {0}",crop.Days));}
                break;
            case 1:
                lines.Add(L.F("Balance: {0} coins",npc.State.Coins));lines.Add(L.F("Recorded income: {0}",npc.State.Income));lines.Add(L.F("Recorded expenses: {0}",npc.State.Expenses));lines.Add(L.T("Totals recorded since this feature was enabled."));break;
            case 2:
                lines.Add(L.T(farm.Tier.ToString()));lines.Add(L.F("Farm plots: {0}",farm.ActivePlotCount));lines.Add(L.T("Greenhouse")+" · "+L.T(farm.GreenhouseBuilt?"Built":"Not built"));lines.Add(L.T("Living sanctuary")+" · "+L.T(npc.Sanctuary.Built?"Built":"Not built"));break;
            case 3:
                foreach(SanctuaryKind kind in System.Enum.GetValues<SanctuaryKind>()){var care=npc.Sanctuary.Get(kind);lines.Add(L.T(SanctuaryModel.Name(kind))+" · "+L.T(care.Adopted?"Adopted":care.Observed?"Observed":"Unknown"));if(care.Observed)lines.Add(L.F("Trust: {0}/{1}",care.Trust,SanctuaryModel.MaxTrust));}break;
            case 4:
                for(int i=0;i<MemoryJournal.Count;i++){var spec=MemoryJournal.Spec(i);lines.Add(npc.Memory.Found(spec.Id)?L.T(spec.Title)+" · "+L.T(npc.Memory.Reviewed(spec.Id)?"Reviewed":"Discovered"):L.T("Unknown discovery"));}break;
            case 5:
                for(int i=0;i<CommunityRequests.Count;i++)lines.Add(L.T(CommunityRequests.Spec(i).Title)+" · "+L.T(npc.Requests.Status(i).ToString()));break;
            case 6:
                lines.Add(L.T(PixelFantasy.World.ElaraSchedule.Activity(farm.Part,farm.Weather,npc.State.IsFlowRestored)));
                lines.Add(L.T(PixelFantasy.World.ElaraSchedule.GarrickActivity(farm)));
                if(npc.State.IsFlowRestored)lines.Add(L.T(PixelFantasy.World.ElaraSchedule.LyraActivity(farm,true)));break;
            case 7:
                var inv=GetNode<SessionInventory>("/root/SessionInventory");var craft=new CraftingModel(inv.Bag,inv.Chest);
                for(int i=0;i<CraftingModel.RecipeCount;i++){var output=craft.Output(i);var costs=System.Array.ConvertAll(craft.Costs(i),c=>L.T(c.Item.DisplayName)+" ×"+c.Quantity);lines.Add(L.T(output.Item.DisplayName)+" — "+string.Join(", ",costs));}break;
            case 8:
                foreach(CropKind kind in System.Enum.GetValues<CropKind>()){var crop=CropCatalog.Get(kind);lines.Add(L.T(crop.Name)+" · "+L.F("Buy {0} / Sell {1}",crop.SeedPrice,crop.SellPrice));}break;
            case 9:
                var mastery=GetNode<SaveSession>("/root/SaveSession").Mastery;
                foreach(MasteryKind kind in System.Enum.GetValues<MasteryKind>())lines.Add(L.F("{0}  |  Lv {1}  |  {2} XP",L.T(kind.ToString()),mastery.Level(kind),mastery.Xp(kind)));break;
        }
        _body.Text=string.Join("\n\n",lines);
    }
}
