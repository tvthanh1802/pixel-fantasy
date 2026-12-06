using System;
using System.IO;
using System.Linq;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using Godot;
using PixelFantasy.Core;
using PixelFantasy.Player;
using PixelFantasy.Systems;
using PixelFantasy.UI;
using PixelFantasy.World;

namespace PixelFantasy.Tests;

public partial class Week71UiTest : Node
{
    private int _failures;
    private readonly string _path="user://week71_ui_"+Guid.NewGuid().ToString("N")+".json";
    private readonly string _prefs="user://week71_ui_prefs_"+Guid.NewGuid().ToString("N")+".json";
    public override void _Ready(){ProcessMode=ProcessModeEnum.Always;CallDeferred(MethodName.Run);}
    private async void Run()
    {
        var tree=GetTree();
        try{if(tree.CurrentScene==this)tree.CurrentScene=null;await Cases(tree);}
        catch(Exception ex){_failures++;GD.PushError(ex.ToString());}
        finally
        {
            foreach(string suffix in new[]{"",".bak",".tmp",".bak.tmp"})File.Delete(ProjectSettings.GlobalizePath(_path+suffix));
            File.Delete(ProjectSettings.GlobalizePath(_prefs));tree.Quit(_failures==0?0:1);
        }
    }
    private async Task Wait(SceneTree tree,SceneManager scenes,string path)
    {
        for(int i=0;i<240;i++){await ToSignal(tree,SceneTree.SignalName.ProcessFrame);if(tree.CurrentScene?.SceneFilePath==path&&!scenes.IsTransitioning)return;}
        throw new Exception("Scene transition timed out: "+path);
    }
    private async Task Cases(SceneTree tree)
    {
        var theme=GD.Load<Theme>("res://resources/ui/aether_theme.tres");
        var nine=theme.GetStylebox("normal","Button") as StyleBoxTexture;
        Check("TC-1496",nine!=null&&nine.RegionRect.Size==new Vector2(32,24)&&nine.Texture.GetSize()==new Vector2(160,120));
        Check("TC-1497",theme.GetTypeVariationBase(AetherButtonSkin.Primary)=="Button"&&theme.GetTypeVariationBase(AetherButtonSkin.Danger)=="Button");
        var variants=new[]{"Button",AetherButtonSkin.Primary,AetherButtonSkin.Secondary,AetherButtonSkin.Danger,AetherButtonSkin.Selected};
        Check("TC-1498",variants.All(v=>new[]{"normal","hover","pressed","disabled","focus","hover_pressed"}.All(s=>theme.GetStylebox(s,v) is StyleBoxTexture)));
        Check("TC-1499",theme.GetStylebox("normal",AetherButtonSkin.Primary)!=theme.GetStylebox("normal",AetherButtonSkin.Danger));
        var prefs=tree.Root.GetNode<PreferenceSession>("PreferenceSession");prefs.ActivePath=_prefs;
        prefs.TryCommit(PlayerPreferences.Defaults with {ReducedMotion=true});
        var save=tree.Root.GetNode<SaveSession>("SaveSession");save.ActivePath=_path;save.NewGame();
        var scenes=tree.Root.GetNode<SceneManager>("SceneManager");tree.ChangeSceneToFile(SaveSession.MenuPath);await Wait(tree,scenes,SaveSession.MenuPath);
        var menu=(TitleMenu)tree.CurrentScene;
        var newGame=menu.GetNode<Button>("NewGame");var quit=menu.GetNode<Button>("Quit");
        Check("TC-1500",newGame.ThemeTypeVariation==AetherButtonSkin.Primary&&quit.ThemeTypeVariation==AetherButtonSkin.Danger);
        Check("TC-1501",newGame.Icon?.GetSize()==new Vector2(12,12)&&quit.Icon?.GetSize()==new Vector2(12,12));
        Check("TC-1502",newGame.GetThemeStylebox("normal") is StyleBoxTexture&&newGame.GetThemeStylebox("normal")==theme.GetStylebox("normal",AetherButtonSkin.Primary));
        Check("TC-1503",menu.GetNode<Button>("Continue").Disabled&&menu.GetNode<Button>("Slot1").ThemeTypeVariation==AetherButtonSkin.Selected);
        Check("TC-1504",newGame.MouseDefaultCursorShape==Control.CursorShape.PointingHand&&newGame.HasMeta("aether_feedback_registered"));
        newGame.EmitSignal(Control.SignalName.MouseEntered);
        Check("TC-1505",newGame.SelfModulate.R>1f);
        newGame.EmitSignal(BaseButton.SignalName.ButtonDown);
        Check("TC-1506",newGame.SelfModulate.R<1f);
        newGame.EmitSignal(BaseButton.SignalName.ButtonUp);newGame.EmitSignal(Control.SignalName.MouseExited);
        Check("TC-1507",newGame.SelfModulate==Colors.White&&newGame.Size==new Vector2(212,37));
        menu.GetNode<Button>("Settings").EmitSignal(BaseButton.SignalName.Pressed);
        var settings=menu.GetNode<SettingsPanel>("SettingsPanel");
        Check("TC-1508",settings.Visible&&settings.GetNode<Button>("Panel/Apply").ThemeTypeVariation==AetherButtonSkin.Primary&&settings.GetNode<Button>("Panel/Cancel").ThemeTypeVariation==AetherButtonSkin.Secondary);
        Check("TC-1509",settings.GetNode<OptionButton>("Panel/Resolution").GetThemeStylebox("normal") is StyleBoxTexture);
        settings.Cancel();
        tree.ChangeSceneToFile(GreenwoodWorld.VillagePath);await Wait(tree,scenes,GreenwoodWorld.VillagePath);
        var world=(GreenhavenWorld)tree.CurrentScene;var hud=world.GetNode<InventoryHud>("InventoryHud");
        var slot0=hud.GetNode<TextureButton>("HUD/HotbarSlot0");var slot1=hud.GetNode<TextureButton>("HUD/HotbarSlot1");
        Check("TC-1510",slot0.TextureNormal.ResourcePath.EndsWith("slot_selected.png")&&slot1.TextureNormal.ResourcePath.EndsWith("slot_normal.png")&&slot1.TexturePressed.ResourcePath.EndsWith("slot_pressed.png"));
        hud.Select(1);Check("TC-1511",slot1.TextureNormal.ResourcePath.EndsWith("slot_selected.png")&&slot0.TextureHover.ResourcePath.EndsWith("slot_hover.png"));
        var quick=hud.GetNode<Button>("HUD/QuickBag");Check("TC-1512",quick.Icon!=null&&quick.Size.X==32&&hud.GetNode<Button>("HUD/QuickInteract").Size.X==78);
        var saveButton=world.GetNode<Button>("SaveHud/Root/Save");save.TrySave("greenhaven",out _);
        saveButton.EmitSignal(BaseButton.SignalName.Pressed);Check("TC-1513",saveButton.ThemeTypeVariation==AetherButtonSkin.Danger);
        saveButton.EmitSignal(BaseButton.SignalName.Pressed);Check("TC-1514",saveButton.ThemeTypeVariation==AetherButtonSkin.Primary);
        Check("TC-1515",GD.Load<AudioStream>("res://assets/audio/ui_click.wav")?.GetLength()>0);
        prefs.TryCommit(PlayerPreferences.Defaults with{Language="vi",ReducedMotion=true});
        var journal=world.GetNode<AdventureHud>("AdventureHud");Check("TC-1516",journal.OpenSettings());
        Check("TC-1517",journal.GetNode<SettingsPanel>("SettingsPanel").GetNode<Button>("Panel/Apply").Size.X==154);journal.Close();
    }
    private void Check(string id,bool pass){GD.Print(id+(pass?" PASS":" FAIL"));if(!pass)_failures++;}
}
