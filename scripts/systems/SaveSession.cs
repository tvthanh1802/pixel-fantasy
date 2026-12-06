using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using Godot;
using PixelFantasy.World;

namespace PixelFantasy.Systems;

public partial class SaveSession : Node
{
    public const int Schema = 3;
    public const string MenuPath = "res://scenes/main/title_menu.tscn";
    public const string SavePath = "user://first_flow_v1.json";
    public const int SlotCount = 3;
    private string _slotBase = SavePath;
    public int ActiveSlot { get; private set; } = 1;

    // Tests may override the base path; production retains the original slot-1 filename.
    internal string ActivePath
    {
        get => PathForSlot(ActiveSlot);
        set { _slotBase = value; ActiveSlot = 1; }
    }

    internal string PathForSlot(int slot)
    {
        if (slot < 1 || slot > SlotCount) throw new ArgumentOutOfRangeException(nameof(slot));
        if (slot == 1) return _slotBase;
        return _slotBase.EndsWith(".json", StringComparison.Ordinal)
            ? _slotBase[..^5] + "_slot" + slot + ".json"
            : _slotBase + "_slot" + slot + ".json";
    }

    internal bool SelectSlot(int slot)
    {
        if (slot < 1 || slot > SlotCount) return false;
        ActiveSlot = slot;
        return true;
    }

