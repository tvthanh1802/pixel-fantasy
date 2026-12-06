using System;

namespace PixelFantasy.Systems;

public enum Daypart { Morning, Afternoon, Evening, Night }

public enum LandTier { Homestead = 1, Cottage = 2, Farmstead = 3 }

public enum CropStage { Empty, Sprout, Young, Mature }

public readonly record struct FarmPlotState(CropStage Stage, bool Watered, CropKind Kind = CropKind.Moonroot, int Growth = 0);

public sealed class FarmingModel
{
    public const int PlotCount = 6; // Starter count, stable for old saves and supplies.
    public const int MaxPlotCount = 12;
    public const int IslandPlotCount = 6;
    public const int GreenhouseStart=MaxPlotCount+IslandPlotCount;
    public const int GreenhousePlotCount=3;
    public const int FarmsteadStart=GreenhouseStart+GreenhousePlotCount,FarmsteadExtra=12;
    public bool FarmsteadUnlocked=>Tier==LandTier.Farmstead;
    public bool GreenhouseBuilt {get;private set;}
    public bool TideShrineRestored {get;private set;}
    public CareResult RestoreTideShrine(InventoryModel bag)
    {
        if(!IslandUnlocked||!LighthouseRestored||TideShrineRestored||bag==null)return CareResult.Unavailable;
        if(!bag.TryConsumePair("aether_crystal",2,"sunhoney",2))return CareResult.MissingMaterials;
        TideShrineRestored=true;bag.PublishChanged();Changed?.Invoke();return CareResult.Success;
    }
    public bool LighthouseSurveyed {get;private set;}
    public bool LighthouseRestored {get;private set;}
    public bool GreenhouseIrrigation {get;private set;}
    public CareResult SurveyLighthouse()
    {
        if(!IslandUnlocked||LighthouseSurveyed)return CareResult.Unavailable;
        LighthouseSurveyed=true;Changed?.Invoke();return CareResult.Success;
    }
    public CareResult RestoreLighthouse(InventoryModel bag)
    {
        if(!IslandUnlocked||!LighthouseSurveyed||LighthouseRestored||bag==null)return CareResult.Unavailable;
        if(!bag.TryConsumePair("stone_fitting",4,"aether_crystal",3))return CareResult.MissingMaterials;
        LighthouseRestored=true;bag.PublishChanged();Changed?.Invoke();return CareResult.Success;
    }
    public CareResult BuildGreenhouseIrrigation(InventoryModel bag)
    {
        if(!GreenhouseBuilt||!LighthouseRestored||GreenhouseIrrigation||bag==null)return CareResult.Unavailable;
        if(!bag.TryConsumePair("copper_ingot",2,"aether_crystal",2))return CareResult.MissingMaterials;
        GreenhouseIrrigation=true;WaterDryPlots(GreenhousePlotCount,GreenhouseStart,GreenhouseStart+GreenhousePlotCount);bag.PublishChanged();Changed?.Invoke();return CareResult.Success;
    }
    public bool IsGreenhouse(int index)=>GreenhouseBuilt&&index>=GreenhouseStart&&index<GreenhouseStart+GreenhousePlotCount;
    public CareResult BuildGreenhouse(InventoryModel bag)
    {
        if(!IslandUnlocked||GreenhouseBuilt||bag==null)return CareResult.Unavailable;
        if(!bag.TryConsumePair("wooden_plank",6,"copper_ingot",3))return CareResult.MissingMaterials;
        GreenhouseBuilt=true;bag.PublishChanged();Changed?.Invoke();return CareResult.Success;
    }
    public bool IrrigationBuilt {get;private set;}
    public bool IslandUnlocked {get;private set;}
    public int TotalPlotCount => FarmsteadUnlocked?FarmsteadStart+FarmsteadExtra:IslandUnlocked?GreenhouseStart+(GreenhouseBuilt?GreenhousePlotCount:0):ActivePlotCount;
    public CareResult BuildIrrigation(InventoryModel bag)
    {
        if(IrrigationBuilt||Tier==LandTier.Homestead||bag==null)return CareResult.Unavailable;
        if(!bag.TryConsumePair("copper_ingot",2,"stone_fitting",2))return CareResult.MissingMaterials;
        IrrigationBuilt=true;bag.PublishChanged();Changed?.Invoke();return CareResult.Success;
    }
    public CareResult UnlockIsland(InventoryModel bag,FarmHelperModel helper)
    {
        if(IslandUnlocked||!IrrigationBuilt||helper?.Built!=true||bag==null)return CareResult.Unavailable;
        if(!bag.TryConsumePair("wooden_plank",3,"waystone_shard",1))return CareResult.MissingMaterials;
        IslandUnlocked=true;bag.PublishChanged();Changed?.Invoke();return CareResult.Success;
    }
    internal FarmPlotState[] CaptureIslandPlots()=>IslandUnlocked?_plots[MaxPlotCount..GreenhouseStart]:Array.Empty<FarmPlotState>();
    internal FarmPlotState[] CaptureGreenhousePlots()=>GreenhouseBuilt?_plots[GreenhouseStart..FarmsteadStart]:Array.Empty<FarmPlotState>();
    public LandTier Tier { get; private set; } = LandTier.Homestead;
    public int ActivePlotCount => CapacityFor(Tier);
    public static int CapacityFor(LandTier tier) => tier switch { LandTier.Homestead=>PlotCount, LandTier.Cottage=>MaxPlotCount,LandTier.Farmstead=>MaxPlotCount+FarmsteadExtra, _=>0 };
    internal void UpgradeLand()
    {
        if(Tier!=LandTier.Homestead)return;
        Tier=LandTier.Cottage;
        Changed?.Invoke();
    }
    internal void UpgradeFarmstead(){if(Tier==LandTier.Cottage){Tier=LandTier.Farmstead;Changed?.Invoke();}}
    public const int DaysPerSeason = 14;
    public const int SeasonsPerYear = 4;
    public const int MorningMinute = 360;
    public const int MidnightMinute = 1440;
    public const double ActiveSecondsPerDay = 960;
    private double _minute = MorningMinute;
    public double MinuteOfDay => _minute;
    public string ClockText => FormatTime(_minute);
    public Daypart Part => PartAt(_minute);
    public WeatherKind Weather => WeatherCalendar.ForDay(Day);
    public WeatherKind? TomorrowWeather => WeatherCalendar.Tomorrow(Day);
    public event Action ClockChanged;
    public event Action DayAdvanced;

