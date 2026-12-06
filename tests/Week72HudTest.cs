using System;
using System.IO;
using System.Threading.Tasks;
using Godot;
using PixelFantasy.Core;
using PixelFantasy.Systems;
using PixelFantasy.UI;
using PixelFantasy.World;

namespace PixelFantasy.Tests;

public partial class Week72HudTest : Node
{
    private int _failures;
    private readonly string _prefs="user://week72_"+Guid.NewGuid().ToString("N")+".json";
    public override void _Ready(){ProcessMode=ProcessModeEnum.Always;CallDeferred(MethodName.Run);}
    private async void Run()
    {
        var tree=GetTree();
        try{if(tree.CurrentScene==this)tree.CurrentScene=null;await Cases(tree);}
        catch(Exception ex){_failures++;GD.PushError(ex.ToString());}
        finally{File.Delete(ProjectSettings.GlobalizePath(_prefs));tree.Quit(_failures==0?0:1);}
    }
    private async Task Wait(SceneTree tree, string path)
    {
        for(int i=0;i<240;i++){await ToSignal(tree,SceneTree.SignalName.ProcessFrame);if(tree.CurrentScene?.SceneFilePath==path)return;}
        throw new Exception("Scene transition timed out: "+path);
    }
    private async Task Cases(SceneTree tree)
    {
        var prefs=tree.Root.GetNode<PreferenceSession>("PreferenceSession");prefs.ActivePath=_prefs;
        prefs.TryCommit(PlayerPreferences.Defaults with {ReducedMotion=true});
        tree.Root.GetNode<SaveSession>("SaveSession").NewGame();tree.Root.GetNode<GameManager>("GameManager").StartGame();
        var combat=tree.Root.GetNode<CombatSession>("CombatSession").State;
        var quest=tree.Root.GetNode<NpcSession>("NpcSession").State;
        tree.ChangeSceneToFile(GreenwoodWorld.VillagePath);await Wait(tree,GreenwoodWorld.VillagePath);
        var village=(GreenhavenWorld)tree.CurrentScene;var hud=village.GetNode<InventoryHud>("InventoryHud");
        var root=hud.GetNode<Control>("HUD");
        hud.SetHudMode(GameplayHudMode.Minimal);
        Check("V27-06",hud.Mode==GameplayHudMode.Minimal);
        hud.Select(7);Check("V27-07",hud.CycleHotbar(1)&&hud.SelectedIndex==0);
        Check("V27-08",hud.CycleHotbar(-1)&&hud.SelectedIndex==7);
        hud.SetHotbarLocked(true);
        Check("V27-09",hud.HotbarLocked&&hud.BeginSlotDrag(false,7,true)==0);
        hud.SetHotbarLocked(false);
        hud.SetHudMode(GameplayHudMode.Cinematic);
        Check("V27-10",!root.Visible&&!hud.CycleHotbar(1));
        hud.Open(false);Check("V27-11",root.Visible&&!hud.CycleHotbar(1));hud.Close();
        hud.SetHudMode(GameplayHudMode.Standard);
        Check("V27-12",root.Visible&&!hud.HotbarLocked);
        var lead30=Vector2.Zero;var lead144=Vector2.Zero;
        for(int i=0;i<60;i++)lead30=PixelFantasy.Player.CameraLookAhead.EaseLead(lead30,new Vector2(8,0),1.0/30);
        for(int i=0;i<288;i++)lead144=PixelFantasy.Player.CameraLookAhead.EaseLead(lead144,new Vector2(8,0),1.0/144);
        Check("V34-FEEL-01",lead30.DistanceTo(lead144)<.01f);
        Check("V34-FEEL-02",MovementPad.Resolve(new Vector2(7,0),Vector2.Zero,34).Length()<.05f);
        Check("V34-FEEL-03",MovementPad.Resolve(new Vector2(68,0),Vector2.Zero,34)==Vector2.Right);
        hud.Select(0);
        Vector2 screen(Vector2 p)=>root.GetGlobalTransformWithCanvas()*p;
        Check("V28-HUD-01",hud.IsPointerOverHud(screen(new Vector2(10,10))));
        Check("V28-HUD-02",!hud.IsPointerOverHud(screen(new Vector2(320,170))));
        hud.SetHudMode(GameplayHudMode.Cinematic);
        Check("V28-HUD-03",!hud.IsPointerOverHud(screen(new Vector2(10,10))));
        hud.SetHudMode(GameplayHudMode.Standard);
        var bag=tree.Root.GetNode<SessionInventory>("SessionInventory").Bag;
        var wood=GD.Load<ItemDefinition>("res://resources/items/wood.tres");
        Check("V28-HUD-04",bag.TryAdd(wood,1));
        hud._Process(0);
        var receipt=root.GetNode<Label>("ItemReceipt");
        Check("V28-HUD-05",receipt.Visible&&receipt.Text.Contains("+1"));
        Check("V29-HUD-01",bag.TryAdd(wood,2));hud._Process(0);
        Check("V29-HUD-02",receipt.Text.Contains("+3"));
        Check("V29-HUD-03",InventoryHud.ClampHud(new Vector2(-50,-50),new Vector2(280,24))==new Vector2(8,8));
        Check("V29-HUD-04",InventoryHud.ClampHud(new Vector2(900,900),new Vector2(280,24))==new Vector2(352,328));
        hud._Process(4);
        Check("V28-HUD-06",!receipt.Visible);
        Check("V29-HUD-05",bag.TryAdd(wood,1));hud._Process(0);
        Check("V29-HUD-06",receipt.Text.Contains("+1")&&!receipt.Text.Contains("+4"));
        var mastery=tree.Root.GetNode<SaveSession>("SaveSession").Mastery;
        mastery.Award(MasteryKind.Gathering,MasteryModel.Step);hud._Process(0);
        Check("V28-HUD-07",root.GetNode<Label>("XpToast").Text.Contains("Level up!"));
        var vitals=root.GetNode<AdventureVitals>("Vitals");
        var health=vitals.GetNode<PixelMeter>("Health");var attack=vitals.GetNode<PixelMeter>("AttackRecovery");
        Check("TC-1518",root.GetNode<Panel>("HeaderBackground").GetThemeStylebox("panel") is StyleBoxTexture);
        Check("TC-1519",health.Segments==CombatModel.MaxHealth&&health.Fraction==1&&health.DisplayFraction==1);
        Check("TC-1520",!attack.Visible&&health.MouseFilter==Control.MouseFilterEnum.Ignore);
        combat.TryDamage();vitals.Refresh(false);
        Check("TC-1521",health.Fraction==.8f&&health.DisplayFraction==.8f&&vitals.GetNode<Label>("HealthLabel").Text=="HP 4/5");
        combat.Rest();vitals.Refresh(false);
        Check("TC-1522",health.DisplayFraction==1);
        prefs.TryCommit(PlayerPreferences.Defaults with{Language="vi",ReducedMotion=false});combat.TryDamage();vitals.Refresh(false);
        Check("TC-1523",health.Fraction==.8f&&health.DisplayFraction==1&&vitals.GetNode<Label>("HealthLabel").Text=="Máu 4/5");
        health._Process(1);
        Check("TC-1524",health.DisplayFraction==health.Fraction&&!health.IsProcessing());
        health.SetFraction(float.NaN,true);Check("TC-1525",health.Fraction==0);
        health.SetFraction(2,true);Check("TC-1526",health.Fraction==1);
        prefs.TryCommit(PlayerPreferences.Defaults with{ReducedMotion=true});
        hud.SetPrompt("Interact");Check("TC-1527",root.GetNode<Panel>("PromptFrame").Visible&&root.GetNode<Panel>("PromptFrame").MouseFilter==Control.MouseFilterEnum.Ignore);
        hud.Open(false);Check("TC-1528",!root.GetNode<Panel>("PromptFrame").Visible);hud.Close();
        hud.Notify("Test");Check("TC-1529",root.GetNode<Panel>("FeedbackFrame").Visible);hud._Process(3);
        Check("TC-1530",!root.GetNode<Panel>("FeedbackFrame").Visible);
        var elara=village.GetNode<ElaraHud>("ElaraHud");var panel=elara.GetNode<Panel>("Root/DialoguePanel");
        Check("TC-1531",panel.GetThemeStylebox("panel") is StyleBoxTexture&&panel.GetNode<Panel>("PortraitFrame").MouseFilter==Control.MouseFilterEnum.Ignore);
        Check("TC-1532",panel.GetNode<Panel>("SpeechFrame").GetRect().End.Y<=panel.GetNode<Button>("ShopPage").Position.Y);
        Check("TC-1533",panel.GetNode<Button>("ShopPage").GetRect().End.Y<=panel.GetNode<Label>("Balance").Position.Y&&panel.GetNode<Label>("Balance").GetRect().End.Y<=panel.GetNode<Button>("BuySeed").Position.Y);
        var journal=village.GetNode<AdventureHud>("AdventureHud");
        Check("TC-1534",journal.OpenJournal());
        var progress=journal.GetNode<PixelMeter>("Journal/QuestProgress");
        Check("TC-1535",progress.Segments==4&&progress.Fraction==0&&journal.GetNode<Label>("Journal/QuestStage").Text.EndsWith("0/4"));
        journal.Close();quest.AcceptFirstFlow();journal.OpenJournal();
        Check("TC-1536",progress.Fraction==.25f&&journal.GetNode<Label>("Journal/QuestStage").Text.EndsWith("1/4"));journal.Close();
        combat.Rest();tree.ChangeSceneToFile(GreenwoodWorld.Path);await Wait(tree,GreenwoodWorld.Path);
        vitals=tree.CurrentScene.GetNode<AdventureVitals>("InventoryHud/HUD/Vitals");attack=vitals.GetNode<PixelMeter>("AttackRecovery");health=vitals.GetNode<PixelMeter>("Health");
        Check("TC-1537",attack.Visible&&attack.Fraction==1);
        combat.TryAttackAction();vitals.Refresh(false);
        Check("TC-1538",attack.Fraction==0&&vitals.GetNode<Label>("AttackLabel").Text=="Recovering");
        combat.Tick(CombatModel.AttackInterval/2);vitals.Refresh(false);
        Check("TC-1539",Math.Abs(attack.Fraction-.5f)<.001f);
        combat.Tick(CombatModel.AttackInterval);vitals.Refresh(false);
        Check("TC-1540",attack.Fraction==1&&vitals.GetNode<Label>("AttackLabel").Text=="Attack ready");
        var energy=vitals.GetNode<PixelMeter>("Energy");
        Check("V27-01",Math.Abs(energy.Fraction-.9405f)<.001f);
        Check("V27-02",combat.TryDodge());vitals.Refresh(true);
        Check("V27-03",Math.Abs(energy.Fraction-.7405f)<.001f);
        combat.Tick(CombatModel.DodgeInterval/2);vitals.Refresh(true);
        Check("V27-04",Math.Abs(energy.Fraction-.8845f)<.001f);
        combat.Tick(CombatModel.DodgeInterval);vitals.Refresh(true);
        Check("V27-05",energy.Fraction==1);
        Check("TC-1541",!tree.CurrentScene.GetNode<Label>("InventoryHud/HUD/CombatStatus").Text.Contains("HP"));
    }
    private void Check(string id,bool pass){GD.Print((id.StartsWith("TC-")?id:"TC-"+id)+(pass?" PASS":" FAIL"));if(!pass)_failures++;}
}

