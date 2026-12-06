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
    public static CropSpec Get(CropKind kind) => kind switch
    {
        CropKind.Sunberry => new(kind, "sunberry", "Sunberry", 3, 4, 10),
        CropKind.Frostbloom => new(kind, "frostbloom", "Frostbloom", 4, 5, 14),
        CropKind.Goldenwheat => new(kind,"goldenwheat","Goldenwheat",3,4,9),
        CropKind.Jadeleaf => new(kind,"jadeleaf","Jadeleaf",3,5,12),
        CropKind.Starleaf => new(kind,"starleaf","Starleaf",4,6,16),
        CropKind.Dunemint=>new(kind,"dunemint","Dunemint",3,7,19),
        _ => new(CropKind.Moonroot, "moonroot", "Moonroot", 2, 3, 6)
    };

    public static CropSpec? BySeed(string id) => id switch
    {
        "moonroot_seed" => Get(CropKind.Moonroot),
        "sunberry_seed" => Get(CropKind.Sunberry),
        "frostbloom_seed" => Get(CropKind.Frostbloom),
        "goldenwheat_seed" => Get(CropKind.Goldenwheat),
        "jadeleaf_seed" => Get(CropKind.Jadeleaf),
        "starleaf_seed" => Get(CropKind.Starleaf),
        "dunemint_seed"=>Get(CropKind.Dunemint),
        _ => null
    };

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
