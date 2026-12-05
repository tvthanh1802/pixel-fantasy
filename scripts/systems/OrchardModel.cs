using System;
using Godot;
namespace PixelFantasy.Systems;

public enum OrchardStage { Empty, Sapling, Blossom, Ripe }
public readonly record struct OrchardTree(int PlantedDay,int HarvestDay);
public readonly record struct OrchardProgress(OrchardTree Tree0,OrchardTree Tree1,OrchardTree Tree2,bool HiveBuilt,int HoneyCharge,int HiveCheckedDay);
public sealed class OrchardModel
{
    public const int TreeCount=3, PlantCoins=8;
    private OrchardProgress _state;
    public OrchardProgress Capture()=>_state;
    public event Action Changed;
    public bool HiveBuilt=>_state.HiveBuilt;
    public bool HoneyReady=>_state.HoneyCharge==2;
    public int HoneyCharge=>_state.HoneyCharge;
    public bool AnyTree=>_state.Tree0.PlantedDay>0||_state.Tree1.PlantedDay>0||_state.Tree2.PlantedDay>0;
    private bool Known(int i)=>i>=0&&i<TreeCount;
    public OrchardTree Tree(int i)=>i switch{0=>_state.Tree0,1=>_state.Tree1,2=>_state.Tree2,_=>default};
    private void Set(int i,OrchardTree tree)=>_state=i switch{0=>_state with{Tree0=tree},1=>_state with{Tree1=tree},2=>_state with{Tree2=tree},_=>_state};
    public OrchardStage Stage(int i,int day)
    {
        var tree=Tree(i);if(tree.PlantedDay==0)return OrchardStage.Empty;
        if(tree.HarvestDay>0)return (long)day-tree.HarvestDay>=3?OrchardStage.Ripe:OrchardStage.Blossom;
        long age=(long)day-tree.PlantedDay;
        return age<3?OrchardStage.Sapling:age<5?OrchardStage.Blossom:OrchardStage.Ripe;
    }
    public TradeResult Plant(int i,FarmingModel farm,InventoryModel bag,NpcModel npc)
    {
        if(!Known(i)||farm?.IslandUnlocked!=true||bag==null||npc==null||Tree(i).PlantedDay>0)return TradeResult.Unavailable;
        if(npc.Coins<PlantCoins)return TradeResult.InsufficientCoins;
        if(!bag.TryConsume("wood",1))return TradeResult.MissingItem;
        npc.Debit(PlantCoins);Set(i,new(farm.Day,0));bag.PublishChanged();npc.PublishChanged();Changed?.Invoke();return TradeResult.Success;
    }
    public CareResult Harvest(int i,FarmingModel farm,InventoryModel bag)
    {
        if(!Known(i)||farm?.IslandUnlocked!=true||bag==null)return CareResult.Unavailable;
        if(Stage(i,farm.Day)!=OrchardStage.Ripe)return CareResult.NotReady;
        var item=GD.Load<ItemDefinition>("res://resources/items/sunpear.tres");
        if(!bag.CanAdd(item,2))return CareResult.BackpackFull;
        Set(i,Tree(i) with{HarvestDay=farm.Day});bag.TryAdd(item,2);Changed?.Invoke();return CareResult.Success;
    }
    public CareResult BuildHive(FarmingModel farm,InventoryModel bag)
    {
        if(HiveBuilt||!AnyTree||farm?.IslandUnlocked!=true||bag==null)return CareResult.Unavailable;
        if(!bag.TryConsumePair("wooden_plank",3,"stone_fitting",1))return CareResult.MissingMaterials;
        _state=_state with{HiveBuilt=true,HiveCheckedDay=farm.Day};bag.PublishChanged();Changed?.Invoke();return CareResult.Success;
    }
    public CareResult CollectHoney(FarmingModel farm,InventoryModel bag)
    {
        if(!HiveBuilt||farm?.IslandUnlocked!=true||bag==null)return CareResult.Unavailable;
        if(!HoneyReady)return CareResult.NotReady;
        var item=GD.Load<ItemDefinition>("res://resources/items/sunhoney.tres");
        if(!bag.CanAdd(item,1))return CareResult.BackpackFull;
        _state=_state with{HoneyCharge=0};bag.TryAdd(item,1);Changed?.Invoke();return CareResult.Success;
    }
    internal void Dawn(FarmingModel farm)
    {
        if(!HiveBuilt||!farm.IslandUnlocked||farm.Day<=_state.HiveCheckedDay)return;
        bool flowers=false;for(int i=0;i<TreeCount;i++)flowers|=Stage(i,farm.Day)==OrchardStage.Blossom;
        _state=_state with{HiveCheckedDay=farm.Day,HoneyCharge=flowers&&farm.Weather!=WeatherKind.Rainy?Math.Min(2,HoneyCharge+1):HoneyCharge};
        Changed?.Invoke();
    }
    public static bool Valid(OrchardProgress p,int day,bool island)
    {
        if(!island)return p==default;
        bool TreeValid(OrchardTree t)=>t.PlantedDay==0?t==default:t.PlantedDay>0&&t.PlantedDay<=day&&(t.HarvestDay==0||(long)t.HarvestDay-t.PlantedDay>=5&&t.HarvestDay<=day);
        return TreeValid(p.Tree0)&&TreeValid(p.Tree1)&&TreeValid(p.Tree2)&&
            (!p.HiveBuilt?p.HoneyCharge==0&&p.HiveCheckedDay==0:(p.Tree0.PlantedDay>0||p.Tree1.PlantedDay>0||p.Tree2.PlantedDay>0)&&p.HiveCheckedDay==day&&p.HoneyCharge>=0&&p.HoneyCharge<=2);
    }
    internal void Restore(OrchardProgress state){_state=state;Changed?.Invoke();}
}
