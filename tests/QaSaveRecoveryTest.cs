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
            string primaryBefore = File.ReadAllText(file);
            string backupBefore = File.ReadAllText(file+".bak");
            // Simulate I/O failure at each pre-commit staging path without touching real user saves.
            foreach (string suffix in new[]{".tmp", ".bak.tmp"})
            {
                Directory.CreateDirectory(file+suffix);
                try
                {
                    Check("staging-failure-"+suffix.Replace(".","-"), !save.TrySave("greenhaven",out _)
                        && File.ReadAllText(file)==primaryBefore && File.ReadAllText(file+".bak")==backupBefore);
                }
                finally { Directory.Delete(file+suffix); }
            }
            File.WriteAllText(file+".tmp","{interrupted");
            File.WriteAllText(file+".bak.tmp","{interrupted");
            Check("stale-staging-ignored",save.TryRead(out var checkpoint,out _) && checkpoint.Day==2);
            Check("stale-staging-replaced",save.TrySave("greenhaven",out _) && !File.Exists(file+".tmp") && !File.Exists(file+".bak.tmp"));
            // A future-format backup must never be rotated out by an older executable.
            var futureBackup=JsonNode.Parse(primaryBefore).AsObject();
            futureBackup["Schema"]=SaveSession.Schema+1;
            File.WriteAllText(file+".bak",futureBackup.ToJsonString());
            string futureBytes=File.ReadAllText(file+".bak");
            Check("future-backup-preserved",!save.TrySave("greenhaven",out _) && File.ReadAllText(file+".bak")==futureBytes && File.ReadAllText(file)==primaryBefore);
            File.WriteAllText(file+".bak",backupBefore);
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