    public static string FormatTime(double minute) => $"{(int)minute / 60:00}:{(int)minute % 60:00}";
    public static bool ValidMinute(double minute) => double.IsFinite(minute) && minute >= MorningMinute && minute < MidnightMinute;
    public static Daypart PartAt(double minute) => minute < 720 ? Daypart.Morning : minute < 1020 ? Daypart.Afternoon : minute < 1140 ? Daypart.Evening : Daypart.Night;
    public static string PartName(Daypart part) => part switch { Daypart.Morning => "Morning", Daypart.Afternoon => "Afternoon", Daypart.Evening => "Evening", _ => "Night" };

    public void AdvanceTime(double realSeconds)
    {
        if (!double.IsFinite(realSeconds) || realSeconds <= 0 || Day == int.MaxValue) return;
        // Bound a single stalled frame to a full day; normal frame deltas are much smaller.
        double next = _minute + Math.Min(realSeconds, ActiveSecondsPerDay) * (MidnightMinute-MorningMinute) / ActiveSecondsPerDay;
        if (next >= MidnightMinute)
        {
            AdvanceDayCore(MorningMinute + next - MidnightMinute);
            return;
        }
        int previous = (int)_minute;
        _minute = next;
        if ((int)_minute != previous) ClockChanged?.Invoke();
    }
    private readonly FarmPlotState[] _plots = new FarmPlotState[FarmsteadStart+FarmsteadExtra];

    public event Action Changed;
    public event Action HarvestSucceeded;
    internal Func<int> SeedBonus {get;set;}
    public int HarvestSeedCount=>1+Math.Clamp(SeedBonus?.Invoke()??0,0,2);
    public int Day { get; private set; } = 1;
    public int Year => (Day - 1) / (DaysPerSeason * SeasonsPerYear) + 1;
    public int SeasonIndex => (Day - 1) / DaysPerSeason % SeasonsPerYear;
    public int DayOfSeason => (Day - 1) % DaysPerSeason + 1;
    public string SeasonName => SeasonIndex switch { 0 => "Spring", 1 => "Summer", 2 => "Autumn", _ => "Winter" };

