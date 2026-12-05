using Godot;
using PixelFantasy.Core;
using PixelFantasy.Player;
using PixelFantasy.Systems;
using PixelFantasy.UI;
using L=PixelFantasy.Systems.LocaleText;

namespace PixelFantasy.World;
public partial class FarmIslandWorld : World
{
    public const string Path="res://scenes/world/farm_island.tscn";
    private FarmingModel _farm;private FarmingSession _farming;private FarmHelperModel _helper;private SessionInventory _session;
    private GameManager _game;private SceneManager _scenes;private PlayerController _player;private InventoryHud _hud;
    private DayNightCycle _cycle;private WorldAudio _audio;private Node2D _exit,_hut,_chest,_helperSite;
    public static bool IsLand(int x,int y)=>(x>=5&&x<=34&&y>=3&&y<=18)&&!(x<8&&(y<6||y>15))&&!(x>31&&(y<6||y>15))&&!(x>=27&&x<=30&&y>=6&&y<=8);
    public override void _Ready()
    {
        var ground=GetNode<TileMapLayer>("Ground");var water=GetNode<TileMapLayer>("Water");
        for(int y=0;y<22;y++)for(int x=0;x<40;x++)
        {
            var c=new Vector2I(x,y);
            if(IsLand(x,y))ground.SetCell(c,0,new Vector2I((x*7+y*13)%4,y==12||x==13?1:0));
            else water.SetCell(c,0,new Vector2I((x+y)%2,2));
        }
        base._Ready();
        _game=GetNode<GameManager>("/root/GameManager");_scenes=GetNode<SceneManager>("/root/SceneManager");_session=GetNode<SessionInventory>("/root/SessionInventory");
        _farming=GetNode<FarmingSession>("/root/FarmingSession");_farm=_farming.Farm;_helper=GetNode<NpcSession>("/root/NpcSession").FarmHelper;
        _player=Entities.GetNode<PlayerController>("Player");_exit=Entities.GetNode<Node2D>("VillageExit");_hut=Entities.GetNode<Node2D>("IslandHut");_chest=Entities.GetNode<Node2D>("StorageChest");_helperSite=Entities.GetNode<Node2D>("IslandHelper");
        _hud=new InventoryHud{Name="InventoryHud"};AddChild(_hud);_hud.Configure(_session);
        foreach(Node child in _hud.GetNode<Control>("HUD").GetChildren())
            if(child is Label label&&label.Text.StartsWith("GREENHAVEN"))label.Text=L.T("Willow Isle").ToUpperInvariant()+"  /  "+GetNode<ProfileSession>("/root/ProfileSession").PlayerName;
            else if(child is Label controls&&controls.Text.StartsWith("WASD"))controls.Text=L.T("WASD Move   E Interact   I Bag   F Eat");
        _farm.Changed+=Refresh;Refresh();
        var save=new SaveHud{Name="SaveHud"};AddChild(save);save.Configure(_player,"farmisland");
        var tools=new AdventureHud{Name="AdventureHud"};AddChild(tools);tools.Configure(this,_player,true);
        _audio=new WorldAudio{Name="WorldAudio"};AddChild(_audio);_audio.Configure(_player,GetNode<NpcSession>("/root/NpcSession").State,true,Vector2.Zero);
        _cycle=new DayNightCycle{Name="DayNightCycle"};AddChild(_cycle);_cycle.Configure(_player,_hud,true);
        var weather=new WeatherPresentation{Name="WeatherPresentation"};AddChild(weather);weather.Configure(this,_hud,true);
    }
    private void Refresh(){foreach(Node n in Entities.GetChildren())if(n is FarmPlot p){p.Visible=_farm.IsValid(p.PlotIndex);p.Render(_farm.GetPlot(p.PlotIndex));}}
    public override void _ExitTree(){if(_farm!=null)_farm.Changed-=Refresh;}
    private bool Active=>_player!=null&&!_player.InputLocked&&!_hud.IsOpen&&_game.IsPlaying&&!_scenes.IsTransitioning&&!GetTree().Paused;
    public Node2D Nearest()
    {
        Node2D nearest=null;float best=24*24;
        foreach(Node n in Entities.GetChildren())
            if(n is Node2D p&&(p==_exit||p==_hut||p==_chest||p==_helperSite||p is FarmPlot plot&&_farm.IsValid(plot.PlotIndex)))
            {float d=p.GlobalPosition.DistanceSquaredTo(_player.GlobalPosition);if(d<best){best=d;nearest=p;}}
        return nearest;
    }
    private ItemDefinition Seed=>CropCatalog.BySeed(_hud.SelectedItem?.Id)!=null?_hud.SelectedItem:_farming.Seed;
    public override void _Process(double delta)
    {
        if(_hud==null)return;_cycle.Tick(delta);var n=Nearest();
        string prompt=n==_exit?"E  Return to Greenhaven":n==_hut?"E  Rest until tomorrow":n==_chest?"E  Open storage chest":n==_helperSite?(_helper.Capture().ScheduledDay>0?"Watering scheduled for tomorrow":"E  Assign island helper (1 Goldenwheat)"):"";
        if(n is FarmPlot p){var state=_farm.GetPlot(p.PlotIndex);prompt=state.Stage==CropStage.Empty?L.F("E  Plant {0}",L.T(CropCatalog.BySeed(Seed.Id).Value.Name)):state.Stage==CropStage.Mature?L.F("E  Harvest {0}",L.T(CropCatalog.Get(state.Kind).Name)):state.Watered?"Already watered today":L.F("E  Water {0}",L.T(CropCatalog.Get(state.Kind).Name));}
        _hud.SetPrompt(prompt);
    }
    public bool TryInteract()
    {
        if(!Active)return false;var n=Nearest();
        if(n==_exit)return _scenes.ChangeScene(GreenwoodWorld.VillagePath)==Error.Ok;
        if(!_farm.IslandUnlocked)return false;
        if(n==_hut){if(_farm.Day==int.MaxValue)return false;_farm.AdvanceDay();_hud.Notify("A new day begins.");return true;}
        if(n==_chest){_hud.Open(true);_player.InputLocked=true;return true;}
        if(n==_helperSite)
        {
            var r=_helper.Schedule(_farm.Day,_session.Bag,true,_farm);
            _hud.Notify(r==CareResult.Success?"Island watering scheduled":r==CareResult.AlreadyDone?"Already scheduled":r==CareResult.MissingMaterials?"Need materials":"Unavailable");return r==CareResult.Success;
        }
        if(n is not FarmPlot plot)return false;
        var state=_farm.GetPlot(plot.PlotIndex);bool ok;string message;
        if(state.Stage==CropStage.Empty){ok=_farm.TryPlant(plot.PlotIndex,_session.Bag,Seed);message=ok?"Seed planted":"Need seeds or suitable season";}
        else if(state.Stage==CropStage.Mature){var spec=CropCatalog.Get(state.Kind);ok=_farm.TryHarvest(plot.PlotIndex,_session.Bag,GD.Load<ItemDefinition>($"res://resources/items/{spec.Id}.tres"),GD.Load<ItemDefinition>($"res://resources/items/{spec.SeedId}.tres"));message=ok?L.F("+1 {0}  +1 seed",L.T(spec.Name)):"Backpack is full";}
        else{ok=_session.Bag.Count(CraftingModel.WandId)>0?_farm.TryWaterWithWand(plot.PlotIndex,_session.Bag)>0:_farm.TryWater(plot.PlotIndex);message=ok?"Plot watered":"Already watered today";}
        if(ok)_audio.Emit(state.Stage==CropStage.Empty?WorldCue.Plant:state.Stage==CropStage.Mature?WorldCue.Harvest:WorldCue.Water,plot.GlobalPosition);
        _hud.Notify(message);return ok;
    }
    public override void _UnhandledInput(InputEvent input)
    {
        if(!_game.IsPlaying||GetTree().Paused||_scenes.IsTransitioning)return;
        if(input.IsActionPressed(InputActions.Inventory)||(_hud.IsOpen&&input is InputEventKey esc&&esc.Pressed&&!esc.Echo&&esc.Keycode==Key.Escape))
        {if(_hud.IsOpen){_hud.Close();_player.InputLocked=false;}else if(!_player.InputLocked){_hud.Open(false);_player.InputLocked=true;}}
        else if(input.IsActionPressed(InputActions.Interact))TryInteract();
        else if(input.IsActionPressed(InputActions.Eat)&&Active)_hud.TryEatSelected(GetNode<CombatSession>("/root/CombatSession").State);
        else if(input is InputEventKey key&&key.Pressed&&!key.Echo&&(long)key.PhysicalKeycode>=49&&(long)key.PhysicalKeycode<=56)_hud.Select((int)key.PhysicalKeycode-49);
        else return;GetViewport().SetInputAsHandled();
    }
}
