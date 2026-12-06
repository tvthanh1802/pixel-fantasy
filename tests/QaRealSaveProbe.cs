using System;
using System.IO;
using System.Linq;
using Godot;
using PixelFantasy.Systems;

namespace PixelFantasy.Tests;

// Manual-only. The caller supplies a disposable copy, not an original profile.
public partial class QaRealSaveProbe : Node
{
    public override void _Ready()
    {
        string isolated = "user://qa-real-" + Guid.NewGuid().ToString("N") + ".json";
        string local = ProjectSettings.GlobalizePath(isolated);
        int result = 1;
        try
        {
            string[] args = OS.GetCmdlineUserArgs();
            if (args.Length != 1 || new FileInfo(args[0]).Length > 65536)
                throw new InvalidOperationException("Supply one copied save within 64 KiB.");
            File.Copy(args[0], local);
            var save = GetNode<SaveSession>("/root/SaveSession");
            save.ActivePath = isolated;
            if (!save.TryRead(out var source, out _) || !save.TryRestore(source)
                || !save.TrySave(source.Region, out _) || !save.TryRead(out var roundTrip, out _))
                throw new InvalidOperationException("Migration or round-trip failed.");
            if (source.Coins != roundTrip.Coins || source.Day != roundTrip.Day || source.Tier != roundTrip.Tier
                || source.Quest != roundTrip.Quest || source.Region != roundTrip.Region
                || source.RestoredDay != roundTrip.RestoredDay || source.Health != roundTrip.Health
                || source.SlimeHealth != roundTrip.SlimeHealth || source.Awakening != roundTrip.Awakening
                || !source.Plots.SequenceEqual(roundTrip.Plots) || !source.Runes.SequenceEqual(roundTrip.Runes)
                || !source.Bag.SequenceEqual(roundTrip.Bag.Take(source.Bag.Length))
                || !source.Chest.SequenceEqual(roundTrip.Chest.Take(source.Chest.Length)))
                throw new InvalidOperationException("Checkpoint invariant failed.");
            var grove = typeof(MistwoodProgress).GetProperty("GroveAwakened");
            var personal = typeof(SaveData).GetProperty("PersonalQuestMask");
            if (grove != null || personal != null)
            {
                if (grove == null || personal == null ||
                    !Equals(personal.GetValue(source), personal.GetValue(roundTrip)) ||
                    source.Mistwood.Delivered != roundTrip.Mistwood.Delivered ||
                    source.Mistwood.Opened != roundTrip.Mistwood.Opened ||
                    source.Mistwood.SurveyMask != roundTrip.Mistwood.SurveyMask ||
                    source.Mistwood.Harvest0 != roundTrip.Mistwood.Harvest0 ||
                    source.Mistwood.Harvest1 != roundTrip.Mistwood.Harvest1 ||
                    ((source.Mistwood.Delivered || Equals(grove.GetValue(source.Mistwood), true)) !=
                     (roundTrip.Mistwood.Delivered || Equals(grove.GetValue(roundTrip.Mistwood), true))))
                    throw new InvalidOperationException("AI04 migration invariant failed.");
            }
            GD.Print($"QA_REAL_SAVE input_schema={source.Schema} output_schema={roundTrip.Schema} bytes={new FileInfo(local).Length} result=PASS");
            result = 0;
        }
        catch (Exception) { GD.Print("QA_REAL_SAVE result=FAIL"); }
        finally
        {
            foreach (string suffix in new[]{"", ".bak", ".tmp", ".bak.tmp"}) File.Delete(local+suffix);
            GetTree().Quit(result);
        }
    }
}
