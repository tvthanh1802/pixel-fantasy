using System;
using Godot;
using PixelFantasy.Systems;
using L=PixelFantasy.Systems.LocaleText;
namespace PixelFantasy.UI;

public partial class FarmExpansionHud : CanvasLayer
{
    private FarmingModel _farm;private InventoryModel _bag;private FarmHelperModel _helper;private PreferenceSession _prefs;
    private Control _root;private Label _title,_hint,_status,_feedback;private Button _pump,_island,_close;
    public bool IsOpen=>_root.Visible;
    public event Action Closed;
    public void Configure(FarmingModel farm,InventoryModel bag,FarmHelperModel helper)
    {
        _farm=farm;_bag=bag;_helper=helper;_prefs=GetNode<PreferenceSession>("/root/PreferenceSession");Layer=8;
        _root=new Control{Name="Root",MouseFilter=Control.MouseFilterEnum.Stop};AddChild(_root);_root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        _root.AddChild(new ColorRect{Size=new Vector2(640,360),Color=new Color(0,0,0,.5f)});
        var p=new Panel{Name="Panel",Position=new Vector2(20,20),Size=new Vector2(600,320)};_root.AddChild(p);
        _title=LabelAt(p,"Title",12,12,576,32,20);_hint=LabelAt(p,"Hint",12,52,576,75,14);_hint.AutowrapMode=TextServer.AutowrapMode.WordSmart;
        _status=LabelAt(p,"Status",12,133,576,24,14);
        _pump=ButtonAt(p,"BuildPump",12,169,576,()=>Report(TryBuildPump()));
        _island=ButtonAt(p,"UnlockIsland",12,207,576,()=>Report(TryUnlockIsland()));
        _feedback=LabelAt(p,"Feedback",12,251,440,30,13);_close=ButtonAt(p,"Close",465,270,120,Close);
        _farm.Changed+=Refresh;_bag.Changed+=Refresh;_helper.Changed+=Refresh;_prefs.Changed+=Refresh;_root.Hide();Refresh();LegacyMenuFlow.Attach(p);
    }
    private static Label LabelAt(Control p,string n,int x,int y,int w,int h,int size){var l=new Label{Name=n,Position=new Vector2(x,y),Size=new Vector2(w,h)};l.AddThemeFontSizeOverride("font_size",size);p.AddChild(l);return l;}
    private static Button ButtonAt(Control p,string n,int x,int y,int w,Action cb){var b=new Button{Name=n,Position=new Vector2(x,y),Size=new Vector2(w,30),FocusMode=Control.FocusModeEnum.All};b.AddThemeFontSizeOverride("font_size",13);b.Pressed+=cb;p.AddChild(b);return b;}
    public void Open(){_feedback.Text="";_root.Show();Refresh();MenuAccess.FocusFirst(_root);}
    public void Close(){if(!IsOpen)return;_root.Hide();Closed?.Invoke();}
    private bool Active=>IsOpen&&!GetTree().Paused;
    public CareResult TryBuildPump()=>Active?_farm.BuildIrrigation(_bag):CareResult.Unavailable;
    public CareResult TryUnlockIsland()=>Active?_farm.UnlockIsland(_bag,_helper):CareResult.Unavailable;
    private void Report(CareResult r)=>_feedback.Text=L.T(r==CareResult.Success?"Order completed":r==CareResult.MissingMaterials?"Need materials":"Unavailable");
    private void Refresh()
    {
        _title.Text=L.T("AETHER IRRIGATION / WILLOW ISLE");
        _hint.Text=L.T("Upgrade to Cottage to build irrigation. The pump waters the first three village plots every dawn. Build a helper station to unlock Willow Isle.");
        _hint.AddThemeFontSizeOverride("font_size",_prefs.Current.LargeDialogue?16:14);
        _status.Text=L.T(_farm.IslandUnlocked?"Willow Isle unlocked - visit the dock":_farm.IrrigationBuilt?"Irrigation active":"Irrigation not built");
        _pump.Text=L.F("Pump: copper ingots {0}/2 + fittings {1}/2",_bag.Count("copper_ingot"),_bag.Count("stone_fitting"));
        _pump.Disabled=_farm.IrrigationBuilt||_farm.Tier==LandTier.Homestead||_bag.Count("copper_ingot")<2||_bag.Count("stone_fitting")<2;
        _island.Text=L.F("Island: planks {0}/3 + waystone {1}/1",_bag.Count("wooden_plank"),_bag.Count("waystone_shard"));
        _island.Disabled=_farm.IslandUnlocked||!_farm.IrrigationBuilt||!_helper.Built||_bag.Count("wooden_plank")<3||_bag.Count("waystone_shard")<1;
        _close.Text=L.T("Close (Esc)");
    }
    public override void _ExitTree(){if(_farm!=null){_farm.Changed-=Refresh;_bag.Changed-=Refresh;_helper.Changed-=Refresh;_prefs.Changed-=Refresh;}}
}
