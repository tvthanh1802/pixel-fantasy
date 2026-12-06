using System.Collections.Generic;
using Godot;
using PixelFantasy.Systems;
using PixelFantasy.UI;
using L=PixelFantasy.Systems.LocaleText;

namespace PixelFantasy.World;

// Peaceful herbal survey extension; no combat or changes to the First Flow requirements.
public partial class MistwoodWorld : QuietRegionWorld
{
    public const string Path="res://scenes/world/mistwood.tscn";
    private const string Art="res://assets/sprites/environment/mistwood/";
    private MistwoodModel _mist;
    private Node2D _exit,_shelter,_frostGate;
    private FrostArchiveModel _archive;
    private readonly Node2D[] _stones=new Node2D[3],_herbs=new Node2D[2];
    private readonly PointLight2D[] _glows=new PointLight2D[3];
    private Node2D[] _targets;
    private Texture2D _ripe,_empty;
    private Label _status;
    private int _lastDay;
    public override void _Ready()
    {
        var ground=GetNode<TileMapLayer>("Ground");var water=GetNode<TileMapLayer>("Water");
        for(int y=0;y<28;y++)for(int x=0;x<48;x++)
        {
            var cell=new Vector2I(x,y);
            bool boundary=x==0||x==47||y==0||y==27;
            bool pond=x>=17&&x<=28&&y>=9&&y<=17;
            bool trail=(x>=4&&x<=43&&y is 5 or 6 or 20 or 21)||(y>=6&&y<=21&&(x is 5 or 6 or 38 or 39));
            if(boundary||pond)water.SetCell(cell,0,new Vector2I((x+y)%4,2));
            else ground.SetCell(cell,0,new Vector2I((x+y)%4,trail?1:0));
        }
        _exit=Prop("GreenwoodExit",new Vector2(56,194),Art+"trail_gate.png");
        Vector2[] stones={new(160,112),new(530,112),new(590,344)};
        Vector2[] herbs={new(154,306),new(620,231)};
        var glow=AncientMineWorld.GlowTexture();
        for(int i=0;i<3;i++)
        {
            _stones[i]=Prop("EchoStone"+i,stones[i],Art+"echo_stone.png",solid:true);
            _glows[i]=new PointLight2D{Name="Glow",Texture=glow,Color=new Color("9ae5d3"),Energy=.65f,Position=new Vector2(0,-12),Enabled=false};_stones[i].AddChild(_glows[i]);
            _stones[i].GetNode<Sprite2D>("Sprite2D").Modulate=new Color("a5a6b3");
        }
        for(int i=0;i<2;i++)_herbs[i]=Prop("Mistleaf"+i,herbs[i],Art+"mistleaf.png");
        _shelter=Prop("TeaShelter",new Vector2(382,352),Art+"tea_shelter.png",solid:true);
        Vector2[] trees={new(82,62),new(240,63),new(355,66),new(465,59),new(657,65),new(709,104),new(119,160),new(235,171),new(490,175),new(700,195),new(80,282),new(220,243),new(505,269),new(693,301),new(80,400),new(213,404),new(294,397),new(474,405),new(680,399)};
        for(int i=0;i<trees.Length;i++)Prop("MistPine"+i,trees[i],Art+"mist_pine.png",solid:true);
        Prop("Fernfinch",new Vector2(462,321),"res://assets/sprites/creatures/fernfinch_awake.png");
        var bird=Entities.GetNode<Node2D>("Fernfinch");var idle=new AnimalIdle{Name="Idle"};bird.AddChild(idle);idle.Configure(bird.GetNode<Sprite2D>("Sprite2D"),2);
        _frostGate=Prop("FrostGate",new Vector2(705,345),"res://assets/sprites/environment/frostlands/snow_gate.png");
        var targets=new List<Node2D>{_exit,_shelter,_frostGate};targets.AddRange(_stones);targets.AddRange(_herbs);_targets=targets.ToArray();
        base._Ready();SetupRegion("mistwood","Mistwood",false);
        _mist=Npcs.Mistwood;_mist.Changed+=Refresh;_archive=Npcs.FrostArchive;_archive.Changed+=Refresh;
        _ripe=GD.Load<Texture2D>(Art+"mistleaf.png");_empty=GD.Load<Texture2D>(Art+"mistleaf_empty.png");
        _status=new Label{Name="SurveyStatus",Position=new Vector2(12,76),Size=new Vector2(615,24),MouseFilter=Control.MouseFilterEnum.Ignore};
        _status.AddThemeFontSizeOverride("font_size",12);Hud.GetNode<Control>("HUD").AddChild(_status);
        var weather=new WeatherPresentation{Name="WeatherPresentation"};AddChild(weather);weather.Configure(this,Hud,true);
        Refresh();
    }
    private void Refresh()
    {
        _lastDay=Farm.Day;
        _frostGate.Visible=_mist.Delivered;_frostGate.GetNode<Sprite2D>("Sprite2D").Modulate=_archive.Opened?Colors.White:new Color("8397a8");
        for(int i=0;i<3;i++)
        {
            bool found=_mist.Surveyed(i);_glows[i].Enabled=_mist.Complete&&!_mist.GroveAwakened?System.Array.IndexOf(WoodLeylinePuzzle.Order,i)<_mist.Grove.Step:found;
            var glyph=_stones[i].GetNode<Sprite2D>("Sprite2D");
            glyph.Texture=GD.Load<Texture2D>("res://assets/sprites/story_v75/"+new[]{"canopy","root","seed"}[i]+(_glows[i].Enabled?"_lit.png":"_dormant.png"));glyph.Modulate=Colors.White;
        }
        for(int i=0;i<2;i++)
        {
            var sprite=_herbs[i].GetNode<Sprite2D>("Sprite2D");
            sprite.Texture=_mist.CanHarvest(i,Farm.Day)?_ripe:_empty;
            sprite.Modulate=_mist.Delivered&&i==0?new Color("c5f8ae"):Colors.White;
        }
        _status.Text=_mist.Delivered?L.T("Wood leyline restored · first patch yields two Mistleaf"):L.F("Echo stones: {0}/3 · {1}",_mist.SurveyCount,L.T(_mist.GroveAwakened?"Return to Greenhaven":_mist.Complete?"Awaken root, canopy, seed":"Survey the misty grove"));
    }
    public override void _Process(double delta)
    {
        if(Hud==null)return;Cycle.Tick(delta);if(_lastDay!=Farm.Day)Refresh();
        var near=Nearest(_targets);string prompt=near==_exit?"E  Return to Greenwood":near==_shelter?"E  Brew Mistleaf tea (2 leaves)":near==_frostGate&&_mist.Delivered?(_archive.Opened?"E  Enter Frostlands":"E  Repair Frostlands pass (2 Mistleaf + 3 stone)"):"";
        for(int i=0;i<3;i++)if(near==_stones[i])prompt=_mist.Complete&&!_mist.GroveAwakened?new[]{"E  Awaken Canopy","E  Awaken Root","E  Awaken Seed"}[i]:_mist.Surveyed(i)?"Echo stone recorded":"E  Record echo stone";
        for(int i=0;i<2;i++)if(near==_herbs[i])prompt=_mist.CanHarvest(i,Farm.Day)?"E  Gather Mistleaf":"Mistleaf regrows tomorrow";
        Hud.SetPrompt(L.T(prompt),near?.GlobalPosition);
    }
    public override bool TryInteract()
    {
        if(!Active)return false;var near=Nearest(_targets);
        if(near==_exit)return Scenes.ChangeScene(GreenwoodWorld.Path)==Error.Ok;
        if(!_mist.Opened)return false;
        if(near==_frostGate)
        {
            if(!_mist.Delivered)return false;
            if(_archive.Opened)return Scenes.ChangeScene(FrostlandsWorld.Path)==Error.Ok;
            bool opened=_archive.Open(_mist,Inventory.Bag);Hud.Notify(L.T(opened?"Frostlands pass opened":"Need 2 Mistleaf and 3 stone"));
            if(opened)Audio.Emit(WorldCue.Restore,near.GlobalPosition);return opened;
        }
        for(int i=0;i<3;i++)if(near==_stones[i])
        {
            if(_mist.Complete&&!_mist.GroveAwakened){bool aligned=_mist.TouchGrove(i);Hud.Notify(_mist.GroveAwakened?L.T("The grove awakens! Return to Greenhaven."):aligned?L.F("Grove resonance {0}/3",_mist.Grove.Step):L.T("Listen: root, canopy, seed."));return aligned;}
            bool ok=_mist.Survey(i);Hud.Notify(ok?L.F("Echo recorded: {0}/3",_mist.SurveyCount):L.T("Echo stone recorded"));
            if(ok)Audio.Emit(WorldCue.Restore,near.GlobalPosition);return ok;
        }
        for(int i=0;i<2;i++)if(near==_herbs[i])
        {
            bool ready=_mist.CanHarvest(i,Farm.Day),ok=_mist.Harvest(i,Farm.Day,Inventory.Bag);
            Hud.Notify(ok?L.F("+{0} Mistleaf",_mist.HarvestYield(i)):L.T(ready?"Backpack is full":"Mistleaf regrows tomorrow"));
            if(ok){Audio.Emit(WorldCue.Harvest,near.GlobalPosition);Hud.PlayTool(PixelFantasy.Player.ToolPose.Harvest,near.GlobalPosition);}return ok;
        }
        if(near==_shelter)
        {
            var result=_mist.Brew(Inventory.Bag);Hud.Notify(L.T(result==CraftResult.Success?"Brewed Mistleaf tea":result==CraftResult.BackpackFull?"Backpack is full":"Need 2 Mistleaf"));
            if(result==CraftResult.Success)Audio.Emit(WorldCue.Pickup,near.GlobalPosition);return result==CraftResult.Success;
        }
        return false;
    }
    public override void _ExitTree(){if(_mist!=null)_mist.Changed-=Refresh;if(_archive!=null)_archive.Changed-=Refresh;}
}
