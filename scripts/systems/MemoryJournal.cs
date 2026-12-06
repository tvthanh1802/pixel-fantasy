using System;

namespace PixelFantasy.Systems;

[Flags]
public enum MemoryClue { None=0, ForestInscription=1, MineRecord=2 }
public readonly record struct MemoryProgress(MemoryClue Discovered, MemoryClue Interpreted);
public readonly record struct MemorySpec(MemoryClue Id,string Title,string Location,string Hint,string Evidence,string Interpretation);

// Stable flags are the save contract; interpretation never invents unexplored evidence.
public sealed class MemoryJournal
{
    private static readonly MemorySpec[] Specs={
        new(MemoryClue.ForestInscription,"The local channels","Greenwood","Search Greenwood for a stone inscription.",
            "A carved diagram links a spring, a garden and a small Aether conduit.",
            "Lyra: Elyndor's local conduits could work without the central Worldheart. Some still do."),
        new(MemoryClue.MineRecord,"The sleeping network","Ancient Mine","Search the eastern mine chamber.",
            "A crystal record describes a falling Aether supply and a deliberate shutdown.",
            "Lyra: This may be evidence of an intentional shutdown, not simply a disaster. We need more records.")
    };
    private const MemoryClue All=MemoryClue.ForestInscription|MemoryClue.MineRecord;
    private MemoryProgress _progress;
    public event Action Changed;
    public event Action Discovered;
    public static int Count=>Specs.Length;
    public static MemorySpec Spec(int index)=>Specs[index];
    private static bool Known(MemoryClue id)=>id is MemoryClue.ForestInscription or MemoryClue.MineRecord;
    public MemoryProgress Capture()=>_progress;
    public bool Found(MemoryClue id)=>Known(id)&&(_progress.Discovered&id)!=0;
    public bool Reviewed(MemoryClue id)=>Known(id)&&(_progress.Interpreted&id)!=0;
    public int ReviewedCount=>(Reviewed(MemoryClue.ForestInscription)?1:0)+(Reviewed(MemoryClue.MineRecord)?1:0);
    public bool Discover(MemoryClue id)
    {
        if(!Known(id)||Found(id))return false;
        _progress=_progress with{Discovered=_progress.Discovered|id};Discovered?.Invoke();Changed?.Invoke();return true;
    }
    public bool Interpret(MemoryClue id)
    {
        if(!Found(id)||Reviewed(id))return false;
        _progress=_progress with{Interpreted=_progress.Interpreted|id};Changed?.Invoke();return true;
    }
    public static bool Valid(MemoryProgress p)=>(p.Discovered&~All)==0&&(p.Interpreted&~p.Discovered)==0;
    internal void Restore(MemoryProgress p){_progress=p;Changed?.Invoke();}
}
