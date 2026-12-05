using System;

namespace PixelFantasy.Systems;

public enum WeatherKind { Sunny, Cloudy, Rainy }

// Pure calendar: no mutable RNG, no extra save field, no reroll on scene entry.
public static class WeatherCalendar
{
    // 14-day seasonal patterns (S: sunny, C: cloudy, R: rainy).
    private static readonly string[] Patterns =
    {
        "SSCSSRCRSRCRSC", // spring: 4 rain days
        "SSCRSSSCRSSSRC", // summer: 3
        "RCRSCRRCRSCRSC", // autumn: 6
        "CCSCCRSCCRSCSC"  // winter: 2
    };

    public static WeatherKind ForDay(int day)
    {
        if (day < 1) throw new ArgumentOutOfRangeException(nameof(day));
        int index = day - 1;
        int season = index / FarmingModel.DaysPerSeason % FarmingModel.SeasonsPerYear;
        int year = index / (FarmingModel.DaysPerSeason * FarmingModel.SeasonsPerYear);
        int offset = (index % FarmingModel.DaysPerSeason + year % FarmingModel.DaysPerSeason) % FarmingModel.DaysPerSeason;
        return Patterns[season][offset] switch
        {
            'R' => WeatherKind.Rainy,
            'C' => WeatherKind.Cloudy,
            _ => WeatherKind.Sunny
        };
    }

    public static WeatherKind? Tomorrow(int day) => day == int.MaxValue ? null : ForDay(day + 1);

    public static string Name(WeatherKind weather) => weather switch
    {
        WeatherKind.Rainy => "Rainy",
        WeatherKind.Cloudy => "Cloudy",
        _ => "Sunny"
    };
}