    internal FarmPlotState[] CapturePlots() => FarmsteadUnlocked?System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Concat(_plots[..MaxPlotCount],_plots[FarmsteadStart..])):_plots[..ActivePlotCount];

    internal void Restore(int day, FarmPlotState[] plots, double minute = MorningMinute, LandTier tier = LandTier.Homestead, bool irrigation=false, bool island=false, FarmPlotState[] islandPlots=null,bool greenhouse=false,FarmPlotState[] greenhousePlots=null,bool lighthouseSurveyed=false,bool lighthouseRestored=false,bool greenhouseIrrigation=false,bool tideShrineRestored=false)
    {
        Day = day;
        _minute = minute;
        Tier=tier;IrrigationBuilt=irrigation;IslandUnlocked=island;GreenhouseBuilt=greenhouse&&island;LighthouseSurveyed=lighthouseSurveyed&&island;LighthouseRestored=lighthouseRestored&&LighthouseSurveyed;GreenhouseIrrigation=greenhouseIrrigation&&GreenhouseBuilt&&LighthouseRestored;TideShrineRestored=tideShrineRestored&&LighthouseRestored;
        Array.Clear(_plots);
        Array.Copy(plots, _plots, Math.Min(ActivePlotCount,MaxPlotCount));
        if(FarmsteadUnlocked)Array.Copy(plots,MaxPlotCount,_plots,FarmsteadStart,FarmsteadExtra);
        if(IslandUnlocked&&islandPlots!=null)Array.Copy(islandPlots,0,_plots,MaxPlotCount,IslandPlotCount);
        if(GreenhouseBuilt&&greenhousePlots!=null)Array.Copy(greenhousePlots,0,_plots,GreenhouseStart,GreenhousePlotCount);
        HydrateRain();
        Changed?.Invoke();
        ClockChanged?.Invoke();
    }

    public FarmPlotState GetPlot(int index) => IsValid(index) ? _plots[index] : default;
    public bool IsValid(int index) => index>=0&&(index<Math.Min(ActivePlotCount,MaxPlotCount)||IslandUnlocked&&index>=MaxPlotCount&&index<GreenhouseStart||IsGreenhouse(index)||FarmsteadUnlocked&&index>=FarmsteadStart&&index<FarmsteadStart+FarmsteadExtra);

    public bool TryPlant(int index, InventoryModel bag, ItemDefinition seed)
    {
        if (!IsValid(index) || seed is null || bag is null || _plots[index].Stage != CropStage.Empty ||
            CropCatalog.BySeed(seed.Id) is not CropSpec spec || !IsGreenhouse(index)&&!spec.Suitable(SeasonIndex) ||
            bag.Count(seed.Id) == 0) return false;
        _plots[index] = new FarmPlotState(CropStage.Sprout, IsGreenhouse(index)?GreenhouseIrrigation:Weather == WeatherKind.Rainy, spec.Kind);
        if (!bag.TryRemove(seed.Id, 1)) { _plots[index] = default; return false; }
        Changed?.Invoke();
        return true;
    }

    public bool TryWater(int index)
    {
        if (!IsValid(index)) return false;
        FarmPlotState plot = _plots[index];
        if (plot.Stage is CropStage.Empty or CropStage.Mature || plot.Watered) return false;
        _plots[index] = plot with { Watered = true };
        Changed?.Invoke();
        return true;
    }

    // The wand waters the selected plot and its immediate orthogonal neighbours.
    // No extra growth, no watering empty/mature plots, and no diagonal reach.
    public int TryWaterWithWand(int index, InventoryModel bag)
    {
        if (!IsValid(index) || bag is null || bag.Count(CraftingModel.WandId) == 0 ||
            _plots[index].Stage is CropStage.Empty or CropStage.Mature) return 0;
        int count=0;
        int start=index>=FarmsteadStart?FarmsteadStart:IsGreenhouse(index)?GreenhouseStart:index>=MaxPlotCount?MaxPlotCount:0;
        int end=index>=FarmsteadStart?FarmsteadStart+FarmsteadExtra:IsGreenhouse(index)?FarmsteadStart:index>=MaxPlotCount?GreenhouseStart:Math.Min(ActivePlotCount,MaxPlotCount);
        for(int i=start;i<end;i++)
        {
            if(Math.Abs(i%3-index%3)+Math.Abs(i/3-index/3)>1 ||
                _plots[i].Stage is CropStage.Empty or CropStage.Mature || _plots[i].Watered)continue;
            _plots[i]=_plots[i] with {Watered=true};count++;
        }
        if(count>0)Changed?.Invoke();
        return count;
    }

    public bool TryHarvest(int index, InventoryModel bag, ItemDefinition crop, ItemDefinition seed)
    {
        if (!IsValid(index) || bag is null || _plots[index].Stage != CropStage.Mature) return false;
        CropSpec spec = CropCatalog.Get(_plots[index].Kind);
        if (crop?.Id != spec.Id || seed?.Id != spec.SeedId) return false;
        FarmPlotState previous = _plots[index];
        _plots[index] = default;
        if (!bag.TryAddBatch(new ItemStack(crop, 1), new ItemStack(seed, HarvestSeedCount)))
        {
            _plots[index] = previous;
            return false;
        }
        HarvestSucceeded?.Invoke();
        Changed?.Invoke();
        return true;
    }

    internal int WaterDryPlots(int max,int start=0,int end=MaxPlotCount)
    {
        int count=0;
        for(int i=start;i<Math.Min(end,TotalPlotCount)&&count<max;i++)
        {
            if(!IsValid(i)||_plots[i].Stage is not (CropStage.Sprout or CropStage.Young)||_plots[i].Watered)continue;
            _plots[i]=_plots[i] with{Watered=true};count++;
        }
        return count;
    }
    // Rotating source gate: distribute finite dawn flow without extra growth.
    internal int RouteChannelWater(int capacity,int start)
    {
        int count=0;
        for(int offset=0;offset<PlotCount&&count<capacity;offset++)
        {
            int plot=(start+offset)%PlotCount;
            count+=WaterDryPlots(1,plot,plot+1);
        }
        return count;
    }
    private void HydrateRain()
    {
        if (Weather != WeatherKind.Rainy) return;
        for (int i = 0; i < TotalPlotCount; i++)
            if (IsValid(i)&&!IsGreenhouse(i)&&_plots[i].Stage is CropStage.Sprout or CropStage.Young)
                _plots[i] = _plots[i] with { Watered = true };
    }

    public void AdvanceDay() => AdvanceDayCore(MorningMinute);

    private void AdvanceDayCore(double minute)
    {
        if (Day == int.MaxValue) return;
        int growthSeason = SeasonIndex;
        Day++;
        _minute = minute;
        for (int i = 0; i < TotalPlotCount; i++)
        {
            if(!IsValid(i))continue;
            FarmPlotState plot = _plots[i];
            if (plot.Watered && plot.Stage is CropStage.Sprout or CropStage.Young &&
                (IsGreenhouse(i)||CropCatalog.Get(plot.Kind).Suitable(growthSeason)))
            {
                if (plot.Kind == CropKind.Moonroot)
                    plot = plot with { Stage = (CropStage)((int)plot.Stage + 1) };
                else
                {
                    int growth = plot.Growth + 1;
                    plot = plot with { Growth = growth,
                        Stage = growth >= CropCatalog.Get(plot.Kind).Days ? CropStage.Mature : CropStage.Young };
                }
            }
            _plots[i] = plot with { Watered = false };
        }
        HydrateRain();
        if(IrrigationBuilt)WaterDryPlots(3,0,3);
        if(GreenhouseIrrigation)WaterDryPlots(GreenhousePlotCount,GreenhouseStart,GreenhouseStart+GreenhousePlotCount);
        DayAdvanced?.Invoke();
        Changed?.Invoke();
        ClockChanged?.Invoke();
    }
}
