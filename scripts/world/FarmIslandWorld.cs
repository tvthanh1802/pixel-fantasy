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
    private OrchardModel _orchard;private NpcModel _npc;private Texture2D[] _treeArt;private Node2D[] _trees;private Node2D _hive;private FarmingModel _farm;private FarmingSession _farming;private FarmHelperModel _helper;private SessionInventory _session;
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
        _orchard=GetNode<NpcSession>("/root/NpcSession").Orchard;_npc=GetNode<NpcSession>("/root/NpcSession").State;
        _trees=new Node2D[OrchardModel.TreeCount];for(int i=0;i<_trees.Length;i++)_trees[i]=Entities.GetNode<Node2D>("OrchardTree"+i);_hive=Entities.GetNode<Node2D>("Beehive");
        _treeArt=new[]{GD.Load<Texture2D>("res://assets/sprites/environment/island/island_sign.png"),GD.Load<Texture2D>("res://assets/sprites/environment/island/sunpear_sapling.png"),GD.Load<Texture2D>("res://assets/sprites/environment/island/sunpear_blossom.png"),GD.Load<Texture2D>("res://assets/sprites/environment/island/sunpear_ripe.png")};
        _player=Entities.GetNode<PlayerController>("Player");_exit=Entities.GetNode<Node2D>("VillageExit");_hut=Entities.GetNode<Node2D>("IslandHut");_chest=Entities.GetNode<Node2D>("StorageChest");_helperSite=Entities.GetNode<Node2D>("IslandHelper");
        _hud=new InventoryHud{Name="InventoryHud"};AddChild(_hud);_hud.Configure(_session);
        foreach(Node child in _hud.GetNode<Control>("HUD").GetChildren())
            if(child is Label label&&label.Text.StartsWith("GREENHAVEN"))label.Text=L.T("Willow Isle").ToUpperInvariant()+"  /  "+GetNode<ProfileSession>("/root/ProfileSession").PlayerName;
            else if(child is Label controls&&controls.Text.StartsWith("WASD"))controls.Text=L.T("WASD Move   E Interact   I Bag   F Eat");
        _farm.Changed+=Refresh;_orchard.Changed+=Refresh;Refresh();
        var save=new SaveHud{Name="SaveHud"};AddChild(save);save.Configure(_player,"farmisland");
        var tools=new AdventureHud{Name="AdventureHud"};AddChild(tools);tools.Configure(this,_player,true);
        _audio=new WorldAudio{Name="WorldAudio"};AddChild(_audio);_audio.Configure(_player,GetNode<NpcSession>("/root/NpcSession").State,true,Vector2.Zero);
        _cycle=new DayNightCycle{Name="DayNightCycle"};AddChild(_cycle);_cycle.Configure(_player,_hud,true);
        var weather=new WeatherPresentation{Name="WeatherPresentation"};AddChild(weather);weather.Configure(this,_hud,true);
    }
    private int TreeIndex(Node2D n)=>System.Array.IndexOf(_trees,n);
    private void Refresh()
    {
        foreach(Node n in Entities.GetChildren())if(n is FarmPlot p){p.Visible=_farm.IsValid(p.PlotIndex);p.Render(_farm.GetPlot(p.PlotIndex));}
        for(int i=0;i<_trees.Length;i++){var sprite=_trees[i].GetNode<Sprite2D>("Sprite2D");sprite.Texture=_treeArt[(int)_orchard.Stage(i,_farm.Day)];sprite.Position=new Vector2(0,4-sprite.Texture.GetHeight()/2f);}
        _hive.GetNode<Sprite2D>("Hive").Visible=_orchard.HiveBuilt;_hive.GetNode<Sprite2D>("Sign").Visible=!_orchard.HiveBuilt;
        _hive.GetNode<Sprite2D>("Honey").Visible=_orchard.HoneyReady;
    }
    public override void _ExitTree(){if(_farm!=null)_farm.Changed-=Refresh;if(_orchard!=null)_orchard.Changed-=Refresh;}
    private bool Active=>_player!=null&&!_player.InputLocked&&!_hud.IsOpen&&_game.IsPlaying&&!_scenes.IsTransitioning&&!GetTree().Paused;
    public Node2D Nearest()
    {
        Node2D nearest=null;float best=24*24;
        foreach(Node n in Entities.GetChildren())
            if(n is Node2D p&&(p==_exit||p==_hut||p==_chest||p==_helperSite||p==_hive||TreeIndex(p)>=0||p is FarmPlot plot&&_farm.IsValid(plot.PlotIndex)))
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
