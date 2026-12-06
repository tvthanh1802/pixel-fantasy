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

public partial class Week12BilingualTest : Node
{
    private int _failures;
    private readonly string _prefsPath="user://week12_prefs_"+Guid.NewGuid().ToString("N")+".json";
    private readonly string _savePath="user://week12_save_"+Guid.NewGuid().ToString("N")+".json";
    public override void _Ready(){ProcessMode=ProcessModeEnum.Always;CallDeferred(MethodName.Run);}
    private async void Run()
    {
        var tree=GetTree();
        try{if(tree.CurrentScene==this)tree.CurrentScene=null;await Cases(tree);}
        catch(Exception ex){_failures++;GD.PushError(ex.ToString());}
        finally{foreach(string p in new[]{_prefsPath,_savePath,_savePath+".bak",_savePath+".tmp",_savePath+".bak.tmp"})File.Delete(ProjectSettings.GlobalizePath(p));tree.Quit(_failures==0?0:1);}
    }
    private async Task Cases(SceneTree tree)
    {
        var prefs=tree.Root.GetNode<PreferenceSession>("PreferenceSession");prefs.ActivePath=_prefsPath;
        var save=tree.Root.GetNode<SaveSession>("SaveSession");save.ActivePath=_savePath;
        var scenes=tree.Root.GetNode<SceneManager>("SceneManager");
        var farm=tree.Root.GetNode<FarmingSession>("FarmingSession").Farm;
        var npc=tree.Root.GetNode<NpcSession>("NpcSession").State;
        Check("TC-433",!prefs.Load()&&LocaleText.Language=="en"&&LocaleText.T("Settings")=="Settings");
        File.WriteAllText(ProjectSettings.GlobalizePath(_prefsPath),"{\"Schema\":2,\"MasterVolume\":70,\"ReducedMotion\":false,\"LargeDialogue\":false,\"HighContrastMap\":false,\"SfxVolume\":60,\"AmbienceVolume\":30}");
        Check("TC-434",prefs.Load()&&prefs.Current.Language=="en"&&prefs.Current.SfxVolume==60);
        Check("TC-435",!prefs.TryCommit(prefs.Current with {Language="xx"}));
        Check("TC-436",LocaleText.TranslationCount>=170);
        Check("TC-437","Tiếng Việt Nguyệt Căn Đường".All(c=>ThemeDB.FallbackFont.HasChar(c)));
        tree.ChangeSceneToFile(SaveSession.MenuPath);await Wait(tree,scenes,SaveSession.MenuPath);
        var menu=(TitleMenu)tree.CurrentScene;
        var settings=menu.GetNode<SettingsPanel>("SettingsPanel");
        menu.GetNode<Button>("Settings").EmitSignal(BaseButton.SignalName.Pressed);
        var select=settings.GetNode<OptionButton>("Panel/Language");
        Check("TC-438",settings.Visible&&select.ItemCount==2&&!select.Disabled&&select.GetItemText(1)=="Tiếng Việt");
        select.Select(1);settings.Cancel();
        Check("TC-439",LocaleText.Language=="en"&&menu.GetNode<Button>("Settings").Text=="Settings");
        settings.Open();select.Select(1);
        Check("TC-440",settings.Apply()&&LocaleText.Language=="vi"&&menu.GetNode<Button>("Settings").Text=="Cài đặt");
        Check("TC-441",menu.GetNode<Button>("NewGame").Text=="Hành trình mới"&&prefs.Load()&&prefs.Current.Language=="vi");
        settings.Open();Check("TC-442",select.Selected==1&&settings.GetNode<Button>("Panel/Apply").Text=="Áp dụng");settings.Cancel();
        Check("TC-443",menu.StartNew()&&!menu.StartNew());await Wait(tree,scenes,CharacterCreation.Path);
        var creation=(CharacterCreation)tree.CurrentScene;
        Check("TC-444",creation.GetNode<LineEdit>("Form/NameInput").Text=="Lữ khách");
        creation.GetNode<LineEdit>("Form/NameInput").Text="Minh Anh";
        Check("TC-445",creation.GetNode<Button>("Form/Confirm").Text==LocaleText.T("Continue")&&creation.ConfirmProfile());
        Check("TC-446",creation.GetNode<Control>("Prologue").GetChildren().OfType<Label>().Any(l=>l.Text.Contains("Greenhaven")&&l.Text.Contains("xuân",StringComparison.OrdinalIgnoreCase)));
        creation.AdvanceStory();creation.AdvanceStory();creation.AdvanceStory();await Wait(tree,scenes,GreenwoodWorld.VillagePath);
        var village=(GreenhavenWorld)tree.CurrentScene;
        var player=village.GetNode<PlayerController>("Entities/Player");
        Check("TC-447",village.GetNode<Label>("GuideHud/Root/Hint").Text==LocaleText.F("GUIDE  /  {0}",LocaleText.T(tree.Root.GetNode<ProfileSession>("ProfileSession").Hint)));
        var tools=village.GetNode<AdventureHud>("AdventureHud");
        var map=tools.GetNode<RegionMap>("Journal/RegionMap");
        Check("TC-448",tools.OpenJournal()&&map.Target=="Elara"&&map.TerrainBuildCount==1);
        village.CloseInventory();village.OpenInventory(false);
        Check("TC-449",player.InputLocked&&!village.TryInteract()&&tools.IsOpen&&!village.GetNode<InventoryHud>("InventoryHud").IsOpen);
        tools.Close();tools.OpenJournal();
        Check("TC-450",map.TerrainBuildCount==1&&tools.GetNode<Button>("Journal/Close").Text==LocaleText.T("Close (Esc)"));tools.Close();
        Check("TC-451",tools.OpenSettings());settings=tools.GetNode<SettingsPanel>("SettingsPanel");
        Check("TC-452",settings.GetNode<OptionButton>("Panel/Language").Disabled);settings.ResetDraft();settings.Apply();
        Check("TC-453",LocaleText.Language=="vi"&&!tree.Paused&&!player.InputLocked);
        player.GlobalPosition=village.GetNode<Node2D>("Entities/StorageChest").GlobalPosition;
        Check("TC-454",village.TryInteract()&&village.GetNode<InventoryHud>("InventoryHud").IsOpen);village.CloseInventory();
        player.GlobalPosition=village.GetNode<Node2D>("Entities/Elara").GlobalPosition;
        Check("TC-455",village.TryInteract()&&village.GetNode<Label>("ElaraHud/Root/DialoguePanel/Dialogue").Text.Contains("Greenwood"));
        var elara=village.GetNode<ElaraHud>("ElaraHud");
        Check("TC-456",elara.GetNode<Button>("Root/DialoguePanel/Accept").Text==LocaleText.T("Accept The First Flow"));
        elara.GetNode<Button>("Root/DialoguePanel/Accept").EmitSignal(BaseButton.SignalName.Pressed);elara.Back();
        Check("TC-457",npc.Quest==FirstFlowStage.InvestigateGreenwood&&save.TrySave("greenhaven",out string message,_savePath)&&message=="Đã lưu tiến trình.");
        player.GlobalPosition=village.GetNode<Node2D>("Entities/ForestGate").GlobalPosition;
        Check("TC-458",village.TryInteract()&&!village.TryInteract());await Wait(tree,scenes,GreenwoodWorld.Path);
        var forest=(GreenwoodWorld)tree.CurrentScene;player=forest.GetNode<PlayerController>("Entities/Player");
        player.GlobalPosition=forest.GetNode<Node2D>("Entities/AncientChannel").GlobalPosition;
        Check("TC-459",forest.TryInteract()&&forest.TryInteract());
        var puzzle=forest.GetNode<AetherHud>("AetherHud");
        Check("TC-460",puzzle.IsOpen&&puzzle.GetNode<Button>("Root/PuzzlePanel/Activate").Text==LocaleText.T("Activate channel")&&!forest.TryAttack());
        Check("TC-461",!puzzle.Submit()&&puzzle.GetNode<Label>("Root/PuzzlePanel/Feedback").Text==LocaleText.T("The runes do not align. Read the inscription."));
        for(int i=0;i<3;i++){puzzle.Rotate(i);puzzle.Rotate(i);}
        Check("TC-462",puzzle.Submit()&&npc.IsFlowRestored);
        Check("TC-463",save.TrySave("greenwood",out _,_savePath)&&save.TryReadBackup(out SaveData backup,out _,_savePath)&&backup.Quest==FirstFlowStage.InvestigateGreenwood);
        player.GlobalPosition=forest.GetNode<Node2D>("Entities/VillageExit").GlobalPosition;
        Check("TC-464",forest.TryInteract());await Wait(tree,scenes,GreenwoodWorld.VillagePath);
        village=(GreenhavenWorld)tree.CurrentScene;
        var inventory=tree.Root.GetNode<SessionInventory>("SessionInventory");
        npc.ClaimFlowReward(inventory.Bag,tree.Root.GetNode<FarmingSession>("FarmingSession").Seed);farm.AdvanceDay();
        tools=village.GetNode<AdventureHud>("AdventureHud");tools.OpenJournal();
        Check("TC-465",npc.Quest==FirstFlowStage.RewardClaimed&&tools.GetNode<TextureRect>("Journal/JournalArt").Texture.ResourcePath==FirstFlowIllustration.Path(6)&&tools.GetNode<TextureRect>("Journal/JournalArt").Texture.GetSize()==new Vector2(640,360));tools.Close();
        Check("TC-466",save.TrySave("greenhaven",out _,_savePath)&&save.TryReadBackup(out SaveData prior,out _,_savePath)&&prior.Region=="greenwood");
        File.WriteAllText(ProjectSettings.GlobalizePath(_savePath),"{broken");
        Check("TC-467",!save.TryRead(out _,out _,_savePath)&&save.TryReadBackup(out _,out _,_savePath));
        scenes.ChangeScene(SaveSession.MenuPath);await Wait(tree,scenes,SaveSession.MenuPath);menu=(TitleMenu)tree.CurrentScene;
        Check("TC-468",menu.GetNode<Button>("Continue").Disabled&&menu.GetNode<Button>("Recover").Visible);
        Check("TC-469",menu.RecoverGame());await Wait(tree,scenes,GreenwoodWorld.Path);
        Check("TC-470",npc.Quest==FirstFlowStage.FlowRestored&&File.ReadAllText(ProjectSettings.GlobalizePath(_savePath))=="{broken");
        Check("TC-471",save.TrySave("greenwood",out _,_savePath)&&save.TryReadBackup(out SaveData recovered,out _,_savePath)&&recovered.Region=="greenwood");
        for(int i=0;i<4;i++)
        {
            scenes.ChangeScene(GreenwoodWorld.VillagePath);await Wait(tree,scenes,GreenwoodWorld.VillagePath);
            Check("TC-472-"+i,tree.CurrentScene.GetChildren().Count(x=>x is WorldAudio)==1&&tree.CurrentScene.GetNode<Node>("Entities").GetChildren().Count(x=>x is PlayerController)==1);
            scenes.ChangeScene(GreenwoodWorld.Path);await Wait(tree,scenes,GreenwoodWorld.Path);
        }
        scenes.ChangeScene(SaveSession.MenuPath);await Wait(tree,scenes,SaveSession.MenuPath);menu=(TitleMenu)tree.CurrentScene;
        settings=menu.GetNode<SettingsPanel>("SettingsPanel");settings.Open();settings.GetNode<OptionButton>("Panel/Language").Select(0);
        Check("TC-473",settings.Apply()&&menu.GetNode<Button>("Settings").Text=="Settings"&&prefs.Load()&&LocaleText.Language=="en");
    }
    private static async Task Wait(SceneTree tree,SceneManager scenes,string path)
    {
        for(int i=0;i<240;i++){if(!scenes.IsTransitioning&&tree.CurrentScene?.SceneFilePath==path)return;await tree.ToSignal(tree,SceneTree.SignalName.ProcessFrame);}
        throw new TimeoutException(path);
    }
    private void Check(string id,bool ok){GD.Print(id+(ok?": PASS":": FAIL"));if(!ok)_failures++;}
}
