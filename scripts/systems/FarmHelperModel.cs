using System;
namespace PixelFantasy.Systems;

public readonly record struct HelperProgress(bool Built,int ScheduledDay,int LastWorkedDay,int LastWatered,bool IslandTask=false,bool LastIslandTask=false);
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
    public CareResult Schedule(int day,InventoryModel bag,bool island=false,FarmingModel farm=null)
    {
        if(island&&farm?.IslandUnlocked!=true)return CareResult.Unavailable;
        if(!Built||day<1||day==int.MaxValue||day<_state.LastWorkedDay||bag==null)return CareResult.Unavailable;
        if(_state.ScheduledDay>0)return CareResult.AlreadyDone;
        if(!bag.TryConsume("goldenwheat",1))return CareResult.MissingMaterials;
        _state=_state with{ScheduledDay=day+1,IslandTask=island};bag.PublishChanged();Changed?.Invoke();return CareResult.Success;
    }
    internal void Dawn(FarmingModel farm)
    {
        if(!Built||_state.ScheduledDay!=farm.Day)return;
        bool island=_state.IslandTask;
        _state=_state with{ScheduledDay=0,LastWorkedDay=farm.Day,LastWatered=island?farm.WaterDryPlots(5,FarmingModel.MaxPlotCount,FarmingModel.MaxPlotCount+FarmingModel.IslandPlotCount):farm.WaterDryPlots(3),IslandTask=false,LastIslandTask=island};
        Changed?.Invoke();
    }
    public static bool Valid(HelperProgress p,int day,ExpeditionProgress expedition,bool island=false)=>
        !p.Built?p==default:expedition.Completed>0&&(p.ScheduledDay==0||(long)p.ScheduledDay==(long)day+1)&&
        p.LastWorkedDay>=0&&p.LastWorkedDay<=day&&p.LastWatered>=0&&p.LastWatered<=(p.LastIslandTask?5:3)&&(p.LastWorkedDay>0||p.LastWatered==0)&&(!p.IslandTask||(island&&p.ScheduledDay>0))&&(!p.LastIslandTask||(island&&p.LastWorkedDay>0));
    internal void Restore(HelperProgress p){_state=p;Changed?.Invoke();}
}
