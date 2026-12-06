using System;
using Godot;

namespace PixelFantasy.Core;

public partial class GameManager : Node
{
    public event Action<GameState, GameState> StateChanged;

    public GameState CurrentState { get; private set; } = GameState.Initializing;
    public bool IsPlaying => CurrentState == GameState.Playing;
    public bool IsPaused => CurrentState == GameState.Paused;

    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Always;
        if (Array.IndexOf(OS.GetCmdlineUserArgs(), "--qa-telemetry") >= 0)
            AddChild(new QaTelemetry { Name = "QaTelemetry" });
        AddChild(new PixelFantasy.UI.ButtonFeedback{Name="ButtonFeedback"});
        GD.Print("[GameManager] Initialized.");
        GD.Print($"[{GameInfo.Name}] Game initialized.");
        GD.Print($"[{GameInfo.Name}] Version: {GameInfo.Version}");
    }

    public bool StartGame() => TryTransition(GameState.Initializing, GameState.Playing);
    public bool PauseGame() => TryTransition(GameState.Playing, GameState.Paused);
    public bool ResumeGame() => TryTransition(GameState.Paused, GameState.Playing);

    private bool TryTransition(GameState requiredState, GameState nextState)
    {
        if (CurrentState != requiredState || !IsInsideTree())
        {
            return false;
        }

        GameState previousState = CurrentState;
        CurrentState = nextState;
        GetTree().Paused = IsPaused;

        GD.Print($"[GameManager] State: {previousState} -> {CurrentState}");
        StateChanged?.Invoke(previousState, CurrentState);
        return true;
    }
}
