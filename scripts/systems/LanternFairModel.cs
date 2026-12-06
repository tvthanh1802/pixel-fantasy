using System;
namespace PixelFantasy.Systems;

public readonly record struct LanternFairProgress(int Spring,int Summer,int Autumn,int Winter);
public readonly record struct LanternOffering(string Title,string First,int FirstCount,string Second,int SecondCount,int Coins);
public sealed class LanternFairModel
{
    private LanternFairProgress _state;
    public event Action Changed;
    private static readonly LanternOffering[] Offerings={
        new("Spring awakening","moonroot",2,"wood",1,20),
        new("Summer sunshine","sunberry",2,"goldenwheat",1,36),
        new("Autumn harvest","goldenwheat",2,"jadeleaf",1,40),
        new("Winter starlight","frostbloom",2,"stone",1,40)
    };
    public static LanternOffering Spec(int season)=>Offerings[season];
    public LanternFairProgress Capture()=>_state;
    public int LastYear(int i)=>i switch{0=>_state.Spring,1=>_state.Summer,2=>_state.Autumn,3=>_state.Winter,_=>0};
    public bool Lit(int i)=>LastYear(i)>0;
    public const int CelebrationDay=14;
    public static bool IsCelebration(FarmingModel farm) => farm!=null && farm.DayOfSeason==CelebrationDay;
    public bool Delivered(FarmingModel farm)=>farm!=null&&LastYear(farm.SeasonIndex)==farm.Year;
    public RequestResult Deliver(FarmingModel farm,NpcModel npc,InventoryModel bag)
    {
        if(farm==null||npc?.IsFlowRestored!=true||bag==null||LastYear(farm.SeasonIndex)>=farm.Year)return RequestResult.Unavailable;
        int i=farm.SeasonIndex,year=farm.Year;var spec=Spec(i);
        if(!npc.CanCredit(spec.Coins))return RequestResult.CoinLimit;
        if(!bag.TryConsumePair(spec.First,spec.FirstCount,spec.Second,spec.SecondCount))return RequestResult.MissingItems;
        _state=i switch{0=>_state with{Spring=year},1=>_state with{Summer=year},2=>_state with{Autumn=year},_=>_state with{Winter=year}};
        npc.Credit(spec.Coins);bag.PublishChanged();npc.PublishChanged();Changed?.Invoke();return RequestResult.Success;
    }
    public static bool Valid(LanternFairProgress p,int day,bool restored)
    {
        if(p==default)return true;if(!restored||day<1)return false;
        int year=(day-1)/56+1,season=(day-1)/14%4;
        int[] stamps={p.Spring,p.Summer,p.Autumn,p.Winter};
        for(int i=0;i<4;i++)if(stamps[i]<0||stamps[i]>year||(stamps[i]==year&&i>season))return false;
        return true;
    }
    internal void Restore(LanternFairProgress state){_state=state;Changed?.Invoke();}
}
