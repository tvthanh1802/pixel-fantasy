using System;

namespace PixelFantasy.Systems;

public enum Daypart { Morning, Afternoon, Evening, Night }

public enum LandTier { Homestead = 1, Cottage = 2 }

public enum CropStage { Empty, Sprout, Young, Mature }

public readonly record struct FarmPlotState(CropStage Stage, bool Watered, CropKind Kind = CropKind.Moonroot, int Growth = 0);

public sealed class FarmingModel
{
    public const int PlotCount = 6; // Starter count, stable for old saves and supplies.
    public const int MaxPlotCount = 12;
    public LandTier Tier { get; private set; } = LandTier.Homestead;
    public int ActivePlotCount => CapacityFor(Tier);
    public static int CapacityFor(LandTier tier) => tier switch { LandTier.Homestead=>PlotCount, LandTier.Cottage=>MaxPlotCount, _=>0 };
    internal void UpgradeLand()
    {
        if(Tier!=LandTier.Homestead)return;
        Tier=LandTier.Cottage;
        Changed?.Invoke();
    }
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
    private readonly FarmPlotState[] _plots = new FarmPlotState[MaxPlotCount];

    public event Action Changed;
    public int Day { get; private set; } = 1;
    public int Year => (Day - 1) / (DaysPerSeason * SeasonsPerYear) + 1;
    public int SeasonIndex => (Day - 1) / DaysPerSeason % SeasonsPerYear;
    public int DayOfSeason => (Day - 1) % DaysPerSeason + 1;
    public string SeasonName => SeasonIndex switch { 0 => "Spring", 1 => "Summer", 2 => "Autumn", _ => "Winter" };

    internal FarmPlotState[] CapturePlots() => _plots[..ActivePlotCount];

    internal void Restore(int day, FarmPlotState[] plots, double minute = MorningMinute, LandTier tier = LandTier.Homestead)
    {
        Day = day;
        _minute = minute;
        Tier=tier;
        Array.Clear(_plots);
        Array.Copy(plots, _plots, ActivePlotCount);
        HydrateRain();
        Changed?.Invoke();
        ClockChanged?.Invoke();
    }

    public FarmPlotState GetPlot(int index) => IsValid(index) ? _plots[index] : default;
    public bool IsValid(int index) => index >= 0 && index < ActivePlotCount;

    public bool TryPlant(int index, InventoryModel bag, ItemDefinition seed)
    {
        if (!IsValid(index) || seed is null || bag is null || _plots[index].Stage != CropStage.Empty ||
            CropCatalog.BySeed(seed.Id) is not CropSpec spec || !spec.Suitable(SeasonIndex) ||
            bag.Count(seed.Id) == 0) return false;
        _plots[index] = new FarmPlotState(CropStage.Sprout, Weather == WeatherKind.Rainy, spec.Kind);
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
        for(int i=0;i<ActivePlotCount;i++)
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
        if (!bag.TryAddBatch(new ItemStack(crop, 1), new ItemStack(seed, 1)))
        {
            _plots[index] = previous;
            return false;
        }
        Changed?.Invoke();
        return true;
    }

    internal int WaterDryPlots(int max)
    {
        int count=0;
        for(int i=0;i<ActivePlotCount&&count<max;i++)
        {
            if(_plots[i].Stage is not (CropStage.Sprout or CropStage.Young)||_plots[i].Watered)continue;
            _plots[i]=_plots[i] with{Watered=true};count++;
        }
        return count;
    }
    private void HydrateRain()
    {
        if (Weather != WeatherKind.Rainy) return;
        for (int i = 0; i < ActivePlotCount; i++)
            if (_plots[i].Stage is CropStage.Sprout or CropStage.Young)
                _plots[i] = _plots[i] with { Watered = true };
    }

    public void AdvanceDay() => AdvanceDayCore(MorningMinute);

    private void AdvanceDayCore(double minute)
    {
        if (Day == int.MaxValue) return;
        int growthSeason = SeasonIndex;
        Day++;
        _minute = minute;
        for (int i = 0; i < ActivePlotCount; i++)
        {
            FarmPlotState plot = _plots[i];
            if (plot.Watered && plot.Stage is CropStage.Sprout or CropStage.Young &&
                CropCatalog.Get(plot.Kind).Suitable(growthSeason))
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
        DayAdvanced?.Invoke();
        Changed?.Invoke();
        ClockChanged?.Invoke();
    }
}
