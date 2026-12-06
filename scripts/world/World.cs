using Godot;
using PixelFantasy.Player;
using PixelFantasy.Systems;

namespace PixelFantasy.World;

public partial class World : Node2D
{
    [Export] public PackedScene PlayerScene { get; set; }
    [Export] public Node2D Entities { get; set; }
    [Export] public Marker2D PlayerSpawn { get; set; }
    [Export] public Rect2I CameraBounds { get; set; } = new(0, 0, 640, 352);

    public override void _Ready()
    {
        // Every world, including runtime-added tiles and props, inherits nearest sampling.
        TextureFilter=CanvasItem.TextureFilterEnum.Nearest;
        if (Entities is null || PlayerSpawn is null)
        {
            GD.PushError("[World] Configure Entities and the PlayerSpawn marker.");
            return;
        }

        if (PlayerScene is null || !PlayerScene.CanInstantiate())
        {
            GD.PushError("[World] Configure a valid PlayerScene.");
            return;
        }

        Node instance = PlayerScene.Instantiate();
        if (instance is not PlayerController player)
        {
            instance?.Free();
            GD.PushError("[World] PlayerScene must have a PlayerController root.");
            return;
        }

        Vector2 spawn=PlayerSpawn.GlobalPosition;
        string from=GetNode<PixelFantasy.Core.SceneManager>("/root/SceneManager").ArrivalFrom;
        if(this is GreenhavenWorld&&from==FrontierWorld.FarmsteadPath)spawn=new Vector2(65,280);
        if(this is FrostlandsWorld&&from==FrontierWorld.SunscarPath)spawn=new Vector2(680,224);
        if(this is FrontierWorld fw){if(fw.RegionId=="sunscar"&&from==FrontierWorld.LostCityPath)spawn=new Vector2(662,224);else if(fw.RegionId=="lostcity"&&from==FrontierWorld.VaultPath)spawn=new Vector2(659,224);else if(fw.RegionId=="aethervault"&&from==FrontierWorld.SkyPath)spawn=new Vector2(640,304);else spawn=new Vector2(80,224);}
        if(this is GreenhavenWorld&&from==VillageWorkshopWorld.ForgePath)spawn=new Vector2(461,330);
        if(this is GreenhavenWorld&&from==VillageWorkshopWorld.MillPath)spawn=new Vector2(332,294);
        if(this is GreenhavenWorld)foreach(var site in VillageWorkshopWorld.CivicSites)if(from==site.Path)spawn=site.Return;
        if(this is GreenhavenWorld&&from==CottageWorld.Path)spawn=new Vector2(196,260);
        if(this is GreenwoodWorld&&from==MistwoodWorld.Path)spawn=new Vector2(670,369);
        if(this is MistwoodWorld&&from==FrostlandsWorld.Path)spawn=new Vector2(682,345);
        player.Position = Entities.ToLocal(spawn);
        Entities.AddChild(player);
        var profile=GetNode<ProfileSession>("/root/ProfileSession");
        var animation=player.GetNode<PlayerAnimation>("AnimatedSprite2D");
        animation.SpriteFrames=ProfileSession.Frames(profile.Outfit,profile.Gender,profile.Appearance);
        animation.UpdatePose(Vector2.Down,false);

        // Each World owns its own camera limits; the camera dies with the Player.
        Camera2D camera = player.GetNode<Camera2D>("Camera2D");
        camera.LimitLeft = CameraBounds.Position.X;
        camera.LimitTop = CameraBounds.Position.Y;
        camera.LimitRight = CameraBounds.End.X;
        camera.LimitBottom = CameraBounds.End.Y;
        camera.AddChild(new CameraLookAhead{Name="CameraLookAhead"});
        camera.Enabled = true;
        camera.MakeCurrent();
        camera.ResetSmoothing();
        player.AddChild(new PlayerMotionEffects{Name="MotionEffects"});
        player.AddChild(new ToolAction{Name="ToolAction"});
        if(this is GreenwoodWorld or AncientMineWorld || (this is FrontierWorld combatWorld && (combatWorld.RegionId is "lostcity" or "aethervault")))
            player.AddChild(new CombatWardVisual{Name="CombatWardVisual"});
        var shadow=new CharacterShadow{Name="ContactShadow"};player.AddChild(shadow);player.MoveChild(shadow,0);
        if(this is GreenhavenWorld or GreenwoodWorld or FarmIslandWorld or AncientMineWorld or MistwoodWorld||this is FrontierWorld farmstead&&farmstead.RegionId=="farmstead")
        {
            var ground=GetNodeOrNull<TileMapLayer>("Ground")??GetNodeOrNull<TileMapLayer>("Environment/Ground");
            var water=GetNodeOrNull<TileMapLayer>("Water")??GetNodeOrNull<TileMapLayer>("Environment/Water");
            // A child of ground stays above the terrain but behind entity sprites.
            if(ground!=null)
            {
                var details=new TerrainDetails{Name="TerrainDetails"};
                ground.AddChild(details);details.Configure(ground,water,this is AncientMineWorld);
                if(this is GreenhavenWorld)
                {
                    V76WorldDetails.Add(ground,water,"flower_planter",new Vector2I[]{new(11,13),new(13,13),new(25,16),new(29,16),new(19,11)});
                    V76WorldDetails.Add(ground,water,"cobble",new Vector2I[]{new(13,14),new(14,14),new(19,16),new(20,16)});
                    V76WorldDetails.Add(ground,water,"sun_bloom",new Vector2I[]{new(7,9),new(10,10),new(28,8),new(36,13)});
                    V76WorldDetails.AddTrail(ground,water,new Vector2I[]{new(12,16),new(13,16),new(14,16),new(15,16),new(16,16),new(17,16),new(18,17),new(19,17),new(20,18),new(21,18),new(22,18),new(23,18),new(24,19),new(25,19)});
                }
                if(this is GreenwoodWorld)
                {
                    V76WorldDetails.Add(ground,water,"mushroom_patch",new Vector2I[]{new(7,21),new(11,23),new(13,22)});
                    V76WorldDetails.Add(ground,water,"moss_stone",new Vector2I[]{new(4,19),new(9,23),new(14,20)});
                    V76WorldDetails.Add(ground,water,"wild_bloom",new Vector2I[]{new(8,21),new(11,22),new(12,23)});
                    V76WorldDetails.Add(ground,water,"forest_fern",new Vector2I[]{new(5,19),new(6,20),new(8,22),new(10,23),new(12,22)});
                    V76WorldDetails.Add(ground,water,"trail_stone",new Vector2I[]{new(5,17),new(6,18),new(7,19),new(8,20),new(9,21),new(10,22)});
                    V76WorldDetails.AddTrail(ground,water,new Vector2I[]{new(5,15),new(6,15),new(7,15),new(8,16),new(9,16),new(10,17),new(11,17),new(12,17),new(13,17),new(14,16)});
                }
                if(this is FrontierWorld)
                {
                    V76WorldDetails.Add(ground,water,"flower_planter",new Vector2I[]{new(26,19),new(41,19),new(26,26),new(41,26)});
                    V76WorldDetails.Add(ground,water,"sun_bloom",new Vector2I[]{new(25,19),new(41,20),new(25,26)});
                    V76WorldDetails.Add(ground,water,"reeds",new Vector2I[]{new(2,4),new(45,7),new(46,26)});
                    V76WorldDetails.Add(ground,water,"wildflower_border",new Vector2I[]{new(26,20),new(43,23),new(42,25)});
                    V76WorldDetails.AddTrail(ground,water,new Vector2I[]{new(24,21),new(25,21),new(26,21),new(27,21),new(28,21),new(29,21),new(30,21),new(31,21),new(32,21),new(33,21),new(34,21),new(35,21)});
                }
                if(this is AncientMineWorld)
                {
                    V76WorldDetails.Add(ground,GetNode<TileMapLayer>("Walls"),"crystal_cluster",new Vector2I[]{new(6,6),new(8,4),new(17,8),new(25,8),new(32,5),new(35,12)});
                    V76WorldDetails.Add(ground,null,"ore_chips",new Vector2I[]{new(7,7),new(10,6),new(28,7),new(31,15)});
                    V76WorldDetails.Add(ground,null,"trail_stone",new Vector2I[]{new(15,11),new(18,11),new(21,11),new(24,11),new(27,11)});
                    V76WorldDetails.AddTrail(ground,null,new Vector2I[]{new(13,11),new(14,11),new(16,11),new(17,11),new(19,11),new(20,11),new(22,11),new(23,11),new(25,11),new(26,11)});
                }
                if(this is not AncientMineWorld)
                {
                    ground.AddChild(new SkyShadows{Name="SkyShadows",Bounds=CameraBounds});
                    if(water!=null && this is FrontierWorld)
                    {
                        var seasonal=new SeasonalEcosystem{Name="V67SeasonalEcosystem",ZIndex=-1};
                        AddChild(seasonal);seasonal.Configure(ground,water);
                        var habitat=new HabitatDetails{Name="V67HabitatDetails",ZIndex=2};
                        AddChild(habitat);habitat.Configure(Entities,water);
                    }
                }
            }
        }
        if(this is GreenhavenWorld)
        {
            // Authored footprint widths match the current building sprites (80, 48, 72 px).
            // Avoid borrowing native texture handles during scene activation.
            foreach(var (name,width) in new[]{("Cottage",58),("Forge",36),("Windmill",58),("SeedStudy",36),("VillageArchive",36),("CouncilLodge",36)})
            {
                var building=Entities.GetNodeOrNull<Node2D>(name);
                if(building?.GetNodeOrNull<Sprite2D>("Sprite2D") is null)continue;
                var baseArt=new BuildingFootprint{Name="Foundation",Width=width};
                building.AddChild(baseArt);building.MoveChild(baseArt,0);
            }
            foreach(string name in new[]{"Garrick","Lyra"})
            {
                var npc=Entities.GetNodeOrNull<Node2D>(name);
                if(npc?.GetNodeOrNull<Sprite2D>("Sprite2D") is not Sprite2D sprite)continue;
                var npcShadow=new CharacterShadow{Name="ContactShadow"};npc.AddChild(npcShadow);npc.MoveChild(npcShadow,0);
                var idle=new NpcIdlePose{Name="IdlePose"};npc.AddChild(idle);idle.Configure(sprite,name=="Garrick"?0:1);
            }
        }
        camera.ForceUpdateScroll();
        if(this is GreenhavenWorld or GreenwoodWorld or FarmIslandWorld or MistwoodWorld)
            AddChild(new AtmosphereOverlay{Name="AtmosphereOverlay",Bounds=CameraBounds,Forest=this is GreenwoodWorld or MistwoodWorld,ZIndex=3});
        if(this is GreenhavenWorld or GreenwoodWorld or FarmIslandWorld or MistwoodWorld)AddChild(new AmbientMotes{Name="AmbientMotes",Bounds=CameraBounds,ZIndex=2});
    }
}
