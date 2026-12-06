using System;
using System.Collections.Generic;
using Godot;

namespace PixelFantasy.Core;

public partial class SceneManager : Node
{
    public event Action<string> SceneChanging;
    public event Action<string> SceneChanged;
    public event Action<string, Error> SceneChangeFailed;

    private bool _notifying;
    private bool _awaitingSceneChanged;
    private string _pendingPath = string.Empty;
    private string _departurePath=string.Empty;
    public string ArrivalFrom=>IsTransitioning?_departurePath:string.Empty;
    private GameManager _gameManager;
    // Keep managed PackedScene references alive between visits. Instantiated scene nodes are still freed.
    private readonly Dictionary<string,PackedScene> _sceneCache=new();

    public string CurrentScenePath => GetTree().CurrentScene?.SceneFilePath ?? string.Empty;
    public bool IsTransitioning => _pendingPath.Length != 0;

    public override void _Ready()
    {
        _gameManager = GetNode<GameManager>("/root/GameManager");
        GetTree().SceneChanged += OnSceneChanged;
        AddChild(new PixelFantasy.UI.SceneArrivalFade{Name="SceneArrivalFade"});
        GD.Print("[SceneManager] Initialized.");
    }

    public override void _ExitTree()
    {
        GetTree().SceneChanged -= OnSceneChanged;
        _awaitingSceneChanged = false;
        _pendingPath = string.Empty;
        _sceneCache.Clear();
    }

    public Error ChangeScene(string scenePath)
    {
        if (_notifying)
        {
            return Error.Busy;
        }

        if (IsTransitioning)
        {
            return ReportFailure(scenePath, Error.Busy);
        }

        if (!_gameManager.IsPlaying || GetTree().Paused)
        {
            return ReportFailure(scenePath, Error.Unavailable);
        }

        if (string.IsNullOrWhiteSpace(scenePath) || !scenePath.StartsWith("res://", StringComparison.Ordinal))
        {
            return ReportFailure(scenePath, Error.InvalidParameter);
        }

        scenePath = scenePath.SimplifyPath();
        if (scenePath == CurrentScenePath)
        {
            return ReportFailure(scenePath, Error.AlreadyInUse);
        }

        if (!ResourceLoader.Exists(scenePath))
        {
            return ReportFailure(scenePath, Error.FileNotFound);
        }

        if (!_sceneCache.TryGetValue(scenePath,out PackedScene scene))
        {
            // Seasonal worlds have replaceable TileSets and stale native subresource handles on first load.
            // Preserve shared resource identity in other scenes.
            var mode=scenePath is "res://scenes/world/greenhaven.tscn" or "res://scenes/world/greenwood.tscn"?ResourceLoader.CacheMode.IgnoreDeep:ResourceLoader.CacheMode.Reuse;
            scene=ResourceLoader.Load(scenePath,"PackedScene",mode) as PackedScene;
            if(scene==null)return ReportFailure(scenePath,Error.InvalidData);
            _sceneCache.Add(scenePath,scene);
        }

        _departurePath=CurrentScenePath;
        _pendingPath = scenePath;
        Callable.From(() => ApplyChange(scene)).CallDeferred();
        return Error.Ok;
    }

    private void ApplyChange(PackedScene scene)
    {
        if (!_gameManager.IsPlaying || GetTree().Paused)
        {
            FailPending(Error.Unavailable);
            return;
        }

        string path = _pendingPath;
        GD.Print($"[SceneManager] Changing scene: {path}");
        Notify(() => SceneChanging?.Invoke(path));

        if (!_gameManager.IsPlaying || GetTree().Paused)
        {
            FailPending(Error.Unavailable);
            return;
        }

        _awaitingSceneChanged = true;
        Error result = GetTree().ChangeSceneToPacked(scene);
        if (result != Error.Ok)
        {
            FailPending(result);
        }
    }

    private void OnSceneChanged()
    {
        if (!_awaitingSceneChanged)
        {
            return;
        }

        _awaitingSceneChanged = false;
        string path = _pendingPath;
        if (CurrentScenePath != path)
        {
            FailPending(Error.Failed);
            return;
        }

        _pendingPath = string.Empty;
        GD.Print($"[SceneManager] Scene loaded: {path}");
        Notify(() => SceneChanged?.Invoke(path));
    }

    private void FailPending(Error error)
    {
        string path = _pendingPath;
        _pendingPath = string.Empty;
        _awaitingSceneChanged = false;
        ReportFailure(path, error);
    }

    private Error ReportFailure(string path, Error error)
    {
        string target = path ?? string.Empty;
        GD.Print($"[SceneManager] Scene change rejected or failed ({error}): {target}");
        Notify(() => SceneChangeFailed?.Invoke(target, error));
        return error;
    }

    private void Notify(Action callback)
    {
        _notifying = true;
        try
        {
            callback();
        }
        catch (Exception exception)
        {
            GD.PushError(exception.ToString());
        }
        finally
        {
            _notifying = false;
        }
    }
}
