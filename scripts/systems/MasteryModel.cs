using System;
namespace PixelFantasy.Systems;

public enum MasteryKind { Farming, Gathering, Adventure }
public readonly record struct MasteryProgress(int Farming,int Gathering,int Adventure);

// XP is granted only by completed gameplay transactions; no passive grind or stat inflation.
public sealed class MasteryModel
{
    public const int MaxLevel=10,Step=10,MaxXp=(MaxLevel-1)*Step;
    private MasteryProgress _progress;
    public MasteryProgress Capture()=>_progress;
    public static bool Valid(MasteryProgress p)=>p.Farming is >=0 and <=MaxXp&&p.Gathering is >=0 and <=MaxXp&&p.Adventure is >=0 and <=MaxXp;
    internal void Restore(MasteryProgress p)=>_progress=p;
    public int Xp(MasteryKind kind)=>kind switch{MasteryKind.Farming=>_progress.Farming,MasteryKind.Gathering=>_progress.Gathering,MasteryKind.Adventure=>_progress.Adventure,_=>0};
    public int Level(MasteryKind kind)=>1+Xp(kind)/Step;
    public float Fraction(MasteryKind kind)=>Level(kind)==MaxLevel?1:(Xp(kind)%Step)/(float)Step;
    internal void Award(MasteryKind kind,int amount=1)
    {
        int next=Math.Min(MaxXp,Xp(kind)+Math.Clamp(amount,0,MaxXp));
        _progress=kind switch{MasteryKind.Farming=>_progress with{Farming=next},MasteryKind.Gathering=>_progress with{Gathering=next},MasteryKind.Adventure=>_progress with{Adventure=next},_=>_progress};
    }
}
