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

public partial class Week10UxTest : Node
{
    private int _failures;
    private readonly string _path="user://week10_preferences_"+Guid.NewGuid().ToString("N")+".json";
    private readonly string _savePath="user://week10_save_"+Guid.NewGuid().ToString("N")+".json";
    public override void _Ready(){ProcessMode=ProcessModeEnum.Always;CallDeferred(MethodName.Run);}
    private async void Run()
    {
        SceneTree tree=GetTree();
        try{if(tree.CurrentScene==this)tree.CurrentScene=null;await Cases(tree);}
        catch(Exception ex){_failures++;GD.PushError(ex.ToString());}
        finally
        {
            File.Delete(ProjectSettings.GlobalizePath(_path));File.Delete(ProjectSettings.GlobalizePath(_savePath));
            tree.CurrentScene?.QueueFree();
            tree.CurrentScene=null;
            await tree.ToSignal(tree,SceneTree.SignalName.ProcessFrame);
            await tree.ToSignal(tree,SceneTree.SignalName.ProcessFrame);
            // Match existing scene-heavy test teardown: drain managed wrappers before Godot Mono shutdown.
            GC.Collect();GC.WaitForPendingFinalizers();GC.Collect();
            await tree.ToSignal(tree,SceneTree.SignalName.ProcessFrame);
            tree.Quit(_failures==0?0:1);
        }
    }
    private async Task Cases(SceneTree tree)
    {
        var prefs=tree.Root.GetNode<PreferenceSession>("PreferenceSession");prefs.ActivePath=_path;
        var game=tree.Root.GetNode<GameManager>("GameManager");
        var scenes=tree.Root.GetNode<SceneManager>("SceneManager");
        var save=tree.Root.GetNode<SaveSession>("SaveSession");save.ActivePath=_savePath;
        var npc=tree.Root.GetNode<NpcSession>("NpcSession").State;
        var farm=tree.Root.GetNode<FarmingSession>("FarmingSession");
        string local=ProjectSettings.GlobalizePath(_path);
        Check("TC-367",!prefs.Load()&&prefs.Current==PlayerPreferences.Defaults);
        Check("TC-368",!prefs.TryCommit(new(-1,false,false,false))&&!File.Exists(local));
        Check("TC-369",prefs.TryCommit(new(0,true,true,true))&&AudioServer.IsBusMute(0));
        Check("TC-370",prefs.Load()&&prefs.Current==new PlayerPreferences(0,true,true,true));
        File.WriteAllText(local,"{\"Schema\":1,\"MasterVolume\":101,\"ReducedMotion\":true,\"LargeDialogue\":true,\"HighContrastMap\":true}");
        Check("TC-371",!prefs.Load()&&prefs.Current==PlayerPreferences.Defaults&&!AudioServer.IsBusMute(0));
        File.WriteAllText(local,"{bad");Check("TC-372",!prefs.Load()&&File.ReadAllText(local)=="{bad");
        prefs.TryCommit(PlayerPreferences.Defaults);
        save.NewGame();save.TrySave("greenhaven",out _,_savePath);string original=File.ReadAllText(ProjectSettings.GlobalizePath(_savePath));
        tree.ChangeSceneToFile(SaveSession.MenuPath);await Wait(tree,scenes,SaveSession.MenuPath);
        var menu=(TitleMenu)tree.CurrentScene;
        menu.GetNode<Button>("Settings").EmitSignal(BaseButton.SignalName.Pressed);
        var settings=menu.GetNode<SettingsPanel>("SettingsPanel");
        Check("TC-373",settings.Visible&&!menu.StartNew()&&!menu.ContinueGame());
        settings.GetNode<HSlider>("Panel/Volume").Value=25;settings.Cancel();
        Check("TC-374",!settings.Visible&&prefs.Current.MasterVolume==80);
        settings.Open();
        settings.GetNode<HSlider>("Panel/Volume").Value=35;
        settings.GetNode<CheckButton>("Panel/ReducedMotion").ButtonPressed=true;
        settings.GetNode<CheckButton>("Panel/LargeDialogue").ButtonPressed=true;
        settings.GetNode<CheckButton>("Panel/HighContrastMap").ButtonPressed=true;
        Check("TC-375",settings.Apply()&&prefs.Current==new PlayerPreferences(35,true,true,true)&&!settings.Visible);
        Check("TC-376",File.ReadAllText(ProjectSettings.GlobalizePath(_savePath))==original&&save.TryRead(out SaveData data,out _,_savePath)&&data.Schema==3);
        Check("TC-377",menu.ContinueGame());await Wait(tree,scenes,GreenwoodWorld.VillagePath);
        var village=(GreenhavenWorld)tree.CurrentScene;var player=village.GetNode<PlayerController>("Entities/Player");
        await tree.ToSignal(tree,SceneTree.SignalName.ProcessFrame);
        Check("TC-378",!village.GetNode<AmbientMotes>("AmbientMotes").Visible);
        var tools=village.GetNode<AdventureHud>("AdventureHud");
        var map=tools.GetNode<RegionMap>("Journal/RegionMap");
        Check("TC-379",tools.OpenJournal()&&tools.IsOpen&&game.IsPaused&&tree.Paused&&player.InputLocked);
        Check("TC-380",map.Target=="Elara"&&map.LandmarkCount==24&&map.MapPosition(new Vector2(640,352)).IsEqualApprox(map.Size));
        var filter=tools.GetNode<OptionButton>("Journal/QuestFilter");filter.Select(2);filter.EmitSignal(OptionButton.SignalName.ItemSelected,2);
        filter.Select(4);filter.EmitSignal(OptionButton.SignalName.ItemSelected,4);
        var ley=tools.GetNode<Panel>("Journal/LeylinePage");
        Check("TC-AI04-LEYLINE",ley.Visible&&ley.GetNode<TextureRect>("LeylineBadge0").Texture.GetWidth()==32&&tools.GetNode<Button>("Journal/Track").Disabled);
        filter.Select(2);filter.EmitSignal(OptionButton.SignalName.ItemSelected,2);
        Check("TC-AI04-RETURN",!ley.Visible);

        Check("TC-V42-JOURNAL",tools.GetNode<Label>("Journal/QuestObjective").Text==LocaleText.T("No matching quests"));
        filter.Select(0);filter.EmitSignal(OptionButton.SignalName.ItemSelected,0);
        Check("TC-V42-MAP",map.CycleLandmark(1)&&map.SelectedLandmark!=null&&map.SetTracked(map.SelectedLandmark));map.SetTracked(null);
        Check("TC-381",tools.GetNode<TextureRect>("Journal/JournalArt").Texture.GetSize()==new Vector2(640,360)&&tools.GetNode<TextureRect>("Journal/JournalArt").Texture.ResourcePath==FirstFlowIllustration.Path(1));
        Check("TC-382",!tools.OpenSettings()&&!village.TryInteract()&&farm.Farm.Day==1);
        tools.Close();Check("TC-V5-MANAGEMENT",tools.OpenManagement());
        var panel=tools.GetNode<Control>("ManagementPanel");var tabs=panel.GetNode<OptionButton>("Panel/Category");
        Check("TC-V6-OVERVIEW",panel.GetNode<Label>("Panel/Heading").Text==LocaleText.T("Overview")&&panel.GetNode<Panel>("Panel/ManagementHeader").GetThemeStylebox("panel") is StyleBoxTexture);
        for(int i=0;i<tabs.ItemCount;i++){tabs.Select(i);tabs.EmitSignal(OptionButton.SignalName.ItemSelected,i);}
        Check("TC-V5-TABS",tabs.ItemCount==10);
        tabs.Select(4);tabs.EmitSignal(OptionButton.SignalName.ItemSelected,4);
        Check("TC-V6-LEYLINES",panel.FindChildren("*","Label",true,false).Any(n=>n is Label l&&l.Text.Contains("Leyline dormant")));
        int rowCount=panel.GetNode<ScrollContainer>("Panel/Rows").GetChild(0).GetChildCount();
        for(int i=0;i<5;i++){tabs.Select(4);tabs.EmitSignal(OptionButton.SignalName.ItemSelected,4);}
        Check("TC-V6-ROWS-REUSED",panel.GetNode<ScrollContainer>("Panel/Rows").GetChild(0).GetChildCount()==rowCount);tools.Close();
        Check("TC-383",!tree.Paused&&!player.InputLocked&&game.IsPlaying);
        village.OpenInventory(false);Check("TC-384",!tools.OpenJournal()&&!tools.OpenSettings());var inventory=village.GetNode<InventoryHud>("InventoryHud");
        Check("TC-V42-FOCUS",inventory.GetNode<TextureButton>("HUD/InventoryPanel/BagSlot0").FocusMode==Control.FocusModeEnum.All&&inventory.GetNode<Button>("HUD/InventoryPanel/UseItem").Visible);
        Check("TC-V6-MANAGEMENT-SKIN",inventory.GetNode<Panel>("HUD/InventoryPanel").GetThemeStylebox("panel") is StyleBoxTexture skin&&skin.Texture.ResourcePath.EndsWith("management/frame_wood.png"));
        village.CloseInventory();
        var dialogue=village.GetNode<ElaraHud>("ElaraHud");
        Check("TC-385",dialogue.GetNode<Label>("Root/DialoguePanel/Dialogue").GetThemeFontSize("font_size")==18);
        Check("TC-386",tools.OpenSettings());settings=tools.GetNode<SettingsPanel>("SettingsPanel");settings.ResetDraft();settings.Cancel();
        Check("TC-387",prefs.Current.MasterVolume==35&&game.IsPlaying);
        tools.OpenSettings();settings.ResetDraft();Check("TC-388",settings.Apply()&&prefs.Current==PlayerPreferences.Defaults&&!tree.Paused);
        await tree.ToSignal(tree,SceneTree.SignalName.ProcessFrame);
        Check("TC-389",village.GetNode<AmbientMotes>("AmbientMotes").Visible&&dialogue.GetNode<Label>("Root/DialoguePanel/Dialogue").GetThemeFontSize("font_size")==15);
        npc.AcceptFirstFlow();tools.OpenJournal();Check("TC-390",map.Target=="ForestGate");tools.Close();
        player.GlobalPosition=village.GetNode<Node2D>("Entities/ForestGate").GlobalPosition;
        Check("TC-391",village.TryInteract());await Wait(tree,scenes,GreenwoodWorld.Path);
        var forest=(GreenwoodWorld)tree.CurrentScene;tools=forest.GetNode<AdventureHud>("AdventureHud");map=tools.GetNode<RegionMap>("Journal/RegionMap");
        Check("TC-392",tools.OpenJournal()&&map.Target=="AncientChannel"&&map.LandmarkCount==8&&!forest.TryAttack()&&!forest.TryInteract());tools.Close();
        npc.DiscoverChannel();tools.OpenJournal();Check("TC-393",map.Target=="AncientChannel"&&QuestJournal.Resolve(true,npc.Quest,false).Description.Contains("align"));tools.Close();
        for(int i=0;i<3;i++){npc.RotateRune(i);npc.RotateRune(i);}npc.RestoreFlow(farm.Farm.Day);
        Check("TC-394",tools.OpenJournal()&&map.Target=="VillageExit");tools.Close();
        Check("TC-395",QuestJournal.Resolve(false,FirstFlowStage.FlowRestored,false).Target=="Elara"&&QuestJournal.Resolve(false,FirstFlowStage.RewardClaimed,false).Target=="Cottage"&&QuestJournal.Resolve(false,FirstFlowStage.RewardClaimed,true).Target=="Elara");
        Check("TC-396",QuestJournal.Resolve(true,FirstFlowStage.NotStarted,false).Target=="VillageExit");
        Check("TC-397",prefs.Load()&&prefs.Current==PlayerPreferences.Defaults);
    }
    private static async Task Wait(SceneTree tree,SceneManager scenes,string path)
    {
        for(int i=0;i<240;i++){if(!scenes.IsTransitioning&&tree.CurrentScene?.SceneFilePath==path)return;await tree.ToSignal(tree,SceneTree.SignalName.ProcessFrame);}
        throw new TimeoutException(path);
    }
    private void Check(string id,bool ok){GD.Print(id+(ok?": PASS":": FAIL"));if(!ok)_failures++;}
}
