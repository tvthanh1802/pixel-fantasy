using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Godot;
using PixelFantasy.Core;
using PixelFantasy.UI;

namespace PixelFantasy.Tests;

public partial class SceneManagerTest : Node
{
    private const string WorldPath = "res://scenes/world/world.tscn";
    private const string TestWorldPath = "res://scenes/world/test_world.tscn";
    private const string SwitchButtonPath = "DebugUI/Center/Panel/SwitchScene";
    private int _failures;

    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Always;
        CallDeferred(MethodName.Run);
    }

    private async void Run()
    {
        SceneTree tree = GetTree();
        try
        {
            Reparent(tree.Root);
            await RunCases(tree);
        }
        catch (Exception exception)
        {
            _failures++;
            GD.PushError(exception.ToString());
        }
        finally
        {
            tree.Quit(_failures == 0 ? 0 : 1);
        }
    }

    private async Task RunCases(SceneTree tree)
    {
        SceneManager scenes = GetNode<SceneManager>("/root/SceneManager");
        GameManager game = GetNode<GameManager>("/root/GameManager");
        Check("TC-016", scenes.GetParent() == tree.Root
            && (string)ProjectSettings.GetSetting("autoload/SceneManager") == "*res://scripts/core/SceneManager.cs");
        Check("TC-035", ReadVersion() == "0.4.0-dev");

        List<string> loaded = new();
        List<(string Path, Error Error)> failures = new();
        bool readyDuringEvents = true;
        bool clearedDuringEvents = true;
        Error reentrant = Error.Ok;

        void RecordLoaded(string path)
        {
            loaded.Add(path);
            readyDuringEvents &= tree.CurrentScene?.IsNodeReady() == true
                && tree.CurrentScene.SceneFilePath == path && scenes.CurrentScenePath == path;
            clearedDuringEvents &= !scenes.IsTransitioning;
            reentrant = scenes.ChangeScene(TestWorldPath);
        }

        void RecordFailed(string path, Error error) => failures.Add((path, error));

        scenes.SceneChanged += RecordLoaded;
        scenes.SceneChangeFailed += RecordFailed;
        try
        {
            string mainPath = (string)ProjectSettings.GetSetting("application/run/main_scene");
            if (tree.ChangeSceneToFile(mainPath) != Error.Ok)
            {
                throw new InvalidOperationException("Could not load the configured bootstrap scene.");
            }

            await WaitForScene(tree, scenes, WorldPath);
            Node firstWorld = tree.CurrentScene;
            Check("TC-018", firstWorld.Name == "World" && loaded.Count == 1
                && firstWorld.GetNodeOrNull<Marker2D>("SpawnPoints/PlayerSpawn") is not null);
            int sceneManagerCount = 0;
            foreach (Node node in tree.Root.FindChildren("*", "", true, false))
            {
                if (node is SceneManager)
                {
                    sceneManagerCount++;
                }
            }

            Check("TC-017", sceneManagerCount == 1);
            Check("TC-022", scenes.ChangeScene(null) == Error.InvalidParameter
                && scenes.ChangeScene("  ") == Error.InvalidParameter);
            Check("TC-023", scenes.ChangeScene("res://scenes/world/missing.tscn") == Error.FileNotFound);
            Check("TC-024", scenes.ChangeScene("res://icon.svg") == Error.InvalidData);
            Check("TC-025", scenes.ChangeScene(WorldPath) == Error.AlreadyInUse
                && tree.CurrentScene == firstWorld && loaded.Count == 1);

            firstWorld.GetNode<SceneDebugButton>(SwitchButtonPath)._Pressed();
            Check("TC-026", scenes.IsTransitioning
                && scenes.ChangeScene(TestWorldPath) == Error.Busy && reentrant == Error.Busy);
            bool pathWhilePending = scenes.CurrentScenePath == WorldPath && tree.CurrentScene == firstWorld;
            await WaitForScene(tree, scenes, TestWorldPath);
            Node testWorld = tree.CurrentScene;
            Check("TC-019", testWorld.Name == "TestWorld" && loaded.Count == 2);
            Check("TC-021", pathWhilePending && scenes.CurrentScenePath == testWorld.SceneFilePath);

            testWorld.GetNode<SceneDebugButton>(SwitchButtonPath)._Pressed();
            await WaitForScene(tree, scenes, WorldPath);
            Node secondWorld = tree.CurrentScene;
            Check("TC-020", secondWorld.Name == "World" && loaded.Count == 3);
            Check("TC-034", !GodotObject.IsInstanceValid(firstWorld) && !GodotObject.IsInstanceValid(testWorld)
                && tree.Root.FindChildren("World", "", false, false).Count == 1
                && tree.Root.FindChildren("TestWorld", "", false, false).Count == 0);

            Check("TC-027", game.PauseGame() && scenes.ChangeScene(TestWorldPath) == Error.Unavailable
                && game.IsPaused && tree.Paused && tree.CurrentScene == secondWorld);
            bool resumed = game.ResumeGame();
            Error accepted = scenes.ChangeScene(TestWorldPath);
            await WaitForScene(tree, scenes, TestWorldPath);
            Check("TC-028", resumed && accepted == Error.Ok && loaded.Count == 4);
            Check("TC-029", ReferenceEquals(game, GetNode<GameManager>("/root/GameManager")));
            Check("TC-030", ReferenceEquals(scenes, GetNode<SceneManager>("/root/SceneManager")));
            Check("TC-031", game.IsPlaying && !tree.Paused);
            Check("TC-032", readyDuringEvents && loaded.Count == 4
                && loaded[0] == WorldPath && loaded[1] == TestWorldPath
                && loaded[2] == WorldPath && loaded[3] == TestWorldPath);

            Node activeScene = tree.CurrentScene;
            Error pending = scenes.ChangeScene(WorldPath);
            bool pauseBeforeDispatch = game.PauseGame();
            for (int frame = 0; frame < 120 && scenes.IsTransitioning; frame++)
            {
                await ToSignal(tree, SceneTree.SignalName.ProcessFrame);
            }

            Check("TC-033", clearedDuringEvents && pending == Error.Ok && pauseBeforeDispatch
                && !scenes.IsTransitioning && tree.CurrentScene == activeScene && loaded.Count == 4
                && failures.Count == 8 && failures[^1] == (WorldPath, Error.Unavailable));
        }
        finally
        {
            scenes.SceneChanged -= RecordLoaded;
            scenes.SceneChangeFailed -= RecordFailed;
        }
    }

    private async Task WaitForScene(SceneTree tree, SceneManager scenes, string path)
    {
        for (int frame = 0; frame < 120; frame++)
        {
            if (!scenes.IsTransitioning && tree.CurrentScene?.SceneFilePath == path
                && tree.CurrentScene.IsNodeReady())
            {
                return;
            }

            await ToSignal(tree, SceneTree.SignalName.ProcessFrame);
        }

        throw new TimeoutException($"Scene did not become ready: {path}");
    }

    private static string ReadVersion() => GameInfo.Version;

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
