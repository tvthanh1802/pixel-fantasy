using Godot;
using PixelFantasy.Systems;

namespace PixelFantasy.World;

// Nearby safe garden stations, not a full pathfinding/sleep simulation.
public static class ElaraSchedule
{
    public static Vector2 Anchor(Daypart part) => part switch
    {
        Daypart.Morning => new Vector2(408,112),
        Daypart.Afternoon => new Vector2(432,108),
        _ => new Vector2(416,110)
    };

    // Rain moves the afternoon seed-sorting shift to the sheltered lantern station.
    public static Vector2 Anchor(Daypart part, WeatherKind weather) =>
        weather == WeatherKind.Rainy && part == Daypart.Afternoon ? Anchor(Daypart.Evening) : Anchor(part);

    public static Vector2 Anchor(FarmingModel farm) =>
        farm.SeasonIndex==3 && farm.Part==Daypart.Morning ? Anchor(Daypart.Evening) : Anchor(farm.Part,farm.Weather);

    public static string SeasonalActivity(FarmingModel farm, Vector2 actualAnchor, bool restored)
    {
        var part=PartAtAnchor(actualAnchor);
        if(farm.SeasonIndex==3 && part==Daypart.Evening) return "Elara: protecting seeds from frost";
        if(farm.SeasonIndex==2 && part==Daypart.Afternoon) return "Elara: storing autumn seeds";
        return Activity(part,farm.Weather,restored);
    }
    public static Daypart PartAtAnchor(Vector2 position) => position.IsEqualApprox(Anchor(Daypart.Morning))?Daypart.Morning
        : position.IsEqualApprox(Anchor(Daypart.Afternoon))?Daypart.Afternoon:Daypart.Evening;

    public static string Activity(Daypart part, WeatherKind weather, bool restored) =>
        weather == WeatherKind.Rainy ? "Elara: checking rain-soaked seedlings"
        : restored && part == Daypart.Morning ? "Elara: checking the restored channel"
        : Activity(part);
    // Craftspeople remain reachable at their service stations throughout the day.
    // Short local walking routes keep service NPCs within interaction reach.
    public static Vector2 GarrickAnchor(FarmingModel farm) => new Vector2(380,273)+
        (farm.Weather==WeatherKind.Rainy||farm.Part==Daypart.Morning?Vector2.Zero:
         farm.Part==Daypart.Afternoon?new Vector2(12,0):new Vector2(0,-12));
    public static Vector2 LyraAnchor(FarmingModel farm) => new Vector2(480,205)+
        (farm.Weather==WeatherKind.Rainy||farm.Part==Daypart.Morning?Vector2.Zero:
         farm.Part==Daypart.Afternoon?new Vector2(-12,0):new Vector2(0,12));
    public static Vector2 CommunityAnchor(FarmingModel farm,int index,Vector2 normal)=>LanternFairModel.IsCelebration(farm)&&farm.Part==Daypart.Evening&&farm.Weather!=WeatherKind.Rainy?new Vector2(286+index*24,128):normal;
    public static Vector2 AldenAnchor(FarmingModel farm) =>
        farm.Weather==WeatherKind.Rainy?new Vector2(338,126):
        LanternFairModel.IsCelebration(farm)?new Vector2(338,111):
        farm.Part==Daypart.Morning?new Vector2(346,130):
        farm.Part==Daypart.Afternoon?new Vector2(358,130):new Vector2(338,126);
    public static string GarrickActivity(FarmingModel farm) =>
        farm.Weather==WeatherKind.Rainy ? "Garrick: repairing tools indoors"
        : farm.SeasonIndex==3 && farm.Part==Daypart.Morning ? "Garrick: preparing winter tools"
        : GarrickActivity(farm.Part);
    public static string LyraActivity(FarmingModel farm,bool restored) =>
        farm.Weather==WeatherKind.Rainy ? "Lyra: studying sheltered records"
        : farm.SeasonIndex==2 && farm.Part==Daypart.Morning ? "Lyra: recording autumn changes"
        : LyraActivity(farm.Part,restored);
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
