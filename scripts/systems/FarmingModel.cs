using System;

namespace PixelFantasy.Systems;

public enum CropStage { Empty, Sprout, Young, Mature }

public readonly record struct FarmPlotState(CropStage Stage, bool Watered);

public sealed class FarmingModel
{
    public const int PlotCount = 6;
    public const int DaysPerSeason = 14;
    public const int SeasonsPerYear = 4;
    private readonly FarmPlotState[] _plots = new FarmPlotState[PlotCount];

    public event Action Changed;
    public int Day { get; private set; } = 1;
    public int Year => (Day - 1) / (DaysPerSeason * SeasonsPerYear) + 1;
    public int SeasonIndex => (Day - 1) / DaysPerSeason % SeasonsPerYear;
    public int DayOfSeason => (Day - 1) % DaysPerSeason + 1;
    public string SeasonName => SeasonIndex switch { 0 => "Spring", 1 => "Summer", 2 => "Autumn", _ => "Winter" };

    internal FarmPlotState[] CapturePlots() => (FarmPlotState[])_plots.Clone();

    internal void Restore(int day, FarmPlotState[] plots)
    {
        Day = day;
        Array.Copy(plots, _plots, PlotCount);
        Changed?.Invoke();
    }

    public FarmPlotState GetPlot(int index) => IsValid(index) ? _plots[index] : default;
    public bool IsValid(int index) => index >= 0 && index < PlotCount;

    public bool TryPlant(int index, InventoryModel bag, ItemDefinition seed)
    {
        if (!IsValid(index) || seed is null || bag is null || _plots[index].Stage != CropStage.Empty ||
            !bag.TryRemove(seed.Id, 1)) return false;
        _plots[index] = new FarmPlotState(CropStage.Sprout, false);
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

    public bool TryHarvest(int index, InventoryModel bag, ItemDefinition crop, ItemDefinition seed)
    {
        if (!IsValid(index) || bag is null || _plots[index].Stage != CropStage.Mature ||
            !bag.TryAddBatch(new ItemStack(crop, 1), new ItemStack(seed, 1))) return false;
        _plots[index] = default;
        Changed?.Invoke();
        return true;
    }

    public void AdvanceDay()
    {
        if (Day == int.MaxValue) return;
        Day++;
        for (int i = 0; i < PlotCount; i++)
        {
            FarmPlotState plot = _plots[i];
            CropStage next = plot.Watered && plot.Stage is CropStage.Sprout or CropStage.Young
                ? (CropStage)((int)plot.Stage + 1) : plot.Stage;
            _plots[i] = new FarmPlotState(next, false);
        }
        Changed?.Invoke();
    }
}
