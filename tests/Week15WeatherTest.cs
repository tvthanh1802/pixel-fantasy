using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using PixelFantasy.Core;
using PixelFantasy.Player;
using PixelFantasy.Systems;
using PixelFantasy.UI;
using PixelFantasy.World;

namespace PixelFantasy.Tests;

public partial class Week15WeatherTest : Node
{
    private int _failures;
    private readonly string _path="user://week15_"+Guid.NewGuid().ToString("N")+".json";
    private readonly string _prefs="user://week15_prefs_"+Guid.NewGuid().ToString("N")+".json";
    public override void _Ready(){ProcessMode=ProcessModeEnum.Always;CallDeferred(MethodName.Run);}
    private async void Run()
    {
        var tree=GetTree();
        try { if(tree.CurrentScene==this)tree.CurrentScene=null;await Cases(tree); }
        catch(Exception ex){_failures++;GD.PushError(ex.ToString());}
        finally
        {
            foreach(string suffix in new[]{"",".bak",".tmp",".bak.tmp"})File.Delete(ProjectSettings.GlobalizePath(_path+suffix));
            File.Delete(ProjectSettings.GlobalizePath(_prefs));tree.Quit(_failures==0?0:1);
        }
    }
    private async Task Cases(SceneTree tree)
    {
        foreach(string scene in new[]{"seed_study","village_archive","council_lodge","forge_interior","mill_interior"})
            Check("TC-V74-WX-"+scene, AudioManager.SelectTrack(scene+".tscn",720,false)==AudioManager.SelectTrack(scene+".tscn",720,true));
        Check("TC-V74-WX-fallback",AudioManager.SelectTrack("unknown.tscn",1200,true)==AudioManager.DefaultTrack &&
            AudioManager.SelectTrack("greenhaven.tscn",1200,true)=="rain");

        Check("TC-549",Enumerable.Range(1,5).All(d=>WeatherCalendar.ForDay(d)!=WeatherKind.Rainy));
        Check("TC-550",WeatherCalendar.ForDay(6)==WeatherKind.Rainy&&WeatherCalendar.Tomorrow(5)==WeatherKind.Rainy);
        Check("TC-551",Enumerable.Range(1,14).Count(d=>WeatherCalendar.ForDay(d)==WeatherKind.Rainy)==4);
        Check("TC-552",Enumerable.Range(15,14).Count(d=>WeatherCalendar.ForDay(d)==WeatherKind.Rainy)==3);
        Check("TC-553",Enumerable.Range(29,14).Count(d=>WeatherCalendar.ForDay(d)==WeatherKind.Rainy)==6);
        Check("TC-554",Enumerable.Range(43,14).Count(d=>WeatherCalendar.ForDay(d)==WeatherKind.Rainy)==2);
        Check("TC-555",Enumerable.Range(57,14).Select(WeatherCalendar.ForDay).Distinct().Count()==3&&WeatherCalendar.Tomorrow(int.MaxValue)==null);
        Check("TC-556",WeatherCalendar.ForDay(int.MaxValue)==WeatherCalendar.ForDay(int.MaxValue));
        var sample=new FarmingModel();
        var plots=new FarmPlotState[6];
        plots[0]=new(CropStage.Sprout,false);plots[1]=new(CropStage.Young,true);plots[2]=new(CropStage.Mature,false);
        sample.Restore(5,plots,1439);
        sample.AdvanceTime(2);
        Check("TC-557",sample.Day==6&&sample.Weather==WeatherKind.Rainy&&sample.GetPlot(0)==new FarmPlotState(CropStage.Sprout,true));
        Check("TC-558",sample.GetPlot(1)==new FarmPlotState(CropStage.Mature,false)&&sample.GetPlot(2)==new FarmPlotState(CropStage.Mature,false)&&sample.GetPlot(3)==default);
        Check("TC-559",!sample.TryWater(0)&&!sample.TryWater(2)&&!sample.TryWater(3));
        sample.AdvanceDay();
        Check("TC-560",sample.Day==7&&sample.GetPlot(0)==new FarmPlotState(CropStage.Young,false));
        sample.AdvanceDay();
        Check("TC-561",sample.Day==8&&sample.GetPlot(0)==new FarmPlotState(CropStage.Young,true));
        sample.AdvanceDay();
        Check("TC-562",sample.Day==9&&sample.GetPlot(0)==new FarmPlotState(CropStage.Mature,false));
        var seed=tree.Root.GetNode<FarmingSession>("FarmingSession").Seed;
        var pocket=new InventoryModel(3);pocket.TryAdd(seed,2);
        sample.Restore(6,new FarmPlotState[6]);
        Check("TC-563",sample.TryPlant(0,pocket,seed)&&sample.GetPlot(0).Watered&&pocket.Count(seed.Id)==1);
        Check("TC-564",!sample.TryPlant(0,pocket,seed)&&pocket.Count(seed.Id)==1);
        Check("TC-565",DayNightCycle.WeatherTint(Colors.White,WeatherKind.Sunny)==Colors.White&&
            DayNightCycle.WeatherTint(Colors.White,WeatherKind.Rainy).R<DayNightCycle.WeatherTint(Colors.White,WeatherKind.Cloudy).R);
        var save=tree.Root.GetNode<SaveSession>("SaveSession");save.ActivePath=_path;
        var prefs=tree.Root.GetNode<PreferenceSession>("PreferenceSession");prefs.ActivePath=_prefs;
        prefs.TryCommit(PlayerPreferences.Defaults with{Language="vi"});
        var farm=tree.Root.GetNode<FarmingSession>("FarmingSession").Farm;
        var scenes=tree.Root.GetNode<SceneManager>("SceneManager");
        save.NewGame();farm.Restore(6,plots,780);
        Check("TC-566",farm.GetPlot(0).Watered&&save.TrySave("greenhaven",out _)&&save.TryRead(out var snap,out _)&&snap.Schema==3&&snap.Day==6&&snap.Plots[0].Watered);
        farm.AdvanceDay();Check("TC-567",save.TryRead(out snap,out _)&&save.TryRestore(snap)&&farm.Day==6&&farm.Weather==WeatherKind.Rainy&&farm.ClockText=="13:00");
        tree.ChangeSceneToFile(SaveSession.MenuPath);await Wait(tree,scenes,SaveSession.MenuPath);
        Check("TC-568",((TitleMenu)tree.CurrentScene).ContinueGame());await Wait(tree,scenes,GreenwoodWorld.VillagePath);
        var village=(GreenhavenWorld)tree.CurrentScene;
        var weather=village.GetNode<WeatherPresentation>("WeatherPresentation");
        var clock=village.GetNode<DayNightCycle>("DayNightCycle");
        var player=village.GetNode<PlayerController>("Entities/Player");
        Check("TC-569",weather.RainAudioEnabled&&weather.RainMotionVisible&&weather.PuddlesVisible&&weather.PuddleCount==3);
        Check("TC-570",weather.GetNode<AudioStreamPlayer>("RainAmbience").Bus=="Ambience"&&((AudioStreamOggVorbis)weather.GetNode<AudioStreamPlayer>("RainAmbience").Stream).Loop);
        Check("TC-571",weather.GetNode<Node2D>("Puddles").GetChild<Sprite2D>(0).Texture.GetSize()==new Vector2(28,12));
        Check("TC-572",clock.WorldTint==DayNightCycle.WeatherTint(DayNightCycle.TintAt(farm.MinuteOfDay),WeatherKind.Rainy)&&village.GetNode<Label>("InventoryHud/HUD/Clock").Text.Contains("Mưa"));
        prefs.TryCommit(prefs.Current with{ReducedMotion=true});weather.Refresh();
        Check("TC-573",!weather.RainMotionVisible&&weather.PuddlesVisible&&weather.RainAudioEnabled);
        var overlay=village.GetNode<AtmosphereOverlay>("AtmosphereOverlay");
        overlay._Process(0);int drawCount=overlay.RedrawCount;overlay._Process(1);
        Check("TC-V74-MOTION-01",overlay.RedrawCount==drawCount);
        var shadows=village.GetNodeOrNull<TileMapLayer>("Ground")??village.GetNode<TileMapLayer>("Environment/Ground");
        Check("TC-V74-MOTION-02",!shadows.GetNode<SkyShadows>("SkyShadows").Visible&&shadows.GetNode<SkyShadows>("SkyShadows").TreeAnchorCount>0);
        prefs.TryCommit(prefs.Current with{ReducedMotion=false});weather.Refresh();
        Check("TC-574",weather.RainMotionVisible);
        var journal=village.GetNode<AdventureHud>("AdventureHud");
        Check("TC-575",journal.OpenJournal()&&journal.GetNode<Control>("Journal").GetChildren().OfType<Label>().Any(l=>l.Text=="Ngày mai: Nhiều mây"));journal.Close();
        var profile=tree.Root.GetNode<ProfileSession>("ProfileSession");profile.Restore("Linh","classic",GuideFlags.Chest|GuideFlags.Plant,false);
        Check("TC-576",village.GetNode<Label>("GuideHud/Root/Hint").Text.Contains("Mưa tưới"));
        player.GlobalPosition=village.GetNode<Node2D>("Entities/ForestGate").GlobalPosition;
        Check("TC-577",village.TryInteract());await Wait(tree,scenes,GreenwoodWorld.Path);
        var forest=(GreenwoodWorld)tree.CurrentScene;weather=forest.GetNode<WeatherPresentation>("WeatherPresentation");
        Check("TC-578",farm.Day==6&&weather.RainAudioEnabled&&weather.PuddlesVisible&&weather.RainMotionVisible);
        farm.AdvanceDay();weather.Refresh();
        Check("TC-579",farm.Day==7&&!weather.RainAudioEnabled&&!weather.PuddlesVisible&&!weather.RainMotionVisible);
        player=forest.GetNode<PlayerController>("Entities/Player");player.GlobalPosition=forest.GetNode<Node2D>("Entities/VillageExit").GlobalPosition;
        Check("TC-580",forest.TryInteract());await Wait(tree,scenes,GreenwoodWorld.VillagePath);
        village=(GreenhavenWorld)tree.CurrentScene;player=village.GetNode<PlayerController>("Entities/Player");weather=village.GetNode<WeatherPresentation>("WeatherPresentation");
        player.GlobalPosition=village.GetNode<Node2D>("Entities/Cottage").GlobalPosition;
        Check("TC-581",village.TryInteract()&&farm.Day==8&&farm.Weather==WeatherKind.Rainy);
        weather.Refresh();Check("TC-582",weather.RainAudioEnabled&&weather.PuddlesVisible&&weather.RainMotionVisible);
        Check("TC-583",save.TrySave("greenhaven",out _)&&save.TryReadBackup(out var backup,out _)&&backup.Day==6&&WeatherCalendar.ForDay(backup.Day)==WeatherKind.Rainy);
        farm.Restore(43,new FarmPlotState[6],780);
        weather.Refresh();
        Check("TC-V74-SNOW-01",weather.SnowMotionVisible&&!weather.RainMotionVisible&&!weather.RainAudioEnabled&&!weather.PuddlesVisible);
        prefs.TryCommit(prefs.Current with{ReducedMotion=true});weather.Refresh();
        Check("TC-V74-SNOW-02",!weather.SnowMotionVisible&&!weather.RainAudioEnabled);
        prefs.TryCommit(prefs.Current with{ReducedMotion=false});
        save.NewGame();Check("TC-584",farm.Day==1&&farm.Weather==WeatherKind.Sunny&&farm.TomorrowWeather==WeatherKind.Sunny);
    }
    private static async Task Wait(SceneTree tree,SceneManager scenes,string path)
    {
        for(int i=0;i<240;i++){if(!scenes.IsTransitioning&&tree.CurrentScene?.SceneFilePath==path)return;await tree.ToSignal(tree,SceneTree.SignalName.ProcessFrame);}
        throw new TimeoutException(path);
    }
    private void Check(string id,bool ok){GD.Print(id+(ok?": PASS":": FAIL"));if(!ok)_failures++;}
}
