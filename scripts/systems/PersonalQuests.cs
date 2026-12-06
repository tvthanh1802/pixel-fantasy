namespace PixelFantasy.Systems;
public sealed class PersonalQuests
{
    public int Mask {get;private set;}
    public static bool Valid(int mask)=>mask>=0&&(mask&~15)==0;
    internal void Restore(int mask)=>Mask=mask;
    public static (string Title,string Item,int Quantity) Spec(FriendNpc npc)=>npc switch
    {
        FriendNpc.Elara=>("Seeds for the future","moonroot",2),
        FriendNpc.Garrick=>("Tools for tomorrow","wooden_plank",2),
        FriendNpc.Lyra=>("Echoes of Worldseed","mistleaf",2),
        _=>("A lantern for newcomers","wood",3)
    };
    public static string Motivation(FriendNpc npc,bool complete)=> (npc,complete) switch
    {
        (FriendNpc.Elara,false)=>"Help preserve Moonroot for future travellers.",
        (FriendNpc.Elara,true)=>"These Moonroot will keep the seed collection growing.",
        (FriendNpc.Garrick,false)=>"Help me rebuild an old tool with local timber.",
        (FriendNpc.Garrick,true)=>"Together we can keep the old craft alive.",
        (FriendNpc.Lyra,false)=>"Mistleaf will help me study how plants release Aether.",
        (FriendNpc.Lyra,true)=>"Worldseed releases stored Aether gradually, like the living grove.",
        (FriendNpc.Alden,false)=>"Bring wood so I can make another welcoming lantern.",
        (FriendNpc.Alden,true)=>"Another traveller will find a warm welcome here.",
        _=>""
    };
    public bool Complete(FriendNpc npc)=>FriendshipModel.IsKnown(npc)&&(Mask&(1<<(int)npc))!=0;
    public bool CanDeliver(FriendNpc npc,NpcSession session,InventoryModel bag)=>FriendshipModel.IsKnown(npc)&&session!=null&&bag!=null&&!Complete(npc)&&session.State.IsFlowRestored&&session.Friendship.Get(npc).Points>=10&&(npc!=FriendNpc.Lyra||session.Mistwood.Delivered)&&bag.Count(Spec(npc).Item)>=Spec(npc).Quantity&&session.State.CanCredit(10);
    public bool Deliver(FriendNpc npc,NpcSession session,InventoryModel bag)
    {
        if(!CanDeliver(npc,session,bag))return false;
        var spec=Spec(npc);if(!bag.TryConsume(spec.Item,spec.Quantity))return false;
        Mask|=1<<(int)npc;session.State.Credit(10);bag.PublishChanged();session.State.PublishChanged();return true;
    }
}
