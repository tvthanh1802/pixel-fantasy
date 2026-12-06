using System;
using System.IO;
using System.Threading.Tasks;
using Godot;
using PixelFantasy.Core;
using PixelFantasy.Systems;
using PixelFantasy.UI;
using PixelFantasy.World;

namespace PixelFantasy.Tests;

public partial class Week13ProfilesTest : Node
{
    private int _failures;
    private readonly string _path="user://week13_"+Guid.NewGuid().ToString("N")+".json";
    private readonly string _prefs="user://week13_prefs_"+Guid.NewGuid().ToString("N")+".json";
    public override void _Ready(){ProcessMode=ProcessModeEnum.Always;CallDeferred(MethodName.Run);}

    private async void Run()
    {
        var tree=GetTree();
        var save=tree.Root.GetNode<SaveSession>("SaveSession");
        try
        {
            if(tree.CurrentScene==this)tree.CurrentScene=null;
            save.ActivePath=_path;
            await Cases(tree,save);
        }
        catch(Exception ex){_failures++;GD.PushError(ex.ToString());}
        finally
        {
            for(int slot=1;slot<=3;slot++)
                foreach(string suffix in new[]{"",".tmp",".bak",".bak.tmp"})
                    File.Delete(ProjectSettings.GlobalizePath(save.PathForSlot(slot)+suffix));
            File.Delete(ProjectSettings.GlobalizePath(_prefs));
            tree.Quit(_failures==0?0:1);
        }
    }

