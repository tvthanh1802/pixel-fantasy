using System;
using System.Threading.Tasks;
using Godot;
using PixelFantasy.Core;
using PixelFantasy.Player;

namespace PixelFantasy.Tests;

public partial class Week02VisualTest : Node
{
    private const string WorldPath = "res://scenes/world/world.tscn";
    private const string PlaygroundPath = "res://scenes/world/art_playground.tscn";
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
            Input.ActionRelease(InputActions.MoveLeft);
            Input.ActionRelease(InputActions.MoveRight);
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
        SpriteFrames frames = GD.Load<SpriteFrames>("res://resources/player/wanderer_frames.tres");
        Check("TC-111", frames is not null && frames.GetAnimationNames().Length == 16);
        bool allFramesValid = true;
        foreach (string mode in new[] { "idle", "walk" })
        {
            foreach (string direction in new[] { "down", "left", "right", "up" })
            {
                string name = $"{mode}_{direction}";
                allFramesValid &= frames.HasAnimation(name) && frames.GetFrameCount(name) == 4
                    && frames.GetAnimationLoopMode(name) == SpriteFrames.LoopMode.Linear && frames.GetAnimationSpeed(name) == (mode == "idle" ? 4 : 8);
                for (int i = 0; i < 4; i++)
                {
                    Texture2D texture = frames.GetFrameTexture(name, i);
                    allFramesValid &= texture?.GetSize() == new Vector2(32, 32)
                        && texture.GetImage().GetPixel(0, 0).A == 0;
                }
            }
        }

        Check("TC-112", allFramesValid);
        Check("TC-113", PlayerAnimation.ResolveAnimation(Vector2.Zero, false) == "idle_down");
        Check("TC-114", PlayerAnimation.ResolveAnimation(Vector2.Left, true) == "walk_left");
        Check("TC-115", PlayerAnimation.ResolveAnimation(Vector2.Right, true) == "walk_right");
        Check("TC-116", PlayerAnimation.ResolveAnimation(Vector2.Up, true) == "walk_up");
        Check("TC-117", PlayerAnimation.ResolveAnimation(Vector2.Down, true) == "walk_down");
        Check("TC-118", PlayerAnimation.ResolveAnimation(Vector2.One.Normalized(), true) == "walk_down_right"
            && PlayerAnimation.ResolveAnimation(new Vector2(-1, -1).Normalized(), false) == "idle_up_left");

        SceneManager scenes = GetNode<SceneManager>("/root/SceneManager");
        if (tree.ChangeSceneToFile("res://scenes/main/main.tscn") != Error.Ok)
        {
            throw new InvalidOperationException("Cannot load bootstrap.");
        }

        await WaitForScene(tree, scenes, WorldPath);
        PlayerController player = tree.CurrentScene.GetNode<PlayerController>("Entities/Player");
        PlayerAnimation sprite = player.GetNode<PlayerAnimation>("AnimatedSprite2D");
        Camera2D camera = player.GetNode<Camera2D>("Camera2D");
        var pixelCamera=camera.GetNode<CameraLookAhead>("CameraLookAhead");
        Check("TC-V76-PIXEL-01",ProjectSettings.GetSetting("rendering/textures/canvas_textures/default_texture_filter").AsInt32()==0
            && ProjectSettings.GetSetting("rendering/2d/snap/snap_2d_transforms_to_pixel").AsBool()
            && !ProjectSettings.GetSetting("rendering/2d/snap/snap_2d_vertices_to_pixel").AsBool());
        Check("TC-V76-PIXEL-02",ProjectSettings.GetSetting("display/window/size/viewport_width").AsInt32()==640
            && ProjectSettings.GetSetting("display/window/size/viewport_height").AsInt32()==360
            && ProjectSettings.GetSetting("display/window/stretch/mode").AsString()=="canvas_items"
            && ProjectSettings.GetSetting("display/window/stretch/aspect").AsString()=="keep"
            && ProjectSettings.GetSetting("display/window/stretch/scale_mode").AsString()=="integer");
        Check("TC-V76-PIXEL-03",camera.TopLevel&&!camera.PositionSmoothingEnabled&&camera.ProcessCallback==Camera2D.Camera2DProcessCallback.Idle
            && (int)camera.PhysicsInterpolationMode==2 && pixelCamera.ProcessPriority>player.ProcessPriority);
        Check("TC-V76-PIXEL-04",CameraLookAhead.SnapPosition(new Vector2(123.4f,56.8f),new Vector2(.3f,-.2f))==new Vector2(124,57));
        Check("TC-119", sprite.Animation == "idle_down" && sprite.IsPlaying()
            && sprite.Position == new Vector2(0, -14) && player.TextureFilter == CanvasItem.TextureFilterEnum.Nearest);
        Check("TC-120", camera.Enabled && tree.Root.GetCamera2D() == camera && camera.Zoom == new Vector2(2, 2));
        Check("TC-121", camera.LimitLeft == 0 && camera.LimitRight == 640
            && camera.LimitTop == 0 && camera.LimitBottom == 352);

