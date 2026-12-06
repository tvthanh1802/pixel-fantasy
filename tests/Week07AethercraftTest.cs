using System;
using System.Threading.Tasks;
using Godot;
using PixelFantasy.Core;
using PixelFantasy.Player;
using PixelFantasy.Systems;
using PixelFantasy.UI;
using PixelFantasy.World;

namespace PixelFantasy.Tests;

public partial class Week07AethercraftTest : Node
{
    private int _failures;
    public override void _Ready() { ProcessMode = ProcessModeEnum.Always; CallDeferred(MethodName.Run); }
    private async void Run()
    {
        SceneTree tree=GetTree();
        try { if(tree.CurrentScene==this) tree.CurrentScene=null; await Cases(tree); }
        catch(Exception ex) { _failures++; GD.PushError(ex.ToString()); }
        finally { tree.Quit(_failures==0?0:1); }
    }
    private async Task Cases(SceneTree tree)
    {
        var seed=GD.Load<ItemDefinition>("res://resources/items/moonroot_seed.tres");
        var wood=GD.Load<ItemDefinition>("res://resources/items/wood.tres");
        NpcModel m=new();
        InventoryModel bag=new(1);
        Check("TC-257", !m.RotateRune(0) && !m.RestoreFlow(1) && !m.ClaimFlowReward(bag,seed));
        m.AcceptFirstFlow();
        Check("TC-258", !m.RotateRune(0) && !m.RestoreFlow(1));
        m.DiscoverChannel();
        Check("TC-259", m.Puzzle.GetRune(0)==Rune.Water && m.Puzzle.GetRune(1)==Rune.Moon && m.Puzzle.GetRune(2)==Rune.Leaf);
        Check("TC-260", !m.RotateRune(-1) && !m.RotateRune(3) && !m.Puzzle.IsAligned);
        Check("TC-261", !m.RestoreFlow(2) && m.Quest==FirstFlowStage.ChannelDiscovered);
        Check("TC-262", m.RotateRune(0) && m.Puzzle.GetRune(0)==Rune.Moon && m.Puzzle.GetRune(1)==Rune.Moon);
        Check("TC-263", m.RotateRune(0) && m.Puzzle.GetRune(0)==Rune.Leaf);
        for(int i=1;i<3;i++){m.RotateRune(i);m.RotateRune(i);}
        Check("TC-264", m.Puzzle.IsAligned && !m.RestoreFlow(0));
        Check("TC-265", m.RestoreFlow(4) && m.IsFlowRestored && m.RestoredDay==4);
        Check("TC-266", !m.RestoreFlow(5) && !m.RotateRune(0) && m.RestoredDay==4);
        Check("TC-267", !m.HasNewGarden(4) && m.HasNewGarden(5));
        Check("TC-268", !m.ClaimFlowReward(bag,wood));
        bag.TryAdd(wood,99);
        Check("TC-269", !m.ClaimFlowReward(bag,seed) && m.Quest==FirstFlowStage.FlowRestored && bag.Count("wood")==99);
        bag.TryRemove("wood",99);
        Check("TC-270", m.ClaimFlowReward(bag,seed) && bag.Count(seed.Id)==3 && m.Quest==FirstFlowStage.RewardClaimed);
        Check("TC-271", !m.ClaimFlowReward(bag,seed) && bag.Count(seed.Id)==3 && m.IsFlowRestored && m.HasNewGarden(5));
        var scenes=tree.Root.GetNode<SceneManager>("SceneManager");
        if(tree.ChangeSceneToFile("res://scenes/main/main.tscn")!=Error.Ok)throw new InvalidOperationException("Bootstrap failed");
        await Wait(tree,scenes,"res://scenes/world/world.tscn");
        scenes.ChangeScene(GreenwoodWorld.VillagePath);
        await Wait(tree,scenes,GreenwoodWorld.VillagePath);
        GreenhavenWorld village=(GreenhavenWorld)tree.CurrentScene;
        var player=village.GetNode<PlayerController>("Entities/Player");
        var state=tree.Root.GetNode<NpcSession>("NpcSession").State;
        var session=tree.Root.GetNode<SessionInventory>("SessionInventory");
        var farm=tree.Root.GetNode<FarmingSession>("FarmingSession").Farm;
        Check("TC-272", village.GetNode<Sprite2D>("Entities/OldWaterTrough/Sprite2D").Texture.ResourcePath.EndsWith("water_trough_dry.png") && !village.GetNode<Sprite2D>("Entities/NewMoonrootBed/Sprite2D").Visible);
        state.AcceptFirstFlow();
        player.GlobalPosition=village.GetNode<Node2D>("Entities/ForestGate").GlobalPosition;
        Check("TC-273", village.TryInteract()); await Wait(tree,scenes,GreenwoodWorld.Path);
        GreenwoodWorld forest=(GreenwoodWorld)tree.CurrentScene;
        player=forest.GetNode<PlayerController>("Entities/Player");
        var channel=forest.GetNode<Node2D>("Entities/AncientChannel");
        var sprite=channel.GetNode<Sprite2D>("Sprite2D");
        var ui=forest.GetNode<AetherHud>("AetherHud");
        player.GlobalPosition=channel.GlobalPosition+new Vector2(0,20);
        Check("TC-274", forest.TryInteract() && state.Quest==FirstFlowStage.ChannelDiscovered && !ui.IsOpen);
        Check("TC-275", forest.TryInteract() && ui.IsOpen && player.InputLocked);
        Check("TC-276", !forest.TryAttack() && !forest.TryInteract());
        Check("TC-277", !ui.Submit() && ui.IsOpen && sprite.Texture.ResourcePath.EndsWith("/world_overhaul/channel.png"));
        Check("TC-278", ui.Rotate(0) && state.Puzzle.GetRune(0)==Rune.Moon);
        ui.Close();
        Check("TC-279", !player.InputLocked && !ui.IsOpen && !ui.Rotate(0));
        Check("TC-280", forest.TryInteract() && state.Puzzle.GetRune(0)==Rune.Moon);
        ui.Rotate(0);
        for(int i=1;i<3;i++){ui.Rotate(i);ui.Rotate(i);}
        Check("TC-281", state.Puzzle.IsAligned && ui.Submit() && !ui.IsOpen && !player.InputLocked);
        Check("TC-282", state.IsFlowRestored && state.RestoredDay==farm.Day && sprite.Texture.ResourcePath.EndsWith("channel_flowing.png") && channel.GetNode<WaterGlints>("WaterGlints").Visible);
        Check("TC-283", !forest.TryInteract() && !ui.IsOpen);
        player.GlobalPosition=forest.GetNode<Node2D>("Entities/VillageExit").GlobalPosition;
        Check("TC-284", forest.TryInteract());await Wait(tree,scenes,GreenwoodWorld.VillagePath);
        village=(GreenhavenWorld)tree.CurrentScene;player=village.GetNode<PlayerController>("Entities/Player");
        Check("TC-285", village.GetNode<Sprite2D>("Entities/OldWaterTrough/Sprite2D").Texture.ResourcePath.EndsWith("water_trough_flowing.png") &&
            village.GetNode<Sprite2D>("Entities/ResearchPlanter/Sprite2D").Texture.ResourcePath.EndsWith("lush_planter.png") &&
            !village.GetNode<Sprite2D>("Entities/NewMoonrootBed/Sprite2D").Visible);
        player.GlobalPosition=village.GetNode<Elara>("Entities/Elara").GlobalPosition+new Vector2(0,20);
        Check("TC-286", village.TryInteract());
        var elara=village.GetNode<ElaraHud>("ElaraHud");
        Check("TC-287", elara.GetNode<Label>("Root/DialoguePanel/Dialogue").Text.Contains("Water is flowing again"));
        elara.GetNode<Button>("Root/DialoguePanel/Accept").EmitSignal(BaseButton.SignalName.Pressed);
        Check("TC-288", state.Quest==FirstFlowStage.RewardClaimed && session.Bag.Count(seed.Id)==3);
        elara.GetNode<Button>("Root/DialoguePanel/Accept").EmitSignal(BaseButton.SignalName.Pressed);
        Check("TC-289", session.Bag.Count(seed.Id)==3);elara.Close();
        player.GlobalPosition=new Vector2(171,240);
        Check("TC-290", village.TryInteract() && farm.Day==state.RestoredDay+1 && village.GetNode<Sprite2D>("Entities/NewMoonrootBed/Sprite2D").Visible);
        player.GlobalPosition=village.GetNode<Elara>("Entities/Elara").GlobalPosition+new Vector2(0,20);
        Check("TC-291", village.TryInteract() && elara.GetNode<Label>("Root/DialoguePanel/Dialogue").Text.Contains("new Moonroot seedlings"));elara.Close();
        player.GlobalPosition=village.GetNode<Node2D>("Entities/ForestGate").GlobalPosition;
        village.TryInteract();await Wait(tree,scenes,GreenwoodWorld.Path);
        forest=(GreenwoodWorld)tree.CurrentScene;
        Check("TC-292", forest.GetNode<Sprite2D>("Entities/AncientChannel/Sprite2D").Texture.ResourcePath.EndsWith("channel_flowing.png") && state.Quest==FirstFlowStage.RewardClaimed && session.Bag.Count(seed.Id)==3);
    }
    private static async Task Wait(SceneTree tree,SceneManager scenes,string path)
    {
        for(int i=0;i<240;i++){if(!scenes.IsTransitioning && tree.CurrentScene?.SceneFilePath==path)return;await tree.ToSignal(tree,SceneTree.SignalName.ProcessFrame);}
        throw new TimeoutException(path);
    }
    private void Check(string id,bool ok){GD.Print(id+(ok?": PASS":": FAIL"));if(!ok)_failures++;}
}
