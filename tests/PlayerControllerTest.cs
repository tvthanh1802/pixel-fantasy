using System;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using PixelFantasy.Core;
using PixelFantasy.Player;

namespace PixelFantasy.Tests;

public partial class PlayerControllerTest : Node
{
    private const string PlayerPath = "res://scenes/player/player.tscn";
    private const string WorldPath = "res://scenes/world/world.tscn";
    private const string TestWorldPath = "res://scenes/world/test_world.tscn";
    private const int SampleFrames = 6;
    private const float DistanceTolerance = 0.01f;
    private static readonly string[] Actions =
    {
        InputActions.MoveUp, InputActions.MoveDown, InputActions.MoveLeft, InputActions.MoveRight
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
            ReleaseInput();
            if (game.IsPaused)
            {
                game.ResumeGame();
            }

            tree.Quit(_failures == 0 ? 0 : 1);
        }
    }

    private async Task RunCases(SceneTree tree, GameManager game)
    {
        Check("TC-036", Actions.All(action => InputMap.HasAction(action)));
        Check("TC-037", MatchesKeys(physical: true, Key.W, Key.S, Key.A, Key.D));
        Check("TC-038", MatchesKeys(physical: false, Key.Up, Key.Down, Key.Left, Key.Right));

        Node instance = GD.Load<PackedScene>(PlayerPath)?.Instantiate();
        PlayerController standalone = instance as PlayerController;
        if (standalone is null)
        {
            instance?.Free();
            throw new InvalidOperationException("Could not instantiate PlayerController.");
        }

        Check("TC-039", standalone.SceneFilePath == PlayerPath);
        Check("TC-040", instance is CharacterBody2D body
            && body.MotionMode == CharacterBody2D.MotionModeEnum.Floating);
        AnimatedSprite2D sprite = standalone.GetNodeOrNull<AnimatedSprite2D>("AnimatedSprite2D");
        Texture2D firstFrame = sprite?.SpriteFrames?.GetFrameTexture("idle_down", 0);
        CollisionShape2D collision = standalone.GetNodeOrNull<CollisionShape2D>("CollisionShape2D");
        Check("TC-041", firstFrame?.GetSize() == new Vector2(32, 32)
            && sprite.IsVisible() && standalone.TextureFilter == CanvasItem.TextureFilterEnum.Nearest
            && firstFrame.GetImage().GetPixel(0, 0).A == 0.0f
            && collision?.Shape is RectangleShape2D feet && feet.Size.X > 0 && feet.Size.Y > 0
            && !collision.Disabled);
        standalone.Free();

        SceneManager scenes = GetNode<SceneManager>("/root/SceneManager");
        string mainPath = (string)ProjectSettings.GetSetting("application/run/main_scene");
        RequireAccepted(tree.ChangeSceneToFile(mainPath));
        await WaitForScene(tree, scenes, WorldPath);

        Node world = tree.CurrentScene;
        PlayerController player = world.GetNode<PlayerController>("Entities/Player");
        Marker2D spawn = world.GetNode<Marker2D>("SpawnPoints/PlayerSpawn");
        Check("TC-054", player.GlobalPosition.IsEqualApprox(spawn.GlobalPosition)
            && tree.Root.GetVisibleRect().HasPoint(player.GlobalPosition));
        Check("TC-055", CountPlayers(tree.Root) == 1 && player.GetParent().Name == "Entities");
        Check("TC-059", world.IsNodeReady() && player.IsNodeReady() && game.IsPlaying);
        string version = GameInfo.Version;
        Check("TC-060", version == "0.4.0-dev");

        bool initiallyDown = player.FacingDirection == Vector2.Down && !player.IsMoving;
        Vector2 up = await Move(tree, player, InputActions.MoveUp);
        Vector2 down = await Move(tree, player, InputActions.MoveDown);
        Vector2 left = await Move(tree, player, InputActions.MoveLeft);
        Vector2 right = await Move(tree, player, InputActions.MoveRight);
        Check("TC-042", Along(up, Vector2.Up));
        Check("TC-043", Along(down, Vector2.Down));
        Check("TC-044", Along(left, Vector2.Left));
        Check("TC-045", Along(right, Vector2.Right) && SameDistance(right.Length(), player.MoveSpeed * SampleFrames / Engine.PhysicsTicksPerSecond));

        Vector2 diagonal = await Move(tree, player, InputActions.MoveUp, InputActions.MoveRight);
        Vector2 facing = new Vector2(1, -1).Normalized();
        Check("TC-046", Along(diagonal, facing));

        bool allDiagonalsMatch = true;
        foreach ((string vertical, string horizontal, Vector2 direction) in new[]
        {
            (InputActions.MoveUp, InputActions.MoveLeft, new Vector2(-1, -1)),
            (InputActions.MoveDown, InputActions.MoveRight, new Vector2(1, 1)),
            (InputActions.MoveDown, InputActions.MoveLeft, new Vector2(-1, 1))
        })
        {
            Vector2 displacement = await Move(tree, player, vertical, horizontal);
            allDiagonalsMatch &= Along(displacement, direction.Normalized())
                && SameDistance(displacement.Length(), right.Length());
        }

        Check("TC-047", allDiagonalsMatch && SameDistance(diagonal.Length(), right.Length()));
        Check("TC-049", initiallyDown && player.IsMoving
            && player.FacingDirection.IsEqualApprox(new Vector2(-1, 1).Normalized()));
        facing = player.FacingDirection;
        Vector2 released = player.Position;
        await PhysicsFrames(tree, SampleFrames);
        Check("TC-048", player.Position.IsEqualApprox(released) && !player.IsMoving && player.Velocity.IsZeroApprox());
        Check("TC-050", player.FacingDirection.IsEqualApprox(facing));

        float originalSpeed = player.MoveSpeed;
        player.MoveSpeed = originalSpeed / 2;
        player.MoveSpeed = -1;
        player.MoveSpeed = float.NaN;
        player.MoveSpeed = float.PositiveInfinity;
        Vector2 slower = await Move(tree, player, InputActions.MoveRight);
        Check("TC-051", originalSpeed == 80.0f && SameDistance(slower.Length(), right.Length() / 2));
        player.MoveSpeed = originalSpeed;

        Input.ActionPress(InputActions.MoveRight);
        await PhysicsFrames(tree, 2);
        bool paused = game.PauseGame();
        Vector2 pausedAt = player.Position;
        await PhysicsFrames(tree, SampleFrames);
        Check("TC-052", paused && !player.CanProcess() && player.Position.IsEqualApprox(pausedAt)
            && player.Velocity.IsZeroApprox() && !player.IsMoving);
        Input.ActionRelease(InputActions.MoveRight);
        Input.ActionPress(InputActions.MoveLeft);
        bool resumed = game.ResumeGame();
        await PhysicsFrames(tree, SampleFrames);
        Check("TC-053", resumed && Along(player.Position - pausedAt, Vector2.Left));
        ReleaseInput();

        RequireAccepted(scenes.ChangeScene(TestWorldPath));
        await WaitForScene(tree, scenes, TestWorldPath);
        Check("TC-056", !GodotObject.IsInstanceValid(player) && CountPlayers(tree.Root) == 0);

        RequireAccepted(scenes.ChangeScene(WorldPath));
        await WaitForScene(tree, scenes, WorldPath);
        Node newWorld = tree.CurrentScene;
        PlayerController newPlayer = newWorld.GetNode<PlayerController>("Entities/Player");
        Marker2D newSpawn = newWorld.GetNode<Marker2D>("SpawnPoints/PlayerSpawn");
        Check("TC-057", !ReferenceEquals(newPlayer, player) && CountPlayers(tree.Root) == 1
            && newPlayer.GlobalPosition.IsEqualApprox(newSpawn.GlobalPosition) && game.IsPlaying);
        Check("TC-058", ReferenceEquals(game, GetNode<GameManager>("/root/GameManager"))
            && ReferenceEquals(scenes, GetNode<SceneManager>("/root/SceneManager")));
    }

    private static bool MatchesKeys(bool physical, params Key[] keys)
    {
        for (int index = 0; index < Actions.Length; index++)
        {
            Key key = keys[index];
            if (!InputMap.ActionGetEvents(Actions[index]).OfType<InputEventKey>().Any(input =>
                physical ? input.PhysicalKeycode == key : input.Keycode == key))
            {
                return false;
            }
        }

        return true;
    }

    private static bool SameDistance(float actual, float expected) =>
        Mathf.Abs(actual - expected) <= DistanceTolerance;

    private static bool Along(Vector2 displacement, Vector2 direction) =>
        displacement.Length() > 0.1f && displacement.Normalized().IsEqualApprox(direction);

    private static int CountPlayers(Node root) =>
        root.FindChildren("*", "", true, false).OfType<PlayerController>().Count();

    private async Task<Vector2> Move(SceneTree tree, PlayerController player, params string[] actions)
    {
        await PhysicsFrames(tree, 1);
        Vector2 start = player.Position;
        foreach (string action in actions)
        {
            Input.ActionPress(action);
        }

        try
        {
            await PhysicsFrames(tree, SampleFrames);
            return player.Position - start;
        }
        finally
        {
            ReleaseInput();
        }
    }

    private async Task PhysicsFrames(SceneTree tree, int frames)
    {
        for (int frame = 0; frame < frames; frame++)
        {
            await ToSignal(tree, SceneTree.SignalName.PhysicsFrame);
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

    private static void RequireAccepted(Error error)
    {
        if (error != Error.Ok)
        {
            throw new InvalidOperationException($"Scene request rejected: {error}");
        }
    }

    private static void ReleaseInput()
    {
        foreach (string action in Actions)
        {
            Input.ActionRelease(action);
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
