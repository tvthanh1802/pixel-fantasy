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

public partial class Week11AudioTest : Node
{
    private int _failures;
    private readonly string _path="user://week11_prefs_"+Guid.NewGuid().ToString("N")+".json";
    private readonly string _savePath="user://week11_save_"+Guid.NewGuid().ToString("N")+".json";
    public override void _Ready(){ProcessMode=ProcessModeEnum.Always;CallDeferred(MethodName.Run);}
    private async void Run()
    {
        SceneTree tree=GetTree();
        try{if(tree.CurrentScene==this)tree.CurrentScene=null;await Cases(tree);}
        catch(Exception ex){_failures++;GD.PushError(ex.ToString());}
        finally
        {
            File.Delete(ProjectSettings.GlobalizePath(_path));File.Delete(ProjectSettings.GlobalizePath(_savePath));
            // Dispose the world and managed resource wrappers before the audio engine shuts down.
            if(tree.CurrentScene is Node current&&current!=this)
            {
                tree.CurrentScene=null;current.QueueFree();
                await ToSignal(tree,SceneTree.SignalName.ProcessFrame);
                await ToSignal(tree,SceneTree.SignalName.ProcessFrame);
            }
            GC.Collect();GC.WaitForPendingFinalizers();GC.Collect();
            await ToSignal(tree,SceneTree.SignalName.ProcessFrame);
            tree.Quit(_failures==0?0:1);
        }
    }
    private async Task Cases(SceneTree tree)
    {
        var prefs=tree.Root.GetNode<PreferenceSession>("PreferenceSession");prefs.ActivePath=_path;
        var save=tree.Root.GetNode<SaveSession>("SaveSession");save.ActivePath=_savePath;
        var game=tree.Root.GetNode<GameManager>("GameManager");
        var scenes=tree.Root.GetNode<SceneManager>("SceneManager");
        var npc=tree.Root.GetNode<NpcSession>("NpcSession").State;
        var farm=tree.Root.GetNode<FarmingSession>("FarmingSession");
        var inv=tree.Root.GetNode<SessionInventory>("SessionInventory");
        var combat=tree.Root.GetNode<CombatSession>("CombatSession").State;
        string local=ProjectSettings.GlobalizePath(_path);
        File.WriteAllText(local,"{\"Schema\":1,\"MasterVolume\":60,\"ReducedMotion\":true,\"LargeDialogue\":false,\"HighContrastMap\":true}");
        Check("TC-400",prefs.Load()&&prefs.Current==new PlayerPreferences(60,true,false,true,70,45));
        Check("TC-401",!prefs.TryCommit(new PlayerPreferences(50,false,false,false,101,45)));
        Check("TC-402",prefs.TryCommit(new PlayerPreferences(80,false,false,false,0,0))&&AudioServer.IsBusMute(AudioServer.GetBusIndex("SFX"))&&AudioServer.IsBusMute(AudioServer.GetBusIndex("Ambience")));
        Check("TC-403",prefs.Load()&&prefs.Current.SfxVolume==0&&prefs.Current.AmbienceVolume==0);
        save.NewGame();tree.ChangeSceneToFile(SaveSession.MenuPath);await Wait(tree,scenes,SaveSession.MenuPath);
        var menu=(TitleMenu)tree.CurrentScene;var settings=menu.GetNode<SettingsPanel>("SettingsPanel");
        settings.Open();settings.GetNode<HSlider>("Panel/SfxVolume").Value=55;settings.GetNode<HSlider>("Panel/AmbienceVolume").Value=30;
        Check("TC-404",settings.Apply()&&prefs.Current.SfxVolume==55&&prefs.Current.AmbienceVolume==30&&!AudioServer.IsBusMute(AudioServer.GetBusIndex("SFX")));
        prefs.TryCommit(PlayerPreferences.Defaults);
        menu.StartNew();await Wait(tree,scenes,CharacterCreation.Path);
        var creation=(CharacterCreation)tree.CurrentScene;
        Check("TC-V74-INTRO-01",creation.ConfirmProfile()&&creation.ProloguePage==0&&creation.GetNode<TextureRect>("MovingCaravan").Visible);
        var art=creation.GetNode<TextureRect>("CinematicArt");
        Check("TC-V74-INTRO-02",art.Visible&&art.Texture.ResourcePath==CharacterCreation.CinematicArtPath(0));
        prefs.TryCommit(prefs.Current with{ReducedMotion=true,LargeDialogue=true});
        Check("TC-V74-INTRO-03",art.Modulate==Colors.White&&!creation.IsProcessing());
        Check("TC-V74-INTRO-04",creation.AdvanceStory()&&creation.ProloguePage==1&&art.Texture.ResourcePath==CharacterCreation.CinematicArtPath(1)&&!creation.GetNode<TextureRect>("MovingCaravan").Visible);
        Check("TC-V74-INTRO-05",creation.AdvanceStory()&&creation.ProloguePage==2&&art.Texture.ResourcePath==CharacterCreation.CinematicArtPath(2));
        creation.Back();Check("TC-V74-INTRO-06",creation.ProloguePage==1);
        prefs.TryCommit(PlayerPreferences.Defaults);
        creation.AdvanceStory();creation.AdvanceStory();
        await Wait(tree,scenes,GreenwoodWorld.VillagePath);
        var village=(GreenhavenWorld)tree.CurrentScene;var player=village.GetNode<PlayerController>("Entities/Player");var audio=village.GetNode<WorldAudio>("WorldAudio");
        Check("TC-405",audio.AmbiencePath.EndsWith("village_ambience.ogg")&&!audio.FlowEnabled&&audio.CueCount==0);
        var loop=(AudioStreamOggVorbis)audio.GetNode<AudioStreamPlayer>("RegionAmbience").Stream;
        Check("TC-406",loop.Loop&&loop.GetLength()>7&&audio.GetNode<AudioStreamPlayer>("RegionAmbience").Bus=="Ambience");
        Check("TC-407",audio.GetNode<AudioStreamPlayer2D>("FlowAmbience").MaxDistance==140&&audio.GetNode<AudioStreamPlayer2D>("FlowAmbience").GlobalPosition==village.GetNode<Node2D>("Entities/OldWaterTrough").GlobalPosition);
        Check("TC-408",village.GetNode<Sprite2D>("Entities/Cottage/WindChime").Texture.GetSize()==new Vector2(24,32));
        var plot=village.GetNode<FarmPlot>("Entities/FarmPlot0");player.GlobalPosition=plot.GlobalPosition;
        Check("TC-409",!village.TryInteract()&&audio.CueCount==0);
        player.GlobalPosition=village.GetNode<Node2D>("Entities/StorageChest").GlobalPosition;
        Check("TC-410",village.TryInteract()&&audio.LastCue==WorldCue.Chest&&audio.CueCount==1);
        inv.Chest.TryTransferTo(0,inv.Bag,1);village.CloseInventory();player.GlobalPosition=plot.GlobalPosition;
        Check("TC-411",village.TryInteract()&&audio.LastCue==WorldCue.Plant&&audio.GetChildren().OfType<ActionSparkles>().Count()==1);
        Check("TC-412",village.TryInteract()&&audio.LastCue==WorldCue.Water&&audio.GetChildren().OfType<ActionSparkles>().Count()==2);
        int count=audio.CueCount;
        Check("TC-413",!village.TryInteract()&&audio.CueCount==count);
        prefs.TryCommit(new PlayerPreferences(80,true,false,false));
        await tree.ToSignal(tree,SceneTree.SignalName.ProcessFrame);await tree.ToSignal(tree,SceneTree.SignalName.ProcessFrame);
        Check("TC-414",!audio.GetChildren().OfType<ActionSparkles>().Any());
        player.GlobalPosition=new Vector2(171,240);Check("TC-415",village.TryInteract()&&audio.LastCue==WorldCue.Rest&&farm.Farm.Day==2);
        player.GlobalPosition=plot.GlobalPosition;Check("TC-416",village.TryInteract()&&audio.LastCue==WorldCue.Water&&!audio.GetChildren().OfType<ActionSparkles>().Any());
        player.GlobalPosition=new Vector2(171,240);village.TryInteract();
        player.GlobalPosition=plot.GlobalPosition;Check("TC-417",village.TryInteract()&&audio.LastCue==WorldCue.Harvest);
        var pickup=village.Entities.GetChildren().OfType<ResourcePickup>().First();
        player.GlobalPosition=pickup.GlobalPosition;Check("TC-418",village.TryInteract()&&audio.LastCue==WorldCue.Pickup);
        count=audio.CueCount;Check("TC-419",!village.TryInteract()&&audio.CueCount==count);
        player.GlobalPosition=village.GetNode<Elara>("Entities/Elara").GlobalPosition+new Vector2(0,20);
        Check("TC-420",village.TryInteract()&&audio.LastCue==WorldCue.Talk);
        village.GetNode<ElaraHud>("ElaraHud").Close();npc.AcceptFirstFlow();
        player.GlobalPosition=village.GetNode<Node2D>("Entities/ForestGate").GlobalPosition;village.TryInteract();await Wait(tree,scenes,GreenwoodWorld.Path);
        var forest=(GreenwoodWorld)tree.CurrentScene;player=forest.GetNode<PlayerController>("Entities/Player");audio=forest.GetNode<WorldAudio>("WorldAudio");
        Check("TC-421",audio.AmbiencePath.EndsWith("forest_ambience.ogg")&&!audio.FlowEnabled);
        // V7.4 is independently usable before AI02 integration. When the partner
        // clock exists, exercise its actual release boundary, not a second timer.
        var action=combat.GetType().GetProperty("Action")?.GetValue(combat);
        void AdvanceAction(double dt)=>action?.GetType().GetMethod("Advance")?.Invoke(action,new object[]{dt});
        player.GlobalPosition=new Vector2(74,248);
        int release=audio.WeaponReleaseCount;
        Check("TC-422a",forest.TryAttack());
        if(action!=null)
        {
            Check("TC-V74-CLOCK-01",audio.WeaponReleaseCount==release);
            AdvanceAction(.079);
            Check("TC-V74-CLOCK-02",audio.WeaponReleaseCount==release);
            AdvanceAction(.002);
        }
        Check("TC-422",audio.WeaponReleaseCount==release+1&&audio.LastCue==WorldCue.Swing);
        count=audio.CueCount;Check("TC-423",!forest.TryAttack()&&audio.CueCount==count);
        AdvanceAction(.16);combat.Tick(1);player.GlobalPosition=forest.GetNode<Node2D>("Entities/Slime").GlobalPosition;
        int impacts=audio.WeaponImpactCount;
        Check("TC-424a",forest.TryAttack());
        if(action!=null)
        {
            Check("TC-V74-CLOCK-03",audio.WeaponImpactCount==impacts);
            AdvanceAction(.081);
        }
        Check("TC-424",audio.LastCue==WorldCue.Hit&&audio.WeaponImpactCount==impacts+1&&combat.SlimeHealth==2);
        AdvanceAction(.16);
        var tools=forest.GetNode<AdventureHud>("AdventureHud");count=audio.CueCount;
        Check("TC-425",tools.OpenJournal()&&!forest.TryAttack()&&audio.CueCount==count&&game.IsPaused);tools.Close();
        player.GlobalPosition=forest.GetNode<Node2D>("Entities/AncientChannel").GlobalPosition+new Vector2(0,20);
        Check("TC-426",forest.TryInteract()&&audio.LastCue==WorldCue.Talk);
        for(int i=0;i<3;i++){npc.RotateRune(i);npc.RotateRune(i);}
        Check("TC-427",npc.RestoreFlow(farm.Farm.Day)&&audio.FlowEnabled&&audio.LastCue==WorldCue.Restore);
        var restored=audio.GetNode<AudioStreamPlayer2D>("FlowAmbience");
        Check("TC-V74-FLOW-01",restored.Stream is AudioStreamOggVorbis restoredClip&&restoredClip.Loop&&restoredClip.GetLength()>7&&restored.Bus=="Ambience");
        count=audio.CueCount;Check("TC-428",!npc.RestoreFlow(farm.Farm.Day)&&audio.CueCount==count);
        Check("TC-429",save.TrySave("greenwood",out _,_savePath));
        scenes.ChangeScene(SaveSession.MenuPath);await Wait(tree,scenes,SaveSession.MenuPath);
        ((TitleMenu)tree.CurrentScene).ContinueGame();await Wait(tree,scenes,GreenwoodWorld.Path);
        forest=(GreenwoodWorld)tree.CurrentScene;audio=forest.GetNode<WorldAudio>("WorldAudio");
        Check("TC-430",audio.FlowEnabled&&audio.CueCount==0);
        player=forest.GetNode<PlayerController>("Entities/Player");player.GlobalPosition=forest.GetNode<Node2D>("Entities/VillageExit").GlobalPosition;forest.TryInteract();await Wait(tree,scenes,GreenwoodWorld.VillagePath);
        village=(GreenhavenWorld)tree.CurrentScene;audio=village.GetNode<WorldAudio>("WorldAudio");
        Check("TC-431",audio.FlowEnabled&&audio.CueCount==0);
    }
    private static async Task Wait(SceneTree tree,SceneManager scenes,string path)
    {
        for(int i=0;i<240;i++){if(!scenes.IsTransitioning&&tree.CurrentScene?.SceneFilePath==path)return;await tree.ToSignal(tree,SceneTree.SignalName.ProcessFrame);}
        throw new TimeoutException(path);
    }
    private void Check(string id,bool ok){GD.Print(id+(ok?": PASS":": FAIL"));if(!ok)_failures++;}
}
