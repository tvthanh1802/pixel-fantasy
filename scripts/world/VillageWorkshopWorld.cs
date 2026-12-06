using Godot;
using PixelFantasy.UI;
using PixelFantasy.Systems;

namespace PixelFantasy.World;

// Separate walkable room with a safe exit; persistence uses the existing village region.
public partial class VillageWorkshopWorld : QuietRegionWorld
{
    public const string ForgePath="res://scenes/world/forge_interior.tscn", MillPath="res://scenes/world/mill_interior.tscn";
    [Export] public bool Mill {get;set;}
    private Node2D _exit,_station;
    private CraftingHud _craft;
    private MillModel _mill;
    public override void _Ready()
    {
        var floor=GetNode<TileMapLayer>("Ground");
        var walls=GetNode<TileMapLayer>("Water");
        for(int y=0;y<22;y++)for(int x=0;x<40;x++)
            if(x>=8&&x<=31&&y>=5&&y<=17)floor.SetCell(new(x,y),0,new((x+y)%4,0));
            else walls.SetCell(new(x,y),0,new((x+y)%4,2));
        const string art="res://assets/sprites/environment/";
        const string polish=art+"v76/polish/";
        _exit=Prop("Exit",new(320,268),art+"island/greenhouse_door.png");
        _station=Prop("Station",new(320,137),polish+(Mill?"mill_grindstone.png":"forge_anvil.png"),height:-13,solid:true);
        var stationCollider=_station.GetNode<CollisionShape2D>("Collider");
        stationCollider.Shape=new RectangleShape2D{Size=new Vector2(Mill?26:30,12)};
        Prop("LeftShelf",new(180,116),polish+"workshop_shelf.png",height:-13,solid:true);
        Prop("RightShelf",new(460,116),polish+"workshop_shelf.png",height:-13,solid:true);
        Prop("Basket",new(190,199),art+"meadow/basket.png");
        Prop("ToolBench",new(450,200),art+"greenhaven/crafting_workbench.png",solid:true);
        Prop("Window1",new(240,99),art+"cottage/window.png");
        Prop("Window2",new(400,99),art+"cottage/window.png");
        if(Mill)
        {
            Prop("GrainSupply",new(150,158),art+"v76/wheat_crate.png",height:-13,solid:true);
            Prop("GrainSacks",new(490,157),art+"v76/wheat_crate.png",height:-13,solid:true);
        }
        else
        {
            var hearth=Prop("ForgeHearth",new(320,108),polish+"forge_hearth.png",height:-21,solid:true);
            hearth.GetNode<CollisionShape2D>("Collider").Shape=new RectangleShape2D{Size=new Vector2(36,12)};
            hearth.AddChild(new PointLight2D{Texture=AncientMineWorld.GlowTexture(),Color=new Color("E8B85D"),Energy=.6f,Position=new Vector2(0,-15)});
            Prop("SupplyBarrel",new(150,158),art+"v76/barrel.png");
        }
        Prop("SupplyCrate",new(490,157),art+"v76/crate.png");
        var lantern=Prop("WallLantern",new(320,99),art+"v76/lantern.png");
        lantern.AddChild(new PointLight2D{Texture=AncientMineWorld.GlowTexture(),Color=new Color("F6D889"),Energy=.45f,Position=new Vector2(0,-10)});
        V76WorldDetails.Add(floor,walls,"rug",new Vector2I[]{new(19,14),new(20,14)});
        base._Ready();SetupRegion("greenhaven",Mill?"Windmill":"Forge",true);
        _mill=new MillModel(Inventory.Bag);
        _craft=new CraftingHud{Name="WorkshopCrafting"};AddChild(_craft);_craft.Configure(Inventory.Bag,Inventory.Chest);
        _craft.Closed+=()=>Player.InputLocked=false;
    }
    public override void _Process(double delta)
    {
        if(Hud==null)return;
        Cycle.Tick(delta);
        var n=Nearest(_exit,_station);
        Hud.SetPrompt(n==_exit?"E  Return to Greenhaven":n==_station?(Mill?"E  Mill wheat":"E  Use forge"):"",n?.GlobalPosition);
    }
    public override bool TryInteract()
    {
        if(!Active)return false;
        var n=Nearest(_exit,_station);
        if(n==_exit)return Scenes.ChangeScene(GreenwoodWorld.VillagePath)==Error.Ok;
        if(n!=_station)return false;
        if(Mill){var result=_mill.Grind();Hud.Notify(result==CraftResult.Success?"Milled: Wheat flour":"Need 2 Goldenwheat or bag space");return result==CraftResult.Success;}
        Player.InputLocked=true;_craft.Open(2);return true;
    }
    protected override bool HandleModal(InputEvent input)
    {
        if(_craft?.IsOpen!=true)return false;
        if(input.IsActionPressed("ui_cancel"))_craft.Close();return true;
    }
}
