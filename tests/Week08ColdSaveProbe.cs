using System;
using System.Linq;
using Godot;
using PixelFantasy.Systems;

namespace PixelFantasy.Tests;

// Run as two distinct processes with isolated XDG_DATA_HOME (see build guide).
public partial class Week08ColdSaveProbe : Node
{
    public override void _Ready()
    {
        int fail=0;
        try
        {
            var save=GetNode<SaveSession>("/root/SaveSession");
            var prefs=GetNode<PreferenceSession>("/root/PreferenceSession");
            var profile=GetNode<ProfileSession>("/root/ProfileSession");
            var inventory=GetNode<SessionInventory>("/root/SessionInventory");
            var farm=GetNode<FarmingSession>("/root/FarmingSession");
            var npc=GetNode<NpcSession>("/root/NpcSession").State;
            string[] args=OS.GetCmdlineUserArgs();
            void Check(string id,bool pass){ GD.Print(id+(pass?": PASS":": FAIL"));if(!pass)fail++; }
            string a="user://probe_before.json",b="user://probe_restored.json",c="user://probe_next_day.json";
            if(args.Contains("--write"))
            {
                Check("TC-398",prefs.TryCommit(new PlayerPreferences(45,true,true,true,25,35,"vi")));
                profile.Restore("Alden Jr", "azure", GuideFlags.Chest|GuideFlags.Elara, true);
                farm.EnsureStarterSupplies(inventory);
                npc.AcceptFirstFlow();npc.DiscoverChannel();
                Check("TC-331",save.TrySave("greenhaven",out _,a));
                for(int i=0;i<3;i++){npc.RotateRune(i);npc.RotateRune(i);}
                npc.RestoreFlow(farm.Farm.Day);
                Check("TC-332",save.TrySave("greenwood",out _,b));
                npc.ClaimFlowReward(inventory.Bag,farm.Seed);farm.Farm.AdvanceDay();
                Check("TC-333",save.TrySave("greenhaven",out _,c));
                save.ActivePath="user://probe_slots.json";save.SelectSlot(1);farm.Farm.AdvanceTime(320);
                Check("TC-507",save.TrySave("greenhaven",out _));
                save.NewGame();profile.Restore("Linh","ember",GuideFlags.None,false);save.SelectSlot(2);
                farm.Farm.Restore(6,new FarmPlotState[6]);farm.Farm.AdvanceTime(700);
                inventory.Bag.TryAdd(GD.Load<ItemDefinition>("res://resources/items/wood.tres"),2);
                inventory.Bag.TryAdd(GD.Load<ItemDefinition>("res://resources/items/stone.tres"),2);
                var crafting=new CraftingModel(inventory.Bag,inventory.Chest);
                Check("TC-623",crafting.Craft(0)==CraftResult.Success&&crafting.Craft(1)==CraftResult.Success&&crafting.Craft(2)==CraftResult.Success);
                Check("TC-672",inventory.Gathering.Gather("greenwood/slate",6,out int quantity)==GatherResult.Success&&quantity==1);
                npc.Restore(40,FirstFlowStage.NotStarted,0,new[]{Rune.Water,Rune.Moon,Rune.Leaf});
                inventory.Bag.TryAdd(GD.Load<ItemDefinition>("res://resources/items/wood.tres"),NpcModel.UpgradeWood);
                inventory.Bag.TryAdd(GD.Load<ItemDefinition>("res://resources/items/stone.tres"),NpcModel.UpgradeStone);
                inventory.Bag.TryAdd(farm.Seed,1);
                Check("TC-729",npc.TryUpgradeLand(farm.Farm,inventory.Bag)==LandUpgradeResult.Success&&farm.Farm.TryPlant(11,inventory.Bag,farm.Seed));
                var sun=GD.Load<ItemDefinition>("res://resources/items/sunberry_seed.tres");inventory.Bag.TryAdd(sun,2);
                Check("TC-770",farm.Farm.TryPlant(10,inventory.Bag,sun)&&farm.Farm.GetPlot(10).Watered);
                var moon=GD.Load<ItemDefinition>("res://resources/items/moonroot.tres");inventory.Bag.TryAdd(moon,2);
                Check("TC-812",new CookingModel(inventory.Bag).Cook(0)==CraftResult.Success);
                var friendship=GetNode<NpcSession>("/root/NpcSession").Friendship;
                Check("TC-858",friendship.Talk(FriendNpc.Elara,6,out int points)==FriendshipResult.Success&&points==2);
                var requests=GetNode<NpcSession>("/root/NpcSession").Requests;
                inventory.Bag.TryAdd(GD.Load<ItemDefinition>("res://resources/items/wood.tres"),3);
                Check("TC-899",requests.Accept(1)&&requests.Complete(1,6,inventory.Bag,npc,friendship,out int awarded)==RequestResult.Success&&awarded==5&&requests.Accept(0));
                Check("TC-508",save.TrySave("greenwood",out _));
                var memory=GetNode<NpcSession>("/root/NpcSession").Memory;
                Check("TC-984",memory.Discover(MemoryClue.MineRecord)&&memory.Interpret(MemoryClue.MineRecord)&&memory.Discover(MemoryClue.ForestInscription));
                Check("TC-943",inventory.Gathering.Gather("ancientmine/copper1",6,out _)==GatherResult.Success&&inventory.Gathering.Gather("ancientmine/aether",6,out _)==GatherResult.Success&&save.TrySave("ancientmine",out _,"user://probe_mine.json"));
                save.NewGame();
                foreach(var clue in new[]{MemoryClue.ForestInscription,MemoryClue.MineRecord}){memory.Discover(clue);memory.Interpret(clue);}
                var cart=GetNode<NpcSession>("/root/NpcSession").Cartography;
                inventory.Bag.TryAdd(GD.Load<ItemDefinition>("res://resources/items/copper_ingot.tres"),2);
                inventory.Bag.TryAdd(GD.Load<ItemDefinition>("res://resources/items/wooden_plank.tres"),1);
                Check("TC-1036",cart.Calibrate(memory)&&cart.Survey(SurveySite.Greenwood)&&cart.Survey(SurveySite.AncientMine)&&cart.Chart()&&new CraftingModel(inventory.Bag,inventory.Chest).Craft(7)==CraftResult.Success&&save.TrySave("greenhaven",out _,"user://probe_cartography_forge.json"));
                save.NewGame();
                var c27=GetNode<CombatSession>("/root/CombatSession");c27.Construct.Awaken();
                for(int i=0;i<4;i++){c27.State.Tick(1);c27.Construct.Strike(c27.State,true);}
                inventory.Bag.TryAdd(GD.Load<ItemDefinition>("res://resources/items/goldenwheat.tres"),4);
                inventory.Bag.TryAdd(GD.Load<ItemDefinition>("res://resources/items/wood.tres"),1);
                var mill28=new MillModel(inventory.Bag);
                Check("TC-1088",c27.Construct.Claim(inventory.Bag)&&mill28.Grind()==CraftResult.Success&&mill28.Grind()==CraftResult.Success&&new CookingModel(inventory.Bag).Cook(3)==CraftResult.Success&&save.TrySave("greenhaven",out _,"user://probe_construct_mill.json"));
                save.NewGame();
                var sanctuary=GetNode<NpcSession>("/root/NpcSession").Sanctuary;
                foreach(var pair in new[]{("wooden_plank",4),("stone_fitting",2),("moonroot",2),("goldenwheat",2)})inventory.Bag.TryAdd(GD.Load<ItemDefinition>($"res://resources/items/{pair.Item1}.tres"),pair.Item2);
                sanctuary.Build(inventory.Bag);
                foreach(var k in new[]{SanctuaryKind.Moonhare,SanctuaryKind.Fernfinch}){sanctuary.Observe(k);sanctuary.Invite(k);}
                for(int day=1;day<=2;day++){foreach(var k in new[]{SanctuaryKind.Moonhare,SanctuaryKind.Fernfinch}){sanctuary.Pet(k,day);sanctuary.Feed(k,day,inventory.Bag);}farm.Farm.AdvanceDay();}
                Check("TC-1139",sanctuary.Ready(SanctuaryKind.Moonhare,3)&&sanctuary.Collect(SanctuaryKind.Moonhare,3,inventory.Bag)==CareResult.Success&&save.TrySave("greenhaven",out _,"user://probe_sanctuary.json"));
                save.NewGame();
                var teaNpc=GetNode<NpcSession>("/root/NpcSession");
                foreach(var pair in new[]{("wooden_plank",3),("stone_fitting",1),("jade_tea",2)})inventory.Bag.TryAdd(GD.Load<ItemDefinition>($"res://resources/items/{pair.Item1}.tres"),pair.Item2);
                Check("TC-1178",teaNpc.TeaGarden.Build(inventory.Bag)==CareResult.Success&&teaNpc.TeaGarden.Share(FriendNpc.Elara,1,inventory.Bag,teaNpc.Friendship,out _)==FriendshipResult.Success&&teaNpc.TeaGarden.Share(FriendNpc.Garrick,1,inventory.Bag,teaNpc.Friendship,out _)==FriendshipResult.Success&&teaNpc.TeaGarden.Claim(inventory.Bag,teaNpc.Friendship)==CareResult.Success&&save.TrySave("greenhaven",out _,"user://probe_tea.json"));
                save.NewGame();
                foreach(var clue in new[]{MemoryClue.ForestInscription,MemoryClue.MineRecord}){teaNpc.Memory.Discover(clue);teaNpc.Memory.Interpret(clue);}
                teaNpc.Cartography.Calibrate(teaNpc.Memory);teaNpc.Cartography.Survey(SurveySite.Greenwood);teaNpc.Cartography.Survey(SurveySite.AncientMine);teaNpc.Cartography.Chart();
                foreach(var pair in new[]{("hearth_bread",1),("wooden_plank",3),("goldenwheat",1),("jade_tea",1),("copper_ingot",1)})inventory.Bag.TryAdd(GD.Load<ItemDefinition>($"res://resources/items/{pair.Item1}.tres"),pair.Item2);
                teaNpc.Expeditions.Launch(ExpeditionRoute.Greenwood,1,inventory.Bag,teaNpc.Cartography);farm.Farm.AdvanceDay();farm.Farm.AdvanceDay();
                teaNpc.Expeditions.Collect(3,inventory.Bag);teaNpc.FarmHelper.Build(inventory.Bag,teaNpc.Expeditions);
                Check("TC-1218",teaNpc.FarmHelper.Schedule(3,inventory.Bag)==CareResult.Success&&teaNpc.Expeditions.Launch(ExpeditionRoute.AncientMine,3,inventory.Bag,teaNpc.Cartography)==CareResult.Success&&save.TrySave("greenhaven",out _,"user://probe_dispatch.json"));
                farm.Farm.UpgradeLand();
                foreach(var pair in new[]{("copper_ingot",2),("stone_fitting",2),("wooden_plank",3),("waystone_shard",1)})inventory.Bag.TryAdd(GD.Load<ItemDefinition>($"res://resources/items/{pair.Item1}.tres"),pair.Item2);
                Check("TC-1256",farm.Farm.BuildIrrigation(inventory.Bag)==CareResult.Success&&farm.Farm.UnlockIsland(inventory.Bag,teaNpc.FarmHelper)==CareResult.Success&&save.TrySave("farmisland",out _,"user://probe_island.json"));
                inventory.Bag.TryAdd(GD.Load<ItemDefinition>("res://resources/items/wood.tres"),1);
                inventory.Bag.TryAdd(GD.Load<ItemDefinition>("res://resources/items/wooden_plank.tres"),3);
                inventory.Bag.TryAdd(GD.Load<ItemDefinition>("res://resources/items/stone_fitting.tres"),1);
                teaNpc.Orchard.Plant(0,farm.Farm,inventory.Bag,teaNpc.State);teaNpc.Orchard.BuildHive(farm.Farm,inventory.Bag);
                for(int i=0;i<4;i++)farm.Farm.AdvanceDay();
                Check("TC-1300",teaNpc.Orchard.HoneyCharge==1&&teaNpc.Orchard.Stage(0,farm.Farm.Day)==OrchardStage.Blossom&&save.TrySave("greenhaven",out _,"user://probe_orchard.json"));
                teaNpc.State.Restore(100,FirstFlowStage.NotStarted,0,new[]{Rune.Water,Rune.Moon,Rune.Leaf});
                foreach(var pair in new[]{("wooden_plank",14),("stone_fitting",7),("goldenwheat",4),("moonroot",1)})inventory.Bag.TryAdd(GD.Load<ItemDefinition>($"res://resources/items/{pair.Item1}.tres"),pair.Item2);
                var livestock=teaNpc.Livestock;var fishing=teaNpc.Fishing;
                foreach(var kind in new[]{LivestockKind.Hen,LivestockKind.Cow}){livestock.Build(kind,farm.Farm,inventory.Bag);livestock.Adopt(kind,farm.Farm,teaNpc.State);livestock.Feed(kind,farm.Farm,inventory.Bag);}
                Check("TC-1358",livestock.Get(LivestockKind.Hen).Pending==1&&livestock.Get(LivestockKind.Cow).Pending==1&&save.TrySave("farmisland",out _,"user://probe_livestock.json"));
                fishing.Build(farm.Farm,inventory.Bag,false);fishing.Build(farm.Farm,inventory.Bag,true);fishing.Cast(farm.Farm,inventory.Bag);fishing.Stock(farm.Farm,inventory.Bag);fishing.Feed(farm.Farm,inventory.Bag);
                Check("TC-1360",fishing.Stocked&&fishing.FeedDay==farm.Farm.Day&&save.TrySave("farmisland",out _,"user://probe_fishing.json"));
                foreach(var pair in new[]{("wooden_plank",10),("stone_fitting",6),("copper_ingot",5),("aether_crystal",5),("goldenwheat",1),("starleaf",2),("starleaf_seed",1)})inventory.Bag.TryAdd(GD.Load<ItemDefinition>($"res://resources/items/{pair.Item1}.tres"),pair.Item2);
                livestock.Build(LivestockKind.Duck,farm.Farm,inventory.Bag,fishing);livestock.Adopt(LivestockKind.Duck,farm.Farm,teaNpc.State);livestock.Feed(LivestockKind.Duck,farm.Farm,inventory.Bag);
                farm.Farm.BuildGreenhouse(inventory.Bag);farm.Farm.SurveyLighthouse();farm.Farm.RestoreLighthouse(inventory.Bag);farm.Farm.BuildGreenhouseIrrigation(inventory.Bag);
                farm.Farm.TryPlant(18,inventory.Bag,GD.Load<ItemDefinition>("res://resources/items/starleaf_seed.tres"));teaNpc.IslandOrders.Deliver(0,farm.Farm,inventory.Bag,teaNpc.State);
                Check("TC-1436",farm.Farm.GreenhouseIrrigation&&farm.Farm.GetPlot(18).Watered&&teaNpc.IslandOrders.Completed==1&&livestock.Get(LivestockKind.Duck).Pending==1&&save.TrySave("farmisland",out _,"user://probe_island_expansion.json"));
                inventory.Bag.TryAdd(GD.Load<ItemDefinition>("res://resources/items/aether_crystal.tres"),2);
                inventory.Bag.TryAdd(GD.Load<ItemDefinition>("res://resources/items/sunhoney.tres"),2);
                farm.Farm.RestoreTideShrine(inventory.Bag);
                inventory.Gathering.Gather("farmisland/tideflower",farm.Farm.Day,out _,farm.Farm);
                inventory.Chest.TryAdd(GD.Load<ItemDefinition>("res://resources/items/wood.tres"),1);
                int flowerSlot=0;while(flowerSlot<inventory.Bag.Capacity&&inventory.Bag.GetSlot(flowerSlot)?.Item.Id!="tideflower")flowerSlot++;
                inventory.Bag.Swap(flowerSlot,31);
                int lastChest=0;while(lastChest<inventory.Chest.Capacity&&inventory.Chest.GetSlot(lastChest)?.Item.Id!="wood")lastChest++;
                inventory.Chest.Swap(lastChest,47);
                Check("TC-1480",farm.Farm.TideShrineRestored&&inventory.Bag.GetSlot(31)?.Item.Id=="tideflower"&&inventory.Chest.GetSlot(47)?.Item.Id=="wood"&&save.TrySave("greenhouse",out _,"user://probe_quality.json"));









            }
            else if(args.Contains("--read"))
            {
                Check("TC-334",npc.Quest==FirstFlowStage.NotStarted && save.TryRead(out SaveData before,out _,a) && save.TryRestore(before) && npc.Quest==FirstFlowStage.ChannelDiscovered && !npc.IsFlowRestored);
                Check("TC-335",save.TryRead(out SaveData restored,out _,b) && save.TryRestore(restored) && npc.IsFlowRestored && npc.Quest==FirstFlowStage.FlowRestored && restored.Region=="greenwood" && npc.Puzzle.IsAligned);
                Check("TC-336",save.TryRead(out SaveData next,out _,c) && save.TryRestore(next) && npc.Quest==FirstFlowStage.RewardClaimed && npc.HasNewGarden(farm.Farm.Day) && inventory.Bag.Count(farm.Seed.Id)==3 && !npc.ClaimFlowReward(inventory.Bag,farm.Seed));
                Check("TC-399",prefs.Current==new PlayerPreferences(45,true,true,true,25,35,"vi"));
                Check("TC-432",prefs.Current.SfxVolume==25&&prefs.Current.AmbienceVolume==35);
                Check("TC-474",LocaleText.Language=="vi"&&LocaleText.T("Settings")=="Cài đặt");
                save.ActivePath="user://probe_slots.json";
                Check("TC-509",save.ActiveSlot==1&&save.PreviewSlot(1).Data.PlayerName=="Alden Jr");
                Check("TC-510",save.PreviewSlot(2).Data.PlayerName=="Linh"&&save.PreviewSlot(3).State==AdventureSlotState.Empty);
                Check("TC-548",save.PreviewSlot(1).Data.MinuteOfDay==720&&save.PreviewSlot(2).Data.MinuteOfDay==1147.5);
                Check("TC-585",WeatherCalendar.ForDay(save.PreviewSlot(1).Data.Day)==WeatherKind.Sunny&&WeatherCalendar.ForDay(save.PreviewSlot(2).Data.Day)==WeatherKind.Rainy);
                Check("TC-624",save.PreviewSlot(2).Data.Bag.Any(x=>x?.Id==CraftingModel.WandId)&&!save.PreviewSlot(1).Data.Bag.Any(x=>x?.Id==CraftingModel.WandId));
                Check("TC-366",profile.PlayerName=="Alden Jr"&&profile.Outfit=="azure"&&profile.Completed==(GuideFlags.Chest|GuideFlags.Elara)&&profile.GuideHidden);
                Check("TC-673",save.PreviewSlot(1).Data.Gathered.Length==0&&save.PreviewSlot(2).Data.Gathered.Single().Day==6&&save.TryRestore(save.PreviewSlot(2).Data)&&inventory.Gathering.Remaining("greenwood/slate",6)==3);
                Check("TC-771",farm.Farm.GetPlot(10).Kind==CropKind.Sunberry&&farm.Farm.GetPlot(10).Watered&&inventory.Bag.Count("sunberry_seed")==1);
                Check("TC-813",inventory.Bag.Count("moonroot_stew")==1&&save.PreviewSlot(1).Data.Bag.All(x=>x?.Id!="moonroot_stew"));
                Check("TC-859",GetNode<NpcSession>("/root/NpcSession").Friendship.Get(FriendNpc.Elara)==new FriendshipState(2,6,0)&&save.PreviewSlot(1).Data.ElaraFriendship==default);
                Check("TC-900",GetNode<NpcSession>("/root/NpcSession").Requests.Capture()==new RequestProgress(RequestStatus.Accepted,RequestStatus.Completed,RequestStatus.Available)&&GetNode<NpcSession>("/root/NpcSession").Friendship.Get(FriendNpc.Garrick)==new FriendshipState(5,0,0,6)&&save.PreviewSlot(1).Data.Requests==default);
                Check("TC-730",save.PreviewSlot(1).Data.Tier==LandTier.Homestead&&save.PreviewSlot(1).Data.Plots.Length==6&&save.PreviewSlot(2).Data.Tier==LandTier.Cottage&&farm.Farm.ActivePlotCount==12&&farm.Farm.GetPlot(11)==new FarmPlotState(CropStage.Sprout,true));
                Check("TC-944",save.TryRead(out var mine,out _,"user://probe_mine.json")&&mine.Region=="ancientmine"&&save.TryRestore(mine)&&inventory.Gathering.Remaining("ancientmine/aether",6)==4&&inventory.Bag.Count("copper_ore")==1&&inventory.Bag.Count("aether_crystal")==1);
                Check("TC-985",GetNode<NpcSession>("/root/NpcSession").Memory.Capture()==new MemoryProgress(MemoryClue.ForestInscription|MemoryClue.MineRecord,MemoryClue.MineRecord)&&save.PreviewSlot(1).Data.Memories==default);
                Check("TC-1037",save.TryRead(out var forged,out _,"user://probe_cartography_forge.json")&&save.TryRestore(forged)&&GetNode<NpcSession>("/root/NpcSession").Cartography.Charted&&inventory.Bag.Count(GatheringModel.CopperPickaxeId)==1&&inventory.Gathering.Yield(GatherKind.Copper)==4);
                Check("TC-1089",save.TryRead(out var newer,out _,"user://probe_construct_mill.json")&&save.TryRestore(newer)&&GetNode<CombatSession>("/root/CombatSession").Construct.Claimed&&inventory.Bag.Count("ancient_core")==1&&inventory.Bag.Count("wheat_flour")==1&&inventory.Bag.Count("hearth_bread")==1);
                Check("TC-1140",save.TryRead(out var sanctuarySave,out _,"user://probe_sanctuary.json")&&save.TryRestore(sanctuarySave)&&GetNode<NpcSession>("/root/NpcSession").Sanctuary.Ready(SanctuaryKind.Fernfinch,3)&&!GetNode<NpcSession>("/root/NpcSession").Sanctuary.Ready(SanctuaryKind.Moonhare,3)&&inventory.Bag.Count("moon_fluff")==1);
                Check("TC-1179",save.TryRead(out var teaSave,out _,"user://probe_tea.json")&&save.TryRestore(teaSave)&&GetNode<NpcSession>("/root/NpcSession").TeaGarden.CharmClaimed&&inventory.Bag.Count("garden_charm")==1&&GetNode<NpcSession>("/root/NpcSession").Friendship.Get(FriendNpc.Elara).LastTeaDay==1);
                var dispatch=GetNode<NpcSession>("/root/NpcSession");
                Check("TC-1219",save.TryRead(out var dispatchSave,out _,"user://probe_dispatch.json")&&save.TryRestore(dispatchSave)&&dispatch.Expeditions.Capture()==new ExpeditionProgress(ExpeditionRoute.AncientMine,3,1)&&dispatch.FarmHelper.Capture()==new HelperProgress(true,4,0,0));
                Check("TC-1257",save.TryRead(out var islandSave,out _,"user://probe_island.json")&&save.TryRestore(islandSave)&&farm.Farm.IrrigationBuilt&&farm.Farm.IslandUnlocked&&farm.Farm.TotalPlotCount==18&&islandSave.Region=="farmisland");
                Check("TC-1301",save.TryRead(out var orchardSave,out _,"user://probe_orchard.json")&&save.TryRestore(orchardSave)&&dispatch.Orchard.HiveBuilt&&dispatch.Orchard.HoneyCharge==1&&dispatch.Orchard.Stage(0,farm.Farm.Day)==OrchardStage.Blossom);
                Check("TC-1359",save.TryRead(out var animalSave,out _,"user://probe_livestock.json")&&save.TryRestore(animalSave)&&dispatch.Livestock.Get(LivestockKind.Hen).Pending==1&&dispatch.Livestock.Get(LivestockKind.Cow).Pending==1&&!dispatch.Livestock.Ready(LivestockKind.Cow,farm.Farm.Day));
                Check("TC-1361",save.TryRead(out var fishSave,out _,"user://probe_fishing.json")&&save.TryRestore(fishSave)&&dispatch.Fishing.Stocked&&dispatch.Fishing.FeedDay==farm.Farm.Day&&!dispatch.Fishing.Ready(farm.Farm.Day));
                Check("TC-1437",save.TryRead(out var expansion,out _,"user://probe_island_expansion.json")&&save.TryRestore(expansion)&&dispatch.Livestock.Get(LivestockKind.Duck).Pending==1&&farm.Farm.GreenhouseIrrigation&&farm.Farm.GetPlot(18).Kind==CropKind.Starleaf&&farm.Farm.GetPlot(18).Watered&&dispatch.IslandOrders.Completed==1);
                Check("TC-1481",save.TryRead(out var quality,out _,"user://probe_quality.json")&&save.TryRestore(quality)&&quality.Region=="greenhouse"&&farm.Farm.TideShrineRestored&&inventory.Bag.GetSlot(31)?.Item.Id=="tideflower"&&inventory.Chest.GetSlot(47)?.Item.Id=="wood"&&inventory.Gathering.Remaining("farmisland/tideflower",farm.Farm.Day)==3);









            }
            else { GD.PushError("Pass --write or --read."); fail++; }
        }
        catch(Exception ex){GD.PushError(ex.ToString());fail++;}
        GetTree().Quit(fail==0?0:1);
    }
}
