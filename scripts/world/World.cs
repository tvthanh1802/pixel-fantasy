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
        camera.Enabled = true;
        camera.MakeCurrent();
        camera.ResetSmoothing();
        camera.AddChild(new CameraLookAhead{Name="CameraLookAhead"});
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
            foreach(var (name,width) in new[]{("Cottage",58),("Forge",36),("Windmill",58)})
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
