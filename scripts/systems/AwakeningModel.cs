using System;
using System.Numerics;
namespace PixelFantasy.Systems;

public enum AetherStyle { Blade, Bow, Staff }
public readonly record struct AwakeningProgress(bool SunscarOpen, int Trades, int Guilds, bool CityOpen, int Fragments, int GuardianHits, bool Restored, bool Delivered, AetherStyle Style, int GardenLayout=0);
public sealed class AwakeningModel
{
    public AwakeningProgress State {get;private set;}
    public event Action Changed;
    public int TradeCount=>BitOperations.PopCount((uint)State.Trades);
    public int FragmentCount=>BitOperations.PopCount((uint)State.Fragments);
    public static readonly string[] TradeNames={"Moonroot caravan","Sunberry bakery","Winter remedies"};
    public static readonly string[] TradeCosts={"3 moonroot + 1 wood","2 sunberry + 1 wheat flour","2 mistleaf + 1 frostbloom"};
    public static readonly string[] GuildNames={"Verdant Circle","Aether Artisans","Archive Keepers"};
    public static readonly string[] GuildCosts={"3 moonroot + 2 wooden plank","2 aether crystal + 2 stone fitting","2 frostbloom + 2 wooden plank"};
    // Six independent decoration sites; arrangement is reversible and has no collision cost.
    public int GardenAt(int i)=>i is >=0 and <6?(State.GardenLayout>>(i*2))&3:0;
    public bool CycleGarden(int i,bool unlocked)
    {
        if(!unlocked||i<0||i>=6)return false;
        int shift=i*2;Update(State with{GardenLayout=(State.GardenLayout&~(3<<shift))|(((GardenAt(i)+1)%4)<<shift)});return true;
    }
    public bool OpenSunscar(bool archiveDelivered,InventoryModel bag)
    {
        if(State.SunscarOpen)return true;
        if(!archiveDelivered||!bag.TryConsumePair("wooden_plank",3,"stone_fitting",2))return false;
        Update(State with{SunscarOpen=true});bag.PublishChanged();return true;
    }
    public int TradeReward(int i,int season)=>i is >=0 and <3?24+i*8+(season==i+1?8:0):0;
    public bool Trade(int i,FarmingModel farm,InventoryModel bag,NpcModel npc)
    {
        if(i<0||i>2||!State.SunscarOpen||(State.Trades&(1<<i))!=0)return false;
        int reward=TradeReward(i,farm.SeasonIndex);
        if(!npc.CanCredit(reward))return false;
        bool paid=i switch{0=>bag.TryConsumePair("moonroot",3,"wood",1),1=>bag.TryConsumePair("sunberry",2,"wheat_flour",1),_=>bag.TryConsumePair("mistleaf",2,"frostbloom",1)};
        if(!paid)return false;
        npc.Credit(reward);Update(State with{Trades=State.Trades|(1<<i)});bag.PublishChanged();npc.PublishChanged();return true;
    }
    public bool SupportGuild(int i,bool flow,InventoryModel bag,NpcModel npc)
    {
        if(!flow||i<0||i>2||(State.Guilds&(1<<i))!=0||!npc.CanCredit(18))return false;
        bool paid=i switch{0=>bag.TryConsumePair("moonroot",3,"wooden_plank",2),1=>bag.TryConsumePair("aether_crystal",2,"stone_fitting",2),_=>bag.TryConsumePair("frostbloom",2,"wooden_plank",2)};
        if(!paid)return false;
        npc.Credit(18);Update(State with{Guilds=State.Guilds|(1<<i)});bag.PublishChanged();npc.PublishChanged();return true;
    }
    public bool OpenCity(InventoryModel bag)
    {
        if(State.CityOpen)return true;
        if(!State.SunscarOpen||TradeCount<2||!bag.TryConsumePair("stone_fitting",2,"aether_crystal",1))return false;
        Update(State with{CityOpen=true});bag.PublishChanged();return true;
    }
    public bool Discover(int i)
    {
        if(!State.CityOpen||i<0||i>2||(State.Fragments&(1<<i))!=0)return false;
        Update(State with{Fragments=State.Fragments|(1<<i)});return true;
    }
    public bool SelectStyle(AetherStyle style)
    {
        if(!State.CityOpen||!Enum.IsDefined(style))return false;Update(State with{Style=style});return true;
    }
    public float Reach=>State.Style switch{AetherStyle.Blade=>30,AetherStyle.Bow=>70,_=>96};
    public bool Strike(float distance,CombatModel combat)
    {
        if(!State.CityOpen||State.Restored||State.GuardianHits>=6||!float.IsFinite(distance)||distance<0||distance>Reach||!combat.TryAttackAction(State.Style==AetherStyle.Staff))return false;
        Update(State with{GuardianHits=Math.Min(6,State.GuardianHits+(State.Style==AetherStyle.Staff?2:1))});return true;
    }
    public bool RestoreCity(InventoryModel bag)
    {
        if(!State.CityOpen||State.Restored||FragmentCount!=3)return false;
        if(State.GuardianHits<6&&!bag.TryConsumePair("aether_crystal",2,"stone_fitting",2))return false;
        Update(State with{Restored=true});bag.PublishChanged();return true;
    }
    public bool Deliver(NpcModel npc)
    {
        if(!State.Restored||State.Delivered||!npc.CanCredit(40))return false;
        npc.Credit(40);Update(State with{Delivered=true});npc.PublishChanged();return true;
    }
    internal void Restore(AwakeningProgress state)=>Update(state);
    private void Update(AwakeningProgress state){State=state;Changed?.Invoke();}
    public static bool Valid(AwakeningProgress s,bool flow,bool archive)=>
        s.GardenLayout is >=0 and <=4095&&s.Trades is >=0 and <=7&&s.Guilds is >=0 and <=7&&s.Fragments is >=0 and <=7&&s.GuardianHits is >=0 and <=6&&Enum.IsDefined(s.Style)&&
        (s.Guilds==0||flow)&&(!s.SunscarOpen? s.Trades==0&&!s.CityOpen:archive)&&
        (!s.CityOpen?s.Fragments==0&&s.GuardianHits==0&&!s.Restored&&s.Style==AetherStyle.Blade:BitOperations.PopCount((uint)s.Trades)>=2)&&
        (!s.Restored||s.Fragments==7)&&(!s.Delivered||s.Restored);
}
