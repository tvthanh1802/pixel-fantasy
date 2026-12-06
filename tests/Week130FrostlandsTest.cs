using System;
using System.IO;
using System.Threading.Tasks;
using System.Text.Json;
using System.Text.Json.Nodes;
using Godot;
using PixelFantasy.Core;
using PixelFantasy.Player;
using PixelFantasy.Systems;
using PixelFantasy.UI;
using PixelFantasy.World;

namespace PixelFantasy.Tests;

public partial class Week130FrostlandsTest : Node
{
    private int _failures,_number=1817;
    private readonly string _path="user://week130_"+Guid.NewGuid().ToString("N")+".json";
    public override void _Ready(){ProcessMode=ProcessModeEnum.Always;CallDeferred(MethodName.Run);}
    private void Check(bool ok,string label){GD.Print($"TC-{++_number}: {(ok?"PASS":"FAIL")} {label}");if(!ok)_failures++;}
    private static ItemDefinition Item(string id)=>GD.Load<ItemDefinition>($"res://resources/items/{id}.tres");
    private static void At(PixelFantasy.World.World world,string target)=>world.Entities.GetNode<PlayerController>("Player").GlobalPosition=world.Entities.GetNode<Node2D>(target).GlobalPosition;
    private async Task Wait(SceneTree tree,string path)
    {
        for(int i=0;i<240;i++){await ToSignal(tree,SceneTree.SignalName.ProcessFrame);if(tree.CurrentScene?.SceneFilePath==path&&!tree.Root.GetNode<SceneManager>("SceneManager").IsTransitioning)return;}
        throw new Exception("Scene timed out: "+path);
    }
    private async void Run()
    {
        var tree=GetTree();try{if(tree.CurrentScene==this)tree.CurrentScene=null;await Cases(tree);}catch(Exception ex){_failures++;GD.PushError(ex.ToString());}
        finally
        {
            foreach(string suffix in new[]{"",".bak",".tmp",".bak.tmp"})File.Delete(ProjectSettings.GlobalizePath(_path+suffix));
            if(tree.Paused)tree.Root.GetNode<GameManager>("GameManager").ResumeGame();
            if(tree.CurrentScene is Node current&&current!=this){tree.CurrentScene=null;current.QueueFree();await ToSignal(tree,SceneTree.SignalName.ProcessFrame);await ToSignal(tree,SceneTree.SignalName.ProcessFrame);}
            GC.Collect();GC.WaitForPendingFinalizers();GC.Collect();await ToSignal(tree,SceneTree.SignalName.ProcessFrame);tree.Quit(_failures==0?0:1);
        }
    }
    private async Task Cases(SceneTree tree)
    {
        var save=tree.Root.GetNode<SaveSession>("SaveSession");save.ActivePath=_path;save.NewGame();
        var npcs=tree.Root.GetNode<NpcSession>("NpcSession");var quest=npcs.State;var farm=tree.Root.GetNode<FarmingSession>("FarmingSession").Farm;var bag=tree.Root.GetNode<SessionInventory>("SessionInventory").Bag;
        var fair=npcs.LanternFair;var archive=npcs.FrostArchive;
        Check(fair.Deliver(farm,quest,bag)==RequestResult.Unavailable,"fair locked before Flow");
        Check(!archive.Open(npcs.Mistwood,bag)&&!archive.Read(0)&&archive.Choose(1)==ArchiveResult.Unavailable,"archive locked");
        Check(!LanternFairModel.Valid(new(1,0,0,0),1,false)&&!LanternFairModel.Valid(new(0,1,0,0),1,true),"future and unearned fair stamps");
        Check(!FrostArchiveModel.Valid(new(true,0,1,false),true)&&!FrostArchiveModel.Valid(new(true,7,3,true),false),"invalid archive progression");
        tree.Root.GetNode<GameManager>("GameManager").StartGame();tree.ChangeSceneToFile(GreenwoodWorld.VillagePath);await Wait(tree,GreenwoodWorld.VillagePath);
        var village=(GreenhavenWorld)tree.CurrentScene;var site=village.Entities.GetNode<Node2D>("LanternFair");
        Check(!site.Visible,"fair initially hidden");
        quest.AcceptFirstFlow();quest.DiscoverChannel();for(int i=0;i<3;i++){quest.RotateRune(i);quest.RotateRune(i);}
        Check(quest.RestoreFlow(farm.Day)&&site.Visible,"fair opened by First Flow");
        var hud=village.GetNode<AdventureHud>("AdventureHud");var map=hud.GetNode<RegionMap>("Journal/RegionMap");
        Check(hud.OpenJournal()&&map.TryLandmark("LanternFair",out _,out _),"fair map marker");hud.Close();
        At(village,"LanternFair");Check(village.TryInteract(),"open fair panel");
        var panel=village.GetNode<LanternFairHud>("LanternFairHud");int coins=quest.Coins;
        Check(panel.IsOpen&&panel.Offer(1)==RequestResult.Unavailable&&panel.Offer(0)==RequestResult.MissingItems,"out of season and missing materials");
        Check(!panel.ShareArchive(),"cannot share early");
        bag.TryAdd(Item("moonroot"),4);bag.TryAdd(Item("wood"),6);
        Check(panel.Offer(0)==RequestResult.Success&&bag.Count("moonroot")==2&&bag.Count("wood")==5&&quest.Coins==coins+20,"spring offering atomic");
        Check(fair.LastYear(0)==1&&site.GetNode<PointLight2D>("Glow0").Enabled&&!site.GetNode<PointLight2D>("Glow1").Enabled,"spring lantern permanently lit");
        Check(panel.Offer(0)==RequestResult.Unavailable&&quest.Coins==coins+20,"no duplicate offering");
        panel.Close();Check(!panel.IsOpen&&!village.Entities.GetNode<PlayerController>("Player").InputLocked,"modal closes");
        // Advance to the other seasons without altering the restored flow.
        for(int i=0;i<14;i++)farm.AdvanceDay();
        bag.TryAdd(Item("sunberry"),2);bag.TryAdd(Item("goldenwheat"),3);bag.TryAdd(Item("jadeleaf"),1);bag.TryAdd(Item("frostbloom"),2);bag.TryAdd(Item("stone"),8);
        At(village,"LanternFair");village.TryInteract();
        Check(farm.SeasonIndex==1&&panel.Offer(1)==RequestResult.Success&&fair.LastYear(1)==1,"summer offering");panel.Close();
        for(int i=0;i<14;i++)farm.AdvanceDay();At(village,"LanternFair");village.TryInteract();
        Check(panel.Offer(2)==RequestResult.Success&&fair.LastYear(2)==1,"autumn offering");panel.Close();
        for(int i=0;i<14;i++)farm.AdvanceDay();At(village,"LanternFair");village.TryInteract();
        Check(panel.Offer(3)==RequestResult.Success&&fair.LastYear(3)==1,"winter offering");panel.Close();
        Check(site.GetNode<PointLight2D>("Glow3").Enabled&&LanternFairModel.Valid(fair.Capture(),farm.Day,true),"all seasonal lanterns");
        for(int i=0;i<14;i++)farm.AdvanceDay();At(village,"LanternFair");village.TryInteract();
        Check(farm.Year==2&&!fair.Delivered(farm)&&panel.Offer(0)==RequestResult.Success&&fair.LastYear(0)==2,"new year renews");panel.Close();
        var old=JsonNode.Parse(JsonSerializer.Serialize(save.Capture("greenhaven"))).AsObject();old.Remove("LanternFair");old.Remove("FrostArchive");
        Check(save.TryRestore(JsonSerializer.Deserialize<SaveData>(old.ToJsonString()))&&fair.Capture()==default,"legacy v1.20 fields optional");
        // Prior region progression, via real model transactions.
        foreach(MemoryClue clue in new[]{MemoryClue.ForestInscription,MemoryClue.MineRecord}){npcs.Memory.Discover(clue);npcs.Memory.Interpret(clue);}
        npcs.Cartography.Calibrate(npcs.Memory);npcs.Cartography.Survey(SurveySite.Greenwood);npcs.Cartography.Survey(SurveySite.AncientMine);npcs.Cartography.Chart();
        bag.TryAdd(Item("wood"),8);bag.TryAdd(Item("stone"),8);
        Check(npcs.Mistwood.Open(quest,npcs.Cartography,bag),"mistwood route");
        Check(!archive.Open(npcs.Mistwood,bag),"Frostlands requires submitted echoes");
        for(int i=0;i<3;i++)npcs.Mistwood.Survey(i);foreach(int stoneIndex in WoodLeylinePuzzle.Order)npcs.Mistwood.TouchGrove(stoneIndex);Check(npcs.Mistwood.Deliver(quest),"echo survey delivered");
        At(village,"ForestGate");Check(village.TryInteract(),"enter Greenwood");await Wait(tree,GreenwoodWorld.Path);
        var forest=(GreenwoodWorld)tree.CurrentScene;At(forest,"MistwoodGate");Check(forest.TryInteract(),"enter Mistwood");await Wait(tree,MistwoodWorld.Path);
        var mist=(MistwoodWorld)tree.CurrentScene;At(mist,"FrostGate");
        Check(!mist.TryInteract()&&!archive.Opened,"pass missing herbs");
        Check(npcs.Mistwood.Harvest(0,farm.Day,bag)&&npcs.Mistwood.Harvest(1,farm.Day,bag),"gather pass supplies");
        int before=bag.Count("stone"), leaves=bag.Count("mistleaf");
        Check(mist.TryInteract()&&archive.Opened&&leaves==3&&bag.Count("mistleaf")==leaves-2&&bag.Count("stone")==before-3,"open pass atomically");
        hud=mist.GetNode<AdventureHud>("AdventureHud");Check(hud.OpenJournal()&&hud.GetNode<RegionMap>("Journal/RegionMap").TryLandmark("FrostGate",out _,out _),"pass map pin");hud.Close();
        Check(mist.TryInteract(),"enter Frostlands");await Wait(tree,FrostlandsWorld.Path);
        var frost=(FrostlandsWorld)tree.CurrentScene;var ice=frost.GetNode<TileMapLayer>("Water");
        Check(ice.GetCellSourceId(new Vector2I(20,12))>=0&&ice.GetCellSourceId(new Vector2I(5,8))<0,"ice boundary and walkable trail");
        Check(frost.GetNode<WorldAudio>("WorldAudio").AmbiencePath.EndsWith("frostlands_ambience.ogg"),"snow ambience");
        hud=frost.GetNode<AdventureHud>("AdventureHud");map=hud.GetNode<RegionMap>("Journal/RegionMap");Check(hud.OpenJournal()&&map.LandmarkCount==5&&map.Target=="ArchivePage0","archive map target");hud.Close();
        var puzzle=frost.GetNode<FrostArchiveHud>("FrostArchiveHud");
        At(frost,"ArchiveCore");Check(frost.TryInteract()&&puzzle.IsOpen&&puzzle.Choose(1)==ArchiveResult.Unavailable,"read before solving");puzzle.Close();
        for(int i=0;i<3;i++)
        {
            At(frost,"ArchivePage"+i);Check(frost.TryInteract()&&archive.Found(i)&&archive.PageCount==i+1,"discover page "+i);
            Check(puzzle.Choose(1)==ArchiveResult.Unavailable,"page view not puzzle "+i);puzzle.Close();
        }
        Check(hud.OpenJournal()&&map.Target=="ArchiveCore","core waypoint");hud.Close();
        At(frost,"ArchiveCore");Check(frost.TryInteract()&&puzzle.Choose(0)==ArchiveResult.Wrong&&archive.Sequence==0,"wrong rune resets harmlessly");
        Check(puzzle.Choose(1)==ArchiveResult.Correct&&puzzle.Choose(0)==ArchiveResult.Wrong&&archive.Sequence==0,"wrong after partial");
        Check(puzzle.Choose(1)==ArchiveResult.Correct&&puzzle.Choose(2)==ArchiveResult.Correct,"sequence partial");puzzle.Close();
        Check(save.TrySave("frostlands",out _)&&save.TryRead(out var snapshot,out _)&&snapshot.FrostArchive.Sequence==2&&snapshot.Region=="frostlands","partial sequence save");
        At(frost,"ArchiveCore");frost.TryInteract();Check(puzzle.Choose(0)==ArchiveResult.Restored&&archive.Restored&&puzzle.Choose(0)==ArchiveResult.Unavailable,"finished sequence once");puzzle.Close();
        Check(frost.Entities.GetNode<PointLight2D>("ArchiveCore/Glow").Enabled,"restored archive glows");
        Check(hud.OpenJournal()&&map.Target=="MistwoodExit","return waypoint");hud.Close();
        var snow=frost.GetNode<FrostSnow>("SnowCanvas/Snow");snow._Process(.2);int redraw=snow.RedrawCount;snow._Process(.01);Check(snow.Visible&&snow.RedrawCount==redraw,"snow redraw bounded");
        var prefs=tree.Root.GetNode<PreferenceSession>("PreferenceSession");prefs.ActivePath=_path+".prefs";prefs.TryCommit(prefs.Current with{ReducedMotion=true});snow._Process(1);Check(!snow.Visible&&snow.RedrawCount==redraw,"reduced motion");
        At(frost,"MistwoodExit");Check(frost.TryInteract(),"return Mistwood");await Wait(tree,MistwoodWorld.Path);
        mist=(MistwoodWorld)tree.CurrentScene;Check(mist.Entities.GetNode<PlayerController>("Player").Position.DistanceTo(new Vector2(682,345))<2,"return near pass");
        At(mist,"GreenwoodExit");Check(mist.TryInteract(),"return Greenwood");await Wait(tree,GreenwoodWorld.Path);
        forest=(GreenwoodWorld)tree.CurrentScene;At(forest,"VillageExit");Check(forest.TryInteract(),"return Greenhaven");await Wait(tree,GreenwoodWorld.VillagePath);
        village=(GreenhavenWorld)tree.CurrentScene;At(village,"LanternFair");Check(village.TryInteract(),"present research");
        panel=village.GetNode<LanternFairHud>("LanternFairHud");coins=quest.Coins;Check(panel.ShareArchive()&&archive.Delivered&&quest.Coins==coins+24&&!panel.ShareArchive(),"archive reward one-time");
        Check(village.Entities.GetNode<Sprite2D>("LanternFair/ArchiveDisplay").Visible,"archive displayed in village");panel.Close();
        SaveData end=null;Check(save.TrySave("greenhaven",out _)&&save.TryRead(out end,out _)&&end.FrostArchive.Delivered,"completed save");
        var json=JsonNode.Parse(JsonSerializer.Serialize(end)).AsObject();json["FrostArchive"]=JsonSerializer.SerializeToNode(new FrostArchiveProgress(true,7,1,true));
        Check(!save.TryRestore(JsonSerializer.Deserialize<SaveData>(json.ToJsonString()))&&archive.Delivered,"corrupt delivery rejected");
        save.NewGame();Check(archive.Capture()==default&&fair.Capture()==default,"new game resets expansion");
        Check(GameInfo.Version=="7.0.0-alpha","version 1.30");
        File.Delete(ProjectSettings.GlobalizePath(_path+".prefs"));
    }
}