    private async Task Cases(SceneTree tree,SaveSession save)
    {
        var prefs=tree.Root.GetNode<PreferenceSession>("PreferenceSession");prefs.ActivePath=_prefs;
        var scenes=tree.Root.GetNode<SceneManager>("SceneManager");
        var profile=tree.Root.GetNode<ProfileSession>("ProfileSession");
        var farm=tree.Root.GetNode<FarmingSession>("FarmingSession").Farm;
        var npc=tree.Root.GetNode<NpcSession>("NpcSession").State;
        prefs.TryCommit(PlayerPreferences.Defaults);
        Check("TC-475",save.ActiveSlot==1&&save.ActivePath==_path&&save.PathForSlot(1)==_path);
        Check("TC-476",save.PathForSlot(2)!=save.PathForSlot(3)&&save.PathForSlot(2)!=_path);
        Check("TC-477",save.PreviewSlot(1).State==AdventureSlotState.Empty&&save.PreviewSlot(2).State==AdventureSlotState.Empty);
        Check("TC-478",!save.SelectSlot(0)&&!save.SelectSlot(4)&&save.ActiveSlot==1);
        save.NewGame();profile.Restore("Alden","azure",GuideFlags.None,false);farm.AdvanceDay();
        Check("TC-479",save.TrySave("greenhaven",out _)&&save.PreviewSlot(1).Data.PlayerName=="Alden");
        string first=File.ReadAllText(ProjectSettings.GlobalizePath(_path));
        Check("TC-480",save.SelectSlot(2)&&!save.TryRead(out _,out _)&&profile.PlayerName=="Alden"&&farm.Day==2);
        save.NewGame();profile.Restore("Linh","ember",GuideFlags.None,false);npc.AcceptFirstFlow();
        Check("TC-481",save.TrySave("greenwood",out _)&&save.PreviewSlot(2).Data.Quest==FirstFlowStage.InvestigateGreenwood);
        Check("TC-482",File.ReadAllText(ProjectSettings.GlobalizePath(_path))==first&&save.PreviewSlot(1).Data.Day==2);
        farm.AdvanceDay();
        Check("TC-483",save.TrySave("greenwood",out _)&&save.TryReadBackup(out SaveData backup,out _)&&backup.Day==1);
        Check("TC-484",!File.Exists(ProjectSettings.GlobalizePath(_path+".bak")));
        var slot2=save.PathForSlot(2);
        File.WriteAllText(ProjectSettings.GlobalizePath(slot2),"{bad");
        Check("TC-485",save.PreviewSlot(2).State==AdventureSlotState.Recoverable&&save.PreviewSlot(2).Data.PlayerName=="Linh");
        File.WriteAllText(ProjectSettings.GlobalizePath(save.PathForSlot(3)),"{broken");
        Check("TC-486",save.PreviewSlot(3).State==AdventureSlotState.Damaged);
        tree.ChangeSceneToFile(SaveSession.MenuPath);await Wait(tree,scenes,SaveSession.MenuPath);
        var title=(TitleMenu)tree.CurrentScene;
        Check("TC-487",title.GetNode<Button>("Slot2").Text.Contains("Linh")&&title.GetNode<Button>("Recover").Visible&&title.GetNode<Button>("Continue").Disabled);
        Check("TC-488",title.GetNode<TextureRect>("SlotArt").Texture.GetSize()==new Vector2(282,72));
        Check("TC-489",title.SelectSlot(1)&&title.GetNode<Button>("Slot1").Text.Contains("Alden")&&!title.GetNode<Button>("Continue").Disabled);
        Check("TC-490",profile.PlayerName=="Linh"&&npc.Quest==FirstFlowStage.InvestigateGreenwood);
        var settings=title.GetNode<SettingsPanel>("SettingsPanel");settings.Open();
        Check("TC-491",!title.SelectSlot(2)&&save.ActiveSlot==1);
        settings.GetNode<OptionButton>("Panel/Language").Select(1);settings.Apply();
        Check("TC-492",title.GetNode<Button>("Slot1").Text.Contains("Ô lưu 1")&&title.GetNode<Button>("Slot2").Text.Contains("Có bản dự phòng"));
        Check("TC-493",title.SelectSlot(3)&&title.GetNode<Button>("Continue").Disabled&&!title.GetNode<Button>("Recover").Visible&&title.GetNode<Button>("Slot3").Text.Contains("Bản lưu bị lỗi"));
        Check("TC-494",title.SelectSlot(2)&&title.RecoverGame()&&!title.SelectSlot(1));await Wait(tree,scenes,GreenwoodWorld.Path);
        Check("TC-495",profile.PlayerName=="Linh"&&farm.Day==1&&save.ActiveSlot==2);
        Check("TC-496",tree.CurrentScene.GetNode<Label>("SaveHud/Root/ActiveSlot").Text=="Ô lưu 2");
        var button=tree.CurrentScene.GetNode<Button>("SaveHud/Root/Save");
        button.EmitSignal(BaseButton.SignalName.Pressed);
        Check("TC-497",button.Text==LocaleText.T("Overwrite?")&&File.ReadAllText(ProjectSettings.GlobalizePath(slot2))=="{bad");
        button.EmitSignal(BaseButton.SignalName.Pressed);
        Check("TC-498",save.PreviewSlot(2).State==AdventureSlotState.Ready&&save.TryReadBackup(out backup,out _)&&backup.Day==1);
        Check("TC-499",File.ReadAllText(ProjectSettings.GlobalizePath(_path))==first);
        scenes.ChangeScene(SaveSession.MenuPath);await Wait(tree,scenes,SaveSession.MenuPath);title=(TitleMenu)tree.CurrentScene;
        Check("TC-500",save.ActiveSlot==2&&title.GetNode<Button>("Slot2").Text.StartsWith("◆"));
        Check("TC-501",title.SelectSlot(1)&&title.ContinueGame());await Wait(tree,scenes,GreenwoodWorld.VillagePath);
        Check("TC-502",profile.PlayerName=="Alden"&&farm.Day==2&&npc.Quest==FirstFlowStage.NotStarted);
        scenes.ChangeScene(SaveSession.MenuPath);await Wait(tree,scenes,SaveSession.MenuPath);title=(TitleMenu)tree.CurrentScene;
        Check("TC-503",title.SelectSlot(3)&&!title.StartNew()&&title.StartNew());await Wait(tree,scenes,CharacterCreation.Path);
        var creation=(CharacterCreation)tree.CurrentScene;creation.GetNode<LineEdit>("Form/NameInput").Text="Mai";
        creation.ConfirmProfile();creation.AdvanceStory();creation.AdvanceStory();creation.AdvanceStory();
        await Wait(tree,scenes,GreenwoodWorld.VillagePath);
        Check("TC-504",profile.PlayerName=="Mai"&&farm.Day==1&&save.ActiveSlot==3&&save.PreviewSlot(3).State==AdventureSlotState.Damaged);
        Check("TC-505",save.TrySave("greenhaven",out _)&&save.PreviewSlot(3).Data.PlayerName=="Mai"&&save.PreviewSlot(1).Data.PlayerName=="Alden"&&save.PreviewSlot(2).Data.PlayerName=="Linh");
        Check("TC-506",prefs.Load()&&prefs.Current.Language=="vi");
    }
    private static async Task Wait(SceneTree tree,SceneManager scenes,string path)
    {
        for(int i=0;i<240;i++){if(!scenes.IsTransitioning&&tree.CurrentScene?.SceneFilePath==path)return;await tree.ToSignal(tree,SceneTree.SignalName.ProcessFrame);}
        throw new TimeoutException(path);
    }
    private void Check(string id,bool ok){GD.Print(id+(ok?": PASS":": FAIL"));if(!ok)_failures++;}
}
