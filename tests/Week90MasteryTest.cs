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

public partial class Week90MasteryTest : Node
{
    private int _failures;
    private readonly string _prefs="user://week90_"+Guid.NewGuid().ToString("N")+".json";
    public override void _Ready(){ProcessMode=ProcessModeEnum.Always;CallDeferred(MethodName.Run);}
    private async void Run()
    {
        var tree=GetTree();
        try{if(tree.CurrentScene==this)tree.CurrentScene=null;await Cases(tree);}
        catch(Exception ex){_failures++;GD.PushError(ex.ToString());}
        finally{Input.ActionRelease(InputActions.MoveRight);File.Delete(ProjectSettings.GlobalizePath(_prefs));tree.Quit(_failures==0?0:1);}
    }
    private async Task Wait(SceneTree tree,string path)
    {
        for(int i=0;i<240;i++){await ToSignal(tree,SceneTree.SignalName.ProcessFrame);if(tree.CurrentScene?.SceneFilePath==path)return;}
        throw new Exception("Scene timed out: "+path);
    }
    private async Task Frames(SceneTree tree,int count){for(int i=0;i<count;i++)await ToSignal(tree,SceneTree.SignalName.PhysicsFrame);}
    private static ItemDefinition Item(string id)=>GD.Load<ItemDefinition>($"res://resources/items/{id}.tres");
    private async Task Cases(SceneTree tree)
    {
        var prefs=tree.Root.GetNode<PreferenceSession>("PreferenceSession");prefs.ActivePath=_prefs;
        prefs.TryCommit(PlayerPreferences.Defaults);
        var save=tree.Root.GetNode<SaveSession>("SaveSession");save.ActivePath=_prefs+".save";save.NewGame();
        tree.Root.GetNode<GameManager>("GameManager").StartGame();
        var inv=tree.Root.GetNode<SessionInventory>("SessionInventory");var bag=inv.Bag;
        var farm=tree.Root.GetNode<FarmingSession>("FarmingSession").Farm;
        var combatSession=tree.Root.GetNode<CombatSession>("CombatSession");var combat=combatSession.State;
        var npc=tree.Root.GetNode<NpcSession>("NpcSession");var quest=npc.State;
        var xp=save.Mastery;
        Check("TC-1619",xp.Capture()==default&&xp.Level(MasteryKind.Farming)==1);
        var model=new MasteryModel();
        for(int i=0;i<10;i++)model.Award(MasteryKind.Farming);
        Check("TC-1620",model.Level(MasteryKind.Farming)==2&&model.Fraction(MasteryKind.Farming)==0);
        model.Award(MasteryKind.Gathering,10000);
        Check("TC-1621",model.Level(MasteryKind.Gathering)==MasteryModel.MaxLevel&&model.Fraction(MasteryKind.Gathering)==1&&!MasteryModel.Valid(new MasteryProgress(-1,0,0)));
        var plots=new FarmPlotState[FarmingModel.PlotCount];plots[0]=new FarmPlotState(CropStage.Mature,false);
        farm.Restore(1,plots);
        Check("TC-1622",!farm.TryHarvest(0,bag,Item("wood"),Item("moonroot_seed"))&&xp.Xp(MasteryKind.Farming)==0);
        Check("TC-1623",farm.TryHarvest(0,bag,Item("moonroot"),Item("moonroot_seed"))&&xp.Xp(MasteryKind.Farming)==1);
        Check("TC-1624",!farm.TryHarvest(0,bag,Item("moonroot"),Item("moonroot_seed"))&&xp.Xp(MasteryKind.Farming)==1);
        Check("TC-1625",inv.Gathering.Gather("greenhaven/deadwood",farm.Day,out _)==GatherResult.Success&&xp.Xp(MasteryKind.Gathering)==1);
        Check("TC-1626",inv.Gathering.Gather("greenhaven/deadwood",farm.Day,out _)==GatherResult.Recovering&&xp.Xp(MasteryKind.Gathering)==1);
        Check("TC-1627",npc.Memory.Discover(MemoryClue.ForestInscription)&&xp.Xp(MasteryKind.Adventure)==3&&!npc.Memory.Discover(MemoryClue.ForestInscription));
        tree.ChangeSceneToFile(GreenwoodWorld.VillagePath);await Wait(tree,GreenwoodWorld.VillagePath);
        var world=(GreenhavenWorld)tree.CurrentScene;var player=world.Entities.GetNode<PlayerController>("Player");
        var sky=world.GetNode<SkyShadows>("Environment/Ground/SkyShadows");int draws=sky.RedrawCount;
        sky._Process(.01);Check("TC-1628",sky.Visible&&sky.RedrawCount==draws);
        sky._Process(.11);Check("TC-1629",sky.RedrawCount==draws+1);
        prefs.TryCommit(prefs.Current with{ReducedMotion=true});sky._Process(.1);draws=sky.RedrawCount;sky._Process(1);
        Check("TC-1630",sky.RedrawCount==draws);
        var garrick=world.Entities.GetNode<Node2D>("Garrick");var pose=garrick.GetNode<NpcIdlePose>("IdlePose");var art=garrick.GetNode<Sprite2D>("Sprite2D");var anchor=art.Position;
        Check("TC-1631",garrick.HasNode("ContactShadow")&&!pose.IsProcessing());
        prefs.TryCommit(PlayerPreferences.Defaults);Check("TC-1632",pose.IsProcessing());pose._Process(1.7);
        Check("TC-1633",Mathf.Abs(art.Position.Y-anchor.Y)<=1&&art.Position.X==anchor.X);
        prefs.TryCommit(prefs.Current with{ReducedMotion=true});Check("TC-1634",art.Position==anchor&&!pose.IsProcessing());prefs.TryCommit(PlayerPreferences.Defaults);
        var cycle=world.GetNode<DayNightCycle>("DayNightCycle");int lighting=cycle.LightUpdates;cycle.Tick(0);cycle.Tick(0);
        Check("TC-1635",cycle.LightUpdates==lighting);
        farm.Restore(6,farm.CapturePlots(),780);cycle.Tick(0);sky._Process(.1);
        var weather=world.GetNode<WeatherPresentation>("WeatherPresentation");weather.Refresh();
        var rain=weather.GetNode<RainStreaks>("RainCanvas/RainStreaks");
        Check("TC-1636",!sky.Visible&&rain.Visible&&rain.IsProcessing()&&cycle.LightUpdates==lighting+1);
        int r=rain.RedrawCount;rain._Process(.04);Check("TC-1637",rain.RedrawCount==r+1);
        prefs.TryCommit(prefs.Current with{ReducedMotion=true});weather.Refresh();
        Check("TC-1638",!rain.Visible&&!rain.IsProcessing()&&weather.PuddlesVisible);
        prefs.TryCommit(PlayerPreferences.Defaults);
        var adventure=world.GetNode<AdventureHud>("AdventureHud");
        var feedback=tree.Root.GetNode<ButtonFeedback>("GameManager/ButtonFeedback");
        var probe=new Button{Name="TintProbe",Size=new Vector2(100,25)};world.AddChild(probe);
        probe.EmitSignal(Control.SignalName.MouseEntered);
        Check("TC-1664",feedback.ActiveTintCount>0&&feedback.IsProcessing());
        feedback._Process(.1);Check("TC-1665",probe.SelfModulate.R>1&&feedback.ActiveTintCount==0&&!feedback.IsProcessing());
        probe.EmitSignal(BaseButton.SignalName.ButtonDown);probe.QueueFree();await ToSignal(tree,SceneTree.SignalName.ProcessFrame);await ToSignal(tree,SceneTree.SignalName.ProcessFrame);
        Check("TC-1666",feedback.ActiveTintCount==0&&!feedback.IsProcessing());
        Check("TC-1639",adventure.OpenMastery()&&tree.Paused&&player.InputLocked);
        var panel=adventure.GetNode<MasteryPanel>("MasteryPanel");var sheet=panel.GetNode<Panel>("Panel");
        Check("TC-1640",sheet.GetNode<Label>("Skill0").Text.Contains("1 XP")&&Mathf.IsEqualApprox(sheet.GetNode<PixelMeter>("Xp0").Fraction,.1f));
        Check("TC-1641",sheet.GetNode<Label>("Spell").Text.Contains("unlock"));
        adventure.Close();Check("TC-1642",!tree.Paused&&!panel.Visible);
        prefs.TryCommit(prefs.Current with{Language="vi"});adventure.OpenMastery();
        Check("TC-1643",sheet.GetNode<Label>("Title").Text=="Thành thạo / Kỹ năng");adventure.Close();prefs.TryCommit(PlayerPreferences.Defaults);
        tree.ChangeSceneToFile(GreenwoodWorld.Path);await Wait(tree,GreenwoodWorld.Path);var forest=(GreenwoodWorld)tree.CurrentScene;
        player=forest.Entities.GetNode<PlayerController>("Player");
        var hud=forest.GetNode<InventoryHud>("InventoryHud");var quick=hud.GetNode<Button>("HUD/QuickPulse");
        Check("TC-1644",quick.Disabled&&!forest.TryAetherPulse()&&combat.PulseCooldown==0);
        quest.AcceptFirstFlow();quest.DiscoverChannel();for(int i=0;i<3;i++){quest.RotateRune(i);quest.RotateRune(i);}
        Check("TC-1645",quest.RestoreFlow(farm.Day)&&xp.Xp(MasteryKind.Adventure)==13&&!quest.RestoreFlow(farm.Day));
        var slime=forest.Entities.GetNode<CharacterBody2D>("Slime");
        player.GlobalPosition=slime.GlobalPosition+new Vector2(0,100);
        Check("TC-1646",!forest.TryAetherPulse()&&combat.PulseCooldown==0);
        player.GlobalPosition=slime.GlobalPosition+new Vector2(0,40);
        Check("TC-1647",!forest.TryAetherPulse()&&combat.PulseCooldown==0);
        player.GlobalPosition=slime.GlobalPosition+new Vector2(0,-40);
        Check("TC-1648",AetherPulse.CanReach(player,slime)&&forest.TryAetherPulse()&&combat.SlimeHealth==3);
        combat.Action.Advance(.16);var pulse=forest.GetNode<AetherBolt>("AetherBolt");
        Check("V73-pulse-flight",pulse.InFlight&&combat.SlimeHealth==3);pulse.Advance(1);
        Check("V73-pulse-impact",combat.SlimeHealth==2&&xp.Xp(MasteryKind.Adventure)==14);
        hud._Process(0);Check("TC-1649",quick.Disabled&&quick.Text.Contains("3s")&&!forest.TryAetherPulse());
        pulse.Advance(1);Check("TC-1650",!pulse.InFlight&&combat.SlimeHealth==2);
        combat.Tick(3);hud._Process(0);Check("TC-1651",!quick.Disabled&&combat.CanPulse);
        player.InputLocked=true;Check("TC-1652",!forest.TryAetherPulse());player.InputLocked=false;
        tree.ChangeSceneToFile(AncientMineWorld.Path);await Wait(tree,AncientMineWorld.Path);var mine=(AncientMineWorld)tree.CurrentScene;
        player=mine.Entities.GetNode<PlayerController>("Player");var sentinel=mine.Entities.GetNode<Node2D>("AncientSentinel");
        player.GlobalPosition=sentinel.GlobalPosition+new Vector2(0,-40);
        Check("TC-1653",!mine.TryAetherPulse());
        combatSession.Construct.Awaken();Check("TC-1654",mine.TryAetherPulse()&&combatSession.Construct.Health==4);
        combat.Action.Advance(.16);mine.GetNode<AetherBolt>("AetherBolt").Advance(1);
        Check("V73-mine-impact",combatSession.Construct.Health==3&&xp.Xp(MasteryKind.Adventure)==15);
        Check("TC-1655",!mine.TryAetherPulse()&&combatSession.Construct.Health==3);
        combat.Tick(3);
        // A physical obstacle between the actor and target blocks the pulse without consuming cooldown.
        var wall=new StaticBody2D{Position=mine.ToLocal((player.GlobalPosition+sentinel.GlobalPosition)/2),CollisionLayer=1};
        wall.AddChild(new CollisionShape2D{Shape=new RectangleShape2D{Size=new Vector2(20,8)}});
        mine.AddChild(wall);await Frames(tree,2);
        Check("TC-1661",!AetherPulse.CanReach(player,sentinel)&&!mine.TryAetherPulse()&&combat.PulseCooldown==0);
        wall.QueueFree();await Frames(tree,2);
        var mineHud=mine.GetNode<InventoryHud>("InventoryHud");mineHud._Process(0);
        mineHud.GetNode<Button>("HUD/QuickPulse").EmitSignal(BaseButton.SignalName.Pressed);
        combat.Action.Advance(.16);mine.GetNode<AetherBolt>("AetherBolt").Advance(1);
        Check("TC-1662",combatSession.Construct.Health==2&&combat.PulseCooldown>0);
        combat.Tick(3);player.GlobalPosition=sentinel.GlobalPosition+new Vector2(0,-40);
        mine._UnhandledInput(new InputEventKey{Keycode=Key.Q,Pressed=true});
        Check("V73-mine-key-preimpact",combat.Action.Active&&combatSession.Construct.Health==2);
        combat.Action.Advance(.16);
        mine.GetNode<AetherBolt>("AetherBolt").Advance(1);
        Check("TC-1663",combatSession.Construct.Health==1&&combat.PulseCooldown>0);
        var snapshot=xp.Capture();
        Check("TC-1656",save.TrySave("ancientmine",out _)&&save.TryRead(out _,out _));
        string path=ProjectSettings.GlobalizePath(save.ActivePath);string raw=File.ReadAllText(path);
        save.NewGame();Check("TC-1657",xp.Capture()==default&&combat.PulseCooldown==0);
        Check("TC-1658",save.TryRead(out var snap,out _)&&save.TryRestore(snap)&&xp.Capture()==snapshot);
        var json=System.Text.Json.Nodes.JsonNode.Parse(raw).AsObject();json.Remove("Mastery");File.WriteAllText(path,json.ToJsonString());
        Check("TC-1659",save.TryRead(out snap,out _)&&save.TryRestore(snap)&&xp.Capture()==default&&quest.IsFlowRestored);
        json["Mastery"]=System.Text.Json.Nodes.JsonNode.Parse("{\"Farming\":-1,\"Gathering\":0,\"Adventure\":0}");
        File.WriteAllText(path,json.ToJsonString());Check("TC-1660",!save.TryRead(out _,out _));
        File.Delete(path);
    }
    private void Check(string id,bool pass){GD.Print(id+(pass?" PASS":" FAIL"));if(!pass)_failures++;}
}

