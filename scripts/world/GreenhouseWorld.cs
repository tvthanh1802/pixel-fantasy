using Godot;
using PixelFantasy.Core;
using PixelFantasy.Player;
using PixelFantasy.Systems;
using PixelFantasy.UI;
using L=PixelFantasy.Systems.LocaleText;
namespace PixelFantasy.World;

// Shared farm state, separate indoor scene. No weather presentation or outdoor watering.
public partial class GreenhouseWorld : World
{
    public const string Path="res://scenes/world/greenhouse_interior.tscn";
    private FarmingModel _farm;private FarmingSession _farming;private SessionInventory _inventory;
    private GameManager _game;private SceneManager _scenes;private PlayerController _player;
    private InventoryHud _hud;private DayNightCycle _cycle;private WorldAudio _audio;
    private Node2D _exit,_emitter,_chest;
    public override void _Ready()
    {
        var ground=GetNode<TileMapLayer>("Ground");var walls=GetNode<TileMapLayer>("Water");
        for(int y=0;y<22;y++)for(int x=0;x<40;x++)
        {
            var c=new Vector2I(x,y);
            if(x>=8&&x<=31&&y>=5&&y<=17)ground.SetCell(c,0,new Vector2I((x+y)%4,1));
            else walls.SetCell(c,0,new Vector2I(0,2));
        }
        base._Ready();
        _farming=GetNode<FarmingSession>("/root/FarmingSession");_farm=_farming.Farm;_inventory=GetNode<SessionInventory>("/root/SessionInventory");
        _game=GetNode<GameManager>("/root/GameManager");_scenes=GetNode<SceneManager>("/root/SceneManager");_player=Entities.GetNode<PlayerController>("Player");
        _exit=Entities.GetNode<Node2D>("IslandExit");_emitter=Entities.GetNode<Node2D>("Emitter");_chest=Entities.GetNode<Node2D>("StorageChest");
        _hud=new InventoryHud{Name="InventoryHud"};AddChild(_hud);_hud.Configure(_inventory);
        foreach(Node c in _hud.GetNode<Control>("HUD").GetChildren())if(c is Label l&&l.Text.StartsWith("GREENHAVEN"))l.Text=L.T("Greenhouse").ToUpperInvariant();
        var save=new SaveHud{Name="SaveHud"};AddChild(save);save.Configure(_player,"greenhouse");
        var tools=new AdventureHud{Name="AdventureHud"};AddChild(tools);tools.Configure(this,_player,true);
        _cycle=new DayNightCycle{Name="DayNightCycle"};AddChild(_cycle);_cycle.Configure(_player,_hud,true,indoor:true);
        _audio=new WorldAudio{Name="WorldAudio"};AddChild(_audio);_audio.Configure(_player,GetNode<NpcSession>("/root/NpcSession").State,true,Vector2.Zero,ambientVariant:"cottage",localFlow:false);
        FarmIslandWorld.Footprint(Entities.GetNode<Node2D>("ShelfLeft"),30);
        FarmIslandWorld.Footprint(Entities.GetNode<Node2D>("ShelfRight"),30);
        FarmIslandWorld.Footprint(Entities.GetNode<Node2D>("Bench"),54);
        _farm.Changed+=Refresh;Refresh();
    }
    private void Refresh()
    {
        foreach(Node n in Entities.GetChildren())if(n is FarmPlot plot){plot.Visible=_farm.IsValid(plot.PlotIndex);plot.Render(_farm.GetPlot(plot.PlotIndex));}
        _emitter.GetNode<Sprite2D>("Sprite2D").Visible=_farm.GreenhouseIrrigation;
        _emitter.GetNode<Sprite2D>("Sign").Visible=!_farm.GreenhouseIrrigation;
    }
    public override void _ExitTree(){if(_farm!=null)_farm.Changed-=Refresh;}
    private bool Active=>_game.IsPlaying&&!_scenes.IsTransitioning&&!GetTree().Paused&&!_player.InputLocked;
    private Node2D Nearest()
    {
        Node2D best=null;float d=24*24;
        foreach(Node n in Entities.GetChildren())if(n is Node2D p&&(p==_exit||p==_emitter||p==_chest||p is FarmPlot plot&&_farm.IsValid(plot.PlotIndex)))
        {float dist=p.GlobalPosition.DistanceSquaredTo(_player.GlobalPosition);if(dist<d){d=dist;best=p;}}
        return best;
    }
    private ItemDefinition Seed=>CropCatalog.BySeed(_hud.SelectedItem?.Id)!=null?_hud.SelectedItem:_farming.Seed;
    public override void _Process(double delta)
    {
        if(_hud==null)return;_cycle.Tick(delta);var n=Nearest();
        string prompt=n==_exit?"E  Return to Willow Isle":n==_chest?"E  Open storage chest":n==_emitter?(_farm.GreenhouseIrrigation?"Greenhouse: automatic dawn watering":_farm.LighthouseRestored?"E  Install emitter (2 ingots + 2 crystals)":"Restore lighthouse for emitter"):"";
        if(n is FarmPlot p){var s=_farm.GetPlot(p.PlotIndex);prompt=s.Stage==CropStage.Empty?L.F("E  Plant {0}",L.T(CropCatalog.BySeed(Seed.Id).Value.Name)):s.Stage==CropStage.Mature?L.F("E  Harvest {0}",L.T(CropCatalog.Get(s.Kind).Name)):s.Watered?"Already watered today":L.F("E  Water {0}",L.T(CropCatalog.Get(s.Kind).Name));}
        _hud.SetPrompt(prompt,n?.GlobalPosition);
    }
    public bool TryInteract()
    {
        if(!Active)return false;var n=Nearest();if(n==_exit)return _scenes.ChangeScene(FarmIslandWorld.Path)==Error.Ok;
        if(!_farm.GreenhouseBuilt)return false;
        if(n==_chest){_hud.Open(true);_player.InputLocked=true;return true;}
        if(n==_emitter){var r=_farm.BuildGreenhouseIrrigation(_inventory.Bag);_hud.Notify(r==CareResult.Success?"Order completed":r==CareResult.MissingMaterials?"Need materials":"Unavailable");return r==CareResult.Success;}
        if(n is not FarmPlot plot)return false;
        var state=_farm.GetPlot(plot.PlotIndex);bool ok;string message;
        if(state.Stage==CropStage.Empty){ok=_farm.TryPlant(plot.PlotIndex,_inventory.Bag,Seed);message=ok?"Seed planted":"Need seeds or suitable season";}
        else if(state.Stage==CropStage.Mature){var spec=CropCatalog.Get(state.Kind);ok=_farm.TryHarvest(plot.PlotIndex,_inventory.Bag,GD.Load<ItemDefinition>($"res://resources/items/{spec.Id}.tres"),GD.Load<ItemDefinition>($"res://resources/items/{spec.SeedId}.tres"));message=ok?L.F("+1 {0}  +{1} seed",L.T(spec.Name),_farm.HarvestSeedCount):"Backpack is full";}
        else{ok=_inventory.Bag.Count(CraftingModel.WandId)>0?_farm.TryWaterWithWand(plot.PlotIndex,_inventory.Bag)>0:_farm.TryWater(plot.PlotIndex);message=ok?"Plot watered":"Already watered today";}
        if(ok)_hud.PlayTool(state.Stage==CropStage.Empty?PixelFantasy.Player.ToolPose.Plant:state.Stage==CropStage.Mature?PixelFantasy.Player.ToolPose.Harvest:PixelFantasy.Player.ToolPose.Water,plot.GlobalPosition);
        if(ok)_audio.Emit(state.Stage==CropStage.Empty?WorldCue.Plant:state.Stage==CropStage.Mature?WorldCue.Harvest:WorldCue.Water,plot.GlobalPosition);
        if(ok&&state.Stage is CropStage.Sprout or CropStage.Young)AddChild(new WaterSplash{Position=plot.GlobalPosition});
        _hud.Notify(message);return ok;
    }
    public override void _UnhandledInput(InputEvent input)
    {
        if(!_game.IsPlaying||GetTree().Paused||_scenes.IsTransitioning)return;
        if(input.IsActionPressed(InputActions.Inventory)||(_hud.IsOpen&&input.IsActionPressed("ui_cancel")))
        {if(_hud.IsOpen){_hud.Close();_player.InputLocked=false;}else if(!_player.InputLocked){_hud.Open(false);_player.InputLocked=true;}}
        else if(input.IsActionPressed(InputActions.Interact))TryInteract();
        else if(input.IsActionPressed(InputActions.Eat)&&Active)_hud.TryEatSelected(GetNode<CombatSession>("/root/CombatSession").State);
        else if(input is InputEventKey key&&key.Pressed&&!key.Echo&&(long)key.PhysicalKeycode>=49&&(long)key.PhysicalKeycode<=56)_hud.Select((int)key.PhysicalKeycode-49);
        else return;GetViewport().SetInputAsHandled();
    }
}
