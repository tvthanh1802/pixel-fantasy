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

public partial class Week120ExpansionTest : Node
{
    private int _failed,_number=1763;
    private readonly string _path="user://week120_"+Guid.NewGuid().ToString("N")+".json";
    public override void _Ready(){ProcessMode=ProcessModeEnum.Always;CallDeferred(MethodName.Run);}
    private void Check(bool ok,string label){GD.Print($"TC-{++_number}: {(ok?"PASS":"FAIL")} {label}");if(!ok)_failed++;}
    private static ItemDefinition Item(string id)=>GD.Load<ItemDefinition>($"res://resources/items/{id}.tres");
    private async Task Wait(SceneTree tree,string path)
    {
        for(int i=0;i<240;i++){await ToSignal(tree,SceneTree.SignalName.ProcessFrame);if(tree.CurrentScene?.SceneFilePath==path&&!tree.Root.GetNode<SceneManager>("SceneManager").IsTransitioning)return;}
        throw new Exception("Scene timed out: "+path);
    }
    private async void Run()
    {
        var tree=GetTree();try{if(tree.CurrentScene==this)tree.CurrentScene=null;await Cases(tree);}catch(Exception ex){_failed++;GD.PushError(ex.ToString());}
        finally
        {
            foreach(string suffix in new[]{"",".bak"})File.Delete(ProjectSettings.GlobalizePath(_path+suffix));
            if(tree.Paused)tree.Root.GetNode<GameManager>("GameManager").ResumeGame();
            if(tree.CurrentScene is Node current&&current!=this){tree.CurrentScene=null;current.QueueFree();await ToSignal(tree,SceneTree.SignalName.ProcessFrame);await ToSignal(tree,SceneTree.SignalName.ProcessFrame);}
            GC.Collect();GC.WaitForPendingFinalizers();GC.Collect();await ToSignal(tree,SceneTree.SignalName.ProcessFrame);tree.Quit(_failed==0?0:1);
        }
    }
    private static void At(PixelFantasy.World.World w,string name)=>w.Entities.GetNode<PlayerController>("Player").GlobalPosition=w.Entities.GetNode<Node2D>(name).GlobalPosition;
    private async Task Cases(SceneTree tree)
    {
        var home=new HomeModel();var local=new InventoryModel(8);local.TryAdd(Item("wood"),10);local.TryAdd(Item("stone"),10);local.TryAdd(Item("moonroot"),4);local.TryAdd(Item("mistleaf"),2);
        Check(!home.Craft(DecorKind.MistbloomVase,local,false)&&local.Count("mistleaf")==2,"locked vase");
        Check(home.Craft(DecorKind.WovenRug,local,false)&&local.Count("wood")==9&&local.Count("moonroot")==2,"rug transaction");
        Check(!home.Craft(DecorKind.WovenRug,local,false)&&local.Count("wood")==9,"duplicate craft");
        Check(home.Craft(DecorKind.BookShelf,local,false)&&home.Place(DecorKind.WovenRug,0)&&home.Place(DecorKind.BookShelf,1),"furniture placement");
        Check(home.Place(DecorKind.WovenRug,1)&&home.At(0)==DecorKind.BookShelf&&home.At(1)==DecorKind.WovenRug,"swap existing slots");
        Check(home.Store(1)&&home.Owns(DecorKind.WovenRug)&&home.At(1)==DecorKind.Empty,"store preserves ownership");
        var rotation = new HomeModel();
        Check(!rotation.RotateRug(), "unowned rug cannot rotate");
        rotation.Restore(new HomeProgress(1,1,0,0,0));
        Check(rotation.RotateRug() && rotation.RugRotation==1 && rotation.Place(DecorKind.WovenRug,2) &&
            rotation.RugRotation==1 && rotation.At(2)==DecorKind.WovenRug, "rug rotation survives move");
        Check(HomeModel.Valid(rotation.Capture(),false) && !HomeModel.Valid(new HomeProgress(0,0,0,0,0,1),false) &&
            !HomeModel.Valid(new HomeProgress(1,1,0,0,0,4),false), "rotation save validation");
        Check(!HomeModel.Valid(new HomeProgress(1,1,1,0,0),false)&&!HomeModel.Valid(new HomeProgress(0,1,0,0,0),false),"invalid decoration slots");
        var save=tree.Root.GetNode<SaveSession>("SaveSession");save.ActivePath=_path;save.NewGame();
        var npcs=tree.Root.GetNode<NpcSession>("NpcSession");var bag=tree.Root.GetNode<SessionInventory>("SessionInventory").Bag;
        var farm=tree.Root.GetNode<FarmingSession>("FarmingSession").Farm;
        Check(!save.TryClaimFieldAchievement(0,"greenhaven")&&!save.TryClaimFieldAchievement(-1,"greenhaven"),"unearned guide claim");
        Check(!npcs.Mistwood.Open(npcs.State,npcs.Cartography,bag)&&!npcs.Mistwood.Survey(0),"locked Mistwood");
        tree.Root.GetNode<GameManager>("GameManager").StartGame();tree.ChangeSceneToFile(GreenwoodWorld.VillagePath);await Wait(tree,GreenwoodWorld.VillagePath);
        var village=(GreenhavenWorld)tree.CurrentScene;
        At(village,"HomeDoor");Check(village.TryInteract(),"enter cottage");await Wait(tree,CottageWorld.Path);
        var cottage=(CottageWorld)tree.CurrentScene;
        Check(cottage.Entities.HasNode("DesignDesk")&&cottage.Entities.HasNode("DecorSlot3"),"cottage scene ready");
        var journal=cottage.GetNode<AdventureHud>("AdventureHud");var map=journal.GetNode<RegionMap>("Journal/RegionMap");
        Check(journal.OpenJournal()&&map.LandmarkCount==5&&map.Target=="DesignDesk","cottage map");journal.Close();
        At(cottage,"DesignDesk");Check(cottage.TryInteract(),"open design panel");
        var panel=cottage.GetNode<HomePanel>("HomePanel");
        bag.TryAdd(Item("wood"),10);bag.TryAdd(Item("stone"),10);bag.TryAdd(Item("moonroot"),4);
        Check(panel.IsOpen&&panel.CraftOrSelect(DecorKind.AmberLantern)&&panel.TryPlace(0),"craft/place lantern using panel");
        await ToSignal(tree,SceneTree.SignalName.ProcessFrame);
        Check(cottage.Entities.GetNode<PointLight2D>("DecorSlot0/Glow").Enabled&&cottage.Entities.GetNode<Sprite2D>("DecorSlot0/Sprite2D").Visible,"placed visible lantern");
        Check(!cottage.TryInteract(),"modal blocks world action");panel.Close();
        Check(journal.OpenGuide(),"open field guide");
        var guide=journal.GetNode<FieldGuidePanel>("FieldGuidePanel");int coins=npcs.State.Coins;
        Check(guide.ClaimRow(2)&&npcs.State.Coins==coins+3&&!guide.ClaimRow(2),"earned reward once");
        Check(guide.SetPage(1)&&!guide.ClaimRow(0)&&!guide.SetPage(2)&&guide.SetPage(0),"two-page navigation");
        guide.OpenCatalog(false);
        var catalog=guide.GetNode<Panel>("NatureCatalog");
        Check(catalog.Visible&&catalog.GetNode<VBoxContainer>("CatalogScroll/CatalogRows").GetChildCount()==7&&!guide.ClaimRow(2),"seven real crop entries, no milestone claim");
        guide.OpenCatalog(true);
        Check(catalog.GetNode<VBoxContainer>("CatalogScroll/CatalogRows").GetChildCount()==2,"two creature entries");
        catalog.GetNode<Button>("Back").EmitSignal(Button.SignalName.Pressed);
        Check(!catalog.Visible,"catalog back");journal.Close();
        At(cottage,"Bed");int day=farm.Day;Check(cottage.TryInteract()&&farm.Day==day+1,"indoor sleep");
        Check(save.TrySave("cottage",out _)&&save.TryRead(out var loaded,out _)&&loaded.Region=="cottage"&&loaded.Home.Owned!=0&&loaded.FieldGuideClaims==4,"cottage saved");
        At(cottage,"VillageExit");Check(cottage.TryInteract(),"leave cottage");await Wait(tree,GreenwoodWorld.VillagePath);
        village=(GreenhavenWorld)tree.CurrentScene;Check(village.Entities.GetNode<PlayerController>("Player").Position.DistanceTo(new Vector2(196,260))<2,"cottage return anchor");
        var quest=npcs.State;quest.AcceptFirstFlow();quest.DiscoverChannel();for(int i=0;i<3;i++){quest.RotateRune(i);quest.RotateRune(i);}
        Check(quest.RestoreFlow(farm.Day),"First Flow works");
        foreach(MemoryClue clue in new[]{MemoryClue.ForestInscription,MemoryClue.MineRecord}){npcs.Memory.Discover(clue);npcs.Memory.Interpret(clue);}
        Check(npcs.Cartography.Calibrate(npcs.Memory)&&npcs.Cartography.Survey(SurveySite.Greenwood)&&npcs.Cartography.Survey(SurveySite.AncientMine)&&npcs.Cartography.Chart(),"chart route");
        At(village,"ForestGate");Check(village.TryInteract(),"go forest");await Wait(tree,GreenwoodWorld.Path);
        var forest=(GreenwoodWorld)tree.CurrentScene;
        At(forest,"MistwoodGate");int wood=bag.Count("wood"),stone=bag.Count("stone");
        Check(forest.TryInteract()&&npcs.Mistwood.Opened&&bag.Count("wood")==wood-2&&bag.Count("stone")==stone-1,"repair route");
        journal=forest.GetNode<AdventureHud>("AdventureHud");Check(journal.OpenJournal()&&journal.GetNode<RegionMap>("Journal/RegionMap").TryLandmark("MistwoodGate",out _,out _),"route map pin");journal.Close();
        Check(forest.TryInteract(),"enter Mistwood");await Wait(tree,MistwoodWorld.Path);
        var mist=(MistwoodWorld)tree.CurrentScene;
        journal=mist.GetNode<AdventureHud>("AdventureHud");map=journal.GetNode<RegionMap>("Journal/RegionMap");
        Check(journal.OpenJournal()&&map.Target=="EchoStone0"&&map.LandmarkCount==7,"survey map target");
        Check(map.TryLandmark("EchoStone1",out var marker,out _)&&map.SelectAt(map.MapPosition(marker.GlobalPosition))&&journal.ToggleTracking()&&journal.TrackedLandmark=="EchoStone1","track echo stone");journal.Close();
        for(int i=0;i<3;i++){At(mist,"EchoStone"+i);Check(mist.TryInteract()&&npcs.Mistwood.Surveyed(i),"record unique echo "+i);}
        At(mist,"EchoStone0");Check(!mist.TryInteract(),"wrong grove order resets");
        foreach(int index in WoodLeylinePuzzle.Order){At(mist,"EchoStone"+index);Check(mist.TryInteract(),"awaken grove stone "+index);}
        Check(npcs.Mistwood.GroveAwakened,"grove solved");
        Check(journal.OpenJournal()&&map.Target=="GreenwoodExit","completed survey guides home");journal.Close();
        At(mist,"Mistleaf0");Check(mist.TryInteract()&&!mist.TryInteract(),"first renewable patch");
        At(mist,"Mistleaf1");Check(mist.TryInteract()&&!mist.TryInteract()&&bag.Count("mistleaf")==2,"second renewable patch");
        At(mist,"TeaShelter");Check(mist.TryInteract()&&!mist.TryInteract()&&bag.Count("mistleaf_tea")==1,"brew two leaves");
        var combat=tree.Root.GetNode<CombatSession>("CombatSession").State;combat.TryDamage();
        Check(CookingModel.Eat(bag,combat,"mistleaf_tea",out int healing)==FoodResult.Success&&healing>0,"drink tea");
        SaveData survey=null;Check(save.TrySave("mistwood",out _)&&save.TryRead(out survey,out _)&&survey.Mistwood.SurveyMask==7,"mistwood save");
        Check(!MistwoodModel.Valid(survey.Mistwood with{Harvest0=farm.Day+1},farm.Day,true,true),"invalid harvest stamp");
        var audio=mist.GetNode<WorldAudio>("WorldAudio");Check(audio.AmbiencePath.EndsWith("mistwood_ambience.ogg")&&!audio.FlowEnabled,"local ambience");
        At(mist,"GreenwoodExit");Check(mist.TryInteract(),"return forest");await Wait(tree,GreenwoodWorld.Path);
        forest=(GreenwoodWorld)tree.CurrentScene;Check(forest.Entities.GetNode<PlayerController>("Player").Position.DistanceTo(new Vector2(670,369))<2,"mistwood return anchor");
        At(forest,"VillageExit");Check(forest.TryInteract(),"return village");await Wait(tree,GreenwoodWorld.VillagePath);
        village=(GreenhavenWorld)tree.CurrentScene;At(village,"MistResearch");coins=quest.Coins;
        Check(village.TryInteract()&&npcs.Mistwood.Delivered&&quest.Coins==coins+15&&!village.TryInteract(),"deliver survey once");
        Check(npcs.Mistwood.HarvestYield(0)==2&&npcs.Mistwood.HarvestYield(1)==1,"wood leyline boosts first patch only");
        farm.AdvanceDay();Check(npcs.Mistwood.CanHarvest(0,farm.Day)&&npcs.Mistwood.CanHarvest(1,farm.Day),"herb regrowth next day");
        int leavesBefore=bag.Count("mistleaf");
        Check(npcs.Mistwood.Harvest(0,farm.Day,bag)&&bag.Count("mistleaf")==leavesBefore+2&&!npcs.Mistwood.Harvest(0,farm.Day,bag),"wood restored yield once per day");
        Check(npcs.Mistwood.Harvest(1,farm.Day,bag)&&npcs.Home.Craft(DecorKind.MistbloomVase,bag,true),"unlock vase");
        Check(save.TryClaimFieldAchievement(5,"greenhaven")&&!save.TryClaimFieldAchievement(5,"greenhaven"),"research achievement");
        SaveData end=null;Check(save.TrySave("greenhaven",out _)&&save.TryRead(out end,out _)&&end.Mistwood.Delivered&&end.FieldGuideClaims==36,"expansion persistence");
        // Serialize legacy JSON with the actual missing fields, not just default values.
        string file=ProjectSettings.GlobalizePath(_path);
        var legacy=JsonNode.Parse(JsonSerializer.Serialize(end)).AsObject();
        legacy["Mistwood"].AsObject().Remove("GroveAwakened");legacy.Remove("PersonalQuestMask");
        File.WriteAllText(file,legacy.ToJsonString());
        Check(save.TryRead(out var migrated,out _)&&migrated.Mistwood.GroveAwakened&&migrated.PersonalQuestMask==0,"V75 legacy completed save read + migrated");
        Check(save.TryRestore(migrated)&&npcs.Mistwood.Delivered&&npcs.Mistwood.GroveAwakened&&npcs.PersonalQuests.Mask==0,"V75 legacy completed save restored");
        int oldCoins=quest.Coins;
        Check(!npcs.Mistwood.TouchGrove(1)&&!npcs.Mistwood.Deliver(quest)&&quest.Coins==oldCoins
            &&npcs.Mistwood.HarvestYield(0)==2&&npcs.Home.Capture()==end.Home,"V75 no replay or duplicate reward");
        Check(save.TrySave("greenhaven",out _)&&save.TryRead(out var roundtrip,out _)&&roundtrip.Mistwood.GroveAwakened,"V75 migration persisted");
        var pending=JsonNode.Parse(JsonSerializer.Serialize(survey)).AsObject();
        pending["Mistwood"].AsObject().Remove("GroveAwakened");pending.Remove("PersonalQuestMask");
        File.WriteAllText(file,pending.ToJsonString());
        Check(save.TryRead(out var incomplete,out _)&&save.TryRestore(incomplete)&&!npcs.Mistwood.GroveAwakened&&!npcs.Mistwood.Delivered
            &&npcs.Mistwood.Complete,"V75 old undelivered survey still needs grove puzzle");
        Check(save.TryRestore(end),"restore completed V75 save");
        var current=JsonNode.Parse(JsonSerializer.Serialize(end)).AsObject();current["PersonalQuestMask"]=5;
        Check(save.TryRestore(JsonSerializer.Deserialize<SaveData>(current.ToJsonString()))&&npcs.PersonalQuests.Mask==5,"V75 explicit personal mask survives");
        current["PersonalQuestMask"]=16;
        Check(!save.TryRestore(JsonSerializer.Deserialize<SaveData>(current.ToJsonString()))&&npcs.PersonalQuests.Mask==5,"V75 invalid personal mask rejected");
        var json=JsonNode.Parse(JsonSerializer.Serialize(end)).AsObject();json["FieldGuideClaims"]=4096;
        Check(!save.TryRestore(JsonSerializer.Deserialize<SaveData>(json.ToJsonString()))&&npcs.Mistwood.Delivered,"corrupt flags rejected");
        save.NewGame();Check(npcs.Home.Capture()==default&&npcs.Mistwood.Capture()==default&&save.FieldGuide.Capture()==0,"new game resets expansion");
        json=JsonNode.Parse(JsonSerializer.Serialize(save.Capture("greenhaven"))).AsObject();json.Remove("Home");json.Remove("Mistwood");json.Remove("FieldGuideClaims");json.Remove("PersonalQuestMask");
        Check(save.TryRestore(JsonSerializer.Deserialize<SaveData>(json.ToJsonString())),"v1.00 save compatible");
        Check(GameInfo.Version=="7.0.0-alpha","version 1.20");
    }
}
