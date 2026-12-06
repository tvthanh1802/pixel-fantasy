using System;

namespace PixelFantasy.Systems;

public enum FriendNpc { Elara, Garrick, Lyra, Alden }
public enum FriendshipResult { Success, AlreadyToday, MissingGift, MaxFriendship, Unavailable }
public readonly record struct FriendshipState(int Points, int LastTalkDay, int LastGiftDay,int LastRequestDay=0,int LastTeaDay=0);
public readonly record struct GiftPreference(string Id, int Points);

public sealed class FriendshipModel
{
    public const int MaxPoints = 100;
    public const int TalkPoints = 2;
    private readonly FriendshipState[] _states = new FriendshipState[4];
    public event Action Changed;

    public static bool IsKnown(FriendNpc npc) => npc is FriendNpc.Elara or FriendNpc.Garrick or FriendNpc.Lyra or FriendNpc.Alden;
    public FriendshipState Get(FriendNpc npc) => IsKnown(npc) ? _states[(int)npc] : default;

    public static string Rank(int points) => points >= 80 ? "Close friend" :
        points >= 50 ? "Trusted friend" : points >= 20 ? "Friend" : "Acquaintance";

    public static GiftPreference[] Gifts(FriendNpc npc) => npc switch
    {
        FriendNpc.Elara => new[] { new GiftPreference("moonroot",8), new GiftPreference("sunberry",12), new GiftPreference("frostbloom",12) },
        FriendNpc.Garrick => new[] { new GiftPreference("wood",4), new GiftPreference("wooden_plank",8), new GiftPreference("stone_fitting",12) },
        FriendNpc.Lyra => new[] {new GiftPreference("stone",4),new GiftPreference("mistleaf",8),new GiftPreference("mistleaf_tea",12)},
        FriendNpc.Alden => new[] {new GiftPreference("wood",4),new GiftPreference("moonroot",8),new GiftPreference("moonroot_stew",12)},
        _ => Array.Empty<GiftPreference>()
    };

    public static string Dialogue(FriendNpc npc, int points) => (npc, Rank(points)) switch
    {
        (FriendNpc.Elara,"Close friend") => "The garden feels more alive with friends tending it together.",
        (FriendNpc.Elara,"Trusted friend") => "You have a careful eye for the small wonders of Greenhaven.",
        (FriendNpc.Elara,"Friend") => "Thank you for helping these plants find their home.",
        (FriendNpc.Elara,_) => "Every seed has a story. Take your time getting to know them.",
        (FriendNpc.Garrick,"Close friend") => "A good village is built one kind deed at a time.",
        (FriendNpc.Garrick,"Trusted friend") => "Your work reminds me why old skills are worth keeping.",
        (FriendNpc.Garrick,"Friend") => "Good to see you again. Have you made something new?",
        (FriendNpc.Lyra,_) => "Worldseed stores Aether slowly; the old network was never meant to drain the land.",
        (FriendNpc.Alden,_) => "Every lantern welcomes a traveller. Our village is built by kindness.",
        _ => "Good tools start with patient hands and sound materials."
    };

    public string ContextDialogue(FriendNpc npc, FarmingModel farm, NpcModel quest, CommunityRequests requests)
    {
        var state=Get(npc);
        if(state.LastGiftDay==farm.Day) return "Your gift brightened my day. Thank you!";
        if(state.LastRequestDay==farm.Day) return "Your help made a real difference in the village.";
        if(npc==FriendNpc.Elara && quest.IsFlowRestored && requests.Status(0)==RequestStatus.Completed)
            return "Our new garden supplies let the channel water two dry plots each morning.";
        if(IsBirthday(npc,farm))return "Today is my birthday. Thank you for visiting!";
        if(LanternFairModel.IsCelebration(farm))return "Meet us at the lantern pavilion this evening.";
        if(quest.IsFlowRestored&&npc==FriendNpc.Elara)return quest.HasNewGarden(farm.Day)
            ? "Our new Moonroot bed grew because the channel flows again."
            : "The water is back! I can prepare new seeds for tomorrow.";
        if(quest.IsFlowRestored&&npc==FriendNpc.Garrick)return "You restored a local mechanism. We can learn from its design.";
        if(quest.IsFlowRestored&&npc==FriendNpc.Lyra)return "The restored channel is evidence of a sustainable local network.";
        if(quest.IsFlowRestored&&npc==FriendNpc.Alden)return "The garden is alive again because you helped.";
        if(farm.SeasonIndex==3&&npc==FriendNpc.Lyra)return "Winter is a good time to compare the old records.";
        if(farm.Weather==WeatherKind.Rainy&&npc==FriendNpc.Lyra)return "Rain keeps the archive quiet.";
        if(farm.Weather==WeatherKind.Rainy&&npc==FriendNpc.Alden)return "Keep warm under the lantern roofs.";
        if(farm.Weather==WeatherKind.Rainy) return npc==FriendNpc.Elara
            ? "Rain gives us time to share stories and plan the next harvest."
            : "A rainy day is perfect for repairing tools.";
        return Dialogue(npc,state.Points);
    }

