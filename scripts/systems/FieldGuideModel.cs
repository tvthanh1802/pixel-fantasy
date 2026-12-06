using System;

namespace PixelFantasy.Systems;

public readonly record struct FieldAchievement(string Title,string Hint,int Coins);
public sealed class FieldGuideModel
{
    public const int Count=12,All=(1<<Count)-1;
    private int _claimed;
    private static readonly FieldAchievement[] Specs={
        new("First Flow","Restore the ancient channel.",5),
        new("Cartographer","Chart both survey beacons.",5),
        new("A place of your own","Craft any cottage decoration.",3),
        new("Home artisan","Own all five decorations.",8),
        new("Into the mist","Repair the Mistwood trail.",5),
        new("Echo researcher","Deliver all three echo records.",8),
        new("Sanctuary keeper","Build the living sanctuary.",5),
        new("Water keeper","Build farm irrigation.",5),
        new("Island farmer","Unlock Willow Isle.",5),
        new("Glass gardener","Build the greenhouse.",5),
        new("Beacon keeper","Restore the lighthouse.",8),
        new("Tide guardian","Restore the tide shrine.",8)
    };
    public static FieldAchievement Spec(int i)=>Specs[i];
    public int Capture()=>_claimed;
    public bool Claimed(int i)=>i>=0&&i<Count&&(_claimed&(1<<i))!=0;
    public static bool Completed(int i,SaveData s)=>s!=null&&(i switch{
        0=>s.Quest is FirstFlowStage.FlowRestored or FirstFlowStage.RewardClaimed,
        1=>s.Cartography.Charted,2=>s.Home.Owned!=0,3=>s.Home.Owned==HomeModel.AllOwned,
        4=>s.Mistwood.Opened,5=>s.Mistwood.Delivered,6=>s.Sanctuary.Built,7=>s.IrrigationBuilt,
        8=>s.IslandUnlocked,9=>s.GreenhouseBuilt,10=>s.LighthouseRestored,11=>s.TideShrineRestored,_=>false
    });
    public bool CanClaim(int i,SaveData data,NpcModel npc)=>i>=0&&i<Count&&!Claimed(i)&&Completed(i,data)&&npc!=null&&npc.CanCredit(Specs[i].Coins);
    internal bool Claim(int i,SaveData data,NpcModel npc)
    {
        if(!CanClaim(i,data,npc))return false;
        npc.Credit(Specs[i].Coins);_claimed|=1<<i;npc.PublishChanged();return true;
    }
    public static bool Valid(int claimed,SaveData s)
    {
        if((claimed&~All)!=0)return false;
        for(int i=0;i<Count;i++)if((claimed&(1<<i))!=0&&!Completed(i,s))return false;
        return true;
    }
    internal void Restore(int claimed)=>_claimed=claimed;
}
