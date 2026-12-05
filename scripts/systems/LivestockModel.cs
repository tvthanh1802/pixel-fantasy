using System;
using Godot;

namespace PixelFantasy.Systems;

public enum LivestockKind { Hen, Cow, Duck }
public readonly record struct LivestockAnimal(bool Built,bool Adopted,int Trust,int LastPetDay,int LastFeedDay,int Pending);
public readonly record struct LivestockProgress(LivestockAnimal Hen,LivestockAnimal Cow,LivestockAnimal Duck=default);

public sealed class LivestockModel
{
    public const int MaxTrust=5;
    private LivestockProgress _state;
    public event Action Changed;
    public LivestockProgress Capture()=>_state;
    public static bool Known(LivestockKind kind)=>kind is LivestockKind.Hen or LivestockKind.Cow or LivestockKind.Duck;
    public LivestockAnimal Get(LivestockKind kind)=>kind switch{LivestockKind.Hen=>_state.Hen,LivestockKind.Cow=>_state.Cow,LivestockKind.Duck=>_state.Duck,_=>default};
    public static string Name(LivestockKind k)=>k switch{LivestockKind.Hen=>"Amber hen",LivestockKind.Cow=>"Meadow cow",_=>"Reed duck"};
    public static string FeedId(LivestockKind k)=>k==LivestockKind.Cow?"moonroot":"goldenwheat";
    public static string ProductId(LivestockKind k)=>k switch{LivestockKind.Hen=>"farm_egg",LivestockKind.Cow=>"meadow_milk",_=>"duck_egg"};
    public static int Planks(LivestockKind k)=>k switch{LivestockKind.Hen=>3,LivestockKind.Cow=>5,_=>4};
    public static int Fittings(LivestockKind k)=>k==LivestockKind.Hen?1:2;
    public static int AdoptionCoins(LivestockKind k)=>k switch{LivestockKind.Hen=>18,LivestockKind.Cow=>32,_=>24};
    private void Set(LivestockKind k,LivestockAnimal a)=>_state=k switch{LivestockKind.Hen=>_state with{Hen=a},LivestockKind.Cow=>_state with{Cow=a},_=>_state with{Duck=a}};
    public static bool SiteAvailable(LivestockKind k,FarmingModel farm,FishingModel fishing)=>Known(k)&&farm?.IslandUnlocked==true&&(k!=LivestockKind.Duck||fishing?.PondBuilt==true);
    public CareResult Build(LivestockKind k,FarmingModel farm,InventoryModel bag,FishingModel fishing=null)
    {
        if(!SiteAvailable(k,farm,fishing)||bag==null||Get(k).Built)return CareResult.Unavailable;
        if(!bag.TryConsumePair("wooden_plank",Planks(k),"stone_fitting",Fittings(k)))return CareResult.MissingMaterials;
        Set(k,Get(k) with{Built=true});bag.PublishChanged();Changed?.Invoke();return CareResult.Success;
    }
    public TradeResult Adopt(LivestockKind k,FarmingModel farm,NpcModel npc)
    {
        var a=Get(k);
        if(!Known(k)||farm?.IslandUnlocked!=true||npc==null||!a.Built||a.Adopted)return TradeResult.Unavailable;
        int coins=AdoptionCoins(k);if(npc.Coins<coins)return TradeResult.InsufficientCoins;
        npc.Debit(coins);Set(k,a with{Adopted=true});npc.PublishChanged();Changed?.Invoke();return TradeResult.Success;
    }
    public CareResult Pet(LivestockKind k,FarmingModel farm)
    {
        var a=Get(k);
        if(!Known(k)||farm?.IslandUnlocked!=true||!a.Adopted||farm.Day<a.LastPetDay||farm.Day<a.LastFeedDay)return CareResult.Unavailable;
        if(a.LastPetDay==farm.Day)return CareResult.AlreadyDone;
        Set(k,a with{LastPetDay=farm.Day,Trust=Math.Min(MaxTrust,a.Trust+1)});Changed?.Invoke();return CareResult.Success;
    }
    public CareResult Feed(LivestockKind k,FarmingModel farm,InventoryModel bag)
    {
        var a=Get(k);
        if(!Known(k)||farm?.IslandUnlocked!=true||!a.Adopted||bag==null||farm.Day==int.MaxValue||farm.Day<a.LastPetDay||farm.Day<a.LastFeedDay)return CareResult.Unavailable;
        if(a.LastFeedDay==farm.Day)return CareResult.AlreadyDone;
        if(a.Pending>0)return CareResult.NotReady;
        if(!bag.TryConsume(FeedId(k),1))return CareResult.MissingMaterials;
        Set(k,a with{LastFeedDay=farm.Day,Pending=a.Trust>=3?2:1});bag.PublishChanged();Changed?.Invoke();return CareResult.Success;
    }
    public bool Ready(LivestockKind k,int day)=>Known(k)&&Get(k).Pending>0&&Get(k).LastFeedDay<day;
    public CareResult Collect(LivestockKind k,FarmingModel farm,InventoryModel bag)
    {
        var a=Get(k);
        if(!Known(k)||farm?.IslandUnlocked!=true||!a.Adopted||bag==null)return CareResult.Unavailable;
        if(!Ready(k,farm.Day))return CareResult.NotReady;
        var item=GD.Load<ItemDefinition>($"res://resources/items/{ProductId(k)}.tres");
        if(!bag.CanAdd(item,a.Pending))return CareResult.BackpackFull;
        Set(k,a with{Pending=0});bag.TryAdd(item,a.Pending);Changed?.Invoke();return CareResult.Success;
    }
    public static bool Valid(LivestockProgress state,int day,bool island,bool pond=false)
    {
        if(!island)return state==default;
        bool Check(LivestockAnimal a)=>!a.Adopted?a==new LivestockAnimal(a.Built,false,0,0,0,0):a.Built&&a.Trust>=0&&a.Trust<=MaxTrust&&a.Trust<=a.LastPetDay&&(a.Trust==0)==(a.LastPetDay==0)&&
            a.LastPetDay<=day&&a.LastFeedDay>=0&&a.LastFeedDay<=day&&a.Pending>=0&&a.Pending<=(a.Trust>=3?2:1)&&(a.Pending==0||a.LastFeedDay>0&&a.LastFeedDay<int.MaxValue);
        return day>=1&&Check(state.Hen)&&Check(state.Cow)&&Check(state.Duck)&&(pond||!state.Duck.Built);
    }
    internal void Restore(LivestockProgress state){_state=state;Changed?.Invoke();}
}
