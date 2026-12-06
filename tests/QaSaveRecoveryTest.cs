using System;
using System.IO;
using System.Text.Json.Nodes;
using Godot;
using PixelFantasy.Systems;

namespace PixelFantasy.Tests;

public partial class QaSaveRecoveryTest : Node
{
    private int _failures;
    private void Check(string id, bool pass)
    {
        GD.Print($"TC-QAS-{id}: {(pass ? "PASS" : "FAIL")}");
        if (!pass) _failures++;
    }

    public override void _Ready()
    {
        string path = "user://qa_recovery_" + Guid.NewGuid().ToString("N") + ".json";
        string file = ProjectSettings.GlobalizePath(path);
        try
        {
            var save = GetNode<SaveSession>("/root/SaveSession");
            var farm = GetNode<FarmingSession>("/root/FarmingSession").Farm;
            save.ActivePath = path;
            save.NewGame();
            Check("initial", save.TrySave("greenhaven", out _));
            string first = File.ReadAllText(file);
            farm.AdvanceDay();
            Check("rotate", save.TrySave("greenhaven", out _) && File.ReadAllText(file+".bak")==first);
            string valid = File.ReadAllText(file);
            foreach (int length in new[] {0,1,valid.Length/2,valid.Length-2})
            {
                File.WriteAllText(file,valid[..length]);
                Check("truncate-"+length,!save.TryRead(out _,out _) && save.TryReadBackup(out var backup,out _) && backup.Day==1);
            }
            foreach (string field in new[]{"Plots","Runes","Bag","Chest","Collected","Gathered","IslandPlots","GreenhousePlots"})
            {
                var json=JsonNode.Parse(valid).AsObject();
                json[field]=null;
                File.WriteAllText(file,json.ToJsonString());
                Check("null-"+field,!save.TryRead(out _,out _) && farm.Day==2);
            }
            File.WriteAllText(file,"{broken");
            Check("preview",save.PreviewSlot(1).State==AdventureSlotState.Recoverable);
            Check("save-after-corruption",save.TrySave("greenhaven",out _) && File.ReadAllText(file+".bak")==first);
            Check("recovered-primary",save.TryRead(out var current,out _) && current.Day==2);
            Check("invalid-region-preserves",!save.TrySave("invalid",out _) && save.TryRead(out var after,out _) && after.Day==2);
            save.SelectSlot(2);
            Check("slot-isolation",save.PreviewSlot(2).State==AdventureSlotState.Empty);
            Check("slot-two",save.TrySave("greenhaven",out _) && save.PreviewSlot(1).State==AdventureSlotState.Ready);
        }
        catch(Exception ex){ _failures++; GD.PushError(ex.ToString()); }
        finally
        {
            foreach(string name in Directory.GetFiles(Path.GetDirectoryName(file),Path.GetFileNameWithoutExtension(file)+"*"))
                File.Delete(name);
            GetTree().Quit(_failures==0?0:1);
        }
    }
}
