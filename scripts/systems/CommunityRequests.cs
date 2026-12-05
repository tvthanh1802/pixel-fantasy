using System;

namespace PixelFantasy.Systems;

public enum RequestStatus { Available, Accepted, Completed }
public enum RequestResult { Success, Unavailable, NotAccepted, MissingItems, CoinLimit }
public readonly record struct RequestProgress(RequestStatus Garden, RequestStatus Lumber, RequestStatus Workshop);
public readonly record struct RequestSpec(string Title, FriendNpc Npc, string Item, int Quantity, int Coins, int Friendship);

// One-time optional village requests. Stable indices are part of the save contract.
public sealed class CommunityRequests
{
    private static readonly RequestSpec[] Specs =
    {
        new("Garden supplies",FriendNpc.Elara,"moonroot",2,16,6),
        new("Timber for repairs",FriendNpc.Garrick,"wood",3,9,5),
        new("Workshop fittings",FriendNpc.Garrick,"stone_fitting",2,14,8)
    };
    public static int Count=>Specs.Length;
    public static RequestSpec Spec(int index)=>Specs[index];
    private RequestProgress _progress;
    public event Action Changed;
    public RequestProgress Capture()=>_progress;
    public RequestStatus Status(int index)=>index switch {0=>_progress.Garden,1=>_progress.Lumber,2=>_progress.Workshop,_=>throw new ArgumentOutOfRangeException(nameof(index))};
    private static bool Known(int index)=>index>=0&&index<Count;
    private void Set(int index,RequestStatus status)=>_progress=index switch
    {
        0=>_progress with{Garden=status},1=>_progress with{Lumber=status},2=>_progress with{Workshop=status},_=>_progress
    };
    public bool Accept(int index)
    {
        if(!Known(index)||Status(index)!=RequestStatus.Available)return false;
        Set(index,RequestStatus.Accepted);Changed?.Invoke();return true;
    }
    public RequestResult Preview(int index,int day,InventoryModel bag,NpcModel npc,FriendshipModel friends)
    {
        if(!Known(index)||day<1||bag is null||npc is null||friends is null)return RequestResult.Unavailable;
        if(Status(index)!=RequestStatus.Accepted)return RequestResult.NotAccepted;
        var spec=Spec(index);
        if(!npc.CanCredit(spec.Coins))return RequestResult.CoinLimit;
        return bag.Count(spec.Item)>=spec.Quantity?RequestResult.Success:RequestResult.MissingItems;
    }
    public RequestResult Complete(int index,int day,InventoryModel bag,NpcModel npc,FriendshipModel friends,out int gained)
    {
        gained=0;
        var result=Preview(index,day,bag,npc,friends);
        if(result!=RequestResult.Success)return result;
        var spec=Spec(index);
        if(!bag.TryConsume(spec.Item,spec.Quantity))return RequestResult.MissingItems;
        Set(index,RequestStatus.Completed);
        npc.Credit(spec.Coins);
        gained=friends.CreditRequest(spec.Npc,day,spec.Friendship);
        // All four models are committed before observers receive any notification.
        bag.PublishChanged();npc.PublishChanged();friends.PublishChanged();Changed?.Invoke();
        return RequestResult.Success;
    }
    public static bool Valid(RequestProgress progress,FriendshipState elara,FriendshipState garrick)
    {
        if(!Enum.IsDefined(progress.Garden)||!Enum.IsDefined(progress.Lumber)||!Enum.IsDefined(progress.Workshop))return false;
        return (progress.Garden==RequestStatus.Completed)==(elara.LastRequestDay>0)&&
            (progress.Lumber==RequestStatus.Completed||progress.Workshop==RequestStatus.Completed)==(garrick.LastRequestDay>0);
    }
    internal void Restore(RequestProgress progress){_progress=progress;Changed?.Invoke();}
}