    // PROVISIONAL ONLY: World Bible v4.1 specifies no birthdays.
    public static (int Season,int Day) Birthday(FriendNpc npc)=>npc switch{FriendNpc.Elara=>(0,6),FriendNpc.Garrick=>(1,8),FriendNpc.Lyra=>(2,5),_=>(3,10)};
    // World Bible v4.1 gives no birthdays; these dates are explicitly provisional.
    public static bool IsBirthday(FriendNpc npc,FarmingModel farm)=>IsKnown(npc)&&Birthday(npc)==(farm.SeasonIndex,farm.DayOfSeason);

    public FriendshipResult PreviewTalk(FriendNpc npc,int day)
    {
        if(!IsKnown(npc)||day<1)return FriendshipResult.Unavailable;
        var state=Get(npc);
        if(state.LastTalkDay>=day)return FriendshipResult.AlreadyToday;
        return state.Points>=MaxPoints?FriendshipResult.MaxFriendship:FriendshipResult.Success;
    }

    public FriendshipResult Talk(FriendNpc npc,int day,out int gained)
    {
        gained=0;var result=PreviewTalk(npc,day);
        if(result!=FriendshipResult.Success)return result;
        var state=Get(npc);gained=Math.Min(TalkPoints,MaxPoints-state.Points);
        _states[(int)npc]=state with { Points=state.Points+gained,LastTalkDay=day };
        Changed?.Invoke();return FriendshipResult.Success;
    }

    public FriendshipResult PreviewGift(FriendNpc npc,int day,InventoryModel bag,string id)
    {
        if(!IsKnown(npc)||day<1||bag is null||Array.FindIndex(Gifts(npc),x=>x.Id==id)<0)return FriendshipResult.Unavailable;
        var state=Get(npc);
        if(state.LastGiftDay>=day)return FriendshipResult.AlreadyToday;
        if(state.Points>=MaxPoints)return FriendshipResult.MaxFriendship;
        return bag.Count(id)>0?FriendshipResult.Success:FriendshipResult.MissingGift;
    }

    public FriendshipResult Give(FriendNpc npc,int day,InventoryModel bag,string id,out int gained)
    {
        gained=0;var result=PreviewGift(npc,day,bag,id);
        if(result!=FriendshipResult.Success)return result;
        var state=Get(npc);var gift=Array.Find(Gifts(npc),x=>x.Id==id);
        int award=Math.Min(gift.Points,MaxPoints-state.Points);
        _states[(int)npc]=state with {Points=state.Points+award,LastGiftDay=day};
        if(!bag.TryRemove(id,1)){_states[(int)npc]=state;return FriendshipResult.MissingGift;}
        gained=award;Changed?.Invoke();return FriendshipResult.Success;
    }

    public FriendshipResult PreviewTea(FriendNpc npc,int day,InventoryModel bag)
    {
        if(!IsKnown(npc)||day<1||bag==null)return FriendshipResult.Unavailable;
        var state=Get(npc);
        if(state.LastTeaDay>=day)return FriendshipResult.AlreadyToday;
        // Sharing tea stays available to close friends, even at the points cap.
        return bag.Count("jade_tea")>0?FriendshipResult.Success:FriendshipResult.MissingGift;
    }
    internal FriendshipResult ShareTea(FriendNpc npc,int day,InventoryModel bag,out int gained)
    {
        gained=0;var result=PreviewTea(npc,day,bag);if(result!=FriendshipResult.Success)return result;
        if(!bag.TryConsume("jade_tea",1))return FriendshipResult.MissingGift;
        var state=Get(npc);gained=Math.Min(6,MaxPoints-state.Points);
        _states[(int)npc]=state with{Points=state.Points+gained,LastTeaDay=day};bag.PublishChanged();Changed?.Invoke();return FriendshipResult.Success;
    }
    internal int CreditRequest(FriendNpc npc,int day,int points)
    {
        var state=Get(npc);int gained=Math.Min(points,MaxPoints-state.Points);
        _states[(int)npc]=state with{Points=state.Points+gained,LastRequestDay=day};
        return gained;
    }
    internal void PublishChanged()=>Changed?.Invoke();

    public static bool Valid(FriendshipState state,int day) =>
        state.Points is >=0 and <=MaxPoints && state.LastTalkDay>=0 && state.LastTalkDay<=day &&
        state.LastGiftDay>=0 && state.LastGiftDay<=day &&
        state.LastRequestDay>=0 && state.LastRequestDay<=day && state.LastTeaDay>=0&&state.LastTeaDay<=day &&
        (state.Points==0 ? state.LastTalkDay==0&&state.LastGiftDay==0&&state.LastRequestDay==0&&state.LastTeaDay==0 : state.LastTalkDay>0||state.LastGiftDay>0||state.LastRequestDay>0||state.LastTeaDay>0);

    internal void Restore(FriendshipState elara,FriendshipState garrick,FriendshipState lyra=default,FriendshipState alden=default)
    {
        _states[0]=elara;_states[1]=garrick;_states[2]=lyra;_states[3]=alden;Changed?.Invoke();
    }
}
