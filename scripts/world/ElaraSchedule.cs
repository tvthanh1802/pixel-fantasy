using Godot;
using PixelFantasy.Systems;

namespace PixelFantasy.World;

// Nearby safe garden stations, not a full pathfinding/sleep simulation.
public static class ElaraSchedule
{
    public static Vector2 Anchor(Daypart part) => part switch
    {
        Daypart.Morning => new Vector2(408,112),
        Daypart.Afternoon => new Vector2(448,108),
        _ => new Vector2(448,144)
    };

    // Rain moves the afternoon seed-sorting shift to the sheltered lantern station.
    public static Vector2 Anchor(Daypart part, WeatherKind weather) =>
        weather == WeatherKind.Rainy && part == Daypart.Afternoon ? Anchor(Daypart.Evening) : Anchor(part);

    public static Daypart PartAtAnchor(Vector2 position) => position.IsEqualApprox(Anchor(Daypart.Morning))?Daypart.Morning
        : position.IsEqualApprox(Anchor(Daypart.Afternoon))?Daypart.Afternoon:Daypart.Evening;

    public static string Activity(Daypart part, WeatherKind weather, bool restored) =>
        weather == WeatherKind.Rainy ? "Elara: checking rain-soaked seedlings"
        : restored && part == Daypart.Morning ? "Elara: checking the restored channel"
        : Activity(part);
    // Craftspeople remain reachable at their service stations throughout the day.
    public static string GarrickActivity(Daypart part) => part switch
    {
        Daypart.Morning => "Garrick: preparing tools",
        Daypart.Afternoon => "Garrick: forging fittings",
        _ => "Garrick: finishing workshop orders"
    };
    public static string LyraActivity(Daypart part, bool restored) => part switch
    {
        Daypart.Morning => "Lyra: cataloguing field notes",
        Daypart.Afternoon when restored => "Lyra: studying the restored flow",
        Daypart.Afternoon => "Lyra: surveying old maps",
        _ => "Lyra: reviewing the archive"
    };
    public static string Activity(Daypart part) => part switch
    {
        Daypart.Morning => "Elara: tending the research garden",
        Daypart.Afternoon => "Elara: sorting seeds by the beds",
        _ => "Elara: resting near the lantern"
    };
}
