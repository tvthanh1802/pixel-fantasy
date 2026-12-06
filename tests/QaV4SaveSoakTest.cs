using System;
using System.IO;
using System.Text.Json.Nodes;
using Godot;
using PixelFantasy.Systems;

namespace PixelFantasy.Tests;

public partial class QaV4SaveSoakTest : Node
{
    private int _failures;
    private void Check(string id, bool ok)
    {
        GD.Print($"TC-QAV4-{id}: {(ok ? "PASS" : "FAIL")}");
        if (!ok) _failures++;
    }

    public override void _Ready()
    {
        var save = GetNode<SaveSession>("/root/SaveSession");
        var farm = GetNode<FarmingSession>("/root/FarmingSession").Farm;
        var profile = GetNode<ProfileSession>("/root/ProfileSession");
        save.ActivePath = "user://qa-v4-" + Guid.NewGuid().ToString("N") + ".json";
        string file = ProjectSettings.GlobalizePath(save.ActivePath);
        try
        {
            save.NewGame();
            profile.Restore("Linh", "azure", GuideFlags.Chest, false, "female");
            for (int day = 1; day <= 56; day++)
            {
                Check("save-" + day, save.TrySave("greenhaven", out _));
                Check("restore-" + day, save.TryRead(out var data, out _) && save.TryRestore(data)
                    && farm.Day == day && profile.Gender == "female" && profile.Outfit == "azure"
                    && profile.Completed == GuideFlags.Chest);
                if (day < 56) farm.AdvanceDay();
            }
            var json = JsonNode.Parse(File.ReadAllText(file)).AsObject();
            json.Remove("Gender");
            File.WriteAllText(file, json.ToJsonString());
            Check("legacy-no-gender", save.TryRead(out var legacy, out _) && save.TryRestore(legacy)
                && profile.Gender == ProfileSession.DefaultGender && farm.Day == 56);
            json["Gender"] = "invalid";
            File.WriteAllText(file, json.ToJsonString());
            Check("invalid-gender", !save.TryRead(out _, out _) && farm.Day == 56);
            json["Schema"] = SaveSession.Schema + 1;
            json["Gender"] = "female";
            File.WriteAllText(file, json.ToJsonString());
            Check("future-schema", !save.TryRead(out _, out _) && farm.Day == 56);
            Check("backup", save.TryReadBackup(out var backup, out _) && backup.Day == 55 && backup.Gender == "female");
        }
        catch (Exception ex) { _failures++; GD.PushError(ex.ToString()); }
        finally
        {
            foreach (string suffix in new[] {"", ".bak", ".tmp", ".bak.tmp"}) File.Delete(file + suffix);
            GetTree().Quit(_failures == 0 ? 0 : 1);
        }
    }
}
