using System;
namespace PixelFantasy.Systems;

public readonly record struct FrostArchiveProgress(bool Opened,int Pages,int Sequence,bool Delivered);
public enum ArchiveResult { Unavailable, Wrong, Correct, Restored }
public sealed class FrostArchiveModel
{
    public const int AllPages=7,Reward=24;
    private FrostArchiveProgress _state;
    private static readonly int[] Order={1,2,0}; // Dawn, current, moon.
    public event Action Changed;
    public FrostArchiveProgress Capture()=>_state;
    public bool Opened=>_state.Opened;
    public int PageCount=>System.Numerics.BitOperations.PopCount((uint)_state.Pages);
    public bool Found(int i)=>i>=0&&i<3&&(_state.Pages&(1<<i))!=0;
    public int Sequence=>_state.Sequence;
    public bool Restored=>Sequence==3;
    public bool Delivered=>_state.Delivered;
    public bool Open(MistwoodModel mist,InventoryModel bag)
    {
        if(Opened||mist?.Delivered!=true||bag==null||!bag.TryConsumePair("mistleaf",2,"stone",3))return false;
        _state=_state with{Opened=true};bag.PublishChanged();Changed?.Invoke();return true;
    }
    public bool Read(int i)
    {
        if(!Opened||i<0||i>2||Found(i))return false;
        _state=_state with{Pages=_state.Pages|(1<<i)};Changed?.Invoke();return true;
    }
    public ArchiveResult Choose(int rune)
    {
        if(!Opened||_state.Pages!=AllPages||Restored||rune<0||rune>2)return ArchiveResult.Unavailable;
        if(Order[Sequence]!=rune){_state=_state with{Sequence=0};Changed?.Invoke();return ArchiveResult.Wrong;}
        _state=_state with{Sequence=Sequence+1};Changed?.Invoke();return Restored?ArchiveResult.Restored:ArchiveResult.Correct;
    }
    public bool Deliver(NpcModel npc)
    {
        if(!Restored||Delivered||npc?.IsFlowRestored!=true||!npc.CanCredit(Reward))return false;
        _state=_state with{Delivered=true};npc.Credit(Reward);npc.PublishChanged();Changed?.Invoke();return true;
    }
    public static bool Valid(FrostArchiveProgress p,bool mistDelivered)
    {
        if(!p.Opened)return p==default;
        return mistDelivered&&(p.Pages&~AllPages)==0&&p.Sequence>=0&&p.Sequence<=3&&(p.Sequence==0||p.Pages==AllPages)&&(!p.Delivered||p.Sequence==3);
    }
    internal void Restore(FrostArchiveProgress p){_state=p;Changed?.Invoke();}
}
