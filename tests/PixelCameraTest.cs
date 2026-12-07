using Godot;
using PixelFantasy.Player;

namespace PixelFantasy.Tests;

public partial class PixelCameraTest : Node
{
    private int _errors;
    private void Check(string id, bool passed)
    {
        GD.Print($"TC-V71-CAMERA-{id}: {(passed ? "PASS" : "FAIL")}");
        if (!passed) _errors++;
    }

    public override void _Ready()
    {
        Check("nearest", (int)ProjectSettings.GetSetting("rendering/textures/canvas_textures/default_texture_filter") == 0);
        Check("snap", (bool)ProjectSettings.GetSetting("rendering/2d/snap/snap_2d_transforms_to_pixel") &&
            !(bool)ProjectSettings.GetSetting("rendering/2d/snap/snap_2d_vertices_to_pixel"));
        Check("viewport", (int)ProjectSettings.GetSetting("display/window/size/viewport_width") == 640 &&
            (int)ProjectSettings.GetSetting("display/window/size/viewport_height") == 360);
        Check("stretch", (string)ProjectSettings.GetSetting("display/window/stretch/mode") == "canvas_items" &&
            (string)ProjectSettings.GetSetting("display/window/stretch/aspect") == "keep" &&
            (string)ProjectSettings.GetSetting("display/window/stretch/scale_mode") == "integer");
        Check("positive", CameraLookAhead.PixelTarget(new Vector2(31.2f, 18.7f), new Vector2(4, -2)) == new Vector2(35, 17));
        Check("negative", CameraLookAhead.PixelTarget(new Vector2(-31.2f, -18.7f), Vector2.Zero) == new Vector2(-31, -19));
        var parent = new Node2D { Position = new Vector2(10.2f, 20.3f) };
        AddChild(parent);
        var player = GD.Load<PackedScene>("res://scenes/player/player.tscn").Instantiate<PlayerController>();
        player.Position = new Vector2(200.4f, 180.4f);
        parent.AddChild(player);
        var camera = player.GetNode<Camera2D>("Camera2D");
        camera.Enabled = true;
        camera.MakeCurrent();
        var look = new CameraLookAhead();
        camera.AddChild(look);
        Check("idle", camera.ProcessCallback == Camera2D.Camera2DProcessCallback.Idle &&
            camera.TopLevel && !camera.PositionSmoothingEnabled && look.ProcessPriority > player.ProcessPriority);
        bool aligned = true;
        for (int tick = 0; tick < 120; tick++)
        {
            Vector2 previousCamera = camera.GlobalPosition;
            player.GlobalPosition += new Vector2(1.333333f, .75f);
            aligned &= camera.GlobalPosition.IsEqualApprox(previousCamera);
            Vector2 before = player.GlobalPosition;
            look._Process(1.0 / 60.0);
            aligned &= camera.GlobalPosition.IsEqualApprox(camera.GlobalPosition.Round()) &&
                camera.GlobalPosition.IsEqualApprox(CameraLookAhead.PixelTarget(before, look.Lead)) &&
                player.GlobalPosition.IsEqualApprox(before) && camera.Offset == Vector2.Zero;
        }
        Check("fractional-parent-and-motion", aligned);
        Check("player-filter", player.GetNode<PlayerAnimation>("AnimatedSprite2D").TextureFilter == CanvasItem.TextureFilterEnum.Nearest);
        var sprite = player.GetNode<PlayerAnimation>("AnimatedSprite2D");
        Vector2 anchor = sprite.Position;
        bool pivotAligned = true;
        foreach (var action in System.Enum.GetValues<CharacterAction>())
        {
            sprite.PlayAction(Vector2.Right, action, .4f);
            sprite._Process(.1);
            pivotAligned &= sprite.Position == anchor;
        }
        Check("action-pivot", pivotAligned);
        var gear = sprite.GetNode<Sprite2D>("HeldGear");
        var pose = sprite.GetNode<Sprite2D>("ActionPoseArt");
        sprite._Process(1);
        var icon = GD.Load<Texture2D>("res://assets/sprites/ui/inventory/aether_lantern.png");
        sprite.SetHeldGear(icon);
        Check("gear-idle-pixel-scale", icon != null && gear.Visible && gear.Scale * camera.Zoom == Vector2.One);
        sprite.PlayAction(Vector2.Right, CharacterAction.Attack, .4f);
        sprite.SetHeldGear(icon); // HUD refresh cannot expose a duplicate tool.
        Check("gear-attack-hidden", pose.Visible && !gear.Visible);
        sprite._Process(1);
        Check("gear-attack-restored", !pose.Visible && gear.Visible);
        player.BeginDodge();
        sprite._Process(.01);
        sprite.SetHeldGear(icon);
        Check("gear-dodge-hidden", pose.Visible && !gear.Visible);
        sprite.SetHeldGear(null);
        Check("gear-cleared", !gear.Visible && gear.Texture == null);
        GetTree().Quit(_errors == 0 ? 0 : 1);
    }
}
