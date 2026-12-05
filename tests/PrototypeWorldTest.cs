using System;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using PixelFantasy.Core;
using PixelFantasy.Player;

namespace PixelFantasy.Tests;

public partial class PrototypeWorldTest : Node
{
    private const string TilesetPath = "res://resources/tilesets/prototype_tileset.tres";
    private const string WorldPath = "res://scenes/world/world.tscn";
    private const string TestWorldPath = "res://scenes/world/test_world.tscn";
    private int _failures;

    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Always;
        CallDeferred(MethodName.Run);
    }

    private async void Run()
    {
        SceneTree tree = GetTree();
        GameManager game = GetNode<GameManager>("/root/GameManager");
        try
        {
            Reparent(tree.Root);
            await RunCases(tree, game);
        }
        catch (Exception exception)
        {
            _failures++;
            GD.PushError(exception.ToString());
        }
        finally
        {
            Input.ActionRelease(InputActions.MoveRight);
            Input.ActionRelease(InputActions.MoveLeft);
            Input.ActionRelease(InputActions.MoveUp);
            Input.ActionRelease(InputActions.MoveDown);
            if (game.IsPaused)
            {
                game.ResumeGame();
            }

            tree.Quit(_failures == 0 ? 0 : 1);
        }
    }

    private async Task RunCases(SceneTree tree, GameManager game)
    {
        Texture2D texture = GD.Load<Texture2D>("res://assets/tilesets/prototype/prototype_tileset.png");
        TileSet tiles = GD.Load<TileSet>(TilesetPath);
        Check("TC-061", texture?.GetSize() == new Vector2(96, 16));
        Check("TC-062", tiles?.GetSource(0) is TileSetAtlasSource atlas && atlas.GetTilesCount() == 6);
        Check("TC-063", tiles?.TileSize == new Vector2I(16, 16));
        Check("TC-070", LoadObject("tree", new Vector2(32, 48), solid: true));
        Check("TC-071", LoadObject("rock", new Vector2(16, 16), solid: true));
        Check("TC-072", LoadObject("bush", new Vector2(16, 16), solid: false));

        SceneManager scenes = GetNode<SceneManager>("/root/SceneManager");
        RequireAccepted(tree.ChangeSceneToFile((string)ProjectSettings.GetSetting("application/run/main_scene")));
        await WaitForScene(tree, scenes, WorldPath);
        Node world = tree.CurrentScene;
        Node environment = world.GetNode("Environment");
        TileMapLayer ground = environment.GetNode<TileMapLayer>("Ground");
        TileMapLayer details = environment.GetNode<TileMapLayer>("GroundDetails");
        TileMapLayer water = environment.GetNode<TileMapLayer>("Water");
        Node obstacles = environment.GetNode("Obstacles");
        Check("TC-064", ground.TileSet == tiles && ground.TextureFilter != CanvasItem.TextureFilterEnum.Linear
            && ((CanvasItem)world).TextureFilter == CanvasItem.TextureFilterEnum.Nearest);
        Check("TC-065", details.TileSet == tiles && details.GetUsedCells().Count > 0);
        Check("TC-066", water.TileSet == tiles && water.CollisionEnabled);
        Check("TC-067", ground.GetUsedRect() == new Rect2I(0, 0, 40, 22)
            && ground.GetUsedCells().Count == 880 && ground.GetUsedCells().All(cell => ground.GetCellTileData(cell) is not null));
        Check("TC-068", ground.GetUsedCellsById(0, new Vector2I(2, 0)).Count > 40);
        int waterCount = water.GetUsedCellsById(0, new Vector2I(3, 0)).Count;
        Check("TC-069", waterCount > 20 && waterCount == water.GetUsedCells().Count);
        Check("TC-073", CountObjects(obstacles, "tree") == 7 && CountObjects(obstacles, "rock") == 3
            && CountObjects(obstacles, "bush") == 5);

        PlayerController player = world.GetNode<PlayerController>("Entities/Player");
        Marker2D marker = world.GetNode<Marker2D>("SpawnPoints/PlayerSpawn");
        await Frame(tree);
        Vector2 spawn = player.GlobalPosition;
        Vector2I spawnCell = ground.LocalToMap(ground.ToLocal(spawn));
        Check("TC-074", spawn.IsEqualApprox(marker.GlobalPosition)
            && ground.GetCellSourceId(spawnCell) == 0 && water.GetCellSourceId(spawnCell) == -1);
        CollisionShape2D feet = player.GetNode<CollisionShape2D>("CollisionShape2D");
        using PhysicsShapeQueryParameters2D query = new()
        {
            Shape = feet.Shape,
            Transform = feet.GlobalTransform,
            CollisionMask = player.CollisionMask
        };
        Check("TC-075", player.GetWorld2D().DirectSpaceState.IntersectShape(query).Count == 0);

        // Place the body at each approach point, then drive it using the same input as gameplay.
        player.GlobalPosition = new Vector2(160, 128);
        await Drive(tree, InputActions.MoveRight, 36);
        Check("TC-076", player.GetLastSlideCollision()?.GetCollider() == obstacles.GetNode("TreeWest")
            && player.GlobalPosition.X > 175 && player.GlobalPosition.X < 183);
        await Drive(tree, InputActions.MoveDown, 20);
        await Drive(tree, InputActions.MoveRight, 26);
        Check("TC-081", player.GlobalPosition.X > 205 && player.GlobalPosition.Y > 150);

        player.GlobalPosition = new Vector2(208, 240);
        await Drive(tree, InputActions.MoveRight, 36);
        Check("TC-077", player.GetLastSlideCollision()?.GetCollider() == obstacles.GetNode("RockSouth")
            && player.GlobalPosition.X > 220 && player.GlobalPosition.X < 231);

        player.GlobalPosition = new Vector2(397, 120);
        await Drive(tree, InputActions.MoveRight, 36);
        Check("TC-078", player.GetLastSlideCollision()?.GetCollider() == water
            && player.GlobalPosition.X > 405 && player.GlobalPosition.X < 416);

        Node boundary = environment.GetNode("MapBoundary");
        bool stoppedAtAllEdges = true;
        foreach ((Vector2 start, string action) in new[]
        {
            (new Vector2(320, 20), InputActions.MoveUp),
            (new Vector2(320, 332), InputActions.MoveDown),
            (new Vector2(20, 180), InputActions.MoveLeft),
            (new Vector2(620, 220), InputActions.MoveRight)
        })
        {
            player.GlobalPosition = start;
            await Drive(tree, action, 24);
            Vector2 point = player.GlobalPosition;
            stoppedAtAllEdges &= player.GetLastSlideCollision()?.GetCollider() == boundary
                && point.X >= 5 && point.X <= 635 && point.Y >= 3 && point.Y <= 349;
        }

        Check("TC-079", stoppedAtAllEdges);
        Vector2 grass = new(300, 250);
        player.GlobalPosition = grass;
        await Drive(tree, InputActions.MoveRight, 12);
        int grassTile = ground.GetCellAtlasCoords(ground.LocalToMap(ground.ToLocal(grass))).X;
        Check("TC-080", grassTile is 0 or 5
            && (player.GlobalPosition - grass).DistanceTo(new Vector2(16, 0)) <= 0.02f
            && player.GetSlideCollisionCount() == 0);

        Vector2 pausedAt = player.GlobalPosition;
        bool paused = game.PauseGame();
        await Drive(tree, InputActions.MoveRight, 8);
        Check("TC-082", paused && player.GlobalPosition.IsEqualApprox(pausedAt));
        bool resumed = game.ResumeGame();
        await Drive(tree, InputActions.MoveRight, 8);
        Check("TC-083", resumed && player.GlobalPosition.X > pausedAt.X + 8);

        RequireAccepted(scenes.ChangeScene(TestWorldPath));
        await WaitForScene(tree, scenes, TestWorldPath);
        Check("TC-084", tree.CurrentScene.Name == "TestWorld" && game.IsPlaying);
        Check("TC-085", !GodotObject.IsInstanceValid(world) && !GodotObject.IsInstanceValid(environment)
            && !GodotObject.IsInstanceValid(obstacles) && !GodotObject.IsInstanceValid(player));

        RequireAccepted(scenes.ChangeScene(WorldPath));
        await WaitForScene(tree, scenes, WorldPath);
        Node newWorld = tree.CurrentScene;
        TileMapLayer newGround = newWorld.GetNode<TileMapLayer>("Environment/Ground");
        TileMapLayer newWater = newWorld.GetNode<TileMapLayer>("Environment/Water");
        Check("TC-086", newGround.GetUsedCells().Count == 880 && newWater.GetUsedCells().Count == waterCount);
        PlayerController newPlayer = newWorld.GetNode<PlayerController>("Entities/Player");
        Check("TC-087", tree.Root.FindChildren("*", "", true, false).OfType<PlayerController>().Count() == 1
            && newPlayer.GlobalPosition.IsEqualApprox(spawn));
        Node newObstacles = newWorld.GetNode("Environment/Obstacles");
        Check("TC-088", newObstacles.GetChildCount() == 15
            && tree.Root.FindChildren("Obstacles", "", true, false).Count == 1);
        Check("TC-089", ReferenceEquals(game, GetNode<GameManager>("/root/GameManager"))
            && ReferenceEquals(scenes, GetNode<SceneManager>("/root/SceneManager")) && game.IsPlaying);
        string version = GameInfo.Version;
        Check("TC-090", version == "0.2.0-dev");
    }

    private static bool LoadObject(string name, Vector2 size, bool solid)
    {
        Node instance = GD.Load<PackedScene>($"res://scenes/world/objects/{name}.tscn")?.Instantiate();
        try
        {
            Sprite2D sprite = instance?.GetNodeOrNull<Sprite2D>("Sprite2D");
            return instance is Node2D && sprite?.Texture?.GetSize() == size
                && sprite.Texture.GetImage().GetPixel(0, 0).A == 0
                && ((instance is StaticBody2D) == solid)
                && (!solid || instance.GetNodeOrNull<CollisionShape2D>("CollisionShape2D")?.Shape is RectangleShape2D);
        }
        finally
        {
            instance?.Free();
        }
    }

    private static int CountObjects(Node parent, string type) =>
        parent.GetChildren().Count(node => node.SceneFilePath == $"res://scenes/world/objects/{type}.tscn");

    private async Task Frame(SceneTree tree)
    {
        await ToSignal(tree, SceneTree.SignalName.PhysicsFrame);
    }

    private async Task Drive(SceneTree tree, string action, int frames)
    {
        await Frame(tree);
        Input.ActionPress(action);
        try
        {
            for (int frame = 0; frame < frames; frame++)
            {
                await Frame(tree);
            }
        }
        finally
        {
            Input.ActionRelease(action);
        }
    }

    private async Task WaitForScene(SceneTree tree, SceneManager scenes, string path)
    {
        for (int frame = 0; frame < 120; frame++)
        {
            if (!scenes.IsTransitioning && tree.CurrentScene?.SceneFilePath == path && tree.CurrentScene.IsNodeReady())
            {
                return;
            }

            await ToSignal(tree, SceneTree.SignalName.ProcessFrame);
        }

        throw new TimeoutException($"Scene did not become ready: {path}");
    }

    private static void RequireAccepted(Error result)
    {
        if (result != Error.Ok)
        {
            throw new InvalidOperationException($"Scene request rejected: {result}");
        }
    }

    private void Check(string testCase, bool passed)
    {
        if (passed)
        {
            GD.Print($"{testCase} PASS");
        }
        else
        {
            _failures++;
            GD.PushError($"{testCase} FAIL");
        }
    }
}
