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
            for(int schema=1;schema<=5;schema++)
            {
                var legacy=new JsonObject{{"Schema",schema},{"MasterVolume",37},{"ReducedMotion",true},{"LargeDialogue",false},{"HighContrastMap",false}};
                if(schema>=2){legacy["SfxVolume"]=60;legacy["AmbienceVolume"]=30;}
                if(schema>=3)legacy["Language"]="vi";
                if(schema>=4)legacy["DisplayScale"]=2;
                if(schema>=5)legacy["TouchControls"]=true;
                File.WriteAllText(local+".prefs",legacy.ToJsonString());
                Check("prefs-read-"+schema,prefs.Load()&&prefs.Current.MasterVolume==37&&!prefs.Current.Fullscreen&&prefs.Current.Vsync);
                Check("prefs-upgrade-"+schema,prefs.TryCommit(prefs.Current)&&JsonNode.Parse(File.ReadAllText(local+".prefs"))["Schema"].GetValue<int>()==6);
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
