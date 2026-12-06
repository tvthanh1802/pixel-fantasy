using System;

namespace PixelFantasy.Systems;

public enum FirstFlowStage { NotStarted, InvestigateGreenwood, ChannelDiscovered, FlowRestored, RewardClaimed }

public enum LandUpgradeResult { Success, AlreadyUpgraded, InsufficientCoins, MissingMaterials, Unavailable }

public enum TradeResult { Success, InsufficientCoins, BackpackFull, MissingItem, Unavailable }

// Session-only quest and small fixed-price shop; no disk or currency simulation yet.
public sealed class NpcModel
{
    public const int StarterCoins = 12;
    public const int SeedPrice = 3;
    public const int CropPrice = 6;
    public const int WoodPrice = 2;
    public const int StonePrice = 2;
    public const int ProcessedPrice = 5;
    public const int UpgradeCoins = 30;
    public const int UpgradeWood = 12;
    public const int UpgradeStone = 8;
    public LandUpgradeResult PreviewLandUpgrade(FarmingModel farm,InventoryModel bag)
    {
        if(farm is null||bag is null)return LandUpgradeResult.Unavailable;
        if(farm.Tier!=LandTier.Homestead)return LandUpgradeResult.AlreadyUpgraded;
        if(Coins<UpgradeCoins)return LandUpgradeResult.InsufficientCoins;
        if(bag.Count("wood")<UpgradeWood||bag.Count("stone")<UpgradeStone)return LandUpgradeResult.MissingMaterials;
        return LandUpgradeResult.Success;
    }
    public LandUpgradeResult TryUpgradeLand(FarmingModel farm,InventoryModel bag)
    {
        var result=PreviewLandUpgrade(farm,bag);
        if(result!=LandUpgradeResult.Success)return result;
        if(!bag.TryConsumePair("wood",UpgradeWood,"stone",UpgradeStone))return LandUpgradeResult.MissingMaterials;
        Debit(UpgradeCoins);
        // All three authoritative states are committed before any event fires.
        farm.UpgradeLand();
        bag.PublishChanged();Changed?.Invoke();
        return LandUpgradeResult.Success;
    }

    public const int FarmsteadCoins=90,FarmsteadWood=8,FarmsteadStone=6;
    public LandUpgradeResult PreviewFarmstead(FarmingModel farm,InventoryModel bag)
    {
        if(farm==null||bag==null||!IsFlowRestored||farm.Tier==LandTier.Homestead)return LandUpgradeResult.Unavailable;
        if(farm.FarmsteadUnlocked)return LandUpgradeResult.AlreadyUpgraded;
        if(Coins<FarmsteadCoins)return LandUpgradeResult.InsufficientCoins;
        return bag.Count("wooden_plank")>=FarmsteadWood&&bag.Count("stone_fitting")>=FarmsteadStone?LandUpgradeResult.Success:LandUpgradeResult.MissingMaterials;
    }
    public LandUpgradeResult TryUpgradeFarmstead(FarmingModel farm,InventoryModel bag)
    {
        var result=PreviewFarmstead(farm,bag);if(result!=LandUpgradeResult.Success)return result;
        if(!bag.TryConsumePair("wooden_plank",FarmsteadWood,"stone_fitting",FarmsteadStone))return LandUpgradeResult.MissingMaterials;
        Debit(FarmsteadCoins);farm.UpgradeFarmstead();bag.PublishChanged();Changed?.Invoke();return LandUpgradeResult.Success;
    }

    public int Coins { get; private set; } = StarterCoins;
    internal bool CanCredit(int amount)=>amount>0&&Coins<=int.MaxValue-amount;
    public long Income {get;private set;}
    public long Expenses {get;private set;}
    internal void RestoreLedger(long income,long expenses){Income=System.Math.Max(0,income);Expenses=System.Math.Max(0,expenses);}
    internal void Credit(int amount){Coins+=amount;Income=System.Math.Min(long.MaxValue-amount,Income)+amount;}
    internal void Debit(int amount){Coins-=amount;Expenses=System.Math.Min(long.MaxValue-amount,Expenses)+amount;}
    internal void PublishChanged()=>Changed?.Invoke();
    public FirstFlowStage Quest { get; private set; }
    public event Action Changed;
    public event Action FlowRestored;
    public AetherPuzzle Puzzle { get; } = new();
    public int RestoredDay { get; private set; }
    public bool IsFlowRestored => Quest is FirstFlowStage.FlowRestored or FirstFlowStage.RewardClaimed;
    public const int RewardSeeds = 3;
    public bool HasNewGarden(int day) => IsFlowRestored && day > RestoredDay;
    // Local channel supplies one dry homestead plot each morning; no extra growth.
    public int ChannelCapacity(CommunityRequests requests) => requests?.Status(0)==RequestStatus.Completed ? 2 : 1;
    internal int WaterFromRestoredChannel(FarmingModel farm, CommunityRequests requests=null) =>
        farm != null && HasNewGarden(farm.Day) ? farm.WaterDryPlots(ChannelCapacity(requests),0,FarmingModel.PlotCount) : 0;

