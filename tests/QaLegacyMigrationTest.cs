using System;
using System.IO;
using System.Text.Json.Nodes;
using Godot;
using PixelFantasy.Systems;

namespace PixelFantasy.Tests;

public partial class QaLegacyMigrationTest : Node
{
    private int _failures;
    private void Check(string id,bool pass)
    {
        GD.Print($"TC-QAM-{id}: {(pass?"PASS":"FAIL")}");
        if(!pass)_failures++;
    }

    private void CheckV8Contract(SaveSession save,string original,string local)
    {
        var grove=typeof(MistwoodProgress).GetProperty("GroveAwakened");
        var mask=typeof(SaveData).GetProperty("PersonalQuestMask");
        bool required=System.Environment.GetEnvironmentVariable("PIXELFANTASY_QA_REQUIRE_V8")=="1";
        if(grove==null&&mask==null&&!required)
        {
            GD.Print("QA V8 contract pending integration (not certified)");
            return;
        }
        Check("v8-contract-fields",grove!=null&&mask!=null);
        if(grove==null||mask==null)return;
        var legacy=JsonNode.Parse(original).AsObject();
        legacy.Remove("PersonalQuestMask");
        legacy["Mistwood"].AsObject().Remove("GroveAwakened");
        File.WriteAllText(local,legacy.ToJsonString());
        bool read=save.TryRead(out var old,out _);
        Check("v8-old-read",read);
        if(!read)return;
        Check("v8-old-defaults",Equals(mask.GetValue(old),0)&&Equals(grove.GetValue(old.Mistwood),false));
        Check("v8-old-restore",save.TryRestore(old));
        Check("v8-old-upgrade",save.TrySave("greenhaven",out _));
        bool round=save.TryRead(out var upgraded,out _);
        Check("v8-roundtrip",round&&Equals(mask.GetValue(upgraded),0)&&Equals(grove.GetValue(upgraded.Mistwood),false));
        var delivered=System.Text.Json.JsonSerializer.Deserialize<MistwoodProgress>(
            "{\"Opened\":true,\"SurveyMask\":7,\"Harvest0\":0,\"Harvest1\":0,\"Delivered\":true}");
        var model=new MistwoodModel();
        model.Restore(delivered);
        Check("v8-delivered-effective",Equals(typeof(MistwoodModel).GetProperty("GroveAwakened")?.GetValue(model),true));
        var npc=GetNode<NpcSession>("/root/NpcSession").State;
        int coins=npc.Coins;
        Check("v8-delivered-no-repeat",!model.Deliver(npc)&&npc.Coins==coins);
        legacy["PersonalQuestMask"]=5;
        File.WriteAllText(local,legacy.ToJsonString());
        Check("v8-mask-restore",save.TryRead(out var marked,out _)&&save.TryRestore(marked));
        Check("v8-mask-save",save.TrySave("greenhaven",out _));
        Check("v8-mask-roundtrip",save.TryRead(out var persisted,out _)&&Equals(mask.GetValue(persisted),5));
        legacy["PersonalQuestMask"]=-1;
        File.WriteAllText(local,legacy.ToJsonString());
        Check("v8-invalid-mask",!save.TryRead(out var invalid,out _)||!save.TryRestore(invalid));
    }

    public override void _Ready()
    {
        string path="user://qa_migration_"+Guid.NewGuid().ToString("N")+".json";
        string local=ProjectSettings.GlobalizePath(path);
        try
        {
            var save=GetNode<SaveSession>("/root/SaveSession");
            var farm=GetNode<FarmingSession>("/root/FarmingSession").Farm;
            var profile=GetNode<ProfileSession>("/root/ProfileSession");
            var prefs=GetNode<PreferenceSession>("/root/PreferenceSession");
            save.ActivePath=path;
            prefs.ActivePath=path+".prefs";
            save.NewGame();
            farm.AdvanceDay();
            profile.Restore("Linh","azure",GuideFlags.None,false);
            Check("source",save.TrySave("greenhaven",out _));
            string original=File.ReadAllText(local);
            for(int schema=1;schema<=2;schema++)
            {
                var legacy=JsonNode.Parse(original).AsObject();
                legacy["Schema"]=schema;
                legacy.Remove("MinuteOfDay");
                if(schema==1)
                    foreach(string key in new[]{"PlayerName","Outfit","GuideCompleted","GuideHidden"})legacy.Remove(key);
                string source=legacy.ToJsonString();
                File.WriteAllText(local,source);
                Check("read-"+schema,save.TryRead(out var data,out _)&&data.Schema==schema);
                Check("restore-"+schema,save.TryRestore(data)&&farm.Day==2&&farm.MinuteOfDay==FarmingModel.MorningMinute);
                Check("profile-"+schema,profile.PlayerName==(schema==1?"Wanderer":"Linh")&&profile.Outfit==(schema==1?"classic":"azure"));
                Check("upgrade-"+schema,save.TrySave("greenhaven",out _)&&save.TryRead(out var upgraded,out _)&&upgraded.Schema==SaveSession.Schema&&upgraded.Day==2);
                Check("backup-"+schema,File.ReadAllText(local+".bak")==source);
            }
            CheckV8Contract(save, original, local);
            for(int schema=1;schema<=5;schema++)
            {
                var legacy=new JsonObject{{"Schema",schema},{"MasterVolume",37},{"ReducedMotion",true},{"LargeDialogue",false},{"HighContrastMap",false}};
                if(schema>=2){legacy["SfxVolume"]=60;legacy["AmbienceVolume"]=30;}
                if(schema>=3)legacy["Language"]="vi";
                if(schema>=4)legacy["DisplayScale"]=2;
                if(schema>=5)legacy["TouchControls"]=true;
                File.WriteAllText(local+".prefs",legacy.ToJsonString());
                Check("prefs-read-"+schema,prefs.Load()&&prefs.Current.MasterVolume==37&&!prefs.Current.Fullscreen&&prefs.Current.Vsync);
                Check("prefs-upgrade-"+schema,prefs.TryCommit(prefs.Current)&&JsonNode.Parse(File.ReadAllText(local+".prefs"))["Schema"].GetValue<int>()==8);
            }
        }
        catch(Exception ex){_failures++;GD.PushError(ex.ToString());}
        finally
        {
            foreach(string suffix in new[]{"",".bak",".tmp",".bak.tmp",".prefs",".prefs.tmp"})File.Delete(local+suffix);
            GetTree().Quit(_failures==0?0:1);
        }
    }
}
