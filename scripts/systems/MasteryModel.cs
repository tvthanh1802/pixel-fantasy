using System;
namespace PixelFantasy.Systems;

public enum MasteryKind { Farming, Gathering, Adventure }
public readonly record struct MasteryProgress(int Farming,int Gathering,int Adventure,int FarmingRank=0,int GatheringRank=0,int AdventureRank=0);

// XP is granted only by completed gameplay transactions; no passive grind or stat inflation.
public sealed class MasteryModel
{
    public const int MaxLevel=10,Step=10,MaxXp=(MaxLevel-1)*Step;
    private MasteryProgress _progress;
    public MasteryProgress Capture()=>_progress;
    public static bool Valid(MasteryProgress p)=>p.Farming is >=0 and <=MaxXp&&p.Gathering is >=0 and <=MaxXp&&p.Adventure is >=0 and <=MaxXp&&ValidRank(p.Farming,p.FarmingRank)&&ValidRank(p.Gathering,p.GatheringRank)&&ValidRank(p.Adventure,p.AdventureRank);
    private static bool ValidRank(int xp,int rank)=>rank is >=0 and <=2&&rank<=xp/Step;
    internal void Restore(MasteryProgress p)=>_progress=p;
    public int Xp(MasteryKind kind)=>kind switch{MasteryKind.Farming=>_progress.Farming,MasteryKind.Gathering=>_progress.Gathering,MasteryKind.Adventure=>_progress.Adventure,_=>0};
    public int Level(MasteryKind kind)=>1+Xp(kind)/Step;
    public float Fraction(MasteryKind kind)=>Level(kind)==MaxLevel?1:(Xp(kind)%Step)/(float)Step;
    public int Rank(MasteryKind kind)=>kind switch{MasteryKind.Farming=>_progress.FarmingRank,MasteryKind.Gathering=>_progress.GatheringRank,MasteryKind.Adventure=>_progress.AdventureRank,_=>0};
    public int Points(MasteryKind kind)=>Math.Max(0,Level(kind)-1-Rank(kind));
    public bool CanUpgrade(MasteryKind kind)=>Enum.IsDefined(kind)&&Rank(kind)<2&&Points(kind)>0;
    public bool TryUpgrade(MasteryKind kind)
    {
        if(!CanUpgrade(kind))return false;
        int rank=Rank(kind)+1;
        _progress=kind switch{MasteryKind.Farming=>_progress with{FarmingRank=rank},MasteryKind.Gathering=>_progress with{GatheringRank=rank},_=>_progress with{AdventureRank=rank}};
        return true;
    }
    internal void Award(MasteryKind kind,int amount=1)
    {
        int next=Math.Min(MaxXp,Xp(kind)+Math.Clamp(amount,0,MaxXp));
        _progress=kind switch{MasteryKind.Farming=>_progress with{Farming=next},MasteryKind.Gathering=>_progress with{Gathering=next},MasteryKind.Adventure=>_progress with{Adventure=next},_=>_progress};
    }
}
