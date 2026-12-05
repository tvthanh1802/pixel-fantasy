using System;
using Godot;
namespace PixelFantasy.Systems;

public readonly record struct TeaGardenProgress(bool Built,bool CharmClaimed);
public sealed class TeaGardenModel
{
    private TeaGardenProgress _state;
    public bool Built=>_state.Built;
    public bool CharmClaimed=>_state.CharmClaimed;
    public TeaGardenProgress Capture()=>_state;
    public event Action Changed;
    private static ItemDefinition Item(string id)=>GD.Load<ItemDefinition>($"res://resources/items/{id}.tres");
    public CareResult Build(InventoryModel bag)
    {
        if(Built||bag==null)return CareResult.Unavailable;
        if(!bag.TryConsumePair("wooden_plank",3,"stone_fitting",1))return CareResult.MissingMaterials;
        _state=_state with{Built=true};bag.PublishChanged();Changed?.Invoke();return CareResult.Success;
    }
    public CraftResult Brew(InventoryModel bag,bool commit=true)=>!Built||bag==null?CraftResult.Unavailable:
        bag.Exchange(new[]{new ItemStack(Item("jadeleaf"),1),new ItemStack(Item("wood"),1)},new ItemStack(Item("jade_tea"),1),commit);
    public FriendshipResult Share(FriendNpc npc,int day,InventoryModel bag,FriendshipModel friendship,out int gained)
    {
        gained=0;return Built&&friendship!=null?friendship.ShareTea(npc,day,bag,out gained):FriendshipResult.Unavailable;
    }
    public bool CanClaim(FriendshipModel f)=>Built&&!CharmClaimed&&f.Get(FriendNpc.Elara).LastTeaDay>0&&f.Get(FriendNpc.Garrick).LastTeaDay>0;
    public CareResult Claim(InventoryModel bag,FriendshipModel f)
    {
        if(bag==null||f==null||!CanClaim(f))return CareResult.Unavailable;
        var item=Item("garden_charm");if(!bag.CanAdd(item,1))return CareResult.BackpackFull;
        _state=_state with{CharmClaimed=true};bag.TryAdd(item,1);Changed?.Invoke();return CareResult.Success;
    }
    public static bool Valid(TeaGardenProgress p,FriendshipState e,FriendshipState g)=>
        (!p.CharmClaimed||p.Built&&e.LastTeaDay>0&&g.LastTeaDay>0)&&(p.Built||e.LastTeaDay==0&&g.LastTeaDay==0);
    internal void Restore(TeaGardenProgress p){_state=p;Changed?.Invoke();}
}
