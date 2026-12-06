using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using PixelFantasy.Core;
using PixelFantasy.Systems;
using PixelFantasy.UI;
using PixelFantasy.World;
using PixelFantasy.Player;

namespace PixelFantasy.Tests;

public partial class Week08SaveTest : Node
{
    private int _failures;
    private string _path = "user://week08_test_" + Guid.NewGuid().ToString("N") + ".json";
    public override void _Ready(){ProcessMode=ProcessModeEnum.Always;CallDeferred(MethodName.Run);}
    private async void Run()
    {
        SceneTree tree=GetTree();
        try{if(tree.CurrentScene==this)tree.CurrentScene=null;await Cases(tree);}
        catch(Exception ex){_failures++;GD.PushError(ex.ToString());}
        finally{File.Delete(ProjectSettings.GlobalizePath(_path));File.Delete(ProjectSettings.GlobalizePath(_path)+".tmp");File.Delete(ProjectSettings.GlobalizePath(_path)+".auto");tree.Quit(_failures==0?0:1);}
    }
    private async Task Cases(SceneTree tree)
    {
        var save=tree.Root.GetNode<SaveSession>("SaveSession");save.ActivePath=_path;
        var inv=tree.Root.GetNode<SessionInventory>("SessionInventory");
        var farming=tree.Root.GetNode<FarmingSession>("FarmingSession");
        var npc=tree.Root.GetNode<NpcSession>("NpcSession").State;
        var combat=tree.Root.GetNode<CombatSession>("CombatSession").State;
        var scenes=tree.Root.GetNode<SceneManager>("SceneManager");
        var seed=farming.Seed;
        var wood=GD.Load<ItemDefinition>("res://resources/items/wood.tres");
        string local=ProjectSettings.GlobalizePath(_path);
        // Complete the economy loop on isolated models without modifying a live save.
        var loopBag=new InventoryModel(8);var loopChest=new InventoryModel(8);
        var loopFarm=new FarmingModel();var loopNpc=new NpcModel();
        var moonroot=GD.Load<ItemDefinition>("res://resources/items/moonroot.tres");
        Check("V35-buy-plant",loopNpc.BuySeed(loopBag,seed)==TradeResult.Success&&loopFarm.TryPlant(0,loopBag,seed)&&loopFarm.TryWater(0));
        var gather=new GatheringModel(loopBag);
        Check("V35-gather",gather.Gather("greenhaven/deadwood",1,out _)==GatherResult.Success&&gather.Gather("greenwood/deadwood",1,out _)==GatherResult.Success);
        Check("V35-gather-no-repeat",gather.Gather("greenhaven/deadwood",1,out _)==GatherResult.Recovering);
        var craft=new CraftingModel(loopBag,loopChest);
        Check("V35-craft",craft.Craft(0)==CraftResult.Success&&loopBag.Count("wood")==0&&loopBag.Count("wooden_plank")==1);
        loopFarm.AdvanceDay();
        Check("V35-day-two",loopFarm.Day==2&&loopFarm.GetPlot(0).Stage==CropStage.Young&&loopFarm.TryWater(0));
        loopFarm.AdvanceDay();
        Check("V35-harvest",loopFarm.TryHarvest(0,loopBag,moonroot,seed)&&loopBag.Count("moonroot")==1);
        Check("V35-sell",loopNpc.Sell(loopBag,"moonroot")==TradeResult.Success&&loopNpc.Coins==15&&loopBag.Count("moonroot")==0);
        var encounter=new CombatModel();
        Check("V35-combat-cooldown",encounter.TrySwing(true)&&!encounter.TrySwing(true)&&encounter.SlimeHealth==2);
        encounter.Tick(CombatModel.AttackInterval);
        Check("V35-combat-second-hit",encounter.TrySwing(true)&&encounter.SlimeHealth==1);
        encounter.Tick(CombatModel.AttackInterval);
        Check("V35-combat-optional",encounter.TrySwing(true)&&encounter.IsDefeated&&!encounter.TryContact());
        Check("V35-guide-before-rest",QuestJournal.VillageGuide(GuideFlags.Chest|GuideFlags.Plant|GuideFlags.Water,loopFarm,loopNpc).Contains("Elara"));
        Check("TC-293", (string)ProjectSettings.GetSetting("application/run/main_scene")==SaveSession.MenuPath);
        Check("TC-294", !save.TryRead(out _,out _,_path));
        tree.ChangeSceneToFile(SaveSession.MenuPath);await Wait(tree,scenes,SaveSession.MenuPath);
        var menu=(TitleMenu)tree.CurrentScene;
        Check("TC-295", menu.GetNode<Button>("Continue").Disabled && menu.GetNode<TextureRect>("Background").Texture.GetSize()==new Vector2(320,180));
        Check("TC-296", menu.StartNew());await FinishCreation(tree,scenes);
        var village=(GreenhavenWorld)tree.CurrentScene;
        Check("TC-297", farming.Farm.Day==1 && npc.Quest==FirstFlowStage.NotStarted && inv.Chest.Count(seed.Id)==6 && farming.StarterSuppliesClaimed);
        inv.Chest.TryTransferTo(0,inv.Bag,2);farming.Farm.TryPlant(0,inv.Bag,seed);farming.Farm.TryWater(0);
        inv.TryCollect("greenhaven/wood1",wood,2);npc.Sell(inv.Bag,"wood");
        npc.AcceptFirstFlow();npc.DiscoverChannel();npc.RotateRune(0);
        Check("V35-guide-quest",QuestJournal.VillageGuide(GuideFlags.Chest|GuideFlags.Plant|GuideFlags.Water,farming.Farm,npc).Contains("Greenwood"));
        Check("TC-298", save.TrySave("greenhaven",out _,_path) && File.Exists(local));
        Check("TC-299", save.TryRead(out SaveData before,out _,_path) && before.Quest==FirstFlowStage.ChannelDiscovered && before.Runes[0]==Rune.Moon);
        Check("TC-300", before.Bag.Length==SessionInventory.BagCapacity && before.Chest.Length==SessionInventory.ChestCapacity && before.Plots[0].Watered && before.Coins==14);
        string original=File.ReadAllText(local);
        Check("TC-301", !save.TrySave("unknown",out _,_path) && File.ReadAllText(local)==original);
        // invalid file reads must not mutate state or overwrite the previous disk contents
        File.WriteAllText(local,"{bad");
        Check("TC-302", !save.TryRead(out _,out _,_path) && npc.Quest==FirstFlowStage.ChannelDiscovered);
        File.WriteAllText(local,original.Replace("\"Schema\": 3","\"Schema\": 999"));
        Check("TC-303", !save.TryRead(out _,out _,_path) && File.ReadAllText(local).Contains("999"));
        File.WriteAllText(local,original.Replace("\"Id\": \"wood\"","\"Id\": \"unknown\""));
        Check("TC-304", !save.TryRead(out _,out _,_path));
        File.WriteAllText(local,new string('x',65537));
        Check("TC-305", !save.TryRead(out _,out _,_path));
        File.WriteAllText(local,original);
        // Exit to menu and use the actual Continue button. Deliberately mutate after saving.
        farming.Farm.AdvanceDay();npc.RotateRune(0);inv.Bag.TryRemove("wood",1);
        scenes.ChangeScene(SaveSession.MenuPath);await Wait(tree,scenes,SaveSession.MenuPath);
        menu=(TitleMenu)tree.CurrentScene;
        Check("TC-306", !menu.GetNode<Button>("Continue").Disabled);
        Check("TC-307", menu.ContinueGame());await Wait(tree,scenes,GreenwoodWorld.VillagePath);
        village=(GreenhavenWorld)tree.CurrentScene;
        Check("TC-308", farming.Farm.Day==1 && farming.Farm.GetPlot(0)==new FarmPlotState(CropStage.Sprout,true));
        Check("TC-309", npc.Coins==14 && npc.Puzzle.GetRune(0)==Rune.Moon && inv.Bag.Count("wood")==1 && inv.Chest.Count(seed.Id)==4);
        Check("TC-310", inv.IsCollected("greenhaven/wood1") && !inv.TryCollect("greenhaven/wood1",wood,2));
        Check("TC-311", village.GetNode<Sprite2D>("Entities/OldWaterTrough/Sprite2D").Texture.ResourcePath.EndsWith("water_trough_dry.png"));
        // Restore the source from a checkpoint in the forest, with partial combat state.
        var player=village.GetNode<PlayerController>("Entities/Player");player.GlobalPosition=village.GetNode<Node2D>("Entities/ForestGate").GlobalPosition;
        village.TryInteract();await Wait(tree,scenes,GreenwoodWorld.Path);
        var forest=(GreenwoodWorld)tree.CurrentScene;
        player=forest.GetNode<PlayerController>("Entities/Player");
        combat.TryContact();combat.TrySwing(true);
        var channel=forest.GetNode<Node2D>("Entities/AncientChannel");player.GlobalPosition=channel.GlobalPosition+new Vector2(0,20);
        var puzzle=forest.GetNode<AetherHud>("AetherHud");forest.TryInteract();puzzle.Rotate(0);for(int i=1;i<3;i++){puzzle.Rotate(i);puzzle.Rotate(i);}
        Check("TC-312", puzzle.Submit() && npc.Quest==FirstFlowStage.FlowRestored);
        Check("TC-313", save.TrySave("greenwood",out _,_path));
        scenes.ChangeScene(SaveSession.MenuPath);await Wait(tree,scenes,SaveSession.MenuPath);
        menu=(TitleMenu)tree.CurrentScene;
        Check("TC-314", menu.ContinueGame());await Wait(tree,scenes,GreenwoodWorld.Path);
        forest=(GreenwoodWorld)tree.CurrentScene;
        Check("TC-315", npc.IsFlowRestored && npc.RestoredDay==1 && combat.Health==4 && combat.SlimeHealth==2);
        Check("TC-316", forest.GetNode<Sprite2D>("Entities/AncientChannel/Sprite2D").Texture.ResourcePath.EndsWith("channel_flowing.png") &&
            forest.GetNode<PlayerController>("Entities/Player").GlobalPosition.IsEqualApprox(forest.PlayerSpawn.GlobalPosition));
        player=forest.GetNode<PlayerController>("Entities/Player");player.GlobalPosition=forest.GetNode<Node2D>("Entities/VillageExit").GlobalPosition;
        Check("TC-317", forest.TryInteract());await Wait(tree,scenes,GreenwoodWorld.VillagePath);
        village=(GreenhavenWorld)tree.CurrentScene;player=village.GetNode<PlayerController>("Entities/Player");
        Check("TC-318", village.GetNode<Sprite2D>("Entities/OldWaterTrough/Sprite2D").Texture.ResourcePath.EndsWith("water_trough_flowing.png") && combat.Health==5);
        player.GlobalPosition=village.GetNode<Elara>("Entities/Elara").GlobalPosition+new Vector2(0,20);village.TryInteract();
        var elara=village.GetNode<ElaraHud>("ElaraHud");elara.GetNode<Button>("Root/DialoguePanel/Accept").EmitSignal(BaseButton.SignalName.Pressed);elara.Close();
        Check("V35-return-guide",QuestJournal.VillageGuide(GuideFlags.Complete,farming.Farm,npc).Contains("tomorrow"));
        Check("TC-319", npc.Quest==FirstFlowStage.RewardClaimed && inv.Bag.Count(seed.Id)==4);
        player.GlobalPosition=new Vector2(171,240);village.TryInteract();
        Check("V35-morning",QuestJournal.MorningMessage(farming.Farm,npc,true).Contains("garden")&&QuestJournal.MorningMessage(farming.Farm,npc,false).Contains("failed"));
        Check("V35-crop-growth",farming.Farm.GetPlot(0).Stage==CropStage.Young&&!farming.Farm.GetPlot(0).Watered);
        Check("V35-reward-once",!npc.ClaimFlowReward(inv.Bag,seed));
        Check("V35-recovery-save",save.TryReadRecovery(out var recovery,out _)&&recovery.Day==2&&recovery.Quest==FirstFlowStage.RewardClaimed);
        Check("TC-320", farming.Farm.Day==2 && village.GetNode<Sprite2D>("Entities/NewMoonrootBed/Sprite2D").Visible);
        var hud=village.GetNode<SaveHud>("SaveHud");
        var saveButton=hud.GetNode<Button>("Root/Save");
        saveButton.EmitSignal(BaseButton.SignalName.Pressed);
        Check("TC-321", saveButton.Text=="Overwrite?" && save.TryRead(out SaveData prior,out _,_path) && prior.Region=="greenwood");
        saveButton.EmitSignal(BaseButton.SignalName.Pressed);
        Check("TC-322", save.TryRead(out SaveData done,out _,_path) && done.Quest==FirstFlowStage.RewardClaimed && done.Day==2 && done.Region=="greenhaven");
        var menuButton=hud.GetNode<Button>("Root/Menu");menuButton.EmitSignal(BaseButton.SignalName.Pressed);
        Check("TC-323", menuButton.Text=="Leave?" && !scenes.IsTransitioning);menuButton.EmitSignal(BaseButton.SignalName.Pressed);
        await Wait(tree,scenes,SaveSession.MenuPath);
        menu=(TitleMenu)tree.CurrentScene;
        Check("TC-324", !menu.StartNew() && menu.StartNew());await FinishCreation(tree,scenes);
        Check("TC-325", npc.Quest==FirstFlowStage.NotStarted && farming.Farm.Day==1 && inv.Bag.Count(seed.Id)==0 && !inv.IsCollected("greenhaven/wood1") && combat.SlimeHealth==3 && inv.Chest.Count(seed.Id)==6);
        Check("TC-326", save.TryRead(out SaveData kept,out _,_path) && kept.Quest==FirstFlowStage.RewardClaimed && kept.Day==2);
        scenes.ChangeScene(SaveSession.MenuPath);await Wait(tree,scenes,SaveSession.MenuPath);
        menu=(TitleMenu)tree.CurrentScene;menu.ContinueGame();await Wait(tree,scenes,GreenwoodWorld.VillagePath);
        village=(GreenhavenWorld)tree.CurrentScene;
        Check("TC-327", npc.Quest==FirstFlowStage.RewardClaimed && farming.Farm.Day==2 && inv.Bag.Count(seed.Id)==4 && !npc.ClaimFlowReward(inv.Bag,seed));
        Check("TC-328", village.GetNode<Sprite2D>("Entities/NewMoonrootBed/Sprite2D").Visible && village.GetNode<Sprite2D>("Entities/ResearchPlanter/Sprite2D").Texture.ResourcePath.EndsWith("lush_planter.png"));
        Check("TC-329", farming.Farm.GetPlot(0).Stage==CropStage.Young && !farming.Farm.GetPlot(0).Watered);
        Check("TC-330", combat.SlimeHealth==2 && npc.Puzzle.IsAligned && npc.RestoredDay==1);
    }
    private static async Task FinishCreation(SceneTree tree,SceneManager scenes)
    {
        await Wait(tree,scenes,CharacterCreation.Path);
        var creation=(CharacterCreation)tree.CurrentScene;
        creation.ConfirmProfile();creation.AdvanceStory();creation.AdvanceStory();creation.AdvanceStory();
        await Wait(tree,scenes,GreenwoodWorld.VillagePath);
    }
    private static async Task Wait(SceneTree tree,SceneManager scenes,string path)
    {
        for(int i=0;i<240;i++){if(!scenes.IsTransitioning && tree.CurrentScene?.SceneFilePath==path)return;await tree.ToSignal(tree,SceneTree.SignalName.ProcessFrame);}
        throw new TimeoutException(path);
    }
    private void Check(string id,bool ok){GD.Print(id+(ok?": PASS":": FAIL"));if(!ok)_failures++;}
}
