using Godot;
using PixelFantasy.Systems;
using PixelFantasy.UI;
using L=PixelFantasy.Systems.LocaleText;
namespace PixelFantasy.World;

public partial class FrostlandsWorld : QuietRegionWorld
{
    public const string Path="res://scenes/world/frostlands.tscn";
    private const string Art="res://assets/sprites/environment/frostlands/";
    private FrostArchiveModel _archive;private FrostArchiveHud _panel;
    private Node2D _exit,_core,_sunscar;private readonly Node2D[] _pages=new Node2D[3];private Node2D[] _targets;
    private PointLight2D _light;private Label _status;
    public override void _Ready()
    {
        var ground=GetNode<TileMapLayer>("Ground");var ice=GetNode<TileMapLayer>("Water");
        for(int y=0;y<28;y++)for(int x=0;x<48;x++)
        {
            var cell=new Vector2I(x,y);
            bool blocked=x==0||x==47||y==0||y==27||(x>=17&&x<=27&&y>=8&&y<=18);
            bool path=(x>=4&&x<=42&&(y==5||y==6||y==20||y==21))||(y>=5&&y<=21&&(x==5||x==6||x==37||x==38));
            (blocked?ice:ground).SetCell(cell,0,new Vector2I((x+y)%4,blocked?2:path?1:0));
        }
        _exit=Prop("MistwoodExit",new Vector2(56,224),Art+"snow_gate.png");
        Vector2[] positions={new(154,103),new(532,105),new(570,348)};
        for(int i=0;i<3;i++)_pages[i]=Prop("ArchivePage"+i,positions[i],Art+"lectern.png",solid:true);
        _core=Prop("ArchiveCore",new Vector2(382,352),Art+"archive_core.png",solid:true);
        _light=new PointLight2D{Name="Glow",Texture=AncientMineWorld.GlowTexture(),Color=new Color("94e6ff"),Energy=.8f,Position=new Vector2(0,-21),Enabled=false};_core.AddChild(_light);
        Vector2[] trees={new(90,60),new(215,58),new(375,64),new(462,59),new(670,63),new(709,127),new(109,166),new(236,152),new(483,181),new(690,212),new(92,293),new(225,266),new(510,259),new(688,302),new(108,397),new(253,405),new(487,401),new(650,397)};
        for(int i=0;i<trees.Length;i++)Prop("SnowFir"+i,trees[i],Art+"snow_fir.png",solid:true);
        _sunscar=Prop("SunscarGate",new Vector2(704,224),Art+"snow_gate.png");
        _targets=new[]{_sunscar,_exit,_core,_pages[0],_pages[1],_pages[2]};
        base._Ready();SetupRegion("frostlands","Frostlands",false,"frostlands");
        _archive=Npcs.FrostArchive;_archive.Changed+=Refresh;
        _panel=new FrostArchiveHud{Name="FrostArchiveHud"};AddChild(_panel);_panel.Configure(_archive);
        _panel.Closed+=()=>Player.InputLocked=false;_panel.Restored+=()=>Audio.Emit(WorldCue.Restore,_core.GlobalPosition);
        _status=new Label{Name="ArchiveStatus",Position=new Vector2(12,76),Size=new Vector2(620,24),MouseFilter=Control.MouseFilterEnum.Ignore};_status.AddThemeFontSizeOverride("font_size",12);Hud.GetNode<Control>("HUD").AddChild(_status);
        var layer=new CanvasLayer{Name="SnowCanvas",Layer=2};AddChild(layer);
        var snow=new FrostSnow{Name="Snow",MouseFilter=Control.MouseFilterEnum.Ignore};layer.AddChild(snow);snow.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        Refresh();
    }
    private void Refresh()
    {
        for(int i=0;i<3;i++)_pages[i].GetNode<Sprite2D>("Sprite2D").Modulate=_archive.Found(i)?Colors.White:new Color("8796a9");
        _light.Enabled=_archive.Restored;
        _core.GetNode<Sprite2D>("Sprite2D").Modulate=_archive.Restored?Colors.White:new Color("8595a9");
        _status.Text=_archive.Delivered?L.T("Archive shared with Greenhaven!"):_archive.Restored?L.T("Return to the Lantern Fair."):L.F("Archive pages: {0}/3",_archive.PageCount);
    }
    public override void _Process(double delta)
    {
        if(Hud==null)return;Cycle.Tick(delta);var near=Nearest(_targets);
        if(near==_sunscar&&!_archive.Delivered)near=null;
        string prompt=near==_sunscar?"E  Sunscar (3 planks + 2 fittings)":near==_exit?"E  Return to Mistwood":near==_core?"E  Read archive and align runes":"";
        for(int i=0;i<3;i++)if(near==_pages[i])prompt=_archive.Found(i)?"E  Review archive page":"E  Read archive page";
        Hud.SetPrompt(prompt,near?.GlobalPosition);
    }
    public override bool TryInteract()
    {
        if(!Active)return false;var near=Nearest(_targets);
        if(near==_sunscar){if(Npcs.Awakening.OpenSunscar(_archive.Delivered,Inventory.Bag))return Scenes.ChangeScene(FrontierWorld.SunscarPath)==Error.Ok;Hud.Notify("Deliver the Frostlands archive; bring 3 planks and 2 fittings.");return false;}
        if(near==_exit)return Scenes.ChangeScene(MistwoodWorld.Path)==Error.Ok;
        if(!_archive.Opened)return false;
        if(near==_core){Player.InputLocked=true;_panel.Open(true);return true;}
        for(int i=0;i<3;i++)if(near==_pages[i])
        {
            if(_archive.Read(i))Audio.Emit(WorldCue.Pickup,near.GlobalPosition);
            Player.InputLocked=true;_panel.Open(false);return true;
        }
        return false;
    }
    protected override bool HandleModal(InputEvent input)
    {
        if(!_panel.IsOpen)return false;if(input.IsActionPressed("ui_cancel"))_panel.Close();return true;
    }
    public override void _ExitTree(){if(_archive!=null)_archive.Changed-=Refresh;}
}
