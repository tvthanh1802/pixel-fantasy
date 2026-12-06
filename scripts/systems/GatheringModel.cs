using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

namespace PixelFantasy.Systems;

public enum GatherKind { Wood, Stone, Copper, Aether, Mooncap, Tideflower }
public enum GatherResult { Success, Recovering, BackpackFull, Unavailable }
public sealed record GatherStamp(string Id, int Day);

// A finite catalogue and absolute-day stamps prevent duplication on scene reentry.
public sealed class GatheringModel
{
    public const string AxeId="field_axe", PickaxeId="field_pickaxe", CopperPickaxeId="copper_pickaxe";
    private static readonly Dictionary<string,GatherKind> Sites=new()
    {
        ["greenhaven/deadwood"]=GatherKind.Wood, ["greenhaven/slate"]=GatherKind.Stone,
        ["greenwood/deadwood"]=GatherKind.Wood, ["greenwood/slate"]=GatherKind.Stone,
        ["ancientmine/copper1"]=GatherKind.Copper, ["ancientmine/copper2"]=GatherKind.Copper,
        ["ancientmine/aether"]=GatherKind.Aether, ["farmisland/mooncap"]=GatherKind.Mooncap, ["farmisland/crystal"]=GatherKind.Aether, ["farmisland/tideflower"]=GatherKind.Tideflower
    };
    private readonly Dictionary<string,int> _last=new();
    private readonly InventoryModel _bag;
    public event Action GatherSucceeded;
    internal Func<int> ResourceBonus {get;set;}
    public GatheringModel(InventoryModel bag)=>_bag=bag;
    public static bool TryKind(string id,out GatherKind kind) => Sites.TryGetValue(id??"",out kind);
    public static int RecoveryDays(GatherKind kind)=>kind switch {GatherKind.Wood=>2,GatherKind.Mooncap=>2,GatherKind.Tideflower=>3,GatherKind.Aether=>4,_=>3};
    public static string ItemId(GatherKind kind)=>kind switch {GatherKind.Wood=>"wood",GatherKind.Copper=>"copper_ore",GatherKind.Aether=>"aether_crystal",GatherKind.Mooncap=>"mooncap",GatherKind.Tideflower=>"tideflower",_=>"stone"};
    public static string SiteName(GatherKind kind)=>kind switch {GatherKind.Wood=>"Deadwood",GatherKind.Stone=>"Slate deposit",GatherKind.Copper=>"Copper vein",GatherKind.Mooncap=>"Mooncap patch",GatherKind.Tideflower=>"Tideflower",_=>"Aether crystal vein"};
    public static string ToolId(GatherKind kind)=>kind==GatherKind.Wood?AxeId:PickaxeId;
    public int Yield(GatherKind kind)=>kind==GatherKind.Mooncap?2:kind==GatherKind.Tideflower?1:(kind!=GatherKind.Wood&&_bag.Count(CopperPickaxeId)>0?4:_bag.Count(ToolId(kind))>0?3:1)+Math.Clamp(ResourceBonus?.Invoke()??0,0,2);
    public int Remaining(string id,int day)
    {
        if(day<1||!TryKind(id,out var kind))return -1;
        return _last.TryGetValue(id,out int last)?(int)Math.Clamp((long)last+RecoveryDays(kind)-day,0,RecoveryDays(kind)):0;
    }
    public GatherResult Gather(string id,int day,out int quantity,FarmingModel farm=null)
    {
        quantity=0;
        if(day<1||!TryKind(id,out var kind)||(id.StartsWith("farmisland/")&&(farm?.IslandUnlocked!=true||farm.Day!=day))||(kind==GatherKind.Tideflower&&farm?.TideShrineRestored!=true))return GatherResult.Unavailable;
        if(Remaining(id,day)>0)return GatherResult.Recovering;
        var item=GD.Load<ItemDefinition>($"res://resources/items/{ItemId(kind)}.tres");
        int count=Yield(kind);
        if(!_bag.CanAdd(item,count))return GatherResult.BackpackFull;
        // Set stamp before inventory events can observe or reenter the operation.
        bool had=_last.TryGetValue(id,out int previous);
        _last[id]=day;
        if(!_bag.TryAdd(item,count))
        {
            if(had)_last[id]=previous;else _last.Remove(id);
            return GatherResult.BackpackFull;
        }
        quantity=count;GatherSucceeded?.Invoke();return GatherResult.Success;
    }
    internal GatherStamp[] Capture()=>_last.OrderBy(p=>p.Key,StringComparer.Ordinal).Select(p=>new GatherStamp(p.Key,p.Value)).ToArray();
    internal void Restore(GatherStamp[] stamps)
    {
        _last.Clear();foreach(var stamp in stamps)_last.Add(stamp.Id,stamp.Day);
    }
    internal static bool Validate(GatherStamp[] stamps,int day)=>stamps is not null&&stamps.Length<=Sites.Count&&
        stamps.All(s=>s is not null&&TryKind(s.Id,out _)&&s.Day>=1&&s.Day<=day)&&
        stamps.Select(s=>s.Id).Distinct(StringComparer.Ordinal).Count()==stamps.Length;
}
