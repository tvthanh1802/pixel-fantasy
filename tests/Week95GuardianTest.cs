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

public partial class Week95GuardianTest : Node
{
    private int _failures;
    private readonly string _prefs="user://week95_"+Guid.NewGuid().ToString("N")+".json";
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
        var prefs=tree.Root.GetNode<PreferenceSession>("PreferenceSession");prefs.ActivePath=_prefs;prefs.TryCommit(PlayerPreferences.Defaults);
        var save=tree.Root.GetNode<SaveSession>("SaveSession");save.ActivePath=_prefs+".save";save.NewGame();
        tree.Root.GetNode<GameManager>("GameManager").StartGame();
        var inv=tree.Root.GetNode<SessionInventory>("SessionInventory");var bag=inv.Bag;
        var farm=tree.Root.GetNode<FarmingSession>("FarmingSession").Farm;
        var combat=tree.Root.GetNode<CombatSession>("CombatSession").State;
        var quest=tree.Root.GetNode<NpcSession>("NpcSession").State;
        var profile=tree.Root.GetNode<ProfileSession>("ProfileSession");var xp=save.Mastery;
        Check("TC-1667",ProfileSession.Outfits.Length==5&&ProfileSession.ValidOutfit("violet")&&ProfileSession.ValidOutfit("sunset")&&!ProfileSession.ValidOutfit("none"));
        foreach(string o in new[]{"violet","sunset"})
        {
            var frames=ProfileSession.Frames(o);
            Check("TC-1668-"+o,frames.GetAnimationNames().Length==16&&frames.GetFrameTexture("walk_right",3).GetSize()==new Vector2(32,32));
        }
        Check("TC-1669",!profile.TrySetOutfit("none")&&profile.Outfit=="classic"&&profile.TrySetOutfit("violet"));
        Check("TC-1670",!profile.TrySetOutfit("violet"));
        Check("TC-1671",!xp.TryUpgrade(MasteryKind.Farming)&&xp.Points(MasteryKind.Farming)==0&&!xp.TryUpgrade((MasteryKind)99));
        xp.Award(MasteryKind.Farming,20);xp.Award(MasteryKind.Gathering,10);xp.Award(MasteryKind.Adventure,10);
        Check("TC-1672",xp.Level(MasteryKind.Farming)==3&&xp.Points(MasteryKind.Farming)==2&&xp.TryUpgrade(MasteryKind.Farming)&&xp.Rank(MasteryKind.Farming)==1);
        Check("TC-1673",xp.TryUpgrade(MasteryKind.Farming)&&xp.Rank(MasteryKind.Farming)==2&&!xp.TryUpgrade(MasteryKind.Farming)&&farm.HarvestSeedCount==3);
        Check("TC-1674",xp.TryUpgrade(MasteryKind.Gathering)&&inv.Gathering.Yield(GatherKind.Wood)==2&&inv.Gathering.Yield(GatherKind.Tideflower)==1);
        Check("TC-1675",!MasteryModel.Valid(new MasteryProgress(0,0,0,1))&&!MasteryModel.Valid(new MasteryProgress(90,0,0,3)));
        var plots=new FarmPlotState[FarmingModel.PlotCount];plots[0]=new FarmPlotState(CropStage.Mature,false);plots[1]=new FarmPlotState(CropStage.Sprout,false);
        farm.Restore(1,plots);
        var full=new InventoryModel(1);full.TryAdd(Item("wood"),99);
        Check("TC-1676",!farm.TryHarvest(0,full,Item("moonroot"),Item("moonroot_seed"))&&farm.GetPlot(0).Stage==CropStage.Mature);
        tree.ChangeSceneToFile(GreenwoodWorld.VillagePath);await Wait(tree,GreenwoodWorld.VillagePath);
        var world=(GreenhavenWorld)tree.CurrentScene;var player=world.Entities.GetNode<PlayerController>("Player");
        var anim=player.GetNode<PlayerAnimation>("AnimatedSprite2D");var tool=player.GetNode<ToolAction>("ToolAction");
        Check("TC-1677",anim.SpriteFrames==ProfileSession.Frames("violet")&&!tool.Active&&!tool.IsProcessing());
        Check("TC-1678",world.Entities.GetNode<BuildingFootprint>("Cottage/Foundation").Width>=24&&world.Entities.HasNode("Forge/Foundation")&&world.Entities.HasNode("Windmill/Foundation"));
        var hud=world.GetNode<AdventureHud>("AdventureHud");hud.OpenEquipment();var gear=hud.GetNode<EquipmentPanel>("EquipmentPanel");
        Check("TC-1679",gear.CycleOutfit()&&profile.Outfit=="sunset"&&anim.SpriteFrames==ProfileSession.Frames("sunset"));
        hud.Close();Check("TC-1680",!gear.CycleOutfit());
        var p0=world.Entities.GetNode<FarmPlot>("FarmPlot0");player.GlobalPosition=p0.GlobalPosition;
        Check("TC-1681",world.TryInteract()&&bag.Count("moonroot")==1&&bag.Count("moonroot_seed")==3&&tool.Pose==ToolPose.Harvest&&tool.Active);
        tool._Process(ToolAction.Duration+1);Check("TC-1682",!tool.Active&&!tool.IsProcessing());
        var p1=world.Entities.GetNode<FarmPlot>("FarmPlot1");player.GlobalPosition=p1.GlobalPosition;
        Check("TC-1683",world.TryInteract()&&farm.GetPlot(1).Watered&&tool.Pose==ToolPose.Water);
        int play=tool.PlayCount;Check("TC-1684",!world.TryInteract()&&tool.PlayCount==play);
        var wood=world.Entities.GetNode<GatheringSite>("DeadwoodSite");player.GlobalPosition=wood.GlobalPosition;
        Check("TC-1685",world.TryInteract()&&tool.Pose==ToolPose.Chop&&bag.Count("wood")==2);
        play=tool.PlayCount;Check("TC-1686",!world.TryInteract()&&tool.PlayCount==play);
        var stone=world.Entities.GetNode<GatheringSite>("SlateSite");player.GlobalPosition=stone.GlobalPosition;
        Check("TC-1687",world.TryInteract()&&tool.Pose==ToolPose.Mine&&bag.Count("stone")==2);
        prefs.TryCommit(prefs.Current with{ReducedMotion=true});tool.Play(ToolPose.Plant,player.GlobalPosition+Vector2.Right);anim._Process(.3);
        Check("TC-1688",anim.Position==new Vector2(0,-14));prefs.TryCommit(PlayerPreferences.Defaults);
        hud.OpenMastery();var panel=hud.GetNode<MasteryPanel>("MasteryPanel");var sheet=panel.GetNode<Panel>("Panel");
        Check("TC-1689",sheet.GetNode<Button>("Upgrade0").Disabled&&sheet.GetNode<Button>("Upgrade0").Text=="Max rank"&&!sheet.GetNode<Button>("Upgrade2").Disabled);
        Check("TC-1690",panel.TryUpgrade(MasteryKind.Adventure)&&xp.Rank(MasteryKind.Adventure)==1&&sheet.GetNode<Button>("Upgrade2").Disabled);
        hud.Close();Check("TC-1691",!panel.TryUpgrade(MasteryKind.Adventure));
        var core=new CombatModel();
        Check("TC-1692",core.TryDodge()&&!core.TryDodge()&&!core.TryDamage()&&core.Health==CombatModel.MaxHealth&&!core.TrySwing(true));
        core.Tick(.3);Check("TC-1693",core.DodgeRemaining==0&&core.TryDamage()&&core.Health==4);
        core.Tick(2);Check("TC-1694",core.CanDodge&&core.TryWard()&&core.WardRemaining==2);
        Check("TC-1695",!core.TryDamage()&&core.Health==4&&core.WardRemaining==0&&!core.TryWard());
        core.Tick(1);Check("TC-1696",core.TryDamage()&&core.Health==3);
        core.Rest();Check("TC-1697",core.Health==5&&core.CanWard&&core.CanDodge);
        tree.ChangeSceneToFile(GreenwoodWorld.Path);await Wait(tree,GreenwoodWorld.Path);
        var forest=(GreenwoodWorld)tree.CurrentScene;player=forest.Entities.GetNode<PlayerController>("Player");var inventory=forest.GetNode<InventoryHud>("InventoryHud");
        Check("TC-1698",inventory.GetNode<Button>("HUD/QuickWard").Disabled&&!forest.TryWard());
        player.GlobalPosition=new Vector2(74,248);Vector2 prior=player.GlobalPosition;
        inventory.GetNode<Button>("HUD/QuickDodge").EmitSignal(BaseButton.SignalName.Pressed);
        Check("TC-1699",player.IsDodging&&combat.DodgeRemaining>0&&!forest.TryDodge()&&!forest.TryAttack());
        await Frames(tree,15);Check("TC-1700",!player.IsDodging&&player.GlobalPosition.DistanceTo(prior)>1&&player.GlobalPosition.DistanceTo(prior)<45);
        quest.AcceptFirstFlow();quest.DiscoverChannel();for(int i=0;i<3;i++){quest.RotateRune(i);quest.RotateRune(i);}
        Check("TC-1701",quest.RestoreFlow(farm.Day)&&xp.Level(MasteryKind.Adventure)>=3);
        forest._UnhandledInput(new InputEventKey{Pressed=true,Keycode=Key.R});
        Check("TC-1702",combat.WardRemaining==2.5&&combat.WardCooldown==CombatModel.WardInterval);
        Check("TC-1703",!combat.TryDamage()&&combat.Health==5&&combat.WardRemaining==0&&!forest.TryWard());
        combat.Tick(6);combat.Tick(1);inventory._Process(0);
        Check("TC-1704",!inventory.GetNode<Button>("HUD/QuickWard").Disabled);
        player.InputLocked=true;Check("TC-1705",!forest.TryWard()&&!forest.TryDodge());player.InputLocked=false;
        Check("TC-1706",forest.TryWard()&&combat.WardRemaining>0);
        tree.ChangeSceneToFile(AncientMineWorld.Path);await Wait(tree,AncientMineWorld.Path);
        var mine=(AncientMineWorld)tree.CurrentScene;
        Check("TC-1707",combat.WardRemaining==0&&combat.WardCooldown>0&&mine.Entities.GetNode<PlayerController>("Player").HasNode("DefenseAura"));
        combat.Tick(6);Check("TC-1708",mine.TryWard());
        var snap=xp.Capture();Check("TC-1709",save.TrySave("ancientmine",out _)&&save.TryRead(out var data,out _));
        string path=ProjectSettings.GlobalizePath(save.ActivePath);string raw=File.ReadAllText(path);
        save.NewGame();Check("TC-1710",xp.Capture()==default&&profile.Outfit=="classic"&&combat.CanWard);
        Check("TC-1711",save.TryRead(out data,out _)&&save.TryRestore(data)&&xp.Capture()==snap&&profile.Outfit=="sunset");
        var json=System.Text.Json.Nodes.JsonNode.Parse(raw).AsObject();var m=json["Mastery"].AsObject();m.Remove("FarmingRank");m.Remove("GatheringRank");m.Remove("AdventureRank");File.WriteAllText(path,json.ToJsonString());
        Check("TC-1712",save.TryRead(out data,out _)&&save.TryRestore(data)&&xp.Rank(MasteryKind.Farming)==0&&xp.Xp(MasteryKind.Farming)==snap.Farming);
        m["FarmingRank"]=3;File.WriteAllText(path,json.ToJsonString());Check("TC-1713",!save.TryRead(out _,out _));File.Delete(path);
    }
    private void Check(string id,bool pass){GD.Print(id+(pass?" PASS":" FAIL"));if(!pass)_failures++;}
}
