using Godot;
using PixelFantasy.UI;
using PixelFantasy.Systems;

namespace PixelFantasy.World;

// Separate walkable room with a safe exit; persistence uses the existing village region.
public partial class VillageWorkshopWorld : QuietRegionWorld
{
    public const string ForgePath="res://scenes/world/forge_interior.tscn", MillPath="res://scenes/world/mill_interior.tscn";
    public const string SeedPath="res://scenes/world/seed_study.tscn",
        ArchivePath="res://scenes/world/village_archive.tscn", CouncilPath="res://scenes/world/council_lodge.tscn";
    public static readonly (string Door, string Path, Vector2 Return, string Label)[] CivicSites =
    {
        ("SeedStudyDoor", SeedPath, new(440,64), "Seed study"),
        ("ArchiveDoor", ArchivePath, new(270,84), "Village archive"),
        ("CouncilDoor", CouncilPath, new(104,84), "Council lodge")
    };
    [Export] public bool Mill {get;set;}
    // 0: existing forge/mill; 1: Elara; 2: Lyra; 3: Alden.
    [Export] public int CivicRoom {get;set;}
    public string RoomName => CivicRoom switch { 1=>"Seed study", 2=>"Village archive", 3=>"Council lodge", _=>Mill?"Windmill":"Forge" };
    public string StationName => CivicRoom switch { 1=>"Seed cabinet", 2=>"Research desk", 3=>"Lantern table", _=>"Workshop station" };
    private string InspectText => CivicRoom switch
    {
        1=>"Elara preserves seeds and records the seasons.",
        2=>"Lyra collects notes about the ancient waterways.",
        _=>"Alden keeps a lantern for every new traveller."
    };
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
        if(CivicRoom!=0) BuildCivicRoom(art,polish,floor,walls);
        else
        {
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
        }
        base._Ready();SetupRegion("greenhaven",RoomName,true);
        if(CivicRoom!=0)return;
        _mill=new MillModel(Inventory.Bag);
        _craft=new CraftingHud{Name="WorkshopCrafting"};AddChild(_craft);_craft.Configure(Inventory.Bag,Inventory.Chest);
        _craft.Closed+=()=>Player.InputLocked=false;
    }
    private void BuildCivicRoom(string art,string polish,TileMapLayer floor,TileMapLayer walls)
    {
        // Keep the central aisle open from spawn to the inspect station.
        Prop("WindowLeft",new(232,99),art+"cottage/window.png");
        Prop("WindowRight",new(408,99),art+"cottage/window.png");
        if(CivicRoom==1)
        {
            _station=Prop("Station",new(320,134),polish+"workshop_shelf.png",height:-13,solid:true);
            Prop("ResearchBedLeft",new(186,146),polish+"herb_bed.png",solid:true);
            Prop("ResearchBedRight",new(454,146),polish+"flower_bed.png",solid:true);
            Prop("SeedTable",new(180,209),art+"garden/workbench.png",solid:true);
            Prop("HerbCabinet",new(460,209),art+"cottage/herb_pot.png",solid:true);
        }
        else if(CivicRoom==2)
        {
            _station=Prop("Station",new(320,146),art+"cottage/design_desk.png",solid:true);
            Prop("ArchiveLeft",new(164,112),art+"cottage/bookshelf.png",solid:true);
            Prop("ArchiveRight",new(476,112),art+"cottage/bookshelf.png",solid:true);
            Prop("ReadingBench",new(192,206),polish+"bench.png",solid:true);
            Prop("RecordShelf",new(448,206),art+"cottage/bookshelf.png",solid:true);
        }
        else
        {
            _station=Prop("Station",new(320,139),art+"greenhaven/tea_table.png",solid:true);
            Prop("CouncilSeatLeft",new(208,176),polish+"bench.png",solid:true);
            Prop("CouncilSeatRight",new(432,176),polish+"bench.png",solid:true);
            var hearth=Prop("CouncilHearth",new(180,113),polish+"forge_hearth.png",height:-21,solid:true);
            hearth.GetNode<CollisionShape2D>("Collider").Shape=new RectangleShape2D{Size=new Vector2(36,12)};
            Prop("CommunityChest",new(456,111),art+"greenhaven/storage_chest.png",solid:true);
            for(int i=0;i<3;i++)Prop("WelcomeLantern"+i,new(280+i*40,98),art+"fair/lantern"+i+".png");
        }
        var light=Prop("RoomLantern",new(320,104),art+"cottage/amber_lantern.png");
        light.AddChild(new PointLight2D{Texture=AncientMineWorld.GlowTexture(),Color=new Color("F6D889"),Energy=.5f,Position=new Vector2(0,-10)});
        V76WorldDetails.Add(floor,walls,"rug",new Vector2I[]{new(19,14),new(20,14),new(19,15),new(20,15)});
    }
    public override void _Process(double delta)
    {
        if(Hud==null)return;
        Cycle.Tick(delta);
        var n=Nearest(_exit,_station);
        Hud.SetPrompt(n==_exit?"E  Return to Greenhaven":n==_station?(CivicRoom!=0?LocaleText.F("E  Inspect {0}",LocaleText.T(StationName)):Mill?"E  Mill wheat":"E  Use forge"):"",n?.GlobalPosition);
    }
    public override bool TryInteract()
    {
        if(!Active)return false;
        var n=Nearest(_exit,_station);
        if(n==_exit)return Scenes.ChangeScene(GreenwoodWorld.VillagePath)==Error.Ok;
        if(n!=_station)return false;
        if(CivicRoom!=0){Hud.Notify(LocaleText.T(InspectText));return true;}
        if(Mill){var result=_mill.Grind();Hud.Notify(result==CraftResult.Success?"Milled: Wheat flour":"Need 2 Goldenwheat or bag space");return result==CraftResult.Success;}
        Player.InputLocked=true;_craft.Open(2);return true;
    }
    protected override bool HandleModal(InputEvent input)
    {
        if(_craft?.IsOpen!=true)return false;
        if(input.IsActionPressed("ui_cancel"))_craft.Close();return true;
    }
}
