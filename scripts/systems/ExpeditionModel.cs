using System;
using Godot;
namespace PixelFantasy.Systems;

public enum ExpeditionRoute { None, Greenwood, AncientMine }
public readonly record struct ExpeditionProgress(ExpeditionRoute Route,int StartedDay,int Completed);
public sealed class ExpeditionModel
{
    private ExpeditionProgress _state;
    public ExpeditionProgress Capture()=>_state;
    public event Action Changed;
    public bool Busy=>_state.Route!=ExpeditionRoute.None;
    public int Completed=>_state.Completed;
    public static int Days(ExpeditionRoute r)=>r switch{ExpeditionRoute.Greenwood=>2,ExpeditionRoute.AncientMine=>3,_=>0};
    public bool Ready(int day)=>Busy&&(long)day-_state.StartedDay>=Days(_state.Route);
    public int Remaining(int day)=>Busy?(int)Math.Clamp((long)_state.StartedDay+Days(_state.Route)-day,0,int.MaxValue):0;
    private static ItemDefinition Item(string id)=>GD.Load<ItemDefinition>($"res://resources/items/{id}.tres");
    public CareResult Launch(ExpeditionRoute route,int day,InventoryModel bag,CartographyModel map)
    {
        if(Busy||Days(route)==0||day<1||day>int.MaxValue-Days(route)||bag==null||map?.Charted!=true||Completed==int.MaxValue)return CareResult.Unavailable;
        bool forest=route==ExpeditionRoute.Greenwood;
        if(!bag.TryConsumePair(forest?"hearth_bread":"jade_tea",1,forest?"wooden_plank":"copper_ingot",1))return CareResult.MissingMaterials;
        _state=_state with{Route=route,StartedDay=day};bag.PublishChanged();Changed?.Invoke();return CareResult.Success;
    }
    public CareResult Collect(int day,InventoryModel bag)
    {
        if(bag==null||!Busy)return CareResult.Unavailable;
        if(!Ready(day))return CareResult.NotReady;
        var before=_state;
        var material=Item(_state.Route==ExpeditionRoute.Greenwood?"wood":"copper_ore");
        _state=new(ExpeditionRoute.None,0,Completed+1);
        if(!bag.TryAddBatch(new ItemStack(Item("waystone_shard"),1),new ItemStack(material,3))){_state=before;return CareResult.BackpackFull;}
        Changed?.Invoke();return CareResult.Success;
    }
    public static bool Valid(ExpeditionProgress p,int day,CartographyProgress chart)=>
        p.Completed>=0&&(p.Route==ExpeditionRoute.None?p.StartedDay==0:Days(p.Route)>0&&p.StartedDay>=1&&p.StartedDay<=day&&p.StartedDay<=int.MaxValue-Days(p.Route)&&p.Completed<int.MaxValue)
        &&(p==default||chart.Charted);
    internal void Restore(ExpeditionProgress p){_state=p;Changed?.Invoke();}
}
