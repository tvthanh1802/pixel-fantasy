using System.Collections.Generic;
using Godot;
using PixelFantasy.Player;
using PixelFantasy.Systems;
using PixelFantasy.World;

namespace PixelFantasy.UI;

// Terrain comes from TileMapLayer, markers from real scene nodes; no duplicate coordinates.
public partial class RegionMap : Control
{
    private PixelFantasy.World.World _world;
    private PlayerController _player;
    private TileMapLayer _ground, _water;
    private Texture2D _terrain;
    public int TerrainBuildCount {get;private set;}
    private PreferenceSession _preferences;
    private CartographyModel _cartography;
    public string TrackedLandmark {get;private set;}
    private readonly List<(string Name, string Label, Node2D Node)> _markers = new();
    public Vector2? CustomPin {get;private set;}
    public bool SetCustomPin(Vector2 point){if(!new Rect2(Vector2.Zero,Size).HasPoint(point))return false;CustomPin=point/Size;QueueRedraw();return true;}
    public void ClearCustomPin(){CustomPin=null;QueueRedraw();}
    public string SelectedLandmark {get;private set;}
    public event System.Action<string> LandmarkSelected;
    public string Target { get; private set; }
    public int LandmarkCount => _markers.Count;
    public void Configure(PixelFantasy.World.World world,PlayerController player,bool forest)
    {
        _world=world;_player=player;_preferences=GetNode<PreferenceSession>("/root/PreferenceSession");
        _cartography=GetNode<NpcSession>("/root/NpcSession").Cartography;
        bool mine=world is AncientMineWorld;bool island=world is FarmIslandWorld;
        _ground=world.GetNode<TileMapLayer>(forest||mine?"Ground":"Environment/Ground");
        _water=world.GetNode<TileMapLayer>(mine?"Walls":forest?"Water":"Environment/Water");
        foreach(var entry in world is FrontierWorld frontier?frontier.Landmarks:world is FrostlandsWorld?new[]{("MistwoodExit","Mistwood exit"),("ArchivePage0","Moon page"),("ArchivePage1","Sun page"),("ArchivePage2","River page"),("ArchiveCore","Archive core")}:world is VillageWorkshopWorld room?new[]{("Exit","Village exit"),("Station",room.StationName)}:world is CottageWorld?new[]{("VillageExit","Village exit"),("Bed","Bed"),("DesignDesk","Design desk"),("StorageChest","Chest"),("IndoorHearth","Hearth")}:world is MistwoodWorld?new[]{("GreenwoodExit","Greenwood exit"),("EchoStone0","Echo stone"),("EchoStone1","Echo stone"),("EchoStone2","Echo stone"),("Mistleaf0","Mistleaf"),("Mistleaf1","Mistleaf"),("TeaShelter","Tea shelter")}:world is GreenhouseWorld?new[]{("IslandExit","Island exit"),("FarmPlot18","Planters"),("Emitter","Emitter"),("StorageChest","Chest")}:island?new[]{("VillageExit","Village exit"),("IslandHut","Island hut"),("StorageChest","Chest"),("FarmPlot12","Farm"),("IslandHelper","Farm helper"),("OrchardTree0","Orchard"),("Beehive","Beehive"),("ChickenCoop","Chicken coop"),("CowBarn","Cow barn"),("FishingDock","Fishing dock"),("FishPond","Fishpond"),("DuckShelter","Duck shelter"),("Greenhouse","Greenhouse"),("IslandOrders","Weekly deliveries"),("MooncapPatch","Mooncap patch"),("IslandCrystal","Island crystal"),("Lighthouse","Lighthouse"),("TideShrine","Tide shrine"),("Tideflower","Tideflower")}:mine?new[]{("VillageExit","Village exit"),("Copper1","Copper vein"),("Copper2","Copper vein"),("Aether","Aether crystal vein"),("MineTablet","Ancient inscription"),("SurveyBeacon","Survey beacon"),("AncientSentinel","Ancient sentinel")}:forest?new[]{("VillageExit","Village exit"),("AncientChannel","Ancient channel"),("DeadwoodSite","Deadwood"),("SlateSite","Slate deposit"),("ForestTablet","Ancient inscription"),("SurveyBeacon","Survey beacon"),("WildMoonhare","Moonhare"),("WildFernfinch","Fernfinch")}:
            new[]{("Cottage","Cottage"),("StorageChest","Chest"),("FarmPlot0","Farm"),("Elara","Elara"),("ForestGate","Forest gate"),("CraftingWorkbench","Workshop"),("DeadwoodSite","Deadwood"),("SlateSite","Slate deposit"),("LandBoard","Land management"),("CookingHearth","Cooking"),("CommunityBoard","Requests"),("MineGate","Ancient Mine"),("Lyra","Lyra"),("Forge","Forge"),("Windmill","Windmill"),("SanctuarySite","Living sanctuary"),("TeaGardenSite","Tea garden"),("ExpeditionBoard","Expeditions"),("HelperSite","Farm helper"),("IrrigationSite","Irrigation"),("IslandDock","Willow Isle")})
            _markers.Add((entry.Item1,entry.Item2,world.Entities.GetNode<Node2D>(entry.Item1)));
        if(world is GreenhavenWorld)foreach(var site in VillageWorkshopWorld.CivicSites)
            _markers.Add((site.Door,site.Label,world.Entities.GetNode<Node2D>(site.Door)));
        MouseFilter=MouseFilterEnum.Stop;FocusMode=FocusModeEnum.All;
        TextureFilter=TextureFilterEnum.Nearest;
        var size=world.CameraBounds.Size/16;
        var image=Image.CreateEmpty(Mathf.CeilToInt(size.X),Mathf.CeilToInt(size.Y),false,Image.Format.Rgba8);
        image.Fill(new Color("172b24"));
        DrawLayer(image,_ground,false);DrawLayer(image,_water,true);
        _terrain=ImageTexture.CreateFromImage(image);TerrainBuildCount++;
    }
    public void RefreshOptionalMarkers()
    {
        if(_world is GreenhavenWorld&&GetNode<FarmingSession>("/root/FarmingSession").Farm.FarmsteadUnlocked&&!_markers.Exists(m=>m.Name=="FarmsteadGate"))_markers.Add(("FarmsteadGate","Farmstead annex",_world.Entities.GetNode<Node2D>("FarmsteadGate")));
        if(_world is GreenhavenWorld&&GetNode<NpcSession>("/root/NpcSession").State.IsFlowRestored&&!_markers.Exists(m=>m.Name=="GuildBoard"))_markers.Add(("GuildBoard","Guild projects",_world.Entities.GetNode<Node2D>("GuildBoard")));
        if(_world is FrostlandsWorld&&GetNode<NpcSession>("/root/NpcSession").FrostArchive.Delivered&&!_markers.Exists(m=>m.Name=="SunscarGate"))_markers.Add(("SunscarGate","Sunscar pass",_world.Entities.GetNode<Node2D>("SunscarGate")));
        var mist=GetNode<NpcSession>("/root/NpcSession").Mistwood;
        var chart=GetNode<NpcSession>("/root/NpcSession").Cartography;
        if(_world is GreenwoodWorld&&(mist.Opened||chart.Charted)&&!_markers.Exists(m=>m.Name=="MistwoodGate"))
            _markers.Add(("MistwoodGate","Mistwood trail",_world.Entities.GetNode<Node2D>("MistwoodGate")));
        if(_world is MistwoodWorld&&mist.Delivered&&!_markers.Exists(m=>m.Name=="FrostGate"))
            _markers.Add(("FrostGate","Frostlands pass",_world.Entities.GetNode<Node2D>("FrostGate")));
        if(_world is GreenhavenWorld&&GetNode<NpcSession>("/root/NpcSession").State.IsFlowRestored&&!_markers.Exists(m=>m.Name=="LanternFair"))
            _markers.Add(("LanternFair","Spirit Lantern Fair",_world.Entities.GetNode<Node2D>("LanternFair")));
        if(_world is GreenhavenWorld&&mist.Opened&&!_markers.Exists(m=>m.Name=="MistResearch"))
            _markers.Add(("MistResearch","Mistwood research",_world.Entities.GetNode<Node2D>("MistResearch")));
    }
    public void SetTarget(string target){Target=target;QueueRedraw();}
    private bool Available(Node2D node)=>GodotObject.IsInstanceValid(node)&&
        (node is not WildCreature creature||creature.Available)&&
        (node is not SurveyBeacon beacon||_cartography.Surveyed(beacon.Site));
    public bool TryLandmark(string name,out Node2D node,out string label)
    {
        if(name==null){node=null;label=null;return false;}
        foreach(var marker in _markers)
            if(marker.Name==name&&Available(marker.Node)){node=marker.Node;label=marker.Label;return true;}
        node=null;label=null;return false;
    }
    public bool SetTracked(string name)
    {
        if(name!=null&&!TryLandmark(name,out _,out _))return false;
        TrackedLandmark=name;QueueRedraw();return true;
    }
    public Vector2 MapPosition(Vector2 worldPosition)
    {
        var bounds=_world.CameraBounds;
        return new Vector2((worldPosition.X-bounds.Position.X)/bounds.Size.X*Size.X,
            (worldPosition.Y-bounds.Position.Y)/bounds.Size.Y*Size.Y);
    }
    public override void _GuiInput(InputEvent input)
    {
        if(input.IsActionPressed("ui_right")||input.IsActionPressed("ui_left")){CycleLandmark(input.IsActionPressed("ui_right")?1:-1);AcceptEvent();return;}
        if(input is InputEventMouseButton pin&&pin.Pressed&&pin.ButtonIndex==MouseButton.Right){if(CustomPin.HasValue)ClearCustomPin();else SetCustomPin(pin.Position);AcceptEvent();return;}
        if(input is not InputEventMouseButton mouse||!mouse.Pressed||mouse.ButtonIndex!=MouseButton.Left)return;
        SelectAt(mouse.Position);AcceptEvent();
    }
    public bool CycleLandmark(int direction)
    {
        if(direction is not (-1 or 1))return false;
        var available=_markers.FindAll(m=>Available(m.Node));
        if(available.Count==0)return false;
        int index=available.FindIndex(m=>m.Name==SelectedLandmark);
        index=index<0?(direction>0?0:available.Count-1):(index+direction+available.Count)%available.Count;
        SelectedLandmark=available[index].Name;LandmarkSelected?.Invoke(available[index].Label);QueueRedraw();return true;
    }
    public bool SelectAt(Vector2 point)
    {
        float best=12*12;string selected=null,label=null;
        foreach(var marker in _markers)
        {
            if(!Available(marker.Node))continue;
            float distance=MapPosition(marker.Node.GlobalPosition).DistanceSquaredTo(point);
            if(distance<best){best=distance;selected=marker.Name;label=marker.Label;}
        }
        SelectedLandmark=selected;LandmarkSelected?.Invoke(label);QueueRedraw();return selected!=null;
    }
    public override void _Draw()
    {
        if(_world is null)return;
        DrawRect(new Rect2(Vector2.Zero,Size),new Color("172b24"));
        if(_terrain!=null)DrawTextureRect(_terrain,new Rect2(Vector2.Zero,Size),false);
        for(int i=0;i<_markers.Count;i++)
        {
            var marker=_markers[i];
            if(!Available(marker.Node))continue;
            Vector2 p=MapPosition(marker.Node.GlobalPosition);
            bool target=marker.Name==Target;
            if(marker.Name==SelectedLandmark)DrawCircle(p,12,new Color("81eaff"),false,2);
            if(marker.Name==TrackedLandmark)DrawRect(new Rect2(p-new Vector2(10,10),new Vector2(20,20)),new Color("d7a6ff"),false,2);
            Color fill=target?new Color("ffd260"):new Color("c8e5c4");
            if(_preferences.Current.HighContrastMap)fill=target?Colors.Yellow:Colors.White;
            if(_world is FarmIslandWorld)
            {
                string number=(i+1).ToString();
                var font=ThemeDB.FallbackFont;float width=font.GetStringSize(number,HorizontalAlignment.Left,-1,10).X;
                DrawCircle(p,8,Colors.Black);DrawCircle(p,7,fill);
                if(target)DrawCircle(p,10,fill,false,1);
                DrawString(font,p+new Vector2(-width/2,3),number,HorizontalAlignment.Left,-1,10,Colors.Black);
                continue;
            }
            DrawRect(new Rect2(p-new Vector2(5,5),new Vector2(10,10)),Colors.Black);
            DrawRect(new Rect2(p-new Vector2(3,3),new Vector2(6,6)),fill);
            if(target)DrawRect(new Rect2(p-new Vector2(8,8),new Vector2(16,16)),fill,false,2);
            DrawString(ThemeDB.FallbackFont,p+new Vector2(7,-5),(i+1).ToString(),HorizontalAlignment.Left,-1,12,Colors.White);
        }
        if(CustomPin is Vector2 pin){Vector2 pos=pin*Size;DrawCircle(pos,7,new Color("d7a6ff"),false,2);DrawLine(pos-new Vector2(4,0),pos+new Vector2(4,0),Colors.White,1);}
        Vector2 player=MapPosition(_player.GlobalPosition);
        DrawCircle(player,5,Colors.Black);DrawCircle(player,3,_preferences.Current.HighContrastMap?Colors.Cyan:new Color("81eaff"));
        DrawRect(new Rect2(Vector2.Zero,Size),new Color("d5b077"),false,2);
    }
    private void DrawLayer(Image image,TileMapLayer layer,bool water)
    {
        foreach(Vector2I cell in layer.GetUsedCells())
        {
            Vector2I atlas=layer.GetCellAtlasCoords(cell);
            Vector2 center=layer.ToGlobal(layer.MapToLocal(cell));
            Vector2 pixel=(center-_world.CameraBounds.Position)/16;
            int x=Mathf.FloorToInt(pixel.X),y=Mathf.FloorToInt(pixel.Y);
            Color color=_world is FrontierWorld fw&&fw.RegionId=="sunscar"?(water?new Color("359198"):atlas.Y==1?new Color("bd8452"):new Color("d4aa64")):_world is FrontierWorld lw&&lw.RegionId=="lostcity"?(water?new Color("34454b"):atlas.Y==1?new Color("918c82"):new Color("657b71")):_world is FrostlandsWorld?(water?new Color("668da9"):atlas.Y==1?new Color("a2afbb"):new Color("d4e7ee")):(_world is CottageWorld or VillageWorkshopWorld)?(water?new Color("453847"):new Color("bd9070")):_world is MistwoodWorld?(water?new Color("407d85"):atlas.Y==1?new Color("b0a087"):new Color("527f72")):_world is AncientMineWorld?(water?new Color("252e42"):new Color("7e8591")):water?new Color("478a91"):atlas.Y==1?new Color("b9a171"):atlas.Y==3?new Color("9c866e"):new Color("668956");
            if(x>=0&&y>=0&&x<image.GetWidth()&&y<image.GetHeight())image.SetPixel(x,y,color);
        }
    }
}
