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

public partial class Week200AwakeningTest : Node
{
    private int _failures,_number=2000;
    private readonly string _path="user://week200_"+Guid.NewGuid().ToString("N")+".json";
    public override void _Ready(){ProcessMode=ProcessModeEnum.Always;CallDeferred(MethodName.Run);}
    private void Check(bool ok,string label){GD.Print($"TC-{++_number}: {(ok?"PASS":"FAIL")} {label}");if(!ok)_failures++;}
    private static ItemDefinition Item(string id)=>GD.Load<ItemDefinition>($"res://resources/items/{id}.tres");
    private static void At(PixelFantasy.World.World world,string target)=>world.Entities.GetNode<PlayerController>("Player").GlobalPosition=world.Entities.GetNode<Node2D>(target).GlobalPosition;
    private static bool ClearAt(PixelFantasy.World.World world,Vector2 point)
    {
        var player=world.Entities.GetNode<PlayerController>("Player");
        var query=new PhysicsShapeQueryParameters2D
        {
            Shape=new RectangleShape2D{Size=new Vector2(10,8)},
            Transform=new Transform2D(0,point),CollisionMask=1,
            Exclude=new Godot.Collections.Array<Rid>{player.GetRid()}
        };
        return world.GetWorld2D().DirectSpaceState.IntersectShape(query,1).Count==0;
    }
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
            foreach(string suffix in new[]{"",".bak",".tmp",".bak.tmp",".auto",".auto.bak"})File.Delete(ProjectSettings.GlobalizePath(_path+suffix));
            if(tree.Paused)tree.Root.GetNode<GameManager>("GameManager").ResumeGame();
            if(tree.CurrentScene is Node current&&current!=this){tree.CurrentScene=null;current.QueueFree();await ToSignal(tree,SceneTree.SignalName.ProcessFrame);await ToSignal(tree,SceneTree.SignalName.ProcessFrame);}
            GC.Collect();GC.WaitForPendingFinalizers();GC.Collect();await ToSignal(tree,SceneTree.SignalName.ProcessFrame);tree.Quit(_failures==0?0:1);
        }
    }
    private async Task Cases(SceneTree tree)
    {
        var save=tree.Root.GetNode<SaveSession>("SaveSession");save.ActivePath=_path;save.NewGame();
        var npcs=tree.Root.GetNode<NpcSession>("NpcSession");var quest=npcs.State;var farm=tree.Root.GetNode<FarmingSession>("FarmingSession").Farm;var bag=tree.Root.GetNode<SessionInventory>("SessionInventory").Bag;var a=npcs.Awakening;var combat=tree.Root.GetNode<CombatSession>("CombatSession").State;
        Check(!a.OpenSunscar(false,bag)&&!a.OpenCity(bag)&&!a.Discover(0),"frontiers locked before story");
        Check(!a.SupportGuild(0,false,bag,quest)&&!a.CycleGarden(0,false),"farm/guild locked");
        Check(!AwakeningModel.Valid(new(false,1,0,false,0,0,false,false,AetherStyle.Blade),true,true),"reject trades without Sunscar");
        tree.Root.GetNode<GameManager>("GameManager").StartGame();tree.ChangeSceneToFile(GreenwoodWorld.VillagePath);await Wait(tree,GreenwoodWorld.VillagePath);
        var village=(GreenhavenWorld)tree.CurrentScene;
        Check(village.GetNode<TileMapLayer>("Environment/Ground/V76GravelTrail").GetUsedCells().Count>0,"village separate trail layer");
        Check(village.Entities.HasNode("GardenNook"),"village quiet garden anchor");
        Check(!village.Entities.GetNode<Node2D>("FarmsteadGate").Visible&&!village.Entities.GetNode<Node2D>("GuildBoard").Visible,"hidden gates");
        Check(village.Entities.GetNode<Sprite2D>("ForgeDoor/EntryMarker").ZIndex==-1 && village.Entities.GetNode<Sprite2D>("MillDoor/EntryMarker").ZIndex==-1,"ground entrance markers");
        At(village,"ForgeDoor");Check(village.TryInteract(),"forge entrance");await Wait(tree,VillageWorkshopWorld.ForgePath);
        var workshop=(VillageWorkshopWorld)tree.CurrentScene;
        Check(workshop.Entities.GetNode<Node2D>("Station") is StaticBody2D&&workshop.Entities.GetNode<Sprite2D>("Station/Sprite2D").Texture.ResourcePath.EndsWith("forge_anvil.png"),"forge distinct interior station and collision");
        Check(workshop.Entities.HasNode("ForgeHearth") && !workshop.Entities.HasNode("GrainSupply") &&
            workshop.Entities.GetNode<CollisionShape2D>("ForgeHearth/Collider").Shape is RectangleShape2D hearth && hearth.Size==new Vector2(36,12), "forge unique hearth and measured footprint");
        Check(workshop.Entities.GetNode<Sprite2D>("Station/Sprite2D").Texture.ResourcePath.Contains("/polish/"), "native production forge sprite");
        At(workshop,"Station");Check(workshop.TryInteract(),"forge indoor crafting");
        workshop.GetNode<CraftingHud>("WorkshopCrafting").Close();
        At(workshop,"Exit");Check(workshop.TryInteract(),"forge exit");await Wait(tree,GreenwoodWorld.VillagePath);village=(GreenhavenWorld)tree.CurrentScene;
        At(village,"MillDoor");Check(village.TryInteract(),"mill entrance");await Wait(tree,VillageWorkshopWorld.MillPath);
        workshop=(VillageWorkshopWorld)tree.CurrentScene;Check(workshop.Mill&&workshop.Entities.GetNode<Sprite2D>("Station/Sprite2D").Texture.ResourcePath.EndsWith("mill_grindstone.png"),"mill interior variant");
        Check(workshop.Entities.HasNode("GrainSupply") && workshop.Entities.HasNode("GrainSacks") && !workshop.Entities.HasNode("ForgeHearth"), "mill unique supplies");
        At(workshop,"Exit");Check(workshop.TryInteract(),"mill exit");await Wait(tree,GreenwoodWorld.VillagePath);village=(GreenhavenWorld)tree.CurrentScene;
        foreach(var site in VillageWorkshopWorld.CivicSites)
        {
            var door=village.Entities.GetNode<Node2D>(site.Door);
            var ground=village.GetNode<TileMapLayer>("Environment/Ground");
            var water=village.GetNode<TileMapLayer>("Environment/Water");
            var cell=ground.LocalToMap(ground.ToLocal(door.GlobalPosition));
            await ToSignal(tree,SceneTree.SignalName.PhysicsFrame);
            Check(ClearAt(village,door.GlobalPosition) && ClearAt(village,site.Return),"civic doorway and return clearance");
            Check(ground.GetCellSourceId(cell)>=0 && water.GetCellSourceId(cell)<0 && ground.GetCellAtlasCoords(cell).Y==1,"dry civic entrance connected by path "+site.Door);
            int beforeCoins=quest.Coins;var beforeQuest=quest.Quest;int beforeDay=farm.Day;
            At(village,site.Door);Check(village.TryInteract(),"enter "+site.Door);await Wait(tree,site.Path);
            workshop=(VillageWorkshopWorld)tree.CurrentScene;
            Check(workshop.CivicRoom!=0 && workshop.Entities.HasNode("Station") && workshop.Entities.HasNode("Exit"),"distinct civic room");
            await ToSignal(tree,SceneTree.SignalName.PhysicsFrame);
            bool clearAisle=true;for(int y=168;y<=264;y+=8)clearAisle &= ClearAt(workshop,new Vector2(320,y));
            Check(clearAisle,"civic central aisle remains traversable");
            var roomMap=workshop.GetNode<AdventureHud>("AdventureHud").GetNode<RegionMap>("Journal/RegionMap");
            Check(roomMap.LandmarkCount==2 && roomMap.TryLandmark("Station",out _,out string roomLabel) && roomLabel==workshop.StationName,"civic room journal");
            At(workshop,"Station");Check(workshop.TryInteract() && quest.Coins==beforeCoins && quest.Quest==beforeQuest && farm.Day==beforeDay,"inspect has no quest or economy side effect");
            At(workshop,"Exit");Check(workshop.TryInteract(),"civic room exit");await Wait(tree,GreenwoodWorld.VillagePath);
            village=(GreenhavenWorld)tree.CurrentScene;
            Check(village.Entities.GetNode<PlayerController>("Player").GlobalPosition.DistanceTo(site.Return)<=2,"return beside "+site.Door);
        }
        var inventoryHud=village.GetNode<InventoryHud>("InventoryHud");var villageHub=inventoryHud.GetNode<Control>("HUD");
        Check(villageHub.GetNode<Label>("RegionTitle").Text=="Greenhaven"&&villageHub.GetNode<Label>("HubObjective").Text=="Meet Elara","new village objective title");
        Check(villageHub.GetNode<Label>("ClockTime").Text==farm.ClockText&&villageHub.GetNode<Label>("HubDetail").Text=="Dry water trough","clock and quest details");
        Check(!village.GetNode<Button>("SaveHud/Root/Save").Visible,"save hidden when hub closed");
        var hubMenu=village.GetNode<Button>("AdventureHud/Buttons/HubMenu");hubMenu.EmitSignal(BaseButton.SignalName.Pressed);
        Check(village.GetNode<Button>("SaveHud/Root/Save").Visible&&village.GetNode<Button>("GuideHud/Root/Toggle").Visible,"save and guide accessible inside hub");
        hubMenu.EmitSignal(BaseButton.SignalName.Pressed);
        At(village,"Elara");village._Process(0);inventoryHud._Process(0);
        var prompt=villageHub.GetNode<Panel>("PromptFrame");
        Check(prompt.Visible&&prompt.GetNode<Button>("ClickInteract").Visible&&prompt.Position.Y<284,"anchored clickable prompt");
        prompt.GetNode<Button>("ClickInteract").EmitSignal(BaseButton.SignalName.Pressed);await ToSignal(tree,SceneTree.SignalName.ProcessFrame);await ToSignal(tree,SceneTree.SignalName.ProcessFrame);
        var dialogue=village.GetNode<ElaraHud>("ElaraHud");
        Check(dialogue.IsOpen,"click uses normal interact path");dialogue.Close();
        quest.AcceptFirstFlow();quest.DiscoverChannel();for(int i=0;i<3;i++){quest.RotateRune(i);quest.RotateRune(i);}Check(quest.RestoreFlow(farm.Day),"First Flow still required");
        quest.Credit(200);bag.TryAdd(Item("wood"),24);bag.TryAdd(Item("stone"),15);bag.TryAdd(Item("wooden_plank"),20);bag.TryAdd(Item("stone_fitting"),20);
        Check(quest.TryUpgradeLand(farm,bag)==LandUpgradeResult.Success,"tier two");
        int coins=quest.Coins;Check(quest.TryUpgradeFarmstead(farm,bag)==LandUpgradeResult.Success&&quest.Coins==coins-90&&farm.ActivePlotCount==24,"tier three atomic cost");
        Check(farm.IsValid(21)&&farm.IsValid(32)&&!farm.IsValid(33)&&!farm.IsValid(12)&&!farm.IsValid(18),"stable index ranges");
        Check(quest.TryUpgradeFarmstead(farm,bag)==LandUpgradeResult.AlreadyUpgraded,"no duplicate purchase");
        Check(village.Entities.GetNode<Node2D>("FarmsteadGate").Visible,"annex opens visually");
        bag.TryAdd(Item("moonroot"),10);bag.TryAdd(Item("frostbloom"),8);bag.TryAdd(Item("aether_crystal"),10);
        coins=quest.Coins;Check(a.SupportGuild(0,true,bag,quest)&&quest.Coins==coins+18&&!a.SupportGuild(0,true,bag,quest),"guild reward once");
        Check(village.Entities.GetNode<Sprite2D>("GuildBoard/Banner0").Visible&&a.SupportGuild(1,true,bag,quest)&&a.SupportGuild(2,true,bag,quest),"three guild banners");
        var hud=village.GetNode<AdventureHud>("AdventureHud");Check(hud.OpenAtlas()&&tree.Paused,"atlas modal");hud.Close();
        Check(WorldAtlas.CanTravel("greenhaven","farmstead",save.Capture("greenhaven"))&&!WorldAtlas.CanTravel("greenhaven","sunscar",save.Capture("greenhaven"))&&!WorldAtlas.CanTravel("greenwood","cottage",save.Capture("greenwood")),"atlas route restrictions");
        At(village,"FarmsteadGate");Check(village.TryInteract(),"annex entry");await Wait(tree,FrontierWorld.FarmsteadPath);var frontier=(FrontierWorld)tree.CurrentScene;
        Check(frontier.Entities.HasNode("MeadowNook")&&frontier.GetNode<TileMapLayer>("Ground/V76GravelTrail").GetUsedCells().Count>0,"meadow refuge and trail");
        Check(frontier.GetNode<TileMapLayer>("Ground").GetCellAtlasCoords(new Vector2I(30,23)).Y==1,"permanent cross-lane between meadow rows");
        Check(frontier.RegionId=="farmstead"&&frontier.Entities.GetNode<FarmPlot>("FarmPlot32").PlotIndex==32,"twelve actual crop sites");
        At(frontier,"MeadowBoard");var meadow=frontier.GetNode<MeadowParcel>("MeadowParcel");
        Check(frontier.TryInteract()&&meadow.IsOpen&&meadow.GridPreviewVisible&&!a.State.MeadowOwned,"preview before purchase");meadow.Close();
        bag.TryAdd(Item("wooden_plank"),3);bag.TryAdd(Item("stone_fitting"),2);quest.Credit(45);
        coins=quest.Coins;
        int planksBefore=bag.Count("wooden_plank"), fittingsBefore=bag.Count("stone_fitting");
        Check(!a.BuyMeadow(false,bag,quest)&&quest.Coins==coins&&bag.Count("wooden_plank")==planksBefore&&bag.Count("stone_fitting")==fittingsBefore,"meadow tier gate");
        Check(a.BuyMeadow(true,bag,quest)&&quest.Coins==coins-45&&!a.BuyMeadow(true,bag,quest)
            &&quest.Coins==coins-45&&bag.Count("wooden_plank")==planksBefore-3&&bag.Count("stone_fitting")==fittingsBefore-2,"atomic purchase once");
        Check(!a.SetMeadow(0,1,false)&&!a.SetMeadow(AwakeningModel.MeadowCells,1,true)&&a.SetMeadow(0,1,true),"placement bounds and occupancy");
        Check(a.RotateMeadow(0,true)&&a.MoveMeadow(0,1,true)&&a.MeadowFacing(1)==1&&a.MeadowAt(0)==0,"rotate and move");
        Check(a.SetMeadow(2,2,true)&&!a.MoveMeadow(1,2,true)&&a.SetMeadow(3,2,true),"reject occupied target");
        var bedArt=frontier.Entities.GetNode<Sprite2D>("MeadowPad2/Sprite2D");
        Check(bedArt.Texture.ResourcePath.Contains("/polish/flower_bed") && bedArt.Texture.GetSize()==new Vector2(32,24), "native meadow bed");
        foreach(string suffix in new[]{"","_summer","_autumn","_winter"})
        {
            var tex=GD.Load<Texture2D>("res://assets/sprites/environment/v76/polish/flower_bed"+suffix+".png");
            Check(tex!=null && tex.GetSize()==new Vector2(32,24),"seasonal bed "+suffix+" preserves canvas");
        }
        Check(!AwakeningModel.ValidMeadow(a.State with { MeadowRotation=8 }),"reject invalid rotations");
        Check(a.SetMeadow(1,0,true)&&a.MeadowFacing(1)==0,"store resets rotation");
        Check(a.MoveMeadow(2,6,true)&&a.MeadowAt(6)==2&&a.UndoMeadow(_=>true)&&a.MeadowAt(2)==2,"grid move and undo");
        Check(a.SetMeadow(4,1,true)&&a.SetMeadow(5,3,true)&&!a.SetMeadow(7,3,true),"four object conservation cap");
        Check(a.UndoMeadow(_=>false)&&a.MeadowAt(5)==0,"undo removal never blocks movement");
        Check(a.MoveMeadow(4,5,true)&&!a.UndoMeadow(_=>false)&&a.UndoMeadow(_=>true)&&a.MeadowAt(4)==1,"undo relocation collision guard");
        Check(a.SetMeadow(4,0,true),"clear extra cell");
        int honeyBefore=bag.Count("sunhoney");
        Check(a.GatherMeadow(farm,bag,Item("sunhoney"),Item("mistleaf"))&&bag.Count("sunhoney")==honeyBefore+1&&
            !a.GatherMeadow(farm,bag,Item("sunhoney"),Item("mistleaf")),"habitat harvest once per day");
        Check(a.MoveMeadow(2,6,true)&&a.MeadowAt(6)==2,"persist upper grid bits");
        var parcelPlayer=frontier.Entities.GetNode<PlayerController>("Player");
        var meadowCamera=parcelPlayer.GetNode<Camera2D>("Camera2D");
        Check(frontier.GetNode<TileMapLayer>("Ground").TextureFilter==CanvasItem.TextureFilterEnum.Nearest
            && frontier.GetNode<TileMapLayer>("Water").TextureFilter==CanvasItem.TextureFilterEnum.Nearest
            && meadowCamera.GlobalPosition==meadowCamera.GlobalPosition.Round(),"Meadow pixel camera and nearest terrain");
        parcelPlayer.GlobalPosition=MeadowParcel.Pads[7];Check(!meadow.PlacementClear(7),"player feet block placement");
        parcelPlayer.GlobalPosition=MeadowParcel.BoardPosition;
        var obstacle=new StaticBody2D{Position=MeadowParcel.Pads[7]};frontier.Entities.AddChild(obstacle);
        obstacle.AddChild(new CollisionShape2D{Shape=new RectangleShape2D{Size=new Vector2(12,12)}});
        await ToSignal(tree,SceneTree.SignalName.PhysicsFrame);await ToSignal(tree,SceneTree.SignalName.PhysicsFrame);
        Check(!meadow.PlacementClear(7),"external static footprint blocks placement");obstacle.QueueFree();
        Check(a.UndoMeadow(_=>true)&&a.State.MeadowRewardDay==farm.Day&&!a.GatherMeadow(farm,bag,Item("sunhoney"),Item("mistleaf")),"undo cannot duplicate reward");
        Check(a.MoveMeadow(2,6,true),"restore upper grid bits");
        var standalone=new AwakeningModel();standalone.Restore(a.State with{MeadowRewardDay=0});
        var fullBag=new InventoryModel(1);fullBag.TryAdd(Item("wood"),Item("wood").MaxStack);
        Check(!standalone.GatherMeadow(farm,fullBag,Item("sunhoney"),Item("mistleaf"))&&standalone.State.MeadowRewardDay==0,"full bag does not consume daily reward");
        var weatherFarm=new FarmingModel();weatherFarm.Restore(6,new FarmPlotState[6]);
        Check(!standalone.GatherMeadow(weatherFarm,new InventoryModel(2),Item("sunhoney"),Item("mistleaf")),"rain blocks gathering");
        weatherFarm.Restore(43,new FarmPlotState[6]);
        Check(!standalone.GatherMeadow(weatherFarm,new InventoryModel(2),Item("sunhoney"),Item("mistleaf")),"winter blocks gathering");
        Check(save.TrySaveRecovery("farmstead",out _)&&save.TryReadRecovery(out var meadowSave,out _)&&meadowSave.Awakening==a.State,"parcel save round trip");
        bag.TryAdd(Item("moonroot_seed"),5);At(frontier,"FarmPlot21");
        Check(frontier.TryInteract()&&farm.GetPlot(21).Stage==CropStage.Sprout,"plant annex");frontier.TryInteract();
        Check(farm.GetPlot(21).Watered,"water annex");
        Check(FrontierWorld.GardenFootprintOverlaps(new Vector2(10,-17),Vector2.Zero)&&!FrontierWorld.GardenFootprintOverlaps(Vector2.Zero,Vector2.Zero),"garden footprint guard");At(frontier,"Decor0");Check(frontier.TryInteract()&&a.GardenAt(0)==1,"decorate configurable site");
        hud=frontier.GetNode<AdventureHud>("AdventureHud");Check(hud.OpenJournal()&&hud.GetNode<RegionMap>("Journal/RegionMap").LandmarkCount==4,"annex journal");hud.Close();
        At(frontier,"Rest");int day=farm.Day;Check(frontier.TryInteract()&&farm.Day==day+1&&save.TryReadRecovery(out var auto,out _)&&auto.Region=="farmstead"&&auto.Plots.Length==24&&auto.Awakening.GardenLayout==1,"rest recovery with annex data");
        Check(!save.TryRead(out _,out _),"separate recovery does not overwrite primary");
        Check(farm.GetPlot(21).Stage==CropStage.Young,"growth in annex");farm.TryWater(21);farm.AdvanceDay();
        Check(farm.GetPlot(21).Stage==CropStage.Mature,"annex maturity");At(frontier,"FarmPlot21");Check(frontier.TryInteract()&&farm.GetPlot(21).Stage==CropStage.Empty,"harvest annex");
        Check(save.TrySave("farmstead",out _)&&save.TryRead(out var snapshot,out _)&&snapshot.Plots.Length==24,"annex save");
        At(frontier,"Exit");Check(frontier.TryInteract(),"return from annex");await Wait(tree,GreenwoodWorld.VillagePath);
        foreach(MemoryClue clue in new[]{MemoryClue.ForestInscription,MemoryClue.MineRecord}){npcs.Memory.Discover(clue);npcs.Memory.Interpret(clue);}
        npcs.Cartography.Calibrate(npcs.Memory);npcs.Cartography.Survey(SurveySite.Greenwood);npcs.Cartography.Survey(SurveySite.AncientMine);npcs.Cartography.Chart();
        Check(npcs.Mistwood.Open(quest,npcs.Cartography,bag),"mist trail");for(int i=0;i<3;i++)npcs.Mistwood.Survey(i);foreach(int stoneIndex in WoodLeylinePuzzle.Order)npcs.Mistwood.TouchGrove(stoneIndex);Check(npcs.Mistwood.Deliver(quest),"mist delivery");
        bag.TryAdd(Item("mistleaf"),4);bag.TryAdd(Item("stone"),6);Check(npcs.FrostArchive.Open(npcs.Mistwood,bag),"frost pass");
        for(int i=0;i<3;i++)npcs.FrostArchive.Read(i);npcs.FrostArchive.Choose(1);npcs.FrostArchive.Choose(2);npcs.FrostArchive.Choose(0);Check(npcs.FrostArchive.Deliver(quest),"archive delivered");
        tree.ChangeSceneToFile(FrostlandsWorld.Path);await Wait(tree,FrostlandsWorld.Path);var frost=(FrostlandsWorld)tree.CurrentScene;
        At(frost,"SunscarGate");Check(frost.TryInteract()&&a.State.SunscarOpen,"Sunscar gate costs");await Wait(tree,FrontierWorld.SunscarPath);frontier=(FrontierWorld)tree.CurrentScene;
        Check(frontier.RegionId=="sunscar"&&frontier.GetNode<TileMapLayer>("Water").GetCellSourceId(new Vector2I(24,8))>=0,"oasis collision");
        Check(!a.OpenCity(bag),"city needs two contracts");
        At(frontier,"Market");Check(frontier.TryInteract()&&frontier.GetNode<AwakeningPanel>("CaravanPanel").IsOpen,"merchant panel");frontier.GetNode<AwakeningPanel>("CaravanPanel").Close();
        coins=quest.Coins;int reward=a.TradeReward(0,farm.SeasonIndex);Check(a.Trade(0,farm,bag,quest)&&quest.Coins==coins+reward&&!a.Trade(0,farm,bag,quest),"trade atomic and one time");
        bag.TryAdd(Item("sunberry"),2);bag.TryAdd(Item("wheat_flour"),1);Check(a.Trade(1,farm,bag,quest)&&a.TradeCount==2,"two contracts");
        Check(a.TradeReward(0,1)>a.TradeReward(0,0),"seasonal premium");
        Check(quest.BuySeed(bag,Item("dunemint_seed"))==TradeResult.Success&&CropCatalog.Get(CropKind.Dunemint).Suitable(1)&&!CropCatalog.Get(CropKind.Dunemint).Suitable(3),"new mint seeds and growing season");
        At(frontier,"Gate");Check(frontier.TryInteract()&&a.State.CityOpen,"city entry");await Wait(tree,FrontierWorld.LostCityPath);frontier=(FrontierWorld)tree.CurrentScene;
        var staminaProbe=new CombatModel();
        staminaProbe.SetEncounterStamina(true);
        Check(staminaProbe.TryAttackAction(false,AetherStyle.Bow,true)&&staminaProbe.Stamina==76,"charged bow stamina");
        staminaProbe.Tick(1);staminaProbe.Tick(2);
        Check(staminaProbe.Stamina==100&&staminaProbe.TryDodge()&&staminaProbe.Stamina==80,"stamina regen and dodge");
        staminaProbe.SetEncounterStamina(false);
        Check(staminaProbe.Stamina==100,"safe region stamina reset");
        At(frontier,"TrainingDummy");
        combat.Tick(5);a.SelectStyle(AetherStyle.Bow);
        int trainingCoins=quest.Coins;
        var trainingBolt=frontier.GetNode<AetherBolt>("AetherBolt");
        Check(frontier.TryInteract()&&!trainingBolt.InFlight&&frontier.PracticeHits==0,"training launch");
        combat.Action.Advance(.16);Check(trainingBolt.InFlight,"training release frame");trainingBolt.Advance(1);
        Check(frontier.PracticeHits==1&&a.State.GuardianHits==0&&quest.Coins==trainingCoins,"training no progression or reward");
        combat.Tick(5);
        Check(!WorldAtlas.CanTravel("lostcity","greenhaven",save.Capture("lostcity")),"unsafe origin cannot teleport");
        for(int i=0;i<3;i++){At(frontier,"Fragment"+i);Check(frontier.TryInteract()&&a.FragmentCount==i+1,"discover fragment "+i);}
        Check(!a.Discover(1),"no duplicate fragments");
        Check(a.SelectStyle(AetherStyle.Blade)&&!a.Strike(31,combat)&&a.Strike(30,combat),"blade reach");
        Check(!a.Strike(1,combat),"attack cooldown");combat.Tick(4);
        Check(a.SelectStyle(AetherStyle.Bow)&&a.BeginCityAttack(70,combat)&&a.State.GuardianHits==1,"bow launch does not damage");
        Check(!a.BeginCityAttack(70,combat)&&a.ResolveCityHit(AetherStyle.Bow)&&a.State.GuardianHits==2,"bow arrival resolves one hit");combat.Tick(4);
        Check(a.SelectStyle(AetherStyle.Staff)&&a.Strike(96,combat)&&a.State.GuardianHits==4,"staff pulse");combat.Tick(4);
        Check(a.Strike(96,combat)&&a.State.GuardianHits==6&&!a.Strike(1,combat),"guardian calmed");
        At(frontier,"Core");Check(frontier.TryInteract()&&a.State.Restored,"restore core");
        Check(WorldAtlas.CanTravel("lostcity","greenhaven",save.Capture("lostcity")),"restored city safe waystone");
        SaveData end=null;Check(save.TrySave("lostcity",out _)&&save.TryRead(out end,out _)&&end.Awakening.Restored,"city save");
        At(frontier,"Exit");Check(frontier.TryInteract(),"return Sunscar");await Wait(tree,FrontierWorld.SunscarPath);
        tree.ChangeSceneToFile(GreenwoodWorld.VillagePath);await Wait(tree,GreenwoodWorld.VillagePath);village=(GreenhavenWorld)tree.CurrentScene;At(village,"GuildBoard");coins=quest.Coins;
        Check(village.TryInteract()&&a.State.Delivered&&quest.Coins==coins+40&&!a.Deliver(quest),"final delivery");
        Check(!a.OpenSky(bag)&&!a.RestoreSky(quest),"locked sky route");
        Check(a.OpenVault()&&a.State.VaultOpen,"vault admission after delivery");
        bag.TryAdd(Item("aether_crystal"),5);bag.TryAdd(Item("stone_fitting"),5);
        Check(a.Forge(AetherStyle.Staff,bag)&&a.Rank(AetherStyle.Staff)==1,"forge rank one");
        Check(a.Forge(AetherStyle.Staff,bag)&&a.VaultReach==112,"rank extends reach");
        Check(!a.BeginVaultAttack(113,combat,true),"range guard");
        tree.ChangeSceneToFile(FrontierWorld.VaultPath);await Wait(tree,FrontierWorld.VaultPath);frontier=(FrontierWorld)tree.CurrentScene;
        Check(frontier.RegionId=="aethervault"&&frontier.HasNode("AetherBolt")&&frontier.Entities.HasNode("Skiff"),"vault scene");
        Check(!WorldAtlas.CanTravel("aethervault","greenhaven",save.Capture("aethervault")),"unsafe vault");
        At(frontier,"Loot");Check(!frontier.TryInteract(),"locked cache");
        var player=frontier.Entities.GetNode<PlayerController>("Player");player.GlobalPosition=frontier.Entities.GetNode<Node2D>("Guardian").GlobalPosition+new Vector2(0,45);combat.Tick(5);
        var styles=frontier.GetNode<Control>("InventoryHud/HUD/StyleButtons");var bolt=frontier.GetNode<AetherBolt>("AetherBolt");
        styles.GetNode<Button>("VaultSkill").EmitSignal(BaseButton.SignalName.Pressed);Check(!bolt.InFlight&&a.State.VaultHits==0,"skill windup");
        combat.Action.Advance(.16);Check(bolt.InFlight&&a.State.VaultHits==0,"skill projectile flight before hit");
        bolt.Advance(1);Check(!bolt.InFlight&&a.State.VaultHits==3,"pooled projectile resolves once");bolt.Advance(1);Check(a.State.VaultHits==3,"no duplicate hit");
        for(int i=0;i<12&&a.CanVaultAttack;i++){combat.Tick(5);Check(a.BeginVaultAttack(10,combat,true)&&a.ResolveVaultHit(AetherStyle.Staff,true),"sentinel hit");}
        At(frontier,"Loot");Check(frontier.TryInteract()&&a.State.VaultLoot&&!frontier.TryInteract(),"atomic cache");
        bag.TryAdd(Item("wooden_plank"),3);bag.TryAdd(Item("aether_crystal"),2);
        At(frontier,"Skiff");Check(frontier.TryInteract()&&a.State.SkyOpen,"skiff repairs and launch");await Wait(tree,FrontierWorld.SkyPath);frontier=(FrontierWorld)tree.CurrentScene;
        Check(frontier.RegionId=="skylands"&&frontier.GetNode<TileMapLayer>("Water").GetCellSourceId(new(21,5))>=0,"sky island edge collision");
        Check(!WorldAtlas.CanTravel("skylands","greenhaven",save.Capture("skylands")),"beacon not yet safe");
        At(frontier,"Core");coins=quest.Coins;Check(frontier.TryInteract()&&a.State.SkyRestored&&quest.Coins==coins+65&&!frontier.TryInteract(),"sky beacon one-time reward");
        Check(WorldAtlas.CanTravel("skylands","greenhaven",save.Capture("skylands")),"sky return waystone");
        SaveData sky=null;Check(save.TrySave("skylands",out _)&&save.TryRead(out sky,out _)&&sky.Awakening.SkyRestored&&sky.Awakening.StaffRank==2,"expansion save");
        Check(!AwakeningModel.Valid(sky.Awakening with{VaultLoot=false},true,true),"reject invalid sky state");
        var hub=frontier.GetNode<Control>("InventoryHud/HUD");
        Check(hub.GetNode<Label>("RegionTitle").Text.Contains("Skylands")&&hub.GetNode<Panel>("HeaderBackground").Size.X<200,"compact region banner");
        var menu=frontier.GetNode<Control>("AdventureHud/Buttons");
        Check(!menu.GetNode<Button>("Equipment").Visible&&menu.GetNode<Button>("HubMenu").Visible,"menu initially collapsed");
        menu.GetNode<Button>("HubMenu").EmitSignal(BaseButton.SignalName.Pressed);Check(menu.GetNode<Button>("Equipment").Visible,"open hub menu");
        menu.GetNode<Button>("HubMenu").EmitSignal(BaseButton.SignalName.Pressed);Check(!menu.GetNode<Button>("Equipment").Visible,"collapse hub menu");
        Check(save.TryRestore(end)&&a.State.Restored&&!a.State.Delivered&&a.GardenAt(0)==1,"restore extended snapshot");
        var corrupt=JsonNode.Parse(JsonSerializer.Serialize(end)).AsObject();corrupt["Awakening"]=JsonSerializer.SerializeToNode(end.Awakening with{Fragments=0});
        Check(!save.TryRestore(JsonSerializer.Deserialize<SaveData>(corrupt.ToJsonString()))&&a.State.Restored,"reject invalid progression");
        save.NewGame();Check(a.State==default&&farm.ActivePlotCount==6,"reset new expanded state");
        var legacy=JsonNode.Parse(JsonSerializer.Serialize(save.Capture("greenhaven"))).AsObject();legacy.Remove("Awakening");
        Check(save.TryRestore(JsonSerializer.Deserialize<SaveData>(legacy.ToJsonString())),"legacy optional Awakening field");
        Check(GameInfo.Version=="7.0.0-alpha","version");
    }
}

