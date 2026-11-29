using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Godot;
using PixelFantasy.Core;

namespace PixelFantasy.Tests;

public partial class GameManagerTest : Node
{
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
        GameManager manager = GetNode<GameManager>("/root/GameManager");
        List<(GameState Previous, GameState Current)> changes = new();
        bool synchronizedDuringEvents = true;

        void Observe(GameState previous, GameState current)
        {
            changes.Add((previous, current));
            synchronizedDuringEvents &= current == manager.CurrentState
                && tree.Paused == (current == GameState.Paused);
        }

        manager.StateChanged += Observe;
        try
        {
            Check("TC-001", manager.CurrentState == GameState.Initializing);
            Check("TC-005", !manager.PauseGame() && manager.CurrentState == GameState.Initializing && changes.Count == 0);
            Check("TC-006", !manager.ResumeGame() && manager.CurrentState == GameState.Initializing && changes.Count == 0);
            Check("TC-014", ReadVersion() == "0.0.5-dev");

            string mainScenePath = (string)ProjectSettings.GetSetting("application/run/main_scene");
            if (tree.ChangeSceneToFile(mainScenePath) != Error.Ok)
            {
                throw new InvalidOperationException("Could not load the configured bootstrap scene.");
            }

            const string worldPath = "res://scenes/world/world.tscn";
            SceneManager scenes = GetNode<SceneManager>("/root/SceneManager");
            for (int frame = 0; frame < 120 && scenes.CurrentScenePath != worldPath; frame++)
            {
                await ToSignal(tree, SceneTree.SignalName.ProcessFrame);
            }

            Check("TC-002", manager.IsPlaying && changes.Count == 1
                && changes[0] == (GameState.Initializing, GameState.Playing));
            int managerCount = 0;
            foreach (Node node in tree.Root.FindChildren("*", "", true, false))
            {
                if (node is GameManager)
                {
                    managerCount++;
                }
            }

            Check("TC-013", managerCount == 1 && manager.GetParent() == tree.Root);
            Check("TC-015", scenes.CurrentScenePath == worldPath && tree.CurrentScene.IsNodeReady() && !scenes.IsTransitioning && manager.IsPlaying);
            Check("TC-007", !manager.StartGame() && manager.IsPlaying && changes.Count == 1);

            Check("TC-003", manager.PauseGame() && manager.IsPaused && tree.Paused);
            Check("TC-008", !manager.PauseGame() && manager.IsPaused && changes.Count == 2);
            GD.Print($"Paused={tree.Paused}, harness={CanProcess()} ({ProcessMode}), manager={manager.CanProcess()} ({manager.ProcessMode})");
            Check("TC-012", tree.Paused && CanProcess() && manager.CanProcess()
                && manager.ProcessMode == ProcessModeEnum.Always);
            bool rejectedStartWhilePaused = !manager.StartGame() && manager.IsPaused;

            Check("TC-004", manager.ResumeGame() && manager.IsPlaying && !tree.Paused);
            Check("TC-009", !manager.ResumeGame() && manager.IsPlaying && changes.Count == 3);
            Check("TC-010", changes.Count == 3
                && changes[0] == (GameState.Initializing, GameState.Playing)
                && changes[1] == (GameState.Playing, GameState.Paused)
                && changes[2] == (GameState.Paused, GameState.Playing));
            Check("TC-011", synchronizedDuringEvents && rejectedStartWhilePaused && !tree.Paused);
        }
        finally
        {
            manager.StateChanged -= Observe;
        }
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
