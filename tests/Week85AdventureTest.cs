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

public partial class Week85AdventureTest : Node
{
    private int _failures;
    private readonly string _prefs="user://week85_"+Guid.NewGuid().ToString("N")+".json";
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
        tree.Root.GetNode<SaveSession>("SaveSession").NewGame();tree.Root.GetNode<GameManager>("GameManager").StartGame();
        var inv=tree.Root.GetNode<SessionInventory>("SessionInventory");var bag=inv.Bag;
        var combatSession=tree.Root.GetNode<CombatSession>("CombatSession");var combat=combatSession.State;
        var quest=tree.Root.GetNode<NpcSession>("NpcSession").State;
        tree.ChangeSceneToFile(GreenwoodWorld.VillagePath);await Wait(tree,GreenwoodWorld.VillagePath);
        var world=(GreenhavenWorld)tree.CurrentScene;var player=world.Entities.GetNode<PlayerController>("Player");
        var terrain=world.GetNode<TerrainDetails>("Environment/Ground/TerrainDetails");
        Check("TC-1588",terrain.MarkCount>0&&!terrain.IsProcessing());
        Check("TC-1589",player.GetChild(0) is CharacterShadow);
        var anim=player.GetNode<PlayerAnimation>("AnimatedSprite2D");var anchor=anim.Position;
        anim.PlayAction(Vector2.Right);Check("TC-1590",anim.Position==anchor); // Authored animation retains its foot pivot.
        anim._Process(.2);Check("TC-1591",anim.Position==anchor);
        prefs.TryCommit(prefs.Current with{ReducedMotion=true});anim.PlayAction(Vector2.Left);
        Check("TC-1592",anim.Position==anchor);prefs.TryCommit(PlayerPreferences.Defaults);
        var adventure=world.GetNode<AdventureHud>("AdventureHud");var hud=world.GetNode<InventoryHud>("InventoryHud");
        var slots=new ItemStack?[bag.Capacity];slots[0]=new ItemStack(Item("wood"),3);slots[8]=new ItemStack(Item(GatheringModel.AxeId),1);
        bag.RestoreSlots(slots);inv.Chest.TryAdd(Item(CraftingModel.WandId),1);
        Check("TC-1593",adventure.OpenEquipment()&&player.InputLocked&&tree.Paused);
        var gear=adventure.GetNode<EquipmentPanel>("EquipmentPanel");var panel=gear.GetNode<Panel>("Panel");
        Check("TC-1594",gear.Visible&&panel.GetNode<Label>("GearName0").Text.Contains("Carried"));
        Check("TC-1595",panel.GetNode<Label>("GearName3").Text.Contains("Stored")&&panel.GetNode<Button>("Ready3").Disabled);
        Check("TC-1596",panel.GetNode<Label>("GearName1").Text.Contains("Not owned")&&!gear.ReadyGear(1));
        Check("TC-1597",gear.ReadyGear(0)&&bag.GetSlot(8)==null&&bag.GetSlot(1)?.Item.Id==GatheringModel.AxeId&&bag.Count("wood")==3);
        Check("TC-1598",hud.SelectedItem?.Id==GatheringModel.AxeId&&gear.ReadyGear(0)&&bag.Count(GatheringModel.AxeId)==1);
        for(int i=0;i<8;i++)slots[i]=new ItemStack(Item("wood"),1);slots[8]=new ItemStack(Item(GatheringModel.AxeId),1);bag.RestoreSlots(slots);
        gear.Refresh();Check("TC-1599",panel.GetNode<Button>("Ready0").Disabled&&!gear.ReadyGear(0)&&bag.Count("wood")==8&&bag.GetSlot(8)?.Item.Id==GatheringModel.AxeId);
        adventure.Close();Check("TC-1600",!tree.Paused&&!player.InputLocked&&!gear.Visible&&!gear.ReadyGear(0));
        prefs.TryCommit(prefs.Current with{Language="vi"});adventure.OpenEquipment();
        Check("TC-1601",panel.GetNode<Label>("Title").Text=="Nhân vật / Trang bị"&&panel.GetNode<Button>("Ready0").TooltipText.EndsWith("Thanh nhanh đã đầy")&&panel.GetNode<Button>("Ready0").TooltipText.Contains("\n"));
        adventure.Close();prefs.TryCommit(PlayerPreferences.Defaults);
        Check("TC-1602",quest.AcceptFirstFlow()&&quest.DiscoverChannel());
        tree.ChangeSceneToFile(GreenwoodWorld.Path);await Wait(tree,GreenwoodWorld.Path);var forest=(GreenwoodWorld)tree.CurrentScene;
        var puzzle=forest.GetNode<AetherHud>("AetherHud");puzzle.Open();
        var meter=puzzle.GetNode<PixelMeter>("Root/PuzzlePanel/AlignmentMeter");
        Check("TC-1603",puzzle.IsOpen&&meter.Fraction==0&&meter.Segments==3&&!puzzle.Submit());
        Check("TC-1604",!forest.GetChildren().OfType<AetherBurst>().Any());
        Check("TC-1605",puzzle.Rotate(0)&&puzzle.Rotate(0)&&Mathf.IsEqualApprox(meter.Fraction,1f/3));
        for(int i=1;i<3;i++){puzzle.Rotate(i);puzzle.Rotate(i);}
        Check("TC-1606",meter.Fraction==1&&puzzle.Submit()&&!puzzle.IsOpen&&!puzzle.Submit());
        var burst=forest.GetChildren().OfType<AetherBurst>().Single();
        Check("TC-1607",quest.Quest==FirstFlowStage.FlowRestored);burst._Process(AetherBurst.Lifetime+1);
        Check("TC-1608",burst.IsQueuedForDeletion());
        var behavior=new SlimeBehavior();var zero=Vector2.Zero;
        Check("TC-1609",behavior.Target(zero,zero,new Vector2(70,0))==new Vector2(70,0)&&behavior.Intent==SlimeIntent.Pursue);
        Check("TC-1610",behavior.Target(zero,zero,new Vector2(85,0))==new Vector2(85,0)&&behavior.Intent==SlimeIntent.Pursue);
        Check("TC-1611",behavior.Target(zero,zero,new Vector2(110,0))==zero&&behavior.Intent==SlimeIntent.Return);
        Check("TC-1612",behavior.Target(zero,new Vector2(20,0),new Vector2(20,0))==zero&&behavior.Intent==SlimeIntent.Return);
        Check("TC-1613",behavior.Target(zero,zero,new Vector2(20,0))==new Vector2(20,0)&&behavior.Intent==SlimeIntent.Pursue);
        var slime=forest.Entities.GetNode<CharacterBody2D>("Slime");player=forest.Entities.GetNode<PlayerController>("Player");
        var indicator=slime.GetNode<EncounterIndicator>("EncounterIndicator");
        player.GlobalPosition=slime.GlobalPosition+new Vector2(0,-20);combat.Tick(1);forest.TryAttack();forest._PhysicsProcess(.08);
        Check("TC-1614",indicator.Health==combat.SlimeHealth&&combat.SlimeHealth==CombatModel.SlimeMaxHealth-1);
        tree.ChangeSceneToFile(AncientMineWorld.Path);await Wait(tree,AncientMineWorld.Path);var mine=(AncientMineWorld)tree.CurrentScene;
        var sentinel=mine.Entities.GetNode<Node2D>("AncientSentinel");indicator=sentinel.GetNode<EncounterIndicator>("EncounterIndicator");
        var construct=combatSession.Construct;construct.Awaken();construct.Tick(.01,true,combat);mine._Process(.01);
        Check("TC-1615",indicator.Health==ConstructModel.MaxHealth&&indicator.Charge>0&&indicator.Charge<.1);
        construct.Tick(.4,true,combat);mine._Process(.01);
        Check("TC-1616",indicator.Charge>.4&&indicator.Charge<.6);
        construct.Sleep();mine._Process(.01);Check("TC-1617",indicator.Charge==0);
        Check("TC-1618",mine.GetNode<TerrainDetails>("Ground/TerrainDetails").MarkCount>0);
    }
    private void Check(string id,bool pass){GD.Print(id+(pass?" PASS":" FAIL"));if(!pass)_failures++;}
}

