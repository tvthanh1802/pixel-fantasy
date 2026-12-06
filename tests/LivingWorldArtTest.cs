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
            var art = world.GetNode<LivingWorldArt>("LivingWorldArt");
            Check(art.SmokeCount == 6 && art.WindowCount == 2 && art.FoliageCount > 10 && art.DetailCount > 20, "authored world decorations");
            var treeBody = world.Entities.GetNode<Node2D>("OakWest");
            var sprite = treeBody.GetNode<Sprite2D>("Sprite2D");
            Vector2 anchor = treeBody.Position;
            art._Process(.7);
            Check(treeBody.Position == anchor && Mathf.Abs(sprite.Position.X) <= 1, "sway preserves collision anchor");
            var prefs = tree.Root.GetNode<PreferenceSession>("PreferenceSession");
            string oldPath = prefs.ActivePath;
            var old = prefs.Current;
            prefs.ActivePath = "user://ai05_test_preferences.json";
            try
            {
                prefs.TryCommit(old with { ReducedMotion = true });
                art._Process(.2);
                Check(!world.Entities.GetNode<Sprite2D>("Cottage/Smoke0").Visible && sprite.Position.X == 0, "reduced motion");
            }
            finally
            {
                prefs.TryCommit(old);
                prefs.ActivePath = oldPath;
                System.IO.File.Delete(ProjectSettings.GlobalizePath("user://ai05_test_preferences.json"));
            }
            Check(DayNightCycle.AmbientLanternEnergy(780) == 0 &&
                DayNightCycle.AmbientLanternEnergy(1260) > .8f &&
                DayNightCycle.AmbientLanternEnergy(360) > .8f, "dawn/day/night lighting");
        }
        catch (Exception e) { GD.PushError(e.ToString()); result = 1; }
        tree.Quit(result);
    }

    private static void Check(bool condition, string name)
    {
        if (!condition) throw new Exception("FAIL: " + name);
        GD.Print("PASS: " + name);
    }
}
