using System;
using System.IO;
using System.Threading.Tasks;
using Godot;
using PixelFantasy.Core;
using PixelFantasy.Player;
using PixelFantasy.Systems;
using PixelFantasy.UI;
using PixelFantasy.World;

namespace PixelFantasy.Tests;

public partial class Week280MenuTest:Node
{
    private int _failures;
    private readonly string _savePath="user://week280_menu_"+Guid.NewGuid().ToString("N")+".json";
    private readonly string _prefsPath="user://week280_menu_prefs_"+Guid.NewGuid().ToString("N")+".json";

    public override void _Ready(){ProcessMode=ProcessModeEnum.Always;CallDeferred(MethodName.Run);}
    private async void Run()
    {
        var tree=GetTree();
        try
        {
            if(tree.CurrentScene==this)tree.CurrentScene=null;
            await Cases(tree);
        }
        catch(Exception ex){_failures++;GD.PushError(ex.ToString());}
        finally
        {
            foreach(string suffix in new[]{"",".tmp",".bak",".bak.tmp",".auto"})File.Delete(ProjectSettings.GlobalizePath(_savePath+suffix));
            File.Delete(ProjectSettings.GlobalizePath(_prefsPath));
            tree.Quit(_failures==0?0:1);
        }
    }
    private async Task Cases(SceneTree tree)
    {
        var game=tree.Root.GetNode<GameManager>("GameManager");
        var scenes=tree.Root.GetNode<SceneManager>("SceneManager");
        var prefs=tree.Root.GetNode<PreferenceSession>("PreferenceSession");prefs.ActivePath=_prefsPath;
        var save=tree.Root.GetNode<SaveSession>("SaveSession");save.ActivePath=_savePath;
        prefs.TryCommit(PlayerPreferences.Defaults);save.NewGame();
        tree.ChangeSceneToFile(SaveSession.MenuPath);await Wait(tree,scenes,SaveSession.MenuPath);
        var title=(TitleMenu)tree.CurrentScene;
        var newGame=title.GetNode<Button>("NewGame");
        var settings=title.GetNode<SettingsPanel>("SettingsPanel");
        Check("MENU-001",title.HasNode("MenuShade")&&newGame.GetThemeStylebox("normal") is StyleBoxTexture,"shared fantasy menu theme");
        settings.Open();
        Check("MENU-002",newGame.FocusMode==Control.FocusModeEnum.None,"no keyboard input leaks beneath settings");
        var language=settings.GetNode<OptionButton>("Panel/Language");
        Check("MENU-003",!language.Disabled&&!language.FocusNext.IsEmpty&&!language.FocusPrevious.IsEmpty,"settings keyboard focus loop");
        Check("MENU-018",title.HasNode("TitleAtmosphere"),"animated title layer");
        var fullscreen=settings.GetNode<CheckButton>("Panel/Fullscreen");
        var vsync=settings.GetNode<CheckButton>("Panel/Vsync");
        fullscreen.ButtonPressed=true;vsync.ButtonPressed=false;
        Check("MENU-019",settings.Apply()&&prefs.Current.Fullscreen&&!prefs.Current.Vsync,"display preferences commit");
        Check("MENU-020",prefs.Load()&&prefs.Current.Fullscreen&&!prefs.Current.Vsync,"display preferences round trip");
        prefs.TryCommit(PlayerPreferences.Defaults with { Language="vi", ReducedMotion=true });
        Check("MENU-027",newGame.Text==LocaleText.T("New adventure")&&newGame.Text!="New adventure","Vietnamese title");
        Check("MENU-028",!title.GetNode<TitleAtmosphere>("TitleAtmosphere").IsProcessing(),"reduced motion disables atmosphere");
        settings.Open();
        Check("MENU-029",language.Selected==1,"Vietnamese settings selection");
        language.Select(0);
        settings.Apply();
        Check("MENU-030",newGame.Text=="New adventure","English title restored");
        prefs.TryCommit(PlayerPreferences.Defaults);
        settings.Open(); settings.Cancel();
        Check("MENU-004",newGame.FocusMode==Control.FocusModeEnum.All&&!settings.Visible,"restore menu focus after cancel");
        title.GetNode<Button>("Help").EmitSignal(BaseButton.SignalName.Pressed);
        var help=title.GetNode<AcceptDialog>("HelpDialog");
        Check("MENU-022",help.Visible&&!title.StartNew(),"help blocks adventure start");
        help.Hide();
        Check("MENU-023",title.SelectSlot(2)&&save.ActiveSlot==2&&title.SelectSlot(1),"three slot selection");
        Check("MENU-032",!title.SelectLatestSave(),"empty profiles have no latest save");
        Check("MENU-005",title.StartNew(),"new adventure");
        await Wait(tree,scenes,CharacterCreation.Path);
        var creation=(CharacterCreation)tree.CurrentScene;
        creation.SelectOutfit(1);
        creation.RotatePreview();
        creation.GetNode<Button>("Form/WalkPreview").EmitSignal(BaseButton.SignalName.Pressed);
        Check("MENU-033",creation.IsProcessing(),"walking preview runs");
        creation.GetNode<Button>("Form/WalkPreview").EmitSignal(BaseButton.SignalName.Pressed);
        creation.GetNode<Button>("Form/RandomOutfit").EmitSignal(BaseButton.SignalName.Pressed);
        creation.SelectOutfit(1);
        Check("MENU-021",creation.GetNode<TextureRect>("Form/Preview").Texture!=null,"direction preview");
        Check("MENU-006",creation.GetNode<Button>("Form/"+ProfileSession.Outfits[1]).ThemeTypeVariation==AetherButtonSkin.Selected,"selected outfit remains visually distinct");
        creation.GetNode<LineEdit>("Form/NameInput").Text="Linh";
        Check("MENU-007",creation.ConfirmProfile(),"profile validation");
        Check("MENU-031",creation.GetNode<Control>("Prologue").Visible,"cinematic intro page visible");
        creation.Back();
        Check("MENU-008",creation.GetNode<Control>("Form").Visible,"prologue back to profile");
        Check("MENU-035",!creation.SkipIntro(),"skip cannot bypass profile validation");
        creation.ConfirmProfile();
        Check("MENU-036",creation.SkipIntro()&&!creation.SkipIntro(),"skip starts exactly one adventure");
        await Wait(tree,scenes,GreenwoodWorld.VillagePath);
        var world=(GreenhavenWorld)tree.CurrentScene;
        var tools=world.GetNode<AdventureHud>("AdventureHud");
        var pause=tools.GetNode<PausePanel>("PausePanel");
        var player=world.GetNode<PlayerController>("Entities/Player");
        Check("MENU-037",world.GetNode<GuideHud>("GuideHud").GetNode<Label>("Root/GuideProgress").Text.Contains("0/5"),"action guide initial progress");
        Check("MENU-038",tools.OpenEquipment(),"equipment preview opens");
        var equipment=tools.GetNode<EquipmentPanel>("EquipmentPanel");
        var portrait=equipment.GetNode<TextureRect>("Panel/Character");
        var before=portrait.Texture;
        equipment.GetNode<Button>("Panel/RotatePortrait").EmitSignal(BaseButton.SignalName.Pressed);
        Check("MENU-039",portrait.Texture!=null&&portrait.Texture!=before,"equipment portrait rotates");
        equipment.GetNode<Button>("Panel/Close").EmitSignal(BaseButton.SignalName.Pressed);
        Check("MENU-009",tools.OpenPause()&&pause.Visible&&game.IsPaused&&tree.Paused&&player.InputLocked,"pause owned by AdventureHud");
        Check("MENU-010",!tools.OpenPause()&&!world.TryInteract(),"no nested commands or gameplay while paused");
        pause.GetNode<Button>("Panel/Settings").EmitSignal(BaseButton.SignalName.Pressed);
        settings=tools.GetNode<SettingsPanel>("SettingsPanel");
        Check("MENU-011",settings.Visible&&!pause.Visible&&tree.Paused,"settings opens under same pause");
        settings.Cancel();
        Check("MENU-012",pause.Visible&&!settings.Visible&&tree.Paused&&player.InputLocked,"cancel settings returns to pause without resuming");
        var saveButton=pause.GetNode<Button>("Panel/Save");
        saveButton.EmitSignal(BaseButton.SignalName.Pressed);
        Check("MENU-013",save.TryRead(out _,out _)&&game.IsPaused,"save while paused");
        string original=File.ReadAllText(ProjectSettings.GlobalizePath(_savePath));
        tree.Root.GetNode<FarmingSession>("FarmingSession").Farm.AdvanceDay();
        saveButton.EmitSignal(BaseButton.SignalName.Pressed);
        Check("MENU-014",saveButton.Text==LocaleText.T("Overwrite?")&&File.ReadAllText(ProjectSettings.GlobalizePath(_savePath))==original,"overwrite requires second click");
        saveButton.EmitSignal(BaseButton.SignalName.Pressed);
        Check("MENU-015",File.ReadAllText(ProjectSettings.GlobalizePath(_savePath))!=original&&save.TryReadBackup(out _,out _),"validated backup preserved");
        var leave=pause.GetNode<Button>("Panel/Menu");
        leave.EmitSignal(BaseButton.SignalName.Pressed);
        Check("MENU-016",leave.Text==LocaleText.T("Leave?")&&tree.CurrentScene==world,"leave requires confirmation");
        pause.GetNode<Button>("Panel/Continue").EmitSignal(BaseButton.SignalName.Pressed);
        Check("MENU-017",!pause.Visible&&!tree.Paused&&!player.InputLocked&&game.IsPlaying,"resume resets confirmation");
        Check("MENU-024",scenes.ChangeScene(SaveSession.MenuPath)==Error.Ok,"return to title");
        await Wait(tree,scenes,SaveSession.MenuPath);
        title=(TitleMenu)tree.CurrentScene;
        Check("MENU-034",title.SelectLatestSave()&&save.ActiveSlot==1,"latest valid save selected");
        Check("MENU-025",!title.StartNew()&&!scenes.IsTransitioning,"occupied slot requires confirmation");
        Check("MENU-026",title.ContinueGame(),"continue saved adventure");
        await Wait(tree,scenes,GreenwoodWorld.VillagePath);
    }
    private static async Task Wait(SceneTree tree,SceneManager scenes,string path)
    {
        for(int i=0;i<240;i++)
        {
            if(!scenes.IsTransitioning&&tree.CurrentScene?.SceneFilePath==path)return;
            await tree.ToSignal(tree,SceneTree.SignalName.ProcessFrame);
        }
        throw new TimeoutException(path);
    }
    private void Check(string id,bool pass,string label){GD.Print("TC-"+id+(pass?": PASS ":": FAIL ")+label);if(!pass)_failures++;}
}
