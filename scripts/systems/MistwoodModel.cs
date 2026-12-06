using System;
using Godot;

namespace PixelFantasy.Systems;

public readonly record struct MistwoodProgress(bool Opened,int SurveyMask,int Harvest0,int Harvest1,bool Delivered,bool GroveAwakened=false);
public sealed class MistwoodModel
{
    public const int SurveyAll=7;
    public const int RewardCoins=15;
    private MistwoodProgress _state;
    public event Action Changed;
    public MistwoodProgress Capture()=>_state;
    public bool Opened=>_state.Opened;
    public bool Delivered=>_state.Delivered;
    public WoodLeylinePuzzle Grove {get;}=new();
    public bool GroveAwakened=>_state.GroveAwakened;
    // A delivered pre-V7.5 survey is already complete; never revoke its rewards.
    public static MistwoodProgress MigrateLegacy(MistwoodProgress state)=>
        state.Opened&&state.Delivered&&state.SurveyMask==SurveyAll?state with{GroveAwakened=true}:state;
    public bool TouchGrove(int index){if(!Complete||GroveAwakened)return false;bool ok=Grove.Touch(index);if(Grove.Solved)_state=_state with{GroveAwakened=true};Changed?.Invoke();return ok;}
    public bool Complete=>_state.SurveyMask==SurveyAll;
    public int SurveyCount=>System.Numerics.BitOperations.PopCount((uint)_state.SurveyMask);
    public bool Surveyed(int index)=>index is >=0 and <3&&(_state.SurveyMask&(1<<index))!=0;
    public bool CanOpen(NpcModel npc,CartographyModel chart)=>!Opened&&npc.IsFlowRestored&&chart.Charted;
    public bool Open(NpcModel npc,CartographyModel chart,InventoryModel bag)
    {
        if(!CanOpen(npc,chart)||bag==null||!bag.TryConsumePair("wood",2,"stone",1))return false;
        _state=_state with{Opened=true};bag.PublishChanged();Changed?.Invoke();return true;
    }
    public bool Survey(int index)
    {
        if(!Opened||index<0||index>=3||Surveyed(index))return false;
        _state=_state with{SurveyMask=_state.SurveyMask|(1<<index)};Changed?.Invoke();return true;
    }
    public bool CanHarvest(int index,int day)=>Opened&&day>0&&(index is 0 or 1)&&(index==0?_state.Harvest0:_state.Harvest1)<day;
    public int HarvestYield(int index)=>Delivered&&index==0?2:1;
    public bool Harvest(int index,int day,InventoryModel bag)
    {
        if(!CanHarvest(index,day)||bag==null)return false;
        var item=GD.Load<ItemDefinition>("res://resources/items/mistleaf.tres");
        int yield=HarvestYield(index);
        if(!bag.CanAdd(item,yield))return false;
        _state=index==0?_state with{Harvest0=day}:_state with{Harvest1=day};
        bag.TryAdd(item,yield);Changed?.Invoke();return true;
    }
    public CraftResult Brew(InventoryModel bag)
    {
        if(!Opened||bag==null)return CraftResult.Unavailable;
        var leaf=GD.Load<ItemDefinition>("res://resources/items/mistleaf.tres");
        var tea=GD.Load<ItemDefinition>("res://resources/items/mistleaf_tea.tres");
        return bag.Exchange(new[]{new ItemStack(leaf,2)},new ItemStack(tea,1),true);
    }
    public bool Deliver(NpcModel npc)
    {
        if(!Opened||!Complete||!GroveAwakened||Delivered||npc==null||!npc.IsFlowRestored||!npc.CanCredit(RewardCoins))return false;
        npc.Credit(RewardCoins);_state=_state with{Delivered=true};npc.PublishChanged();Changed?.Invoke();return true;
    }
    public static bool Valid(MistwoodProgress state,int day,bool flow,bool charted)
    {
        if(!state.Opened)return state==default;
        return flow&&charted&&(state.SurveyMask&~SurveyAll)==0&&state.Harvest0>=0&&state.Harvest0<=day&&
            state.Harvest1>=0&&state.Harvest1<=day&&(!state.Delivered||state.SurveyMask==SurveyAll)&&(!state.GroveAwakened||state.SurveyMask==SurveyAll);
    }
    internal void Restore(MistwoodProgress value){_state=MigrateLegacy(value);Grove.Reset();Changed?.Invoke();}
}
