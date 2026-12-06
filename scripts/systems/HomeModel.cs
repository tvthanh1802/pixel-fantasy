using System;

namespace PixelFantasy.Systems;

public enum DecorKind { Empty, WovenRug, HerbPot, BookShelf, AmberLantern, MistbloomVase }
public readonly record struct HomeProgress(int Owned,int Slot0,int Slot1,int Slot2,int Slot3,int RugRotation=0);

// Four authored display positions. Crafted objects remain owned when stored;
// each object is unique, so placement never duplicates or consumes materials.
public sealed class HomeModel
{
    public const int SlotCount=4;
    public const int AllOwned=31;
    private HomeProgress _state;
    public event Action Changed;
    public HomeProgress Capture()=>_state;
    public static bool Known(DecorKind kind)=>kind is >=DecorKind.WovenRug and <=DecorKind.MistbloomVase;
    private static int Bit(DecorKind kind)=>1<<((int)kind-1);
    public bool Owns(DecorKind kind)=>Known(kind)&&(_state.Owned&Bit(kind))!=0;
    public DecorKind At(int index)=>index switch{0=>(DecorKind)_state.Slot0,1=>(DecorKind)_state.Slot1,2=>(DecorKind)_state.Slot2,3=>(DecorKind)_state.Slot3,_=>DecorKind.Empty};
    private HomeProgress Set(HomeProgress state,int index,DecorKind kind)=>index switch
    {
        0=>state with{Slot0=(int)kind},1=>state with{Slot1=(int)kind},2=>state with{Slot2=(int)kind},3=>state with{Slot3=(int)kind},_=>state
    };
    public static string Name(DecorKind kind)=>kind switch
    {
        DecorKind.WovenRug=>"Woven rug",DecorKind.HerbPot=>"Herb pot",DecorKind.BookShelf=>"Bookshelf",
        DecorKind.AmberLantern=>"Amber lantern",DecorKind.MistbloomVase=>"Mistbloom vase",_=>"Empty"
    };
    public static (string First,int FirstCount,string Second,int SecondCount) Cost(DecorKind kind)=>kind switch
    {
        DecorKind.WovenRug=>("wood",1,"moonroot",2),
        DecorKind.HerbPot=>("stone",2,"moonroot_seed",1),
        DecorKind.BookShelf=>("wood",3,"stone",1),
        DecorKind.AmberLantern=>("wood",1,"stone",2),
        DecorKind.MistbloomVase=>("wood",1,"mistleaf",2),
        _=>("",0,"",0)
    };
    public bool CanCraft(DecorKind kind,InventoryModel bag,bool mistReward)
    {
        if(bag==null||!Known(kind)||Owns(kind)||(kind==DecorKind.MistbloomVase&&!mistReward))return false;
        var c=Cost(kind);return bag.Count(c.First)>=c.FirstCount&&bag.Count(c.Second)>=c.SecondCount;
    }
    public bool Craft(DecorKind kind,InventoryModel bag,bool mistReward)
    {
        if(!CanCraft(kind,bag,mistReward))return false;
        var c=Cost(kind);if(!bag.TryConsumePair(c.First,c.FirstCount,c.Second,c.SecondCount))return false;
        _state=_state with{Owned=_state.Owned|Bit(kind)};bag.PublishChanged();Changed?.Invoke();return true;
    }
    public bool Place(DecorKind kind,int slot)
    {
        if(slot<0||slot>=SlotCount||!Owns(kind)||At(slot)==kind)return false;
        int previous=-1;for(int i=0;i<SlotCount;i++)if(At(i)==kind)previous=i;
        var next=Set(_state,slot,kind);
        if(previous>=0)next=Set(next,previous,At(slot));
        _state=next;Changed?.Invoke();return true;
    }
    // Rotation belongs to the unique rug, not the slot. Upright furniture retains its authored pivot.
    public int RugRotation => _state.RugRotation;
    public bool RotateRug()
    {
        if(!Owns(DecorKind.WovenRug))return false;
        _state=_state with{RugRotation=(_state.RugRotation+1)%4};
        Changed?.Invoke();return true;
    }
    public bool Store(int slot)
    {
        if(slot<0||slot>=SlotCount||At(slot)==DecorKind.Empty)return false;
        _state=Set(_state,slot,DecorKind.Empty);Changed?.Invoke();return true;
    }
    public static bool Valid(HomeProgress state,bool mistReward)
    {
        if(state.RugRotation<0||state.RugRotation>3||(state.RugRotation!=0&&(state.Owned&1)==0))return false;
        if((state.Owned&~AllOwned)!=0||(!mistReward&&(state.Owned&Bit(DecorKind.MistbloomVase))!=0))return false;
        int seen=0;
        foreach(int value in new[]{state.Slot0,state.Slot1,state.Slot2,state.Slot3})
        {
            if(value==0)continue;
            var kind=(DecorKind)value;
            if(!Known(kind)||(state.Owned&Bit(kind))==0||(seen&Bit(kind))!=0)return false;
            seen|=Bit(kind);
        }
        return true;
    }
    internal void Restore(HomeProgress value){_state=value;Changed?.Invoke();}
}
