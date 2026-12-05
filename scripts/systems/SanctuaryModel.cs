using System;
using Godot;

namespace PixelFantasy.Systems;

public enum SanctuaryKind { Moonhare, Fernfinch }
public enum CareResult { Success, Unavailable, AlreadyDone, MissingMaterials, NotReady, BackpackFull }
public readonly record struct CreatureCare(bool Observed,bool Adopted,int Trust,int LastPetDay,int LastFeedDay,int PendingDay);
public readonly record struct SanctuaryProgress(bool Built,CreatureCare Moonhare,CreatureCare Fernfinch);

public sealed class SanctuaryModel
{
    public const int MaxTrust=10, PlankCost=4, FittingCost=2;
    private SanctuaryProgress _state;
    public event Action Changed;
    public bool Built=>_state.Built;
    public SanctuaryProgress Capture()=>_state;
    private static bool Known(SanctuaryKind kind)=>kind is SanctuaryKind.Moonhare or SanctuaryKind.Fernfinch;
    public CreatureCare Get(SanctuaryKind kind)=>kind switch{SanctuaryKind.Moonhare=>_state.Moonhare,SanctuaryKind.Fernfinch=>_state.Fernfinch,_=>default};
    public static string Name(SanctuaryKind k)=>k==SanctuaryKind.Moonhare?"Moonhare":"Fernfinch";
    public static string FeedId(SanctuaryKind k)=>k==SanctuaryKind.Moonhare?"moonroot":"goldenwheat";
    public static string ProductId(SanctuaryKind k)=>k==SanctuaryKind.Moonhare?"moon_fluff":"fern_feather";
    private static ItemDefinition Item(string id)=>GD.Load<ItemDefinition>($"res://resources/items/{id}.tres");
    private void Set(SanctuaryKind k,CreatureCare c){_state=k==SanctuaryKind.Moonhare?_state with{Moonhare=c}:_state with{Fernfinch=c};}
    public bool Observe(SanctuaryKind k)
    {
        if(!Known(k)||Get(k).Observed)return false;
        Set(k,Get(k) with{Observed=true});Changed?.Invoke();return true;
    }
    public CareResult Build(InventoryModel bag)
    {
        if(Built||bag==null)return CareResult.Unavailable;
        if(!bag.TryConsumePair("wooden_plank",PlankCost,"stone_fitting",FittingCost))return CareResult.MissingMaterials;
        _state=_state with{Built=true};bag.PublishChanged();Changed?.Invoke();return CareResult.Success;
    }
    public bool Invite(SanctuaryKind k)
    {
        if(!Known(k)||!Built||!Get(k).Observed||Get(k).Adopted)return false;
        Set(k,Get(k) with{Adopted=true});Changed?.Invoke();return true;
    }
    // A completed day of care makes one gift available the following day.
    // A pending gift never expires or stacks. Missed days cause no penalties.
    private CreatureCare WithGift(CreatureCare c,int day)=>c.PendingDay==0&&c.Trust>=2&&c.LastPetDay==day&&c.LastFeedDay==day?c with{PendingDay=day}:c;
    public CareResult Pet(SanctuaryKind k,int day)
    {
        CreatureCare c=Get(k);
        if(!Known(k)||!c.Adopted||day<1||day<c.LastPetDay||day<c.LastFeedDay)return CareResult.Unavailable;
        if(c.LastPetDay==day)return CareResult.AlreadyDone;
        Set(k,WithGift(c with{LastPetDay=day,Trust=Math.Min(MaxTrust,c.Trust+1)},day));Changed?.Invoke();return CareResult.Success;
    }
    public CareResult Feed(SanctuaryKind k,int day,InventoryModel bag)
    {
        CreatureCare c=Get(k);
        if(!Known(k)||!c.Adopted||day<1||day<c.LastPetDay||day<c.LastFeedDay||bag==null)return CareResult.Unavailable;
        if(c.LastFeedDay==day)return CareResult.AlreadyDone;
        if(!bag.TryConsume(FeedId(k),1))return CareResult.MissingMaterials;
        Set(k,WithGift(c with{LastFeedDay=day},day));bag.PublishChanged();Changed?.Invoke();return CareResult.Success;
    }
    public bool Ready(SanctuaryKind k,int day)=>Known(k)&&Get(k).PendingDay>0&&Get(k).PendingDay<day;
    public CareResult Collect(SanctuaryKind k,int day,InventoryModel bag)
    {
        if(!Known(k)||!Get(k).Adopted||bag==null)return CareResult.Unavailable;
        if(!Ready(k,day))return CareResult.NotReady;
        var item=Item(ProductId(k));
        if(!bag.CanAdd(item,1))return CareResult.BackpackFull;
        // Mark gift cleared before notifying inventory observers.
        Set(k,Get(k) with{PendingDay=0});bag.TryAdd(item,1);Changed?.Invoke();return CareResult.Success;
    }
    public CraftResult Weave(InventoryModel bag,bool commit=true)
    {
        if(!Built||bag==null)return CraftResult.Unavailable;
        return bag.Exchange(new[]{new ItemStack(Item("moon_fluff"),1),new ItemStack(Item("fern_feather"),1)},new ItemStack(Item("aether_thread"),1),commit);
    }
    public static bool Valid(SanctuaryProgress p,int day)
    {
        bool Check(CreatureCare c)=>!c.Adopted?c==(new CreatureCare(c.Observed,false,0,0,0,0)):
            p.Built&&c.Observed&&c.Trust>=0&&c.Trust<=MaxTrust&&c.Trust<=c.LastPetDay&&
            (c.Trust==0)==(c.LastPetDay==0)&&c.LastFeedDay>=0&&c.LastFeedDay<=day&&c.LastPetDay>=0&&c.LastPetDay<=day&&
            c.PendingDay>=0&&c.PendingDay<=Math.Min(c.LastPetDay,c.LastFeedDay)&&(c.PendingDay==0||c.Trust>=2);
        return day>=1&&Check(p.Moonhare)&&Check(p.Fernfinch);
    }
    internal void Restore(SanctuaryProgress p){_state=p;Changed?.Invoke();}
}