    public AdventureSlotPreview PreviewSlot(int slot)
    {
        string path = PathForSlot(slot);
        if (TryRead(out SaveData primary, out _, path))
            return new AdventureSlotPreview(slot, AdventureSlotState.Ready, primary);
        if (TryReadBackup(out SaveData backup, out _, path))
            return new AdventureSlotPreview(slot, AdventureSlotState.Recoverable, backup);
        return new AdventureSlotPreview(slot,
            File.Exists(ProjectSettings.GlobalizePath(path)) || File.Exists(ProjectSettings.GlobalizePath(path + ".bak"))
                ? AdventureSlotState.Damaged : AdventureSlotState.Empty, null);
    }
    private const int MaxBytes = 65536;
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true, UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow };
    private readonly Dictionary<string, ItemDefinition> _items = new();
    private readonly HashSet<string> _pickupIds = new()
    {
        "greenhaven/wood1","greenhaven/wood2","greenhaven/wood3","greenhaven/wood4",
        "greenhaven/stone1","greenhaven/stone2","greenhaven/stone3","greenhaven/stone4",
        "greenwood_forestwood","greenwood_foreststone","greenwood_sourcestone"
    };
    private SessionInventory _inventory;
    private FarmingSession _farming;
    private NpcModel _npc;
    public FieldGuideModel FieldGuide {get;}=new();
    public bool TryClaimFieldAchievement(int index,string region)=>RegionPath(region)!=null&&FieldGuide.Claim(index,Capture(region),_npc);
    private AwakeningModel _awakening;
    private LanternFairModel _fair;private FrostArchiveModel _archive;
    private HomeModel _home;private MistwoodModel _mistwood;
    private FriendshipModel _friendship;
    private CommunityRequests _requests;
    private MemoryJournal _memory;
    private CartographyModel _cartography;
    private CombatModel _combat;
    public MasteryModel Mastery {get;}=new();
    private void FarmXp()=>Mastery.Award(MasteryKind.Farming);
    private void GatherXp()=>Mastery.Award(MasteryKind.Gathering);
    private void CombatXp()=>Mastery.Award(MasteryKind.Adventure);
    private void DiscoveryXp()=>Mastery.Award(MasteryKind.Adventure,3);
    private void FlowXp()=>Mastery.Award(MasteryKind.Adventure,10);
    public override void _ExitTree(){if(_farming!=null){_farming.Farm.HarvestSucceeded-=FarmXp;_farming.Farm.SeedBonus=null;}if(_inventory!=null){_inventory.Gathering.GatherSucceeded-=GatherXp;_inventory.Gathering.ResourceBonus=null;}if(_combat!=null){_combat.HitLanded-=CombatXp;_combat.WardBonus=null;}if(_construct!=null)_construct.HitLanded-=CombatXp;if(_npc!=null)_npc.FlowRestored-=FlowXp;if(_memory!=null)_memory.Discovered-=DiscoveryXp;}
    private ConstructModel _construct;
    private SanctuaryModel _sanctuary;
    private TeaGardenModel _teaGarden;
    private IslandOrdersModel _orders;private FishingModel _fishing;private LivestockModel _livestock;private OrchardModel _orchard;private ExpeditionModel _expeditions;private FarmHelperModel _helper;
    private ProfileSession _profile;

    public override void _Ready()
    {
        _profile = GetNode<ProfileSession>("/root/ProfileSession");
        _inventory = GetNode<SessionInventory>("/root/SessionInventory");
        _farming = GetNode<FarmingSession>("/root/FarmingSession");
        _npc = GetNode<NpcSession>("/root/NpcSession").State;
        _awakening=GetNode<NpcSession>("/root/NpcSession").Awakening;
        _fair=GetNode<NpcSession>("/root/NpcSession").LanternFair;_archive=GetNode<NpcSession>("/root/NpcSession").FrostArchive;
        _home=GetNode<NpcSession>("/root/NpcSession").Home;_mistwood=GetNode<NpcSession>("/root/NpcSession").Mistwood;
        _orders=GetNode<NpcSession>("/root/NpcSession").IslandOrders;_fishing=GetNode<NpcSession>("/root/NpcSession").Fishing;_livestock=GetNode<NpcSession>("/root/NpcSession").Livestock;_orchard=GetNode<NpcSession>("/root/NpcSession").Orchard;_expeditions=GetNode<NpcSession>("/root/NpcSession").Expeditions;_helper=GetNode<NpcSession>("/root/NpcSession").FarmHelper;
        _teaGarden=GetNode<NpcSession>("/root/NpcSession").TeaGarden;
        _sanctuary=GetNode<NpcSession>("/root/NpcSession").Sanctuary;
        _cartography=GetNode<NpcSession>("/root/NpcSession").Cartography;
        _memory=GetNode<NpcSession>("/root/NpcSession").Memory;
        _requests=GetNode<NpcSession>("/root/NpcSession").Requests;
        _friendship=GetNode<NpcSession>("/root/NpcSession").Friendship;
        _combat = GetNode<CombatSession>("/root/CombatSession").State;
        _construct=GetNode<CombatSession>("/root/CombatSession").Construct;
        _farming.Farm.SeedBonus=()=>Mastery.Rank(MasteryKind.Farming);_inventory.Gathering.ResourceBonus=()=>Mastery.Rank(MasteryKind.Gathering);_combat.WardBonus=()=>Mastery.Rank(MasteryKind.Adventure);
        _farming.Farm.HarvestSucceeded+=FarmXp;_inventory.Gathering.GatherSucceeded+=GatherXp;_combat.HitLanded+=CombatXp;_construct.HitLanded+=CombatXp;_npc.FlowRestored+=FlowXp;_memory.Discovered+=DiscoveryXp;
        foreach (string id in new[] { "wood", "stone", "moonroot_seed", "moonroot", "sunberry", "sunberry_seed", "frostbloom", "frostbloom_seed", "moonroot_stew", "sunberry_jam", "frostbloom_tea", "wooden_plank", "stone_fitting", "watering_wand", GatheringModel.AxeId, GatheringModel.PickaxeId, "copper_ore", "aether_crystal", "aether_lantern","copper_ingot",GatheringModel.CopperPickaxeId,"ancient_core","goldenwheat","goldenwheat_seed","wheat_flour","hearth_bread","moon_fluff","fern_feather","aether_thread","jadeleaf_seed","jadeleaf","jade_tea","garden_charm","waystone_shard","sunpear","sunhoney","farm_egg","meadow_milk","meadow_cheese","golden_omelet","silverfin","amberfin","herb_fish","duck_egg","duck_pastry","starleaf","starleaf_seed","starleaf_tonic","sunpear_juice","mooncap","mooncap_soup","tideflower","tide_elixir","mistleaf","mistleaf_tea","dunemint","dunemint_seed" })
            _items.Add(id, GD.Load<ItemDefinition>($"res://resources/items/{id}.tres"));
    }

    public static string RegionPath(string region) => region switch
    {
        "greenhaven" => GreenwoodWorld.VillagePath, "greenwood" => GreenwoodWorld.Path, "ancientmine" => AncientMineWorld.Path, "greenhouse"=>GreenhouseWorld.Path,"farmisland"=>FarmIslandWorld.Path,"cottage"=>CottageWorld.Path,"mistwood"=>MistwoodWorld.Path,"frostlands"=>FrostlandsWorld.Path,"farmstead"=>FrontierWorld.FarmsteadPath,"sunscar"=>FrontierWorld.SunscarPath,"lostcity"=>FrontierWorld.LostCityPath,"aethervault"=>FrontierWorld.VaultPath,"skylands"=>FrontierWorld.SkyPath, _ => null
    };

    public static string RegionName(string region)=>region switch {"greenhaven"=>"Greenhaven","greenwood"=>"Greenwood","ancientmine"=>"Ancient Mine","greenhouse"=>"Greenhouse","farmisland"=>"Willow Isle","cottage"=>"Cottage","mistwood"=>"Mistwood","frostlands"=>"Frostlands","farmstead"=>"Farmstead","sunscar"=>"Sunscar","lostcity"=>"Lost City","aethervault"=>"Aether Vault","skylands"=>"Skylands",_=>region};

    public SaveData Capture(string region) => new()
    {
        Schema=Schema, PlayerName=_profile.PlayerName, Outfit=_profile.Outfit, Gender=_profile.Gender, Appearance=_profile.Appearance, GuideCompleted=_profile.Completed, GuideHidden=_profile.GuideHidden, Region=region, Day=_farming.Farm.Day, MinuteOfDay=_farming.Farm.MinuteOfDay, Tier=_farming.Farm.Tier, Plots=_farming.Farm.CapturePlots(),
        RecordedIncome=_npc.Income,RecordedExpenses=_npc.Expenses,
        FavoriteItems=_inventory.Management.Favorites(),VisitedRegions=_inventory.Management.Visited(region),
        Bag=CaptureSlots(_inventory.Bag), Chest=CaptureSlots(_inventory.Chest),
        Gathered=_inventory.Gathering.Capture(),
        Collected=_inventory.CaptureCollected().OrderBy(id=>id,StringComparer.Ordinal).ToArray(),
        StarterSuppliesClaimed=_farming.StarterSuppliesClaimed,
        IslandOrders=_orders.Capture(),TideShrineRestored=_farming.Farm.TideShrineRestored,LighthouseSurveyed=_farming.Farm.LighthouseSurveyed,LighthouseRestored=_farming.Farm.LighthouseRestored,GreenhouseIrrigation=_farming.Farm.GreenhouseIrrigation,Fishing=_fishing.Capture(),Livestock=_livestock.Capture(),Orchard=_orchard.Capture(),IrrigationBuilt=_farming.Farm.IrrigationBuilt,IslandUnlocked=_farming.Farm.IslandUnlocked,IslandPlots=_farming.Farm.CaptureIslandPlots(),GreenhouseBuilt=_farming.Farm.GreenhouseBuilt,GreenhousePlots=_farming.Farm.CaptureGreenhousePlots(),Expeditions=_expeditions.Capture(),FarmHelper=_helper.Capture(),TeaGarden=_teaGarden.Capture(),Sanctuary=_sanctuary.Capture(),Construct=_construct.Capture(),Cartography=_cartography.Capture(),Memories=_memory.Capture(),
        Requests=_requests.Capture(),
        ElaraFriendship=_friendship.Get(FriendNpc.Elara),GarrickFriendship=_friendship.Get(FriendNpc.Garrick),LyraFriendship=_friendship.Get(FriendNpc.Lyra),AldenFriendship=_friendship.Get(FriendNpc.Alden),PersonalQuestMask=GetNode<NpcSession>("/root/NpcSession").PersonalQuests.Mask,
        Coins=_npc.Coins, Quest=_npc.Quest, RestoredDay=_npc.RestoredDay, Runes=_npc.Puzzle.Capture(),
        Awakening=_awakening.State,LanternFair=_fair.Capture(),FrostArchive=_archive.Capture(),FieldGuideClaims=FieldGuide.Capture(),Home=_home.Capture(),Mistwood=_mistwood.Capture(),Mastery=Mastery.Capture(),Health=_combat.Health, SlimeHealth=_combat.SlimeHealth
    };

    private static SaveSlot[] CaptureSlots(InventoryModel inventory)
    {
        SaveSlot[] slots=new SaveSlot[inventory.Capacity];
        for(int i=0;i<slots.Length;i++)
            if(inventory.GetSlot(i) is ItemStack stack) slots[i]=new SaveSlot(stack.Item.Id,stack.Quantity);
        return slots;
    }

    private bool TryResolveSlots(SaveSlot[] values,int capacity,out ItemStack?[] slots)
    {
        slots=new ItemStack?[capacity];
        if(values is null || (values.Length!=capacity&&values.Length!=SessionInventory.LegacyCapacity))return false;
        for(int i=0;i<values.Length;i++)
        {
            SaveSlot value=values[i];
            if(value is null)continue;
            if(value.Id is null || !_items.TryGetValue(value.Id,out ItemDefinition item) || value.Quantity<1 || value.Quantity>item.MaxStack)return false;
            slots[i]=new ItemStack(item,value.Quantity);
        }
        return true;
    }

    private bool Validate(SaveData data,out ItemStack?[] bag,out ItemStack?[] chest)
    {
        bag=null; chest=null;
        if(data is null || data.Schema is not (1 or 2 or Schema) || RegionPath(data.Region) is null || data.Day<1 ||
            data.Coins<0 || !Enum.IsDefined(data.Quest) || data.Health<1 || data.Health>CombatModel.MaxHealth ||
            data.SlimeHealth<0 || data.SlimeHealth>CombatModel.SlimeMaxHealth ||
            FarmingModel.CapacityFor(data.Tier)==0 || (data.Schema<3 && data.Tier!=LandTier.Homestead) ||
            data.Plots is null || data.Plots.Length!=FarmingModel.CapacityFor(data.Tier) ||
            data.Runes is null || data.Runes.Length!=AetherPuzzle.DialCount ||
            !GatheringModel.Validate(data.Gathered,data.Day) || data.Collected is null || data.Collected.Length>_pickupIds.Count)return false;
        if(!PersonalQuests.Valid(data.PersonalQuestMask)||!FriendshipModel.Valid(data.LyraFriendship,data.Day)||!FriendshipModel.Valid(data.AldenFriendship,data.Day))return false;
        if(!FriendshipModel.Valid(data.ElaraFriendship,data.Day)||!FriendshipModel.Valid(data.GarrickFriendship,data.Day)||
            (data.Schema<3&&(data.ElaraFriendship!=default||data.GarrickFriendship!=default)))return false;
        if(!ExpeditionModel.Valid(data.Expeditions,data.Day,data.Cartography)||!FarmHelperModel.Valid(data.FarmHelper,data.Day,data.Expeditions,data.IslandUnlocked)||(data.Schema<3&&(data.Expeditions!=default||data.FarmHelper!=default)))return false;
        if(data.IslandPlots==null||data.IslandPlots.Length!=(data.IslandUnlocked?FarmingModel.IslandPlotCount:0)||data.IslandPlots.Any(p=>!CropCatalog.Valid(p))||
            (data.IrrigationBuilt&&data.Tier==LandTier.Homestead)||(data.IslandUnlocked&&(!data.IrrigationBuilt||!data.FarmHelper.Built))||(data.Region=="farmisland"&&!data.IslandUnlocked)||(data.Schema<3&&(data.IslandUnlocked||data.IrrigationBuilt)))return false;
        if(data.Region=="greenhouse"&&!data.GreenhouseBuilt)return false;
        if(data.GreenhousePlots==null||data.GreenhousePlots.Length!=(data.GreenhouseBuilt?FarmingModel.GreenhousePlotCount:0)||data.GreenhousePlots.Any(p=>!CropCatalog.Valid(p))||(data.GreenhouseBuilt&&(!data.IslandUnlocked||data.Schema<3)))return false;
        if(!IslandOrdersModel.Valid(data.IslandOrders,data.Day,data.IslandUnlocked)||(data.Schema<3&&data.IslandOrders!=default)||(!data.IslandUnlocked&&(data.LighthouseSurveyed||data.LighthouseRestored||data.GreenhouseIrrigation||data.Gathered.Any(s=>s.Id.StartsWith("farmisland/"))))||(data.LighthouseRestored&&!data.LighthouseSurveyed)||(data.GreenhouseIrrigation&&(!data.GreenhouseBuilt||!data.LighthouseRestored)))return false;
        if((data.TideShrineRestored&&!data.LighthouseRestored)||(!data.TideShrineRestored&&data.Gathered.Any(s=>s.Id=="farmisland/tideflower")))return false;
        if(!FishingModel.Valid(data.Fishing,data.Day,data.IslandUnlocked)||(data.Schema<3&&data.Fishing!=default))return false;
        if(!LivestockModel.Valid(data.Livestock,data.Day,data.IslandUnlocked,data.Fishing.Pond)||(data.Schema<3&&data.Livestock!=default))return false;
        if(!OrchardModel.Valid(data.Orchard,data.Day,data.IslandUnlocked)||(data.Schema<3&&data.Orchard!=default))return false;
        if(!TeaGardenModel.Valid(data.TeaGarden,data.ElaraFriendship,data.GarrickFriendship)||(data.Schema<3&&data.TeaGarden!=default))return false;
        if(!SanctuaryModel.Valid(data.Sanctuary,data.Day)||(data.Schema<3&&data.Sanctuary!=default))return false;
        if(!FieldGuideModel.Valid(data.FieldGuideClaims,data)||(data.Schema<3&&data.FieldGuideClaims!=0))return false;
        if(!MasteryModel.Valid(data.Mastery)||(data.Schema<3&&data.Mastery!=default))return false;
        if(!ConstructModel.Valid(data.Construct)||(data.Schema<3&&data.Construct!=default))return false;
        if(!CartographyModel.Valid(data.Cartography,data.Memories)||(data.Schema<3&&data.Cartography!=default))return false;
        if(!MemoryJournal.Valid(data.Memories)||(data.Schema<3&&data.Memories!=default))return false;
        if(!CommunityRequests.Valid(data.Requests,data.ElaraFriendship,data.GarrickFriendship)||(data.Schema<3&&data.Requests!=default))return false;
        if(data.Schema==Schema && (data.MinuteOfDay is not double minute || !FarmingModel.ValidMinute(minute)))return false;
        if(data.Schema>=2 && (!ProfileSession.ValidName(data.PlayerName) || !ProfileSession.ValidOutfit(data.Outfit) || !ProfileSession.ValidGender(data.Gender) || !data.Appearance.IsValid || !ProfileSession.ValidFlags(data.GuideCompleted)))return false;
        if(data.Plots.Any(p=>!CropCatalog.Valid(p) || (data.Schema<3 && p.Kind!=CropKind.Moonroot)) ||
            data.Runes.Any(r=>!Enum.IsDefined(r)) ||
            data.Collected.Any(id=>id is null || !_pickupIds.Contains(id)) ||
            data.Collected.Distinct(StringComparer.Ordinal).Count()!=data.Collected.Length)return false;
        bool restored=data.Quest is FirstFlowStage.FlowRestored or FirstFlowStage.RewardClaimed;
        if(data.Awakening.MeadowRewardDay>data.Day||!AwakeningModel.Valid(data.Awakening,restored,data.FrostArchive.Delivered)||(data.Schema<3&&data.Awakening!=default)||(data.Tier==LandTier.Farmstead&&!restored)||((data.Awakening.GardenLayout!=0||data.Awakening.MeadowOwned)&&data.Tier!=LandTier.Farmstead)||(data.Region=="farmstead"&&data.Tier!=LandTier.Farmstead)||(data.Region=="sunscar"&&!data.Awakening.SunscarOpen)||(data.Region=="lostcity"&&!data.Awakening.CityOpen)||(data.Region=="aethervault"&&!data.Awakening.VaultOpen)||(data.Region=="skylands"&&!data.Awakening.SkyOpen))return false;
        if(!LanternFairModel.Valid(data.LanternFair,data.Day,restored)||!FrostArchiveModel.Valid(data.FrostArchive,data.Mistwood.Delivered)||(data.Region=="frostlands"&&!data.FrostArchive.Opened)||(data.Schema<3&&(data.LanternFair!=default||data.FrostArchive!=default||data.Region=="frostlands")))return false;
        if(!MistwoodModel.Valid(data.Mistwood,data.Day,restored,data.Cartography.Charted)||!HomeModel.Valid(data.Home,data.Mistwood.Delivered)||
            (data.Region=="mistwood"&&!data.Mistwood.Opened)||(data.Schema<3&&(data.Home!=default||data.Mistwood!=default||data.Region=="cottage"||data.Region=="mistwood")))return false;
        if(restored ? data.RestoredDay<1 || data.RestoredDay>data.Day ||
            !data.Runes.SequenceEqual(new[]{Rune.Leaf,Rune.Water,Rune.Moon}) : data.RestoredDay!=0)return false;
        if(data.Quest is FirstFlowStage.NotStarted or FirstFlowStage.InvestigateGreenwood &&
            !data.Runes.SequenceEqual(new[]{Rune.Water,Rune.Moon,Rune.Leaf}))return false;
        if(!TryResolveSlots(data.Bag,_inventory.Bag.Capacity,out bag)||!TryResolveSlots(data.Chest,_inventory.Chest.Capacity,out chest))return false;
        int cores=data.Bag.Concat(data.Chest).Where(s=>s?.Id=="ancient_core").Sum(s=>s.Quantity);
        return cores==(data.Construct.Claimed?1:0)&&data.Bag.Concat(data.Chest).Where(s=>s?.Id=="garden_charm").Sum(s=>s.Quantity)==(data.TeaGarden.CharmClaimed?1:0);
    }

    public bool TryRestore(SaveData data)
    {
        data?.MigrateV75();
        if(!Validate(data,out ItemStack?[] bag,out ItemStack?[] chest))return false;
        _inventory.Management.Restore(data.FavoriteItems,data.VisitedRegions,data.Region);
        _inventory.RestoreCollected(data.Collected);
        _inventory.Gathering.Restore(data.Gathered);
        _inventory.Bag.RestoreSlots(bag);
        _inventory.Chest.RestoreSlots(chest);
        _farming.RestoreStarterSupplies(data.StarterSuppliesClaimed);
        _farming.Farm.Restore(data.Day,data.Plots,data.Schema>=3?data.MinuteOfDay.Value:FarmingModel.MorningMinute,data.Tier,data.IrrigationBuilt,data.IslandUnlocked,data.IslandPlots,data.GreenhouseBuilt,data.GreenhousePlots,data.LighthouseSurveyed,data.LighthouseRestored,data.GreenhouseIrrigation,data.TideShrineRestored);
        _orders.Restore(data.IslandOrders);_fishing.Restore(data.Fishing);_livestock.Restore(data.Livestock);_orchard.Restore(data.Orchard);_expeditions.Restore(data.Expeditions);_helper.Restore(data.FarmHelper);_teaGarden.Restore(data.TeaGarden);_sanctuary.Restore(data.Sanctuary);_construct.Restore(data.Construct);_memory.Restore(data.Memories);_cartography.Restore(data.Cartography);
        _requests.Restore(data.Requests);
        _friendship.Restore(data.ElaraFriendship,data.GarrickFriendship,data.LyraFriendship,data.AldenFriendship);GetNode<NpcSession>("/root/NpcSession").PersonalQuests.Restore(data.PersonalQuestMask);
        _npc.RestoreLedger(data.RecordedIncome,data.RecordedExpenses);
        _npc.Restore(data.Coins,data.Quest,data.RestoredDay,data.Runes);
        _combat.Restore(data.Health,data.SlimeHealth);Mastery.Restore(data.Mastery);FieldGuide.Restore(data.FieldGuideClaims);_archive.Restore(data.FrostArchive);_awakening.Restore(data.Awakening);_fair.Restore(data.LanternFair);_mistwood.Restore(data.Mistwood);_home.Restore(data.Home);
        if(data.Schema==1)_profile.Restore(ProfileSession.DefaultName,ProfileSession.DefaultOutfit,GuideFlags.None,true);
        else _profile.Restore(data.PlayerName,data.Outfit,data.GuideCompleted,data.GuideHidden,data.Gender,data.Appearance);
        return true;
    }

    public void NewGame()
    {
        TryRestore(new SaveData { Schema=Schema, Region="greenhaven", Day=1, MinuteOfDay=FarmingModel.MorningMinute, Plots=new FarmPlotState[FarmingModel.PlotCount],
            Bag=new SaveSlot[_inventory.Bag.Capacity], Chest=new SaveSlot[_inventory.Chest.Capacity], Collected=Array.Empty<string>(),
            StarterSuppliesClaimed=false, Coins=NpcModel.StarterCoins, Quest=FirstFlowStage.NotStarted, RestoredDay=0,
            Runes=new[]{Rune.Water,Rune.Moon,Rune.Leaf}, Health=CombatModel.MaxHealth, SlimeHealth=CombatModel.SlimeMaxHealth });
    }

    public bool TrySave(string region,out string message,string path=null)
    {
        path ??= ActivePath;
        SaveData data=Capture(region);
        if(!Validate(data,out _,out _)){message=LocaleText.T("Cannot save this state.");return false;}
        string file=ProjectSettings.GlobalizePath(path), temp=file+".tmp", backupTemp=file+".bak.tmp";
        try
        {
            // Protect both durable checkpoints from downgrade writes, even when primary is corrupt.
            foreach(string checkpoint in new[]{file,file+".bak"})
            {
                if(!File.Exists(checkpoint))continue;
                using var existing=new FileStream(checkpoint,FileMode.Open,System.IO.FileAccess.Read,FileShare.Read);
                if(existing.Length>MaxBytes){message=LocaleText.T("Save file is too large.");return false;}
                try
                {
                    using var header=JsonDocument.Parse(existing);
                    if(header.RootElement.ValueKind==JsonValueKind.Object &&
                       header.RootElement.TryGetProperty("Schema",out var schema) &&
                       schema.ValueKind==JsonValueKind.Number && schema.TryGetInt32(out int version) && version>Schema)
                    {message=LocaleText.T("Save invalid or incompatible.");return false;}
                }
                catch(JsonException) { /* Existing corruption: preserve the last valid backup. */ }
            }
            string json=JsonSerializer.Serialize(data,JsonOptions);
            byte[] bytes=System.Text.Encoding.UTF8.GetBytes(json);
            // Never commit a checkpoint larger than the reader accepts.
            if(bytes.Length>MaxBytes){message=LocaleText.T("Save file is too large.");return false;}
            using(var stream=new FileStream(temp,FileMode.Create,System.IO.FileAccess.Write,FileShare.None))
            {
                stream.Write(bytes);stream.Flush(true);
            }
            // Rotate only a validated primary. An unreadable primary cannot replace the last good backup.
            if(TryRead(out _,out _,path))
            {
                using(var input=new FileStream(file,FileMode.Open,System.IO.FileAccess.Read,FileShare.Read))
                using(var backup=new FileStream(backupTemp,FileMode.Create,System.IO.FileAccess.Write,FileShare.None))
                { input.CopyTo(backup);backup.Flush(true); }
                if(!TryRead(out _,out _,path+".bak.tmp"))throw new IOException("Backup validation failed.");
                File.Move(backupTemp,file+".bak",true);
            }
            File.Move(temp,file,true);
            message=LocaleText.T("Progress saved.");return true;
        }
        catch(Exception ex) when(ex is IOException or UnauthorizedAccessException or ArgumentException)
        {
            message=LocaleText.T("Save failed. Previous save unchanged.");return false;
        }
        finally
        {
            // A failed write never replaces the previous checkpoint.
            try { if(File.Exists(temp)) File.Delete(temp); if(File.Exists(backupTemp))File.Delete(backupTemp); }
            catch(IOException) { }
            catch(UnauthorizedAccessException) { }
        }
    }

    public bool TrySaveRecovery(string region,out string message)=>TrySave(region,out message,ActivePath+".auto");
    public bool TryReadRecovery(out SaveData data,out string message)=>TryRead(out data,out message,ActivePath+".auto");
    public bool TryReadBackup(out SaveData data,out string message,string path=null) => TryRead(out data,out message,(path ?? ActivePath)+".bak");

    public bool TryRead(out SaveData data,out string message,string path=null)
    {
        path ??= ActivePath;
        data=null;
        try
        {
            string file=ProjectSettings.GlobalizePath(path);
            if(!File.Exists(file)){message=LocaleText.T("No saved adventure yet.");return false;}
            using var stream=new FileStream(file,FileMode.Open,System.IO.FileAccess.Read,FileShare.Read);
            if(stream.Length>MaxBytes){message=LocaleText.T("Save file is too large.");return false;}
            SaveData candidate=JsonSerializer.Deserialize<SaveData>(stream,JsonOptions);
            candidate?.MigrateV75();
            if(!Validate(candidate,out _,out _)){message=LocaleText.T("Save invalid or incompatible.");return false;}
            data=candidate;message=LocaleText.F("Day {0} / {1}",data.Day,LocaleText.T(RegionName(data.Region)));return true;
        }
        catch(Exception ex) when(ex is IOException or UnauthorizedAccessException or JsonException or ArgumentException)
        {message=LocaleText.T("Save unreadable. Your file was kept.");return false;}
    }
}
