using System;
using System.Numerics;
namespace PixelFantasy.Systems;
public readonly record struct IslandOrderSpec(string Title,string Item,int Quantity,int Reward);
public readonly record struct IslandOrderProgress(int Week,int Mask,int Completed,int Set=0);
public sealed class IslandOrdersModel
{
    private IslandOrderProgress _state;
    private static readonly IslandOrderSpec[] Specs={
        new("Harvest basket","starleaf",2,40),
        new("Fresh eggs","duck_egg",2,44),
        new("Pear refreshments","sunpear_juice",1,42)
    };
    private static readonly IslandOrderSpec[] Alternate={
        new("Fisher basket","silverfin",2,38),new("Dairy delivery","meadow_cheese",1,46),new("Woodland pantry","mooncap_soup",1,31)
    };
    public const int Count=3;
    public IslandOrderSpec CurrentSpec(int index,int day)=>(_state.Week==Week(day)?_state.Set:Week(day)%2==0?1:0)==1?Alternate[index]:Specs[index];
    public static IslandOrderSpec Spec(int index)=>Specs[index];
    public static int Week(int day)=>day<1?0:(day-1)/7+1;
    public int Completed=>_state.Completed;
    public int Rank=>Completed>=12?3:Completed>=6?2:Completed>=3?1:0;
    public int Reward(int index,int day=1)=>CurrentSpec(index,day).Reward+Rank*3;
    public event Action Changed;
    public IslandOrderProgress Capture()=>_state;
    public bool Delivered(int index,int day)=>index>=0&&index<Count&&_state.Week==Week(day)&&(_state.Mask&(1<<index))!=0;
    public RequestResult Deliver(int index,FarmingModel farm,InventoryModel bag,NpcModel npc)
    {
        if(index<0||index>=Count||farm?.IslandUnlocked!=true||bag==null||npc==null||Delivered(index,farm.Day)||_state.Week>Week(farm.Day)||Completed==int.MaxValue)return RequestResult.Unavailable;
        var spec=CurrentSpec(index,farm.Day);int reward=Reward(index,farm.Day);if(!npc.CanCredit(reward))return RequestResult.CoinLimit;
        if(!bag.TryConsume(spec.Item,spec.Quantity))return RequestResult.MissingItems;
        int week=Week(farm.Day);_state=new(week,(_state.Week==week?_state.Mask:0)|(1<<index),Completed+1,_state.Week==week?_state.Set:week%2==0?1:0);
        npc.Credit(reward);bag.PublishChanged();npc.PublishChanged();Changed?.Invoke();return RequestResult.Success;
    }
    public static bool Valid(IslandOrderProgress p,int day,bool island)
    {
        if(p==default)return true;
        if(!island||p.Week<1||p.Week>Week(day)||p.Mask<1||p.Mask>7||p.Set<0||p.Set>1||(p.Set==1&&p.Week%2!=0))return false;
        int n=BitOperations.PopCount((uint)p.Mask);
        return p.Completed>=n&&p.Completed<=(long)(p.Week-1)*Count+n;
    }
    internal void Restore(IslandOrderProgress p){_state=p;Changed?.Invoke();}
}
