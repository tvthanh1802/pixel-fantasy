namespace PixelFantasy.Systems;

public enum LeylineKind { Water, Wood, Earth, Wind, Light }
public readonly record struct LeylineInfo(LeylineKind Kind,bool Restored,string Visual,string Benefit,string Next);

/// <summary>Read-only projection of existing durable milestones; never grants duplicate rewards.</summary>
public static class LeylineProgress
{
    public static LeylineInfo Get(NpcSession n,LeylineKind kind) => kind switch
    {
        LeylineKind.Water => new(kind,n.State.IsFlowRestored,"Flowing trough","Rotating dawn irrigation","Restore the Greenwood channel"),
        LeylineKind.Wood => new(kind,n.Mistwood.Delivered,"Mistbloom garden","First Mistleaf patch yields two after restoration","Deliver the Mistwood survey"),
        LeylineKind.Earth => new(kind,n.GetNode<CombatSession>("/root/CombatSession").Construct.Claimed,"Sentinel core display","Ancient core crafting material","Recover the ancient core"),
        LeylineKind.Wind => new(kind,n.Cartography.Charted,"Route chart","Open the Mistwood trail","Chart both survey sites"),
        LeylineKind.Light => new(kind,n.FrostArchive.Delivered,"Archive display","Unlock Sunscar trade route","Share the Frostlands archive"),
        _ => new(kind,false,"","","")
    };
    public static int RestoredCount(NpcSession n)
    {
        int count=0;foreach(var kind in System.Enum.GetValues<LeylineKind>())if(Get(n,kind).Restored)count++;return count;
    }
    public static string AldenMessage(NpcSession n,FarmingModel farm)=>GameplayData.Line(
        !n.State.IsFlowRestored?"alden_welcome":LanternFairModel.IsCelebration(farm)||n.LanternFair.Delivered(farm)?"alden_fair":farm.Weather==WeatherKind.Rainy?"alden_rain":farm.SeasonIndex==3?"alden_winter":n.Mistwood.Delivered?"alden_wood":"alden_water");
    public static string StoryLead(NpcSession n)
    {
        if(!n.State.IsFlowRestored)return "The First Flow begins with the dry garden.";
        if(n.Memory.ReviewedCount<MemoryJournal.Count)return "Ask Lyra about the local channels and the sleeping network.";
        if(!n.Cartography.Charted)return "Compare the surveys to find the old pathways.";
        if(!n.Mistwood.Delivered)return GameplayData.Line("worldseed");
        if(!n.FrostArchive.Delivered)return GameplayData.Line("sundering");
        return GameplayData.Line("worldheart");
    }
}
