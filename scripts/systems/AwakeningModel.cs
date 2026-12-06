using System;
using System.Numerics;
namespace PixelFantasy.Systems;

public enum AetherStyle { Blade, Bow, Staff }
public readonly record struct AwakeningProgress(bool SunscarOpen, int Trades, int Guilds, bool CityOpen, int Fragments, int GuardianHits, bool Restored, bool Delivered, AetherStyle Style, int GardenLayout=0, int BladeRank=0, int BowRank=0, int StaffRank=0, bool VaultOpen=false, int VaultHits=0, bool VaultLoot=false, bool SkyOpen=false, bool SkyRestored=false, bool MeadowOwned=false, int MeadowLayout=0, int MeadowRotation=0, int MeadowRewardDay=0);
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
    public const int MeadowPrice = 45;
    public bool BuyMeadow(bool farmstead, InventoryModel bag, NpcModel npc)
    {
        if (!farmstead || State.MeadowOwned || bag == null || npc == null || npc.Coins < MeadowPrice ||
            !bag.TryConsumePair("wooden_plank", 3, "stone_fitting", 2)) return false;
        npc.Debit(MeadowPrice);
        Update(State with { MeadowOwned = true });
        bag.PublishChanged(); npc.PublishChanged();
        return true;
    }
    // Eight grid cells, four structures maximum. Low bits retain the V7.0 layout.
    public const int MeadowCells = 8, MeadowCapacity = 4;
    private (int Layout, int Rotation)? _meadowUndo;
    public bool CanUndoMeadow => _meadowUndo.HasValue;
    public int MeadowCount => CountMeadow(State.MeadowLayout);
    private static int CountMeadow(int layout)
    {
        int count=0;
        for(int i=0;i<MeadowCells;i++) if(((layout>>(2*i))&3)!=0)count++;
        return count;
    }
    private void EditMeadow(int layout,int rotation)
    {
        _meadowUndo=(State.MeadowLayout,State.MeadowRotation);
        Update(State with {MeadowLayout=layout,MeadowRotation=rotation});
    }
    public bool UndoMeadow(Func<int,bool> clear)
    {
        if(!State.MeadowOwned||_meadowUndo is not { } old||clear==null)return false;
        for(int i=0;i<MeadowCells;i++)
            if(((old.Layout>>(2*i))&3)!=0 && (((old.Layout>>(2*i))&3)!=MeadowAt(i)||((old.Rotation>>i)&1)!=MeadowFacing(i)) && !clear(i))return false;
        _meadowUndo=null;
        Update(State with {MeadowLayout=old.Layout,MeadowRotation=old.Rotation});
        return true;
    }
    public bool CanPlaceMeadow(int slot,int kind,bool clear) =>
        State.MeadowOwned && slot>=0 && slot<MeadowCells && kind>=1 && kind<=3 && clear &&
        MeadowAt(slot)==0 && MeadowCount<MeadowCapacity;
    public int MeadowAt(int slot) => slot is >= 0 and < MeadowCells ? (State.MeadowLayout >> (slot * 2)) & 3 : 0;
    public int MeadowFacing(int slot) => slot is >= 0 and < MeadowCells ? (State.MeadowRotation >> slot) & 1 : 0;
    public bool SetMeadow(int slot, int kind, bool clear)
    {
        if (!State.MeadowOwned || slot is < 0 or >= MeadowCells || kind is < 0 or > 3 || (kind != 0 && !CanPlaceMeadow(slot,kind,clear)) || (kind == 0 && MeadowAt(slot)==0)) return false;
        int shift = slot * 2;
        EditMeadow((State.MeadowLayout & ~(3 << shift)) | (kind << shift), State.MeadowRotation & ~(1 << slot));
        return true;
    }
    public bool RotateMeadow(int slot, bool clear)
    {
        if (!State.MeadowOwned || !clear || MeadowAt(slot) != 1) return false;
        EditMeadow(State.MeadowLayout,State.MeadowRotation ^ (1 << slot)); return true;
    }
    public bool MoveMeadow(int from, int to, bool clear)
    {
        if (!State.MeadowOwned || !clear || from is < 0 or >= MeadowCells || to is < 0 or >= MeadowCells || from == to ||
            MeadowAt(from) == 0 || MeadowAt(to) != 0) return false;
        int layout = (State.MeadowLayout & ~(3 << (from * 2))) | (MeadowAt(from) << (to * 2));
        int rotation = (State.MeadowRotation & ~(1 << from)) | (MeadowFacing(from) << to);
        EditMeadow(layout,rotation); return true;
    }
    public bool GatherMeadow(FarmingModel farm, InventoryModel bag, ItemDefinition honey, ItemDefinition herb)
    {
        if (!State.MeadowOwned || farm.Day <= State.MeadowRewardDay || farm.SeasonIndex == 3 || farm.Weather == WeatherKind.Rainy) return false;
        int flowers = 0, herbs = 0;
        for (int i = 0; i < MeadowCells; i++) { if (MeadowAt(i) == 2) flowers++; if (MeadowAt(i) == 3) herbs++; }
        if (flowers < 2 && herbs < 2) return false;
        var item = flowers >= herbs ? honey : herb;
        if (item == null || !bag.CanAdd(item, 1)) return false;
        State = State with { MeadowRewardDay = farm.Day };
        bag.TryAdd(item, 1); Changed?.Invoke(); return true;
    }
    public static bool ValidMeadow(AwakeningProgress s)
    {
        if (!s.MeadowOwned) return s.MeadowLayout == 0 && s.MeadowRotation == 0 && s.MeadowRewardDay == 0;
        if (s.MeadowRewardDay < 0 || s.MeadowLayout is < 0 or > 65535 || s.MeadowRotation is < 0 or > 255 || CountMeadow(s.MeadowLayout)>MeadowCapacity) return false;
        for (int i = 0; i < MeadowCells; i++)
            if ((s.MeadowRotation & (1 << i)) != 0 && ((s.MeadowLayout >> (i * 2)) & 3) != 1) return false;
        return true;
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
    public bool Strike(float distance,CombatModel combat,bool charged=false)
    {
        var style=State.Style;
        return BeginCityAttack(distance,combat,charged)&&ResolveCityHit(style,charged);
    }
    public bool BeginCityAttack(float distance,CombatModel combat,bool charged=false)
    {
        return State.CityOpen&&!State.Restored&&State.GuardianHits<6&&float.IsFinite(distance)&&distance>=0&&distance<=Reach&&combat.TryAttackAction(State.Style==AetherStyle.Staff,State.Style,charged);
    }
    public bool ResolveCityHit(AetherStyle style,bool charged=false)
    {
        if(!State.CityOpen||State.Restored||State.GuardianHits>=6||!Enum.IsDefined(style))return false;
        Update(State with{GuardianHits=Math.Min(6,State.GuardianHits+(style==AetherStyle.Staff?2:1)+(charged?1:0))});return true;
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
    public int Rank(AetherStyle style)=>style switch{AetherStyle.Blade=>State.BladeRank,AetherStyle.Bow=>State.BowRank,AetherStyle.Staff=>State.StaffRank,_=>0};
    public int UpgradeCost(AetherStyle style)=>Rank(style)+1;
    public bool Forge(AetherStyle style,InventoryModel bag)
    {
        if(!State.Delivered||!Enum.IsDefined(style)||Rank(style)>=3)return false;
        int cost=UpgradeCost(style);
        if(!bag.TryConsumePair("aether_crystal",cost,"stone_fitting",cost))return false;
        Update(style switch{AetherStyle.Blade=>State with{BladeRank=cost},AetherStyle.Bow=>State with{BowRank=cost},_=>State with{StaffRank=cost}});
        bag.PublishChanged();return true;
    }
    public bool OpenVault()=>State.VaultOpen||(State.Delivered&&SetVaultOpen());
    private bool SetVaultOpen(){Update(State with{VaultOpen=true});return true;}
    public const int VaultMaxHits=12;
    public float VaultReach=>Reach+Rank(State.Style)*8;
    public bool CanVaultAttack=>State.VaultOpen&&State.VaultHits<VaultMaxHits;
    public bool BeginVaultAttack(float range,CombatModel combat,bool skill=false,bool charged=false)
    {
        return CanVaultAttack&&float.IsFinite(range)&&range>=0&&range<=VaultReach&&(!skill||Rank(State.Style)>0)&&combat.TryAttackAction(skill||State.Style==AetherStyle.Staff,State.Style,charged);
    }
    public bool ResolveVaultHit(AetherStyle style,bool skill,bool charged=false)
    {
        if(!CanVaultAttack||!Enum.IsDefined(style))return false;
        int damage=1+(Rank(style)>=2?1:0)+(skill?1:0)+(charged?1:0);
        Update(State with{VaultHits=Math.Min(VaultMaxHits,State.VaultHits+damage)});return true;
    }
    public bool ClaimVault(InventoryModel bag,ItemDefinition crystal,ItemDefinition fitting)
    {
        if(!State.VaultOpen||State.VaultHits<VaultMaxHits||State.VaultLoot||bag==null||crystal?.Id!="aether_crystal"||fitting?.Id!="stone_fitting")return false;
        var before=State;State=State with{VaultLoot=true};
        if(!bag.TryAddBatch(new ItemStack(crystal,4),new ItemStack(fitting,3))){State=before;return false;}
        Changed?.Invoke();return true;
    }
    public bool OpenSky(InventoryModel bag)
    {
        if(State.SkyOpen)return true;
        if(!State.VaultLoot||!bag.TryConsumePair("wooden_plank",3,"aether_crystal",2))return false;
        Update(State with{SkyOpen=true});bag.PublishChanged();return true;
    }
    public bool RestoreSky(NpcModel npc)
    {
        if(!State.SkyOpen||State.SkyRestored||!npc.CanCredit(65))return false;
        npc.Credit(65);Update(State with{SkyRestored=true});npc.PublishChanged();return true;
    }
    internal void Restore(AwakeningProgress state){_meadowUndo=null;Update(state);}
    private void Update(AwakeningProgress state){State=state;Changed?.Invoke();}
    public static bool Valid(AwakeningProgress s,bool flow,bool archive)=>
        ValidMeadow(s)&&s.GardenLayout is >=0 and <=4095&&s.Trades is >=0 and <=7&&s.Guilds is >=0 and <=7&&s.Fragments is >=0 and <=7&&s.GuardianHits is >=0 and <=6&&Enum.IsDefined(s.Style)&&
        (s.Guilds==0||flow)&&(!s.SunscarOpen? s.Trades==0&&!s.CityOpen:archive)&&
        (!s.CityOpen?s.Fragments==0&&s.GuardianHits==0&&!s.Restored&&s.Style==AetherStyle.Blade:BitOperations.PopCount((uint)s.Trades)>=2)&&
        (!s.Restored||s.Fragments==7)&&(!s.Delivered||s.Restored)&&
        s.BladeRank is >=0 and <=3&&s.BowRank is >=0 and <=3&&s.StaffRank is >=0 and <=3&&
        (s.Delivered||(s.BladeRank==0&&s.BowRank==0&&s.StaffRank==0&&!s.VaultOpen))&&
        s.VaultHits is >=0 and <=VaultMaxHits&&(s.VaultOpen||s.VaultHits==0)&&
        (!s.VaultLoot||s.VaultOpen&&s.VaultHits==VaultMaxHits)&&(!s.SkyOpen||s.VaultLoot)&&(!s.SkyRestored||s.SkyOpen);
}
