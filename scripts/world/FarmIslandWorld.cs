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
    private readonly System.Collections.Generic.List<(CollisionShape2D Shape,System.Func<bool> Enabled)> _obstacles=new();
    private FishingHud _fishHud;private Node2D _shrine,_tideflower;private Node2D _duck,_greenhouse,_ordersSite,_mooncap,_crystal,_lighthouse;private IslandOrdersHud _ordersHud;private IslandOrdersModel _orders;private FishingModel _fishing;private Node2D _dock,_pond;private LivestockModel _livestock;private LivestockHud _livestockHud;private Node2D _coop,_barn;private OrchardModel _orchard;private NpcModel _npc;private Texture2D[] _treeArt;private Node2D[] _trees;private Node2D _hive;private FarmingModel _farm;private FarmingSession _farming;private FarmHelperModel _helper;private SessionInventory _session;
    private GameManager _game;private SceneManager _scenes;private PlayerController _player;private InventoryHud _hud;
    private DayNightCycle _cycle;private WorldAudio _audio;private Node2D _exit,_hut,_chest,_helperSite;
    public static bool IsLand(int x,int y)=>(x>=35&&x<=50&&y>=6&&y<=15)||(x>=5&&x<=34&&y>=3&&y<=18)&&!(x<8&&(y<6||y>15))&&!(x>31&&(y<6||y>15))&&!(x>=27&&x<=30&&y>=6&&y<=8);
    public override void _Ready()
    {
        var ground=GetNode<TileMapLayer>("Ground");var water=GetNode<TileMapLayer>("Water");
        for(int y=0;y<22;y++)for(int x=0;x<56;x++)
        {
            var c=new Vector2I(x,y);
            if(IsLand(x,y))ground.SetCell(c,0,new Vector2I((x*7+y*13)%4,y==12||x==13?1:0));
            else water.SetCell(c,0,new Vector2I((x+y)%2,2));
        }
        base._Ready();
        _game=GetNode<GameManager>("/root/GameManager");_scenes=GetNode<SceneManager>("/root/SceneManager");_session=GetNode<SessionInventory>("/root/SessionInventory");
        _farming=GetNode<FarmingSession>("/root/FarmingSession");_farm=_farming.Farm;_helper=GetNode<NpcSession>("/root/NpcSession").FarmHelper;
        _orchard=GetNode<NpcSession>("/root/NpcSession").Orchard;_npc=GetNode<NpcSession>("/root/NpcSession").State;
        _fishing=GetNode<NpcSession>("/root/NpcSession").Fishing;_dock=Entities.GetNode<Node2D>("FishingDock");_pond=Entities.GetNode<Node2D>("FishPond");
        _pond.GetNode<Sprite2D>("Structure").AddChild(new WaterGlints{Name="PondGlints",Length=20,ZIndex=1});
        _shrine=Entities.GetNode<Node2D>("TideShrine");_tideflower=Entities.GetNode<Node2D>("Tideflower");
        _duck=Entities.GetNode<Node2D>("DuckShelter");_greenhouse=Entities.GetNode<Node2D>("Greenhouse");_ordersSite=Entities.GetNode<Node2D>("IslandOrders");_mooncap=Entities.GetNode<Node2D>("MooncapPatch");_crystal=Entities.GetNode<Node2D>("IslandCrystal");_lighthouse=Entities.GetNode<Node2D>("Lighthouse");_orders=GetNode<NpcSession>("/root/NpcSession").IslandOrders;
        _livestock=GetNode<NpcSession>("/root/NpcSession").Livestock;_coop=Entities.GetNode<Node2D>("ChickenCoop");_barn=Entities.GetNode<Node2D>("CowBarn");
        _trees=new Node2D[OrchardModel.TreeCount];for(int i=0;i<_trees.Length;i++)_trees[i]=Entities.GetNode<Node2D>("OrchardTree"+i);_hive=Entities.GetNode<Node2D>("Beehive");
        _treeArt=new[]{GD.Load<Texture2D>("res://assets/sprites/environment/island/island_sign.png"),GD.Load<Texture2D>("res://assets/sprites/environment/island/sunpear_sapling.png"),GD.Load<Texture2D>("res://assets/sprites/environment/island/sunpear_blossom.png"),GD.Load<Texture2D>("res://assets/sprites/environment/island/sunpear_ripe.png")};
        _player=Entities.GetNode<PlayerController>("Player");_exit=Entities.GetNode<Node2D>("VillageExit");_hut=Entities.GetNode<Node2D>("IslandHut");_chest=Entities.GetNode<Node2D>("StorageChest");_helperSite=Entities.GetNode<Node2D>("IslandHelper");
        _hud=new InventoryHud{Name="InventoryHud"};AddChild(_hud);_hud.Configure(_session);
        foreach(Node child in _hud.GetNode<Control>("HUD").GetChildren())
            if(child is Label label&&label.Text.StartsWith("GREENHAVEN"))label.Text=L.T("Willow Isle").ToUpperInvariant()+"  /  "+GetNode<ProfileSession>("/root/ProfileSession").PlayerName;
            else if(child is Label controls&&controls.Text.StartsWith("WASD"))controls.Text=L.T("WASD Move   E Interact   I Bag   F Eat");
        _livestockHud=new LivestockHud{Name="LivestockHud"};AddChild(_livestockHud);_livestockHud.Configure(_livestock,_farm,_session.Bag,_npc,_fishing);_livestockHud.Closed+=()=>_player.InputLocked=false;
        _ordersHud=new IslandOrdersHud{Name="IslandOrdersHud"};AddChild(_ordersHud);_ordersHud.Configure(_orders,_farm,_session.Bag,_npc);_ordersHud.Closed+=()=>_player.InputLocked=false;
        _fishHud=new FishingHud{Name="FishingHud"};AddChild(_fishHud);_fishHud.Configure(_fishing,_farm,_session.Bag);_fishHud.Closed+=()=>_player.InputLocked=false;
        foreach(var pair in new[]{(_coop,0f),(_barn,2f),(_duck,4f)}){var idle=new AnimalIdle{Name="Idle"};pair.Item1.AddChild(idle);idle.Configure(pair.Item1.GetNode<Sprite2D>("Animal"),pair.Item2);}
        AddObstacle(_coop,()=>_livestock.Get(LivestockKind.Hen).Built,30);
        AddObstacle(_barn,()=>_livestock.Get(LivestockKind.Cow).Built,38);
        AddObstacle(_duck,()=>_livestock.Get(LivestockKind.Duck).Built,30);
        AddObstacle(_greenhouse,()=>_farm.GreenhouseBuilt,42);
        AddObstacle(_lighthouse,()=>true,30);
        AddObstacle(_shrine,()=>true,30);
        _farm.Changed+=Refresh;_orchard.Changed+=Refresh;_livestock.Changed+=Refresh;_fishing.Changed+=Refresh;Refresh();
        var save=new SaveHud{Name="SaveHud"};AddChild(save);save.Configure(_player,"farmisland");
        var tools=new AdventureHud{Name="AdventureHud"};AddChild(tools);tools.Configure(this,_player,true);
        _audio=new WorldAudio{Name="WorldAudio"};AddChild(_audio);_audio.Configure(_player,GetNode<NpcSession>("/root/NpcSession").State,true,Vector2.Zero,localFlow:false);
        _cycle=new DayNightCycle{Name="DayNightCycle"};AddChild(_cycle);_cycle.Configure(_player,_hud,true);
        var weather=new WeatherPresentation{Name="WeatherPresentation"};AddChild(weather);weather.Configure(this,_hud,true);
    }
    public static CollisionShape2D Footprint(Node2D node,float width,bool enabled=true)
    {
        var body=new StaticBody2D{Name="Footprint",Position=new Vector2(0,-17),CollisionLayer=1,CollisionMask=0};
        var shape=new CollisionShape2D{Name="Shape",Shape=new RectangleShape2D{Size=new Vector2(width,10)},Disabled=!enabled};
        body.AddChild(shape);node.AddChild(body);return shape;
    }
    private void AddObstacle(Node2D node,System.Func<bool> enabled,float width)=>_obstacles.Add((Footprint(node,width,enabled()),enabled));
    private int TreeIndex(Node2D n)=>System.Array.IndexOf(_trees,n);
    private void Refresh()
    {
        foreach(Node n in Entities.GetChildren())if(n is FarmPlot p){p.Visible=_farm.IsValid(p.PlotIndex);p.Render(_farm.GetPlot(p.PlotIndex));}
        for(int i=0;i<_trees.Length;i++){var sprite=_trees[i].GetNode<Sprite2D>("Sprite2D");sprite.Texture=_treeArt[(int)_orchard.Stage(i,_farm.Day)];sprite.Position=new Vector2(0,4-sprite.Texture.GetHeight()/2f);}
        _hive.GetNode<Sprite2D>("Hive").Visible=_orchard.HiveBuilt;_hive.GetNode<Sprite2D>("Sign").Visible=!_orchard.HiveBuilt;
        _hive.GetNode<Sprite2D>("Honey").Visible=_orchard.HoneyReady;
        _dock.GetNode<Sprite2D>("Sign").Visible=!_fishing.DockBuilt;_dock.GetNode<Sprite2D>("Structure").Visible=_fishing.DockBuilt;
        _pond.GetNode<Sprite2D>("Sign").Visible=!_fishing.PondBuilt;_pond.GetNode<Sprite2D>("Structure").Visible=_fishing.PondBuilt;_pond.GetNode<Sprite2D>("Fish").Visible=_fishing.Stocked;_pond.GetNode<Sprite2D>("Reward").Visible=_fishing.Ready(_farm.Day);
        RenderLivestock(_coop,LivestockKind.Hen);RenderLivestock(_barn,LivestockKind.Cow);RenderLivestock(_duck,LivestockKind.Duck);
        _greenhouse.GetNode<Sprite2D>("Sign").Visible=!_farm.GreenhouseBuilt;_greenhouse.GetNode<Sprite2D>("Structure").Visible=_farm.GreenhouseBuilt;_greenhouse.GetNode<Sprite2D>("Emitter").Visible=_farm.GreenhouseIrrigation;
        _lighthouse.GetNode<Sprite2D>("Ruined").Visible=!_farm.LighthouseRestored;_lighthouse.GetNode<Sprite2D>("Restored").Visible=_farm.LighthouseRestored;
        _shrine.GetNode<Sprite2D>("Ruined").Visible=!_farm.TideShrineRestored;_shrine.GetNode<Sprite2D>("Restored").Visible=_farm.TideShrineRestored;
        RenderGather(_tideflower,"farmisland/tideflower");
        if(!_farm.TideShrineRestored)_tideflower.GetNode<Sprite2D>("Sprite2D").Modulate=new Color(.55f,.55f,.55f);
        foreach(var obstacle in _obstacles)obstacle.Shape.SetDeferred("disabled",!obstacle.Enabled());
        RenderGather(_mooncap,"farmisland/mooncap");RenderGather(_crystal,"farmisland/crystal");
    }
    private void RenderGather(Node2D site,string id)=>site.GetNode<Sprite2D>("Sprite2D").Modulate=_session.Gathering.Remaining(id,_farm.Day)>0?new Color(.55f,.55f,.55f):Colors.White;
    private void RenderLivestock(Node2D site,LivestockKind kind)
    {
        var a=_livestock.Get(kind);site.GetNode<Sprite2D>("Sign").Visible=!a.Built;site.GetNode<Sprite2D>("Shelter").Visible=site.GetNode<Sprite2D>("Trough").Visible=a.Built;site.GetNode<Sprite2D>("Animal").Visible=a.Adopted;site.GetNode<Sprite2D>("Product").Visible=_livestock.Ready(kind,_farm.Day);
    }
    public override void _ExitTree(){if(_fishing!=null)_fishing.Changed-=Refresh;if(_livestock!=null)_livestock.Changed-=Refresh;if(_farm!=null)_farm.Changed-=Refresh;if(_orchard!=null)_orchard.Changed-=Refresh;}
    private bool Active=>_player!=null&&!_player.InputLocked&&!_hud.IsOpen&&_game.IsPlaying&&!_scenes.IsTransitioning&&!GetTree().Paused;
    public Node2D Nearest()
    {
        Node2D nearest=null;float best=24*24;
        foreach(Node n in Entities.GetChildren())
            if(n is Node2D p&&(p==_exit||p==_hut||p==_chest||p==_helperSite||p==_hive||p==_coop||p==_barn||p==_dock||p==_pond||p==_duck||p==_greenhouse||p==_ordersSite||p==_mooncap||p==_crystal||p==_lighthouse||p==_shrine||p==_tideflower||TreeIndex(p)>=0||p is FarmPlot plot&&_farm.IsValid(plot.PlotIndex)))
            {float d=p.GlobalPosition.DistanceSquaredTo(_player.GlobalPosition);if(d<best){best=d;nearest=p;}}
        return nearest;
    }
    private ItemDefinition Seed=>CropCatalog.BySeed(_hud.SelectedItem?.Id)!=null?_hud.SelectedItem:_farming.Seed;
    public override void _Process(double delta)
    {
        if(_hud==null)return;_cycle.Tick(delta);var n=Nearest();
        string prompt=n==_exit?"E  Return to Greenhaven":n==_hut?"E  Rest until tomorrow":n==_chest?"E  Open storage chest":n==_helperSite?(_helper.Capture().ScheduledDay>0?"Watering scheduled for tomorrow":"E  Assign island helper (1 Goldenwheat)"):"";
        if(n is FarmPlot p){var state=_farm.GetPlot(p.PlotIndex);prompt=state.Stage==CropStage.Empty?L.F("E  Plant {0}",L.T(CropCatalog.BySeed(Seed.Id).Value.Name)):state.Stage==CropStage.Mature?L.F("E  Harvest {0}",L.T(CropCatalog.Get(state.Kind).Name)):state.Watered?"Already watered today":L.F("E  Water {0}",L.T(CropCatalog.Get(state.Kind).Name));}
        if(n!=null&&TreeIndex(n)>=0)
        {
            int i=TreeIndex(n);var stage=_orchard.Stage(i,_farm.Day);
            prompt=stage==OrchardStage.Empty?"E  Plant Sunpear (8c + 1 wood)":stage==OrchardStage.Ripe?"E  Harvest 2 Sunpear":stage==OrchardStage.Sapling?"Sunpear sapling - growing":"Sunpear blossoms - bees can visit";
        }
        if(n==_hive)prompt=!_orchard.HiveBuilt?"E  Build hive (3 planks + 1 fitting)":_orchard.HoneyReady?"E  Collect Sunhoney":L.F("Hive nectar: {0}/2 - needs blossoms and dry weather",_orchard.HoneyCharge);
        if(n==_coop)prompt="E  Chicken coop";else if(n==_barn)prompt="E  Cow barn";else if(n==_duck)prompt="E  Duck shelter";
        if(n==_dock)prompt=!_fishing.DockBuilt?"E  Build dock (2 planks + 1 fitting)":_fishing.LastCastDay==_farm.Day?"Already fished today":"E  Fish | R  Timing fishing (1 Goldenwheat)";
        if(n==_pond)prompt=!_fishing.PondBuilt?"E  Build fishpond (4 planks + 3 fittings)":!_fishing.Stocked?"E  Stock pond (1 Silverfin)":_fishing.FeedDay==0?"E  Feed fish (1 Goldenwheat)":_fishing.Ready(_farm.Day)?"E  Harvest 2 Silverfin":L.F("Fish ready in {0} day(s)",3-(_farm.Day-_fishing.FeedDay));
        if(n==_greenhouse)prompt=!_farm.GreenhouseBuilt?"E  Build greenhouse (6 planks + 3 ingots)":"E  Enter greenhouse";
        if(n==_ordersSite)prompt="E  Weekly deliveries";
        if(n==_lighthouse)prompt=!_farm.LighthouseSurveyed?"E  Survey old lighthouse":!_farm.LighthouseRestored?"E  Restore lighthouse (4 fittings + 3 crystals)":"Lighthouse restored";
        if(n==_mooncap||n==_crystal){string id=n==_mooncap?"farmisland/mooncap":"farmisland/crystal";int days=_session.Gathering.Remaining(id,_farm.Day);prompt=days>0?L.F("Recovering: {0} day(s)",days):n==_mooncap?"E  Gather Mooncaps":"E  Gather island crystals";}
        if(n==_shrine)prompt=_farm.TideShrineRestored?"Tide shrine restored":!_farm.LighthouseRestored?"Restore lighthouse first":"E  Restore tide shrine (2 crystals + 2 Sunhoney)";
        if(n==_tideflower)prompt=!_farm.TideShrineRestored?"Restore tide shrine first":_session.Gathering.Remaining("farmisland/tideflower",_farm.Day)>0?"Not ready yet":"E  Gather Tideflower";
        _hud.SetPrompt(prompt,n?.GlobalPosition);
    }
    public bool TryTimingFish(){if(!Active||Nearest()!=_dock||!_fishHud.Open())return false;_player.InputLocked=true;return true;}
    public bool TryInteract()
    {
        if(!Active)return false;var n=Nearest();
        if(n==_exit)return _scenes.ChangeScene(GreenwoodWorld.VillagePath)==Error.Ok;
        if(!_farm.IslandUnlocked)return false;
        if(n==_shrine){var r=_farm.RestoreTideShrine(_session.Bag);_hud.Notify(r==CareResult.Success?"Order completed":r==CareResult.MissingMaterials?"Need materials":"Unavailable");return r==CareResult.Success;}
        if(n==_tideflower){if(!_farm.TideShrineRestored)return false;var r=_session.Gathering.Gather("farmisland/tideflower",_farm.Day,out int count,_farm);RenderGather(n,"farmisland/tideflower");_hud.Notify(r==GatherResult.Success?L.F("Gathered x{0}",count):r==GatherResult.BackpackFull?"Backpack is full":"Not ready yet");return r==GatherResult.Success;}
        if(n==_ordersSite){_player.InputLocked=true;_ordersHud.Open();return true;}
        if(n==_greenhouse&&_farm.GreenhouseBuilt)return _scenes.ChangeScene(GreenhouseWorld.Path)==Error.Ok;
        if(n==_greenhouse||n==_lighthouse)
        {
            var r=n==_greenhouse?(!_farm.GreenhouseBuilt?_farm.BuildGreenhouse(_session.Bag):_farm.BuildGreenhouseIrrigation(_session.Bag)):!_farm.LighthouseSurveyed?_farm.SurveyLighthouse():_farm.RestoreLighthouse(_session.Bag);
            _hud.Notify(r==CareResult.Success?"Order completed":r==CareResult.MissingMaterials?"Need materials":"Unavailable");return r==CareResult.Success;
        }
        if(n==_mooncap||n==_crystal)
        {
            string id=n==_mooncap?"farmisland/mooncap":"farmisland/crystal";var r=_session.Gathering.Gather(id,_farm.Day,out int count,_farm);RenderGather(n,id);
            if(r==GatherResult.Success)_hud.PlayTool(n==_mooncap?PixelFantasy.Player.ToolPose.Harvest:PixelFantasy.Player.ToolPose.Mine,n.GlobalPosition);
            _hud.Notify(r==GatherResult.Success?L.F("Gathered x{0}",count):r==GatherResult.BackpackFull?"Backpack is full":"Not ready yet");return r==GatherResult.Success;
        }
        if(n==_dock||n==_pond)
        {
            bool dock=n==_dock;bool wasBuilt=_fishing.DockBuilt;var r=dock?(!_fishing.DockBuilt?_fishing.Build(_farm,_session.Bag,false):_fishing.Cast(_farm,_session.Bag)):!_fishing.PondBuilt?_fishing.Build(_farm,_session.Bag,true):!_fishing.Stocked?_fishing.Stock(_farm,_session.Bag):_fishing.FeedDay==0?_fishing.Feed(_farm,_session.Bag):_fishing.Harvest(_farm,_session.Bag);
            if(dock&&wasBuilt&&r==CareResult.Success)
            {
                _player.GetNode<PlayerAnimation>("AnimatedSprite2D").PlayAction(_player.FacingDirection,CharacterAction.Fish,.45f);
                _audio.Emit(WorldCue.Water,n.GlobalPosition,"fishing");
            }
            _hud.Notify(r==CareResult.Success?"Order completed":r==CareResult.BackpackFull?"Backpack is full":r==CareResult.AlreadyDone?"Done today":r==CareResult.NotReady?"Not ready yet":r==CareResult.MissingMaterials?"Need materials":"Unavailable");return r==CareResult.Success;
        }
        if(n==_coop||n==_barn||n==_duck){_player.InputLocked=true;_livestockHud.Open(n==_coop?LivestockKind.Hen:n==_barn?LivestockKind.Cow:LivestockKind.Duck);return true;}
        if(n==_hut){if(_farm.Day==int.MaxValue)return false;_farm.AdvanceDay();GetNode<CombatSession>("/root/CombatSession").State.Rest();GetNode<SaveSession>("/root/SaveSession").TrySaveRecovery("farmisland",out _);_hud.Notify("A new day begins.");return true;}
        if(n==_chest){_hud.Open(true);_player.InputLocked=true;return true;}
        if(n==_helperSite)
        {
            var r=_helper.Schedule(_farm.Day,_session.Bag,true,_farm);
            _hud.Notify(r==CareResult.Success?"Island watering scheduled":r==CareResult.AlreadyDone?"Already scheduled":r==CareResult.MissingMaterials?"Need materials":"Unavailable");return r==CareResult.Success;
        }
        if(n!=null&&TreeIndex(n)>=0)
        {
            int i=TreeIndex(n);var stage=_orchard.Stage(i,_farm.Day);
            if(stage==OrchardStage.Empty)
            {
                var r=_orchard.Plant(i,_farm,_session.Bag,_npc);_hud.Notify(r==TradeResult.Success?"Sunpear planted":r==TradeResult.InsufficientCoins?"Not enough coins.":r==TradeResult.MissingItem?"Need materials":"Unavailable");
                if(r==TradeResult.Success)_audio.Emit(WorldCue.Plant,n.GlobalPosition);return r==TradeResult.Success;
            }
            var result=_orchard.Harvest(i,_farm,_session.Bag);_hud.Notify(result==CareResult.Success?"Harvested 2 Sunpear":result==CareResult.BackpackFull?"Backpack is full":"Not ready yet");
            if(result==CareResult.Success)_audio.Emit(WorldCue.Harvest,n.GlobalPosition);return result==CareResult.Success;
        }
        if(n==_hive)
        {
            bool built=_orchard.HiveBuilt;var result=built?_orchard.CollectHoney(_farm,_session.Bag):_orchard.BuildHive(_farm,_session.Bag);
            _hud.Notify(result==CareResult.Success?(built?"Collected Sunhoney":"Beehive built"):result==CareResult.MissingMaterials?"Need materials":result==CareResult.BackpackFull?"Backpack is full":result==CareResult.NotReady?"Not ready yet":"Plant a Sunpear first");
            return result==CareResult.Success;
        }
        if(n is not FarmPlot plot)return false;
        var state=_farm.GetPlot(plot.PlotIndex);bool ok;string message;
        if(state.Stage==CropStage.Empty){ok=_farm.TryPlant(plot.PlotIndex,_session.Bag,Seed);message=ok?"Seed planted":"Need seeds or suitable season";}
        else if(state.Stage==CropStage.Mature){var spec=CropCatalog.Get(state.Kind);ok=_farm.TryHarvest(plot.PlotIndex,_session.Bag,GD.Load<ItemDefinition>($"res://resources/items/{spec.Id}.tres"),GD.Load<ItemDefinition>($"res://resources/items/{spec.SeedId}.tres"));message=ok?L.F("+1 {0}  +{1} seed",L.T(spec.Name),_farm.HarvestSeedCount):"Backpack is full";}
        else{ok=_session.Bag.Count(CraftingModel.WandId)>0?_farm.TryWaterWithWand(plot.PlotIndex,_session.Bag)>0:_farm.TryWater(plot.PlotIndex);message=ok?"Plot watered":"Already watered today";}
        if(ok&&state.Stage is CropStage.Sprout or CropStage.Young)AddChild(new WaterSplash{Position=plot.GlobalPosition});
        if(ok)_hud.PlayTool(state.Stage==CropStage.Empty?PixelFantasy.Player.ToolPose.Plant:state.Stage==CropStage.Mature?PixelFantasy.Player.ToolPose.Harvest:PixelFantasy.Player.ToolPose.Water,plot.GlobalPosition);
        if(ok)_audio.Emit(state.Stage==CropStage.Empty?WorldCue.Plant:state.Stage==CropStage.Mature?WorldCue.Harvest:WorldCue.Water,plot.GlobalPosition);
        _hud.Notify(message);return ok;
    }
    public override void _UnhandledInput(InputEvent input)
    {
        if(!_game.IsPlaying||GetTree().Paused||_scenes.IsTransitioning)return;
        if(_fishHud.IsOpen){if(input.IsActionPressed("ui_cancel"))_fishHud.Close();GetViewport().SetInputAsHandled();return;}
        if(input is InputEventKey cast&&cast.Pressed&&!cast.Echo&&cast.PhysicalKeycode==Key.R&&Active&&Nearest()==_dock){TryTimingFish();GetViewport().SetInputAsHandled();return;}
        if(_ordersHud.IsOpen){if(input.IsActionPressed("ui_cancel"))_ordersHud.Close();GetViewport().SetInputAsHandled();return;}
        if(_livestockHud.IsOpen){if(input.IsActionPressed("ui_cancel"))_livestockHud.Close();GetViewport().SetInputAsHandled();return;}
        if(input.IsActionPressed(InputActions.Inventory)||(_hud.IsOpen&&input.IsActionPressed("ui_cancel")))
        {if(_hud.IsOpen){_hud.Close();_player.InputLocked=false;}else if(!_player.InputLocked){_hud.Open(false);_player.InputLocked=true;}}
        else if(input.IsActionPressed(InputActions.Interact))TryInteract();
        else if(input.IsActionPressed(InputActions.Eat)&&Active)_hud.TryEatSelected(GetNode<CombatSession>("/root/CombatSession").State);
        else if(input is InputEventKey key&&key.Pressed&&!key.Echo&&(long)key.PhysicalKeycode>=49&&(long)key.PhysicalKeycode<=56)_hud.Select((int)key.PhysicalKeycode-49);
        else return;GetViewport().SetInputAsHandled();
    }
}
