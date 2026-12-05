using System;
using Godot;
namespace PixelFantasy.Systems;
public readonly record struct FishingProgress(bool Dock,bool Pond,bool Stocked,int LastCastDay,int FeedDay);
public sealed class FishingModel
{
    private FishingProgress _state;
    public event Action Changed;
    public FishingProgress Capture()=>_state;
    public bool DockBuilt=>_state.Dock;
    public bool PondBuilt=>_state.Pond;
    public bool Stocked=>_state.Stocked;
    public int LastCastDay=>_state.LastCastDay;
    public int FeedDay=>_state.FeedDay;
    public static string CatchId(int day)=>day%3==0?"amberfin":"silverfin";
    private static bool Available(FarmingModel farm,InventoryModel bag)=>farm?.IslandUnlocked==true&&bag!=null;
    private static ItemDefinition Item(string id)=>GD.Load<ItemDefinition>($"res://resources/items/{id}.tres");
    public CareResult Build(FarmingModel farm,InventoryModel bag,bool pond)
    {
        if(!Available(farm,bag)||(pond?PondBuilt||!DockBuilt:DockBuilt))return CareResult.Unavailable;
        if(!bag.TryConsumePair("wooden_plank",pond?4:2,"stone_fitting",pond?3:1))return CareResult.MissingMaterials;
        _state=pond?_state with{Pond=true}:_state with{Dock=true};bag.PublishChanged();Changed?.Invoke();return CareResult.Success;
    }
    public CareResult Cast(FarmingModel farm,InventoryModel bag,bool bonus=false)
    {
        if(!Available(farm,bag)||!DockBuilt||farm.Day<LastCastDay)return CareResult.Unavailable;
        if(farm.Day==LastCastDay)return CareResult.AlreadyDone;
        var result=bag.Exchange(new[]{new ItemStack(Item("goldenwheat"),1)},new ItemStack(Item(CatchId(farm.Day)),bonus?2:1),true,false);
        if(result!=CraftResult.Success)return result==CraftResult.BackpackFull?CareResult.BackpackFull:CareResult.MissingMaterials;
        _state=_state with{LastCastDay=farm.Day};bag.PublishChanged();Changed?.Invoke();return CareResult.Success;
    }
    public CareResult Stock(FarmingModel farm,InventoryModel bag)
    {
        if(!Available(farm,bag)||!PondBuilt||Stocked)return CareResult.Unavailable;
        if(!bag.TryConsume("silverfin",1))return CareResult.MissingMaterials;
        _state=_state with{Stocked=true};bag.PublishChanged();Changed?.Invoke();return CareResult.Success;
    }
    public CareResult Feed(FarmingModel farm,InventoryModel bag)
    {
        if(!Available(farm,bag)||!Stocked||farm.Day>int.MaxValue-3)return CareResult.Unavailable;
        if(FeedDay>0)return CareResult.NotReady;
        if(!bag.TryConsume("goldenwheat",1))return CareResult.MissingMaterials;
        _state=_state with{FeedDay=farm.Day};bag.PublishChanged();Changed?.Invoke();return CareResult.Success;
    }
    public bool Ready(int day)=>FeedDay>0&&day-FeedDay>=3;
    public CareResult Harvest(FarmingModel farm,InventoryModel bag)
    {
        if(!Available(farm,bag)||!Stocked)return CareResult.Unavailable;
        if(!Ready(farm.Day))return CareResult.NotReady;
        var fish=Item("silverfin");if(!bag.CanAdd(fish,2))return CareResult.BackpackFull;
        _state=_state with{FeedDay=0};bag.TryAdd(fish,2);Changed?.Invoke();return CareResult.Success;
    }
    public static bool Valid(FishingProgress s,int day,bool island)
        =>island?day>=1&&(!s.Pond||s.Dock)&&(!s.Stocked||s.Pond)&&s.LastCastDay>=0&&s.LastCastDay<=day&&(s.LastCastDay==0||s.Dock)&&s.FeedDay>=0&&s.FeedDay<=day&&(s.FeedDay==0||s.Stocked&&s.FeedDay<=int.MaxValue-3):s==default;
    internal void Restore(FishingProgress s){_state=s;Changed?.Invoke();}
}
