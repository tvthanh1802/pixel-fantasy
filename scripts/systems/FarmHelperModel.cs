using System;
namespace PixelFantasy.Systems;

public readonly record struct HelperProgress(bool Built,int ScheduledDay,int LastWorkedDay,int LastWatered);
public sealed class FarmHelperModel
{
    private HelperProgress _state;
    public HelperProgress Capture()=>_state;
    public bool Built=>_state.Built;
    public event Action Changed;
    public CareResult Build(InventoryModel bag,ExpeditionModel expedition)
    {
        if(Built||bag==null||expedition==null||expedition.Completed<1)return CareResult.Unavailable;
        if(!bag.TryConsumePair("wooden_plank",2,"waystone_shard",1))return CareResult.MissingMaterials;
        _state=_state with{Built=true};bag.PublishChanged();Changed?.Invoke();return CareResult.Success;
    }
    public CareResult Schedule(int day,InventoryModel bag)
    {
        if(!Built||day<1||day==int.MaxValue||day<_state.LastWorkedDay||bag==null)return CareResult.Unavailable;
        if(_state.ScheduledDay>0)return CareResult.AlreadyDone;
        if(!bag.TryConsume("goldenwheat",1))return CareResult.MissingMaterials;
        _state=_state with{ScheduledDay=day+1};bag.PublishChanged();Changed?.Invoke();return CareResult.Success;
    }
    internal void Dawn(FarmingModel farm)
    {
        if(!Built||_state.ScheduledDay!=farm.Day)return;
        _state=_state with{ScheduledDay=0,LastWorkedDay=farm.Day,LastWatered=farm.WaterDryPlots(3)};
        Changed?.Invoke();
    }
    public static bool Valid(HelperProgress p,int day,ExpeditionProgress expedition)=>
        !p.Built?p==default:expedition.Completed>0&&(p.ScheduledDay==0||(long)p.ScheduledDay==(long)day+1)&&
        p.LastWorkedDay>=0&&p.LastWorkedDay<=day&&p.LastWatered>=0&&p.LastWatered<=3&&(p.LastWorkedDay>0||p.LastWatered==0);
    internal void Restore(HelperProgress p){_state=p;Changed?.Invoke();}
}
