using System;

namespace PixelFantasy.Systems;

public enum CropKind { Moonroot, Sunberry, Frostbloom, Goldenwheat, Jadeleaf, Starleaf, Dunemint }

public readonly record struct CropSpec(CropKind Kind, string Id, string Name, int Days, int SeedPrice, int SellPrice)
{
    public string SeedId => Id + "_seed";
    public bool Suitable(int season) => Kind switch
    {
        CropKind.Moonroot => season is >= 0 and <= 3,
        CropKind.Sunberry => season is 0 or 1,
        CropKind.Frostbloom => season is 2 or 3,
        CropKind.Goldenwheat => season is 0 or 1 or 2,
        CropKind.Jadeleaf => season is 0 or 2,
        CropKind.Starleaf => season is 0 or 3,
        CropKind.Dunemint=>season is 1 or 2,
        _ => false
    };
}

public static class CropCatalog
{
    private static readonly CropSpec[] Specs = GameplayData.Read<CropSpec[]>("crops.json");
    public static CropSpec Get(CropKind kind) => (int)kind>=0 && (int)kind<Specs.Length ? Specs[(int)kind] : Specs[0];
    public static CropSpec? ById(string id)
    {
        foreach(var spec in Specs)if(spec.Id==id)return spec;
        return null;
    }
    public static CropSpec? BySeed(string id)
    {
        foreach(var spec in Specs)if(spec.SeedId==id)return spec;
        return null;
    }

    public static bool Valid(FarmPlotState plot)
    {
        if (!Enum.IsDefined(plot.Kind) || !Enum.IsDefined(plot.Stage)) return false;
        if (plot.Stage == CropStage.Empty) return plot == default;
        if (plot.Stage == CropStage.Mature && plot.Watered) return false;
        if (plot.Kind == CropKind.Moonroot) return plot.Growth == 0;
        int days = Get(plot.Kind).Days;
        return plot.Stage switch
        {
            CropStage.Sprout => plot.Growth == 0,
            CropStage.Young => plot.Growth >= 1 && plot.Growth < days,
            CropStage.Mature => plot.Growth == days,
            _ => false
        };
    }
}
