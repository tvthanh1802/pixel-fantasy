using System;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using PixelFantasy.Core;
using PixelFantasy.Player;
using PixelFantasy.UI;

namespace PixelFantasy.Tests;

public partial class Week01IntegrationTest : Node
{
    private const string WorldPath = "res://scenes/world/world.tscn";
    private const string TestWorldPath = "res://scenes/world/test_world.tscn";
    private const string SwitchButtonPath = "DebugUI/Center/Panel/SwitchScene";
    private const int RoundTrips = 10;
    private static readonly string[] MovementActions =
    {
        InputActions.MoveLeft, InputActions.MoveRight, InputActions.MoveUp, InputActions.MoveDown
    };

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
            RestoreInputAndPause(game);
            // Dispose the active scene before Godot/.NET resource finalization.
            if(tree.CurrentScene is Node current&&current!=this)
            {
                tree.CurrentScene=null;current.QueueFree();
                await ToSignal(tree,SceneTree.SignalName.ProcessFrame);
                await ToSignal(tree,SceneTree.SignalName.ProcessFrame);
            }
            // Release wrappers from the twenty scene transitions while engine is still alive.
            GC.Collect();GC.WaitForPendingFinalizers();GC.Collect();
            await ToSignal(tree,SceneTree.SignalName.ProcessFrame);
            tree.Quit(_failures == 0 ? 0 : 1);
        }
    }

    private async Task RunCases(SceneTree tree, GameManager game)
    {
        SceneManager scenes = GetNode<SceneManager>("/root/SceneManager");
        int stateChanges = 0;
        string loadedPath = string.Empty;
        void RecordState(GameState previous, GameState current) => stateChanges++;
        void RecordScene(string path) => loadedPath = path;

        game.StateChanged += RecordState;
        scenes.SceneChanged += RecordScene;
        try
        {
            string mainPath = "res://scenes/main/main.tscn";
            Error startup = tree.ChangeSceneToFile(mainPath);
            if (startup != Error.Ok)
            {
                throw new InvalidOperationException($"Main scene request failed: {startup}");
            }

            await WaitForScene(tree, scenes, WorldPath);
            Node world = tree.CurrentScene;
            PlayerController player = world.GetNode<PlayerController>("Entities/Player");
            Check("TC-091", game.IsPlaying && stateChanges == 1 && !tree.Paused);
            Check("TC-092", Count<GameManager>(tree.Root) == 1 && game.GetParent() == tree.Root);
            Check("TC-093", Count<SceneManager>(tree.Root) == 1 && scenes.GetParent() == tree.Root);
            Check("TC-094", loadedPath == WorldPath && world.SceneFilePath == WorldPath);
            Check("TC-095", world.GetNode<TileMapLayer>("Environment/Ground").GetUsedCells().Count == 880
                && world.GetNode<TileMapLayer>("Environment/Water").GetUsedCells().Count > 0
                && world.GetNode("Environment/Obstacles").GetChildCount() == 15
                && player.GetNode<AnimatedSprite2D>("AnimatedSprite2D").SpriteFrames is not null);
            Check("TC-096", player.IsNodeReady() && AtSpawn(world, player) && Count<PlayerController>(tree.Root) == 1);

            Vector2 spawn = player.GlobalPosition;
            await Drive(tree, InputActions.MoveRight, 12);
            Check("TC-097", player.GlobalPosition.DistanceTo(spawn + new Vector2(16, 0)) < 0.02f);
            player.GlobalPosition = new Vector2(160, 128);
            await Drive(tree, InputActions.MoveRight, 36);
            Check("TC-098", player.GetLastSlideCollision()?.GetCollider() == world.GetNode("Environment/Obstacles/TreeWest")
                && player.GlobalPosition.X is > 175 and < 183);
            player.GlobalPosition = new Vector2(20, 180);
            await Drive(tree, InputActions.MoveLeft, 24);
            Check("TC-099", player.GetLastSlideCollision()?.GetCollider() == world.GetNode("Environment/MapBoundary")
                && player.GlobalPosition.X is >= 5 and < 6);

            bool paused = game.PauseGame();
            Vector2 pausedPosition = player.GlobalPosition;
            await Drive(tree, InputActions.MoveRight, 8);
            Check("TC-100", paused && tree.Paused && player.GlobalPosition.IsEqualApprox(pausedPosition));
            bool resumed = game.ResumeGame();
            await Drive(tree, InputActions.MoveRight, 8);
            Check("TC-101", resumed && !tree.Paused && player.GlobalPosition.X > pausedPosition.X + 8);

            bool instancesStable = true;
            bool scenesReleased = true;
            bool stateStable = true;
            bool productionScenesClean = HasOnlyProductionNodes(world);
            int completedTrips = 0;
            for (int trip = 0; trip < RoundTrips; trip++)
            {
                world.GetNode<SceneDebugButton>(SwitchButtonPath)._Pressed();
                await WaitForScene(tree, scenes, TestWorldPath);
                Node testWorld = tree.CurrentScene;
                bool cleanTestWorld = !GodotObject.IsInstanceValid(world) && !GodotObject.IsInstanceValid(player)
                    && Count<PlayerController>(tree.Root) == 0 && Count<PixelFantasy.World.World>(tree.Root) == 0;
                scenesReleased &= cleanTestWorld;
                instancesStable &= ManagersMatch(game, scenes);
                stateStable &= game.IsPlaying && !tree.Paused;
                productionScenesClean &= HasOnlyProductionNodes(testWorld);
                if (trip == 0)
                {
                    Check("TC-102", loadedPath == TestWorldPath && cleanTestWorld);
                }

                testWorld.GetNode<SceneDebugButton>(SwitchButtonPath)._Pressed();
                await WaitForScene(tree, scenes, WorldPath);
                world = tree.CurrentScene;
                player = world.GetNode<PlayerController>("Entities/Player");
                bool cleanWorld = !GodotObject.IsInstanceValid(testWorld)
                    && Count<PlayerController>(tree.Root) == 1 && Count<PixelFantasy.World.World>(tree.Root) == 1
                    && AtSpawn(world, player);
                scenesReleased &= cleanWorld;
                instancesStable &= ManagersMatch(game, scenes);
                stateStable &= game.IsPlaying && !tree.Paused;
                productionScenesClean &= HasOnlyProductionNodes(world);
                if (trip == 0)
                {
                    Check("TC-103", loadedPath == WorldPath && cleanWorld);
                }

                completedTrips++;
            }

            Check("TC-104", completedTrips == RoundTrips && !scenes.IsTransitioning);
            Check("TC-105", scenesReleased);
            Check("TC-106", instancesStable);
            Check("TC-107", stateStable && stateChanges == 3);
            RestoreInputAndPause(game);
            Check("TC-108", MovementActions.All(action => !Input.IsActionPressed(action))
                && !tree.Paused && game.IsPlaying);
            Check("TC-109", productionScenesClean && GetParent() == tree.Root
                && !ProjectSettings.HasSetting("autoload/Week01IntegrationTest"));
            string version = GameInfo.Version;
            Check("TC-110", version == "6.0.0-alpha");
            GD.Print($"[Week01Integration] Round trips: {completedTrips}; transitions: {completedTrips * 2}.");
        }
        finally
        {
            game.StateChanged -= RecordState;
            scenes.SceneChanged -= RecordScene;
        }
    }

    private bool ManagersMatch(GameManager game, SceneManager scenes) =>
        ReferenceEquals(game, GetNode<GameManager>("/root/GameManager"))
        && ReferenceEquals(scenes, GetNode<SceneManager>("/root/SceneManager"))
        && Count<GameManager>(GetTree().Root) == 1 && Count<SceneManager>(GetTree().Root) == 1;

    private static bool HasOnlyProductionNodes(Node scene) =>
        !scene.SceneFilePath.StartsWith("res://tests/", StringComparison.Ordinal)
        && scene.FindChildren("*", "", true, false).All(node =>
            !node.SceneFilePath.StartsWith("res://tests/", StringComparison.Ordinal)
            && !(node.GetType().Namespace ?? string.Empty).StartsWith("PixelFantasy.Tests", StringComparison.Ordinal));

    private static bool AtSpawn(Node world, PlayerController player) =>
        player.GlobalPosition.IsEqualApprox(world.GetNode<Marker2D>("SpawnPoints/PlayerSpawn").GlobalPosition);

    private static int Count<T>(Node root) where T : Node =>
        root.FindChildren("*", "", true, false).OfType<T>().Count();

    private async Task Drive(SceneTree tree, string action, int frames)
    {
        await ToSignal(tree, SceneTree.SignalName.PhysicsFrame);
        Input.ActionPress(action);
        try
        {
            for (int frame = 0; frame < frames; frame++)
            {
                await ToSignal(tree, SceneTree.SignalName.PhysicsFrame);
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

    private static void RestoreInputAndPause(GameManager game)
    {
        foreach (string action in MovementActions)
        {
            Input.ActionRelease(action);
        }

        if (game.IsPaused)
        {
            game.ResumeGame();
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
