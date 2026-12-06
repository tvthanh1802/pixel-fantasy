using System;
using Godot;
using PixelFantasy.Systems;
namespace PixelFantasy.UI;
public partial class WorldAtlas : Control
{
    public static readonly string[] Regions={"greenhaven","cottage","greenwood","ancientmine","farmisland","greenhouse","mistwood","frostlands","farmstead","sunscar","lostcity","aethervault","skylands"};
    private readonly Button[] _routes=new Button[Regions.Length];private Label _detail;private string _origin;
    public event Action<string> Travel;
    public event Action Closed;
    public static bool IsUnlocked(string region,SaveData s)=>region switch
    {
        "greenhaven" or "cottage" or "greenwood" or "ancientmine"=>true,"farmisland"=>s.IslandUnlocked,"greenhouse"=>s.GreenhouseBuilt,
        "mistwood"=>s.Mistwood.Opened,"frostlands"=>s.FrostArchive.Opened,"farmstead"=>s.Tier==LandTier.Farmstead,
        "sunscar"=>s.Awakening.SunscarOpen,"lostcity"=>s.Awakening.CityOpen,"aethervault"=>s.Awakening.VaultOpen,"skylands"=>s.Awakening.SkyOpen,_=>false
    };
    public static bool CanTravel(string origin,string destination,SaveData s)
    {
        bool Safe(string r)=>r is "greenhaven" or "cottage" or "farmstead" or "farmisland" or "greenhouse" or "sunscar"||r=="lostcity"&&s.Awakening.Restored||r=="skylands"&&s.Awakening.SkyRestored;
        return s.Quest is FirstFlowStage.FlowRestored or FirstFlowStage.RewardClaimed&&origin!=destination&&Safe(origin)&&Safe(destination)&&IsUnlocked(origin,s)&&IsUnlocked(destination,s);
    }
    public void Configure()
    {
        HubSkin.Plate(this,"AtlasFrame",new Vector2(5,5),new Vector2(630,350));
        var title=new Label{Text=LocaleText.T("AETHERIA  /  World atlas"),Position=new Vector2(22,15),Size=new Vector2(580,34)};title.AddThemeFontSizeOverride("font_size",22);AddChild(title);
        for(int i=0;i<Regions.Length;i++){string region=Regions[i];var button=new Button{Name="Route"+i,Position=new Vector2(22+(i%4)*150,59+(i/4)*57),Size=new Vector2(143,48),FocusMode=FocusModeEnum.All};button.AddThemeFontSizeOverride("font_size",12);AddChild(button);_routes[i]=button;button.Pressed+=()=>Travel?.Invoke(region);}
        _detail=new Label{Position=new Vector2(22,287),Size=new Vector2(462,50),AutowrapMode=TextServer.AutowrapMode.WordSmart};_detail.AddThemeFontSizeOverride("font_size",12);AddChild(_detail);
        var close=new Button{Name="Close",Text=LocaleText.T("Close (Esc)"),Position=new Vector2(502,304),Size=new Vector2(116,32)};AddChild(close);close.Pressed+=()=>Closed?.Invoke();Hide();
    }
    public void Open(string origin,SaveData data)
    {
        _origin=origin;for(int i=0;i<Regions.Length;i++){string r=Regions[i];bool unlocked=IsUnlocked(r,data),travel=CanTravel(origin,r,data);bool visited=r==origin||System.Array.IndexOf(data.VisitedRegions??System.Array.Empty<string>(),r)>=0;_routes[i].Text=LocaleText.T(unlocked?SaveSession.RegionName(r):"Unknown region")+"\n"+LocaleText.T(origin==r?"You are here":!unlocked?"Unexplored / locked":!visited?"Not visited":travel?"Travel":"Explore on foot");_routes[i].Icon=PFTheme.Icon(origin==r?PFIcon.Home:!unlocked?PFIcon.Lock:PFIcon.Map);_routes[i].Disabled=!travel;_routes[i].ThemeTypeVariation=origin==r?AetherButtonSkin.Selected:travel?AetherButtonSkin.Primary:AetherButtonSkin.Secondary;_routes[i].TooltipText=_routes[i].Text;}
        _detail.Text=LocaleText.T("Safe waystones only after First Flow. Dangerous routes must be explored on foot.");PFMotion.Reveal(this);MenuAccess.FocusFirst(this);GetNode<Button>("Close").GrabFocus();
    }
}