        Input.ActionPress(InputActions.MoveRight);
        await PhysicsFrames(tree, 4);
        Check("TC-122", sprite.Animation == "walk_right" && player.IsMoving);
        await PhysicsFrames(tree, 12);
        Check("TC-V76-PIXEL-06",camera.GlobalPosition==camera.GlobalPosition.Round());
        Check("TC-123", sprite.Frame != 0 || sprite.FrameProgress > 0.0f);
        Input.ActionRelease(InputActions.MoveRight);
        await PhysicsFrames(tree, 4);
        Check("TC-124", sprite.Animation == "idle_right" && !player.IsMoving);

        Input.ActionPress(InputActions.MoveUp);
        Input.ActionPress(InputActions.MoveLeft);
        await PhysicsFrames(tree, 4);
        Check("TC-125", sprite.Animation == "walk_up_left");
        Check("TC-126", game.PauseGame());
        int pausedFrame = sprite.Frame;
        float pausedProgress = sprite.FrameProgress;
        Vector2 pausedPosition = player.GlobalPosition;
        await PhysicsFrames(tree, 12);
        Check("TC-127", sprite.Frame == pausedFrame && Mathf.IsEqualApprox(sprite.FrameProgress, pausedProgress)
            && player.GlobalPosition.IsEqualApprox(pausedPosition));
        Input.ActionRelease(InputActions.MoveUp);
        Input.ActionRelease(InputActions.MoveLeft);
        game.ResumeGame();
        await PhysicsFrames(tree, 4);
        Check("TC-128", sprite.Animation == "idle_up_left");
        // Teleport without altering player physics; snap camera explicitly before scroll.
        player.GlobalPosition = new Vector2(300.25f,170.75f);
        Vector2 fractionalPlayer=player.GlobalPosition;
        pixelCamera.SyncCamera();
        Check("TC-V76-PIXEL-05", camera.GlobalPosition==camera.GlobalPosition.Round()
            && player.GlobalPosition==fractionalPlayer);
        player.GlobalPosition = new Vector2(10, 10);
        pixelCamera.SyncCamera();
        Vector2 topLeft = camera.GetScreenCenterPosition();
        player.GlobalPosition = new Vector2(630, 342);
        pixelCamera.SyncCamera();
        Vector2 bottomRight = camera.GetScreenCenterPosition();
        Check("TC-129", topLeft.IsEqualApprox(new Vector2(160, 90))
            && bottomRight.IsEqualApprox(new Vector2(480, 262)));

        if (scenes.ChangeScene(PlaygroundPath) != Error.Ok)
        {
            throw new InvalidOperationException("Cannot load Art Playground.");
        }

        await WaitForScene(tree, scenes, PlaygroundPath);
        PlayerController sample = tree.CurrentScene.GetNode<PlayerController>("Entities/Player");
        Check("TC-130", !GodotObject.IsInstanceValid(player)
            && tree.Root.GetCamera2D() == sample.GetNode<Camera2D>("Camera2D")
            && tree.CurrentScene.GetNodeOrNull<CanvasModulate>("EveningTone") is not null);
        if (scenes.ChangeScene(WorldPath) != Error.Ok)
        {
            throw new InvalidOperationException("Cannot return from Art Playground.");
        }

        await WaitForScene(tree, scenes, WorldPath);
        Check("TC-131", !GodotObject.IsInstanceValid(sample)
            && tree.Root.GetCamera2D() == tree.CurrentScene.GetNode<Camera2D>("Entities/Player/Camera2D"));
    }

    private static async Task PhysicsFrames(SceneTree tree, int count)
    {
        for (int i = 0; i < count; i++)
        {
            await tree.ToSignal(tree, SceneTree.SignalName.PhysicsFrame);
        }
        await tree.ToSignal(tree, SceneTree.SignalName.ProcessFrame);
    }

    private static async Task WaitForScene(SceneTree tree, SceneManager manager, string path)
    {
        for (int i = 0; i < 240; i++)
        {
            if (!manager.IsTransitioning && tree.CurrentScene?.SceneFilePath == path)
            {
                return;
            }
            await tree.ToSignal(tree, SceneTree.SignalName.ProcessFrame);
        }
        throw new TimeoutException($"Scene did not load: {path}");
    }

    private void Check(string id, bool condition)
    {
        if (!condition)
        {
            _failures++;
        }

        GD.Print($"{id}: {(condition ? "PASS" : "FAIL")}");
    }
}
