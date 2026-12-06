using System;
using Godot;
using PixelFantasy.Systems;
using L=PixelFantasy.Systems.LocaleText;
namespace PixelFantasy.UI;

public partial class FishingHud : CanvasLayer
{
    private FishingModel _model;private FarmingModel _farm;private InventoryModel _bag;
    private Control _root;private Panel _panel;private Label _hint,_status;private ColorRect _marker;
    private float _elapsed;private Button _reel;
    public bool IsOpen=>_root!=null&&_root.Visible;
    public float Position01=>TimingPosition(_elapsed);
    public static float TimingPosition(float seconds)=>1-Mathf.Abs((seconds%2.4f)/1.2f-1);
    public static bool Good(float position)=>position>=.36f&&position<=.64f;
    public event Action Closed;
    public void Configure(FishingModel model,FarmingModel farm,InventoryModel bag)
    {
        _model=model;_farm=farm;_bag=bag;Layer=8;
        _root=new Control{Name="Root",MouseFilter=Control.MouseFilterEnum.Stop};AddChild(_root);_root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        _root.AddChild(new ColorRect{Size=new Vector2(640,360),Color=new Color(0,0,0,.45f),MouseFilter=Control.MouseFilterEnum.Stop});
        _panel=new Panel{Name="Panel",Position=new Vector2(70,70),Size=new Vector2(500,220)};_panel.AddThemeStyleboxOverride("panel",new StyleBoxFlat{BgColor=new Color("29372a"),BorderColor=new Color("d5b077"),BorderWidthTop=2,BorderWidthBottom=2,BorderWidthLeft=2,BorderWidthRight=2});_root.AddChild(_panel);
        LabelAt("Title","TIMING FISHING",16,12,468,30,19);_hint=LabelAt("Hint","Reel in the green zone for a bonus fish. Outside it, catch one fish. One bait per successful cast.",16,45,468,48,14);_hint.AutowrapMode=TextServer.AutowrapMode.WordSmart;
        _panel.AddChild(new ColorRect{Name="Track",Position=new Vector2(40,103),Size=new Vector2(420,20),Color=new Color("53636c")});
        _panel.AddChild(new ColorRect{Name="GoodZone",Position=new Vector2(40+420*.36f,103),Size=new Vector2(420*.28f,20),Color=new Color("85c488")});
        _marker=new ColorRect{Name="Marker",Position=new Vector2(40,100),Size=new Vector2(4,26),Color=Colors.White};_panel.AddChild(_marker);
        _status=LabelAt("Status","",16,135,468,27,14);
        _reel=ButtonAt("Reel","Reel in",16,175,220,()=>TryReel());ButtonAt("Close","Close (Esc)",252,175,232,Close);
        _root.Hide();
    }
    private Label LabelAt(string name,string key,int x,int y,int w,int h,int font){var l=new Label{Name=name,Text=L.T(key),Position=new Vector2(x,y),Size=new Vector2(w,h),MouseFilter=Control.MouseFilterEnum.Ignore};l.AddThemeFontSizeOverride("font_size",font);_panel.AddChild(l);return l;}
    private Button ButtonAt(string name,string key,int x,int y,int w,Action cb){var b=new Button{Name=name,Text=L.T(key),Position=new Vector2(x,y),Size=new Vector2(w,32),FocusMode=Control.FocusModeEnum.All};_panel.AddChild(b);b.Pressed+=cb;return b;}
    public bool Open()
    {
        if(IsOpen||!_model.DockBuilt||_model.LastCastDay==_farm.Day||_bag.Count("goldenwheat")<1)return false;
        _elapsed=0;_status.Text="";_reel.Disabled=false;_root.Show();MenuAccess.FocusFirst(_panel);return true;
    }
    public void Close(){if(!IsOpen)return;_root.Hide();Closed?.Invoke();}
    public CareResult TryReel()
    {
        if(!IsOpen||GetTree().Paused)return CareResult.Unavailable;
        bool bonus=Good(Position01);var result=_model.Cast(_farm,_bag,bonus);
        _status.Text=L.T(result==CareResult.Success?(bonus?"Great catch! Two fish.":"Caught one fish."):result==CareResult.BackpackFull?"Backpack is full":result==CareResult.MissingMaterials?"Need materials":"Done today");
        if(result==CareResult.Success)_reel.Disabled=true;
        return result;
    }
    public override void _Process(double delta){if(!IsOpen||_reel.Disabled)return;_elapsed=(_elapsed+(float)delta)%2.4f;_marker.Position=new Vector2(40+Position01*416,100);}
}