    public string GardenDialogue(FarmingModel farm) => Quest switch
    {
        FirstFlowStage.NotStarted => "Welcome, traveller! My research garden is drying out. The old channel runs from Greenwood. Could you find out why the water stopped?",
        FirstFlowStage.InvestigateGreenwood => "The source is in Greenwood. Look for the old water channel; the rare plants need its flow. Come back when you know more.",
        FirstFlowStage.ChannelDiscovered => "You found the old channel! Align the ancient runes to restore its Aether mechanism.",
        FirstFlowStage.FlowRestored => "Listen! Water is flowing again. Please take these three Moonroot seeds as thanks.",
        _ when !HasNewGarden(farm.Day) => "Thank you! Come back tomorrow to see what grows.",
        _ when farm.Weather == WeatherKind.Rainy => "The rain is tending your crops today. Take time to explore or trade.",
        _ when farm.Day == RestoredDay+1 => "Look at the new Moonroot seedlings! The channel waters one dry farm plot each morning.",
        _ when farm.Part == Daypart.Morning => "The channel helps your farm each morning. Keep the other seedlings watered.",
        _ when farm.Part == Daypart.Afternoon => "Harvest mature Moonroot and save the returned seeds for your next planting.",
        _ => "The garden is quiet tonight. Rest whenever you are ready."
    };

    internal void Restore(int coins, FirstFlowStage stage, int day, Rune[] runes)
    {
        Coins = coins;
        Quest = stage;
        RestoredDay = day;
        Puzzle.Restore(runes);
        Changed?.Invoke();
    }

    public bool RotateRune(int index)
    {
        if (Quest != FirstFlowStage.ChannelDiscovered || !Puzzle.Rotate(index)) return false;
        Changed?.Invoke();
        return true;
    }

    public bool RestoreFlow(int day)
    {
        if (Quest != FirstFlowStage.ChannelDiscovered || !Puzzle.IsAligned || day < 1) return false;
        RestoredDay = day;
        Quest = FirstFlowStage.FlowRestored;
        FlowRestored?.Invoke();
        Changed?.Invoke();
        return true;
    }

    public bool ClaimFlowReward(InventoryModel bag, ItemDefinition seed)
    {
        if (Quest != FirstFlowStage.FlowRestored || bag is null || seed?.Id != "moonroot_seed" ||
            !bag.CanAdd(seed, RewardSeeds)) return false;
        Quest = FirstFlowStage.RewardClaimed;
        if (!bag.TryAdd(seed, RewardSeeds))
        {
            Quest = FirstFlowStage.FlowRestored;
            return false;
        }
        Changed?.Invoke();
        return true;
    }

    public bool AcceptFirstFlow()
    {
        if (Quest != FirstFlowStage.NotStarted) return false;
        Quest = FirstFlowStage.InvestigateGreenwood;
        Changed?.Invoke();
        return true;
    }

    public bool DiscoverChannel()
    {
        if (Quest != FirstFlowStage.InvestigateGreenwood) return false;
        Quest = FirstFlowStage.ChannelDiscovered;
        Changed?.Invoke();
        return true;
    }

    public int MaximumBuy(InventoryModel bag,ItemDefinition item)
    {
        if(bag==null||CropCatalog.BySeed(item?.Id) is not CropSpec spec)return 0;
        for(int count=Math.Min(99,Coins/spec.SeedPrice);count>0;count--)
            if(bag.CanAdd(item,count))return count;
        return 0;
    }
    public int MaximumSell(InventoryModel bag,string id)
    {
        int price=SellPrice(id);
        return bag==null||price<=0?0:Math.Min(99,Math.Min(bag.Count(id),(int.MaxValue-Coins)/price));
    }
    public TradeResult BuySeed(InventoryModel bag, ItemDefinition item, int quantity = 1)
    {
        if (quantity is < 1 or > 99 || bag is null || CropCatalog.BySeed(item?.Id) is not CropSpec spec) return TradeResult.Unavailable;
        int total = spec.SeedPrice * quantity;
        if (Coins < total) return TradeResult.InsufficientCoins;
        if (!bag.CanAdd(item, quantity)) return TradeResult.BackpackFull;
        Coins -= total;
        if (!bag.TryAdd(item, quantity))
        {
            Coins += total;
            return TradeResult.BackpackFull;
        }
        Expenses=System.Math.Min(long.MaxValue-total,Expenses)+total;
        Changed?.Invoke();
        return TradeResult.Success;
    }

    public static int SellPrice(string id) => id switch { "moonroot" => CropPrice, "sunberry" => CropCatalog.Get(CropKind.Sunberry).SellPrice, "frostbloom" => CropCatalog.Get(CropKind.Frostbloom).SellPrice, "goldenwheat" => CropCatalog.Get(CropKind.Goldenwheat).SellPrice, "wheat_flour" => 22, "aether_thread" => 28, "starleaf"=>16,"dunemint"=>19,"mooncap"=>10,"tideflower"=>32,"starleaf_tonic"=>38,"sunpear_juice"=>30,"mooncap_soup"=>23,"jadeleaf" => 12, "jade_tea" => 16, "sunpear"=>12, "sunhoney"=>24, "farm_egg"=>12, "meadow_milk"=>16, "meadow_cheese"=>38, "silverfin"=>15,"amberfin"=>28,"herb_fish"=>32,"duck_egg"=>18,"duck_pastry"=>46,"golden_omelet"=>24, "wood" => WoodPrice, "stone" => StonePrice, "wooden_plank" or "stone_fitting" => ProcessedPrice, _ => 0 };

    public TradeResult Sell(InventoryModel bag, string id, int quantity = 1)
    {
        if (quantity is < 1 or > 99) return TradeResult.Unavailable;
        int price = SellPrice(id) * quantity;
        if (bag is null || price == 0 || Coins > int.MaxValue - price) return TradeResult.Unavailable;
        if (bag.Count(id) < quantity) return TradeResult.MissingItem;
        Coins += price;
        if (!bag.TryRemove(id, quantity))
        {
            Coins -= price;
            return TradeResult.MissingItem;
        }
        Income=System.Math.Min(long.MaxValue-price,Income)+price;
        Changed?.Invoke();
        return TradeResult.Success;
    }
}
