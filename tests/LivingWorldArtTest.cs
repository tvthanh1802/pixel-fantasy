using System;
using Godot;
using PixelFantasy.Core;
using PixelFantasy.Systems;
using PixelFantasy.World;

namespace PixelFantasy.Tests;

public partial class LivingWorldArtTest : Node
{
    public override void _Ready() => CallDeferred(MethodName.Run);

    private async void Run()
    {
        SceneTree tree = GetTree();
        int result = 0;
        try
        {
            tree.Root.GetNode<SaveSession>("SaveSession").NewGame();
            tree.Root.GetNode<GameManager>("GameManager").StartGame();
            var world = GD.Load<PackedScene>("res://scenes/world/greenhaven.tscn").Instantiate<GreenhavenWorld>();
            AddChild(world);
            await ToSignal(tree, SceneTree.SignalName.ProcessFrame);
            Check(world.GetNode<TileMapLayer>("Environment/Ground").TileSet.ResourcePath.EndsWith("season_village_spring.tres"), "village terrain");
            Check(world.Entities.HasNode("ForestGate/GateArt"), "village gate artwork");
            var plaza = world.GetNode<TileMapLayer>("Environment/Ground/WellPlaza");
            Check(plaza.GetUsedCells().Count > 0 && !plaza.CollisionEnabled && !plaza.NavigationEnabled, "separate walkable plaza");
            var art = world.GetNode<LivingWorldArt>("LivingWorldArt");
            Check(art.SmokeCount == 6 && art.WindowCount == 2 && art.FoliageCount > 10 && art.DetailCount > 20, "authored world decorations");
            var ecosystem = world.GetNode<SeasonalEcosystem>("Environment/Water/SeasonalEcosystem");
            Check(ecosystem.ShoreCount is > 0 and <= 24 && ecosystem.MeadowCount is > 0 and <= 32, "bounded ecosystem anchors");
            var farm = tree.Root.GetNode<FarmingSession>("FarmingSession").Farm;
            var plots = farm.CapturePlots();
            farm.Restore(1, plots, 780);
            ecosystem._Process(.2);
            Check(ecosystem.InsectCount is > 0 and <= 6, "sunny spring insects");
            farm.Restore(6, plots, 780);
            ecosystem._Process(.2);
            Check(ecosystem.InsectCount == 0, "rain suppresses insects");
            farm.Restore(1, plots, 1260);
            ecosystem._Process(.2);
            Check(ecosystem.InsectCount == 0, "night suppresses butterflies");
            farm.Restore(1, plots, 780);
            ecosystem._Process(.2);
            var treeBody = world.Entities.GetNode<Node2D>("OakWest");
            var sprite = treeBody.GetNode<Sprite2D>("Sprite2D");
            Vector2 anchor = treeBody.Position;
            var collision = treeBody.GetNode<CollisionShape2D>("Collider");
            Vector2 collisionAnchor = collision.GlobalPosition;
            Check(!collision.Disabled, "oak collision enabled");
            var fence = world.Entities.GetNode<Sprite2D>("Cottage/GardenFence");
            Check(fence.Position == new Vector2(-29, -4) && fence.GetChildCount() == 0, "fence decorative anchor");
            art._Process(.7);
            Check(treeBody.Position == anchor && Mathf.Abs(sprite.Position.X) <= 1, "sway preserves collision anchor");
            Check(collision.GlobalPosition == collisionAnchor, "actual collision shape stays at same world position");
            var prefs = tree.Root.GetNode<PreferenceSession>("PreferenceSession");
            string oldPath = prefs.ActivePath;
            var old = prefs.Current;
            prefs.ActivePath = "user://ai05_test_preferences.json";
            try
            {
                prefs.TryCommit(old with { ReducedMotion = true });
                art._Process(.2);
                ecosystem._Process(.2);
                int draws = ecosystem.RedrawCount;
                ecosystem._Process(1);
                Check(ecosystem.InsectCount == 0 && ecosystem.RedrawCount == draws, "reduced motion stops ecosystem animation");
                Check(!world.Entities.GetNode<Sprite2D>("Cottage/Smoke0").Visible && sprite.Position.X == 0, "reduced motion");
            }
            finally
            {
                prefs.TryCommit(old);
                prefs.ActivePath = oldPath;
                System.IO.File.Delete(ProjectSettings.GlobalizePath("user://ai05_test_preferences.json"));
            }
            farm.Restore(29, plots, 780);
            art._Process(.2);
            Check(sprite.Modulate == LivingWorldArt.FoliagePalette(2), "autumn palette");
            farm.Restore(43, plots, 780);
            art._Process(.2);
            Check(sprite.Modulate == LivingWorldArt.FoliagePalette(3), "winter palette");
            var terrain = art.GetNode<SeasonalTerrain>("SeasonalTerrain");
            terrain._Process(0);
            Check(terrain.AppliedSeason == 3 && world.GetNode<TileMapLayer>("Environment/Ground").TileSet.ResourcePath.EndsWith("season_village_winter.tres"), "winter terrain applied");
            var atmosphere = world.GetNode<WorldAtmosphere>("Environment/Water/WorldAtmosphere");
            var habitat = world.GetNode<HabitatDetails>("Environment/Water/HabitatDetails");
            Check(habitat.FlowerCount is > 0 and <= 8 && habitat.TreeCount is > 0 and <= 8 && habitat.WaterCount <= 8, "habitat anchor budget");
            Check(HabitatDetails.Pollinators(0,WeatherKind.Sunny,Daypart.Morning) &&
                !HabitatDetails.Pollinators(3,WeatherKind.Sunny,Daypart.Morning) &&
                !HabitatDetails.Pollinators(0,WeatherKind.Rainy,Daypart.Morning), "seasonal pollinator policy");
            Check(atmosphere.AnchorCount is > 0 and <= 48, "bounded village atmosphere");
            var ground = world.GetNode<TileMapLayer>("Environment/Ground");
            int cells = ground.GetUsedCells().Count;
            var oldTiles = GD.Load<TileSet>("res://resources/tilesets/overhaul_village.tres");
            var oldAtlas = (TileSetAtlasSource)oldTiles.GetSource(0);
            foreach (int day in new[] { 1, 15, 29, 43 })
            {
                farm.Restore(day, plots, 780);
                terrain._Process(0);
                var atlas = (TileSetAtlasSource)ground.TileSet.GetSource(0);
                Check(ground.GetUsedCells().Count == cells && terrain.AppliedSeason == farm.SeasonIndex &&
                    atlas.GetTileData(new Vector2I(0, 2), 0).GetCollisionPolygonsCount(0) ==
                    oldAtlas.GetTileData(new Vector2I(0, 2), 0).GetCollisionPolygonsCount(0), "season terrain preserves cells and collision " + day);
            }
            Check(WorldAtmosphere.FogFor(3, WeatherKind.Cloudy, Daypart.Morning, true) > WorldAtmosphere.FogFor(0, WeatherKind.Cloudy, Daypart.Morning, false) &&
                WorldAtmosphere.FogFor(0, WeatherKind.Rainy, Daypart.Morning, true) == 0, "fog policy");
            Check(AnimalIdle.PoseAt(0) == Vector2.Zero && AnimalIdle.PoseAt(1.9f).Y == -2 &&
                AnimalIdle.PoseAt(2.8f).X == 3, "animal rest hop settle");
            Check(NpcIdlePose.BreathOffset(.9) == -1 && NpcIdlePose.BreathOffset(3) == 0, "npc breathing cadence");
            Check(DayNightCycle.AmbientLanternEnergy(780) == 0 &&
                DayNightCycle.AmbientLanternEnergy(1260) > .8f &&
                DayNightCycle.AmbientLanternEnergy(360) > .8f, "dawn/day/night lighting");
            world.QueueFree();
            await ToSignal(tree, SceneTree.SignalName.ProcessFrame);
            var forest = GD.Load<PackedScene>(GreenwoodWorld.Path).Instantiate<GreenwoodWorld>();
            AddChild(forest);
            Check(forest.GetNode<TileMapLayer>("Ground").TileSet.ResourcePath.EndsWith("season_woodland_winter.tres"), "woodland terrain");
            Check(forest.Entities.HasNode("VillageExit/GateArt"), "forest gate artwork");
            Check(GreenwoodWorld.SlimeFrame(.25, true, false) == 2 &&
                GreenwoodWorld.SlimeFrame(.25, true, true) == 0, "slime rise and reduced motion");
            var forestArt = forest.GetNode<GreenwoodLivingArt>("GreenwoodLivingArt");
            Check(forestArt.PineCount > 20 && !forestArt.AetherLit, "forest pines and dormant aether");
            Check(forest.GetNode<SeasonalEcosystem>("Water/SeasonalEcosystem").ShoreCount > 0, "forest shore coverage");
            Check(forest.Entities.HasNode("WildMoonhare/Sprite2D/ForestIdle") &&
                forest.Entities.HasNode("WildFernfinch/Sprite2D/ForestIdle"), "forest animal poses");
            var pine = forest.Entities.GetNode<Node2D>("Pine0");
            Vector2 basePosition = pine.Position;
            forestArt._Process(.5);
            Check(pine.Position == basePosition && Mathf.Abs(pine.GetNode<Sprite2D>("Sprite2D").Position.X) <= 1, "forest collision unchanged");
            var quest = tree.Root.GetNode<NpcSession>("NpcSession").State;
            quest.Restore(12, FirstFlowStage.FlowRestored, 1, new[] { Rune.Water, Rune.Leaf, Rune.Moon });
            forestArt._Process(.2);
            Check(forestArt.AetherLit && forestArt.AetherEnergy > 0, "restored source glows");
        }
        catch (Exception e) { GD.PushError(e.ToString()); result = 1; }
        tree.Quit(result);
    }

    private static void Check(bool condition, string name)
    {
        if (!condition) throw new Exception("FAIL: " + name);
        GD.Print("TC-LIVING-WORLD PASS " + name);
    }
}
