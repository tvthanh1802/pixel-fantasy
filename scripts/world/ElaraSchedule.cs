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

    public static Daypart PartAtAnchor(Vector2 position) => position.IsEqualApprox(Anchor(Daypart.Morning))?Daypart.Morning
        : position.IsEqualApprox(Anchor(Daypart.Afternoon))?Daypart.Afternoon:Daypart.Evening;

    public static string Activity(Daypart part) => part switch
    {
        Daypart.Morning => "Elara: tending the research garden",
        Daypart.Afternoon => "Elara: sorting seeds by the beds",
        _ => "Elara: resting near the lantern"
    };
}
