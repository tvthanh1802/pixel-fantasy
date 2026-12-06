using System;
using System.IO;
using System.Linq;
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
            var appearance = new CharacterAppearance(2, 1, 3);
            profile.Restore("Linh", "azure", GuideFlags.Chest, false, "female", appearance);
            var inventory = GetNode<SessionInventory>("/root/SessionInventory");
            var npc = GetNode<NpcSession>("/root/NpcSession").State;
            var wood = GD.Load<ItemDefinition>("res://resources/items/wood.tres");
            var stone = GD.Load<ItemDefinition>("res://resources/items/stone.tres");
            npc.Restore(100, FirstFlowStage.NotStarted, 0, new[]{Rune.Water,Rune.Moon,Rune.Leaf});
            inventory.Bag.TryAdd(wood, 16);
            inventory.Bag.TryAdd(stone, 10);
            Check("land-upgrade", npc.TryUpgradeLand(farm, inventory.Bag)==LandUpgradeResult.Success);
            inventory.Chest.TryAdd(wood, 3);
            var expected=save.Capture("greenhaven");
            long peakBytes=0;
            for (int day = 1; day <= 100; day++)
            {
                Check("save-" + day, save.TrySave("greenhaven", out _));
                peakBytes=Math.Max(peakBytes,new FileInfo(file).Length);
                Check("restore-" + day, save.TryRead(out var data, out _) && save.TryRestore(data)
                    && farm.Day == day && profile.Gender == "female" && profile.Outfit == "azure"
                    && profile.Completed == GuideFlags.Chest && profile.Appearance == appearance
                    && npc.Coins == expected.Coins && farm.Tier == expected.Tier
                    && save.Capture("greenhaven").Bag.SequenceEqual(expected.Bag)
                    && save.Capture("greenhaven").Chest.SequenceEqual(expected.Chest));
                if (day < 100) farm.AdvanceDay();
            }
            Check("save-budget",peakBytes>0&&peakBytes<=65536);
            GD.Print($"QA_SAVE_BYTES peak={peakBytes} limit=65536 days=100");
            var json = JsonNode.Parse(File.ReadAllText(file)).AsObject();
            json.Remove("Gender");
            json.Remove("Appearance");
            File.WriteAllText(file, json.ToJsonString());
            Check("legacy-no-gender", save.TryRead(out var legacy, out _) && save.TryRestore(legacy)
                && profile.Appearance == default && profile.Gender == ProfileSession.DefaultGender && farm.Day == 100);
            json["Gender"] = "invalid";
            File.WriteAllText(file, json.ToJsonString());
            Check("invalid-gender", !save.TryRead(out _, out _) && farm.Day == 100);
            json["Schema"] = SaveSession.Schema + 1;
            json["Gender"] = "female";
            File.WriteAllText(file, json.ToJsonString());
            Check("future-schema", !save.TryRead(out _, out _) && farm.Day == 100);
            string future=File.ReadAllText(file);
            Check("future-no-overwrite", !save.TrySave("greenhaven",out _) && File.ReadAllText(file)==future);
            Check("backup", save.TryReadBackup(out var backup, out _) && backup.Day == 99 && backup.Gender == "female");
        }
        catch (Exception ex) { _failures++; GD.PushError(ex.ToString()); }
        finally
        {
            foreach (string suffix in new[] {"", ".bak", ".tmp", ".bak.tmp"}) File.Delete(file + suffix);
            GetTree().Quit(_failures == 0 ? 0 : 1);
        }
    }
}
