using System;
using System.IO;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using Godot;
using PixelFantasy.Core;
using PixelFantasy.Player;
using PixelFantasy.Systems;
using PixelFantasy.UI;
using PixelFantasy.World;

namespace PixelFantasy.Tests;

public partial class Week14DayNightTest : Node
{
    private int _failures;
    private readonly string _path="user://week14_"+Guid.NewGuid().ToString("N")+".json";
    private readonly string _prefs="user://week14_prefs_"+Guid.NewGuid().ToString("N")+".json";
    public override void _Ready(){ProcessMode=ProcessModeEnum.Always;CallDeferred(MethodName.Run);}
    private async void Run()
    {
        var tree=GetTree();
        try{if(tree.CurrentScene==this)tree.CurrentScene=null;await Cases(tree);}
        catch(Exception ex){_failures++;GD.PushError(ex.ToString());}
        finally{foreach(var suffix in new[]{"",".bak",".tmp",".bak.tmp"})File.Delete(ProjectSettings.GlobalizePath(_path+suffix));
            File.Delete(ProjectSettings.GlobalizePath(_prefs));tree.Quit(_failures==0?0:1);}
    }
    private async Task Cases(SceneTree tree)
    {
        foreach(string scene in new[]{"seed_study","village_archive","council_lodge","forge_interior","mill_interior"})
            Check("TC-V74-DN-"+scene, AudioManager.SelectTrack(scene+".tscn",360,false)==AudioManager.SelectTrack(scene+".tscn",1200,false) &&
                AudioManager.LicensedTrackPath(AudioManager.SelectTrack(scene+".tscn",1200,false)).Length>0);

        var model=new FarmingModel();
        Check("TC-511",model.ClockText=="06:00"&&model.Part==Daypart.Morning);
        model.AdvanceTime(320);
        Check("TC-512",model.ClockText=="12:00"&&model.Part==Daypart.Afternoon&&model.Day==1);
        model.AdvanceTime(800.0/3);
        Check("TC-513",model.ClockText=="17:00"&&model.Part==Daypart.Evening);
        model.AdvanceTime(320.0/3);
        Check("TC-514",model.ClockText=="19:00"&&model.Part==Daypart.Night);
        var before=model.MinuteOfDay;model.AdvanceTime(-1);model.AdvanceTime(double.NaN);
        Check("TC-515",model.MinuteOfDay==before);
        model.AdvanceDay();Check("TC-516",model.Day==2&&model.ClockText=="06:00");
        model.AdvanceTime(960);Check("TC-517",model.Day==3&&model.ClockText=="06:00");
        model.Restore(14,new FarmPlotState[6],1439);
        model.AdvanceTime(2);
        Check("TC-518",model.Day==15&&model.SeasonName=="Summer"&&model.DayOfSeason==1&&model.ClockText=="06:01");
        model.Restore(56,new FarmPlotState[6],1439);model.AdvanceTime(1);
        Check("TC-519",model.Year==2&&model.DayOfSeason==1&&model.SeasonIndex==0);
        model.Restore(int.MaxValue,new FarmPlotState[6],1439);model.AdvanceTime(960);model.AdvanceDay();
        Check("TC-520",model.Day==int.MaxValue&&model.MinuteOfDay==1439);
        Check("TC-521",DayNightCycle.TintAt(780)==Colors.White&&DayNightCycle.TintAt(1200).B<1&&DayNightCycle.TintAt(1080)!=DayNightCycle.TintAt(780));
        var save=tree.Root.GetNode<SaveSession>("SaveSession");save.ActivePath=_path;
        var prefs=tree.Root.GetNode<PreferenceSession>("PreferenceSession");prefs.ActivePath=_prefs;prefs.TryCommit(PlayerPreferences.Defaults with{Language="vi"});
        var scenes=tree.Root.GetNode<SceneManager>("SceneManager");
        var farm=tree.Root.GetNode<FarmingSession>("FarmingSession").Farm;
        save.NewGame();farm.AdvanceTime(700);
        double checkpoint=farm.MinuteOfDay;
        Check("TC-522",save.TrySave("greenhaven",out _)&&save.TryRead(out SaveData snapshot,out _)&&snapshot.Schema==3&&snapshot.MinuteOfDay==checkpoint);
        farm.AdvanceDay();Check("TC-523",save.TryRead(out snapshot,out _)&&save.TryRestore(snapshot)&&farm.MinuteOfDay==checkpoint&&farm.Day==1);
        string local=ProjectSettings.GlobalizePath(_path),original=File.ReadAllText(local);
        var json=JsonNode.Parse(original).AsObject();json["Schema"]=2;json.Remove("MinuteOfDay");File.WriteAllText(local,json.ToJsonString());
        Check("TC-524",save.TryRead(out var legacy,out _)&&save.TryRestore(legacy)&&farm.ClockText=="06:00");
        json["Schema"]=3;json["MinuteOfDay"]=1440;File.WriteAllText(local,json.ToJsonString());
        Check("TC-525",!save.TryRead(out _,out _));
        json.Remove("MinuteOfDay");File.WriteAllText(local,json.ToJsonString());
        Check("TC-526",!save.TryRead(out _,out _));
        File.WriteAllText(local,original);
        Check("TC-527",save.PreviewSlot(1).Summary.Contains(FarmingModel.FormatTime(checkpoint)));
        tree.ChangeSceneToFile(SaveSession.MenuPath);await Wait(tree,scenes,SaveSession.MenuPath);
        double titleTime=farm.MinuteOfDay;
        await Frames(tree,8);Check("TC-528",farm.MinuteOfDay==titleTime);
        var menu=(TitleMenu)tree.CurrentScene;Check("TC-529",menu.ContinueGame());
        await Wait(tree,scenes,GreenwoodWorld.VillagePath);
        var village=(GreenhavenWorld)tree.CurrentScene;var cycle=village.GetNode<DayNightCycle>("DayNightCycle");
        var player=village.GetNode<PlayerController>("Entities/Player");var elara=village.GetNode<Elara>("Entities/Elara");
        var hud=village.GetNode<InventoryHud>("InventoryHud");
        Check("TC-530",cycle.LanternCount==2&&cycle.LanternEnergy>0&&cycle.WorldTint!=Colors.White&&elara.Position==ElaraSchedule.Anchor(Daypart.Night));
        Check("TC-531",hud.GetNode<Label>("HUD/Clock").Text.Contains("Đêm")&&village.GetNode<Sprite2D>("Entities/GardenLantern/Post").Texture.GetSize()==new Vector2(24,40));
        double time=farm.MinuteOfDay;village.OpenInventory(false);cycle.Tick(40);
        Check("TC-532",farm.MinuteOfDay==time);village.CloseInventory();
        var adventure=village.GetNode<AdventureHud>("AdventureHud");Check("TC-533",adventure.OpenJournal());cycle.Tick(40);
        Check("TC-534",farm.MinuteOfDay==time);adventure.Close();
        player.GlobalPosition=elara.GlobalPosition;Check("TC-535",village.TryInteract());time=farm.MinuteOfDay;cycle.Tick(40);
        Check("TC-536",farm.MinuteOfDay==time);village.GetNode<ElaraHud>("ElaraHud").Back();
        player.GlobalPosition=new Vector2(320,180);
        farm.AdvanceDay();cycle.Tick(0);for(int i=0;i<30;i++)village._PhysicsProcess(.25);await Frames(tree,2);
        Check("TC-537",farm.Part==Daypart.Morning&&elara.Position==ElaraSchedule.Anchor(Daypart.Morning)&&cycle.LanternEnergy>.8f);
        cycle.Tick(320);for(int i=0;i<30;i++)village._PhysicsProcess(.25);await Frames(tree,2);
        Check("TC-538",elara.Position==ElaraSchedule.Anchor(Daypart.Afternoon)&&cycle.WorldTint==Colors.White);
        player.GlobalPosition=elara.GlobalPosition;cycle.Tick(300);await Frames(tree,2);
        Check("TC-539",elara.Position==ElaraSchedule.Anchor(Daypart.Afternoon)); // no relocation beside player
        player.GlobalPosition=new Vector2(320,180);await ToSignal(tree,SceneTree.SignalName.PhysicsFrame);await Frames(tree,2);for(int i=0;i<30;i++)village._PhysicsProcess(.25);await Frames(tree,3);
        Check("TC-540",elara.Position==ElaraSchedule.Anchor(Daypart.Evening));
        player.GlobalPosition=village.GetNode<Node2D>("Entities/ForestGate").GlobalPosition;
        time=farm.MinuteOfDay;Check("TC-541",village.TryInteract());await Wait(tree,scenes,GreenwoodWorld.Path);
        var forest=(GreenwoodWorld)tree.CurrentScene;cycle=forest.GetNode<DayNightCycle>("DayNightCycle");
        Check("TC-542",farm.MinuteOfDay>=time&&farm.MinuteOfDay<time+2&&cycle.LanternCount==0&&forest.GetNode<Label>("InventoryHud/HUD/ForestDate").Text.Contains("Năm"));
        int prior=farm.Day;
        var plots=new FarmPlotState[6];plots[0]=new FarmPlotState(CropStage.Sprout,true);
        farm.Restore(prior,plots,1439);cycle.Tick(2);
        Check("TC-543",farm.Day==prior+1&&farm.GetPlot(0)==new FarmPlotState(CropStage.Young,false));
        cycle.Tick(1);Check("TC-544",farm.Day==prior+1&&farm.GetPlot(0).Stage==CropStage.Young);
        player=forest.GetNode<PlayerController>("Entities/Player");player.GlobalPosition=forest.GetNode<Node2D>("Entities/VillageExit").GlobalPosition;
        Check("TC-545",forest.TryInteract());await Wait(tree,scenes,GreenwoodWorld.VillagePath);
        village=(GreenhavenWorld)tree.CurrentScene;player=village.GetNode<PlayerController>("Entities/Player");
        player.GlobalPosition=village.GetNode<Node2D>("Entities/Cottage").GlobalPosition;
        prior=farm.Day;Check("TC-546",village.TryInteract()&&farm.Day==prior+1&&farm.ClockText=="06:00");
        save.NewGame();Check("TC-547",farm.Day==1&&farm.ClockText=="06:00");
    }
    private static async Task Frames(SceneTree tree,int count){for(int i=0;i<count;i++)await tree.ToSignal(tree,SceneTree.SignalName.ProcessFrame);}
    private static async Task Wait(SceneTree tree,SceneManager scenes,string path)
    {
        for(int i=0;i<240;i++){if(!scenes.IsTransitioning&&tree.CurrentScene?.SceneFilePath==path)return;await tree.ToSignal(tree,SceneTree.SignalName.ProcessFrame);}
        throw new TimeoutException(path);
    }
    private void Check(string id,bool ok){GD.Print(id+(ok?": PASS":": FAIL"));if(!ok)_failures++;}
}
