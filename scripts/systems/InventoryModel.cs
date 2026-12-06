using System;

namespace PixelFantasy.Systems;

public readonly record struct ItemStack(ItemDefinition Item, int Quantity);

// Single authority for slot contents; every failed operation leaves both inventories unchanged.
public sealed class InventoryModel
{
    private readonly ItemStack?[] _slots;
    public event Action Changed;
    public int Capacity => _slots.Length;

    public InventoryModel(int capacity)
    {
        if (capacity <= 0) throw new ArgumentOutOfRangeException(nameof(capacity));
        _slots = new ItemStack?[capacity];
    }

    internal void RestoreSlots(ItemStack?[] slots)
    {
        Array.Copy(slots, _slots, Capacity);
        Changed?.Invoke();
    }

    public ItemStack? GetSlot(int index) => ValidIndex(index) ? _slots[index] : null;

    public int Count(string itemId)
    {
        int total = 0;
        foreach (ItemStack? slot in _slots)
            if (slot is ItemStack stack && stack.Item.Id == itemId) total += stack.Quantity;
        return total;
    }

    public bool CanAdd(ItemDefinition item, int quantity)
    {
        if (item is null || string.IsNullOrWhiteSpace(item.Id) || item.MaxStack < 1 || quantity <= 0) return false;
        long available = 0;
        foreach (ItemStack? slot in _slots)
        {
            if (slot is null) available += item.MaxStack;
            else if (slot.Value.Item.Id == item.Id)
            {
                if (slot.Value.Item.MaxStack != item.MaxStack) return false;
                available += item.MaxStack - slot.Value.Quantity;
            }
        }
        return available >= quantity;
    }

    public bool TryAdd(ItemDefinition item, int quantity)
    {
        if (!CanAdd(item, quantity)) return false;
        AddUnchecked(item, quantity);
        Changed?.Invoke();
        return true;
    }

    // Commit a multi-item reward together or roll back every mutation.
    public bool TryAddBatch(params ItemStack[] rewards)
    {
        if (rewards is null || rewards.Length == 0) return false;
        ItemStack?[] snapshot = (ItemStack?[])_slots.Clone();
        foreach (ItemStack reward in rewards)
        {
            if (!CanAdd(reward.Item, reward.Quantity))
            {
                Array.Copy(snapshot, _slots, Capacity);
                return false;
            }
            AddUnchecked(reward.Item, reward.Quantity);
        }
        Changed?.Invoke();
        return true;
    }

    // A batch is a single transaction, never a partially completed series of crafts.
    internal CraftResult ExchangeBatch(ItemStack[] costs, ItemStack output, int quantity, bool commit)
    {
        if (quantity is < 1 or > 99) return CraftResult.Unavailable;
        var scaled = Array.ConvertAll(costs, cost => new ItemStack(cost.Item, checked(cost.Quantity * quantity)));
        return Exchange(scaled, new ItemStack(output.Item, checked(output.Quantity * quantity)), commit);
    }

    // Simulate removal and output insertion on a private copy. Publish exactly once on commit.
    internal CraftResult Exchange(ItemStack[] costs, ItemStack output, bool commit,bool notify=true)
    {
        if (costs is null || costs.Length == 0 || output.Item is null || output.Quantity <= 0)
            return CraftResult.Unavailable;
        var trial = new InventoryModel(Capacity);
        Array.Copy(_slots, trial._slots, Capacity);
        foreach (ItemStack cost in costs)
            if (cost.Item is null || !trial.TryRemove(cost.Item.Id, cost.Quantity))
                return CraftResult.MissingMaterials;
        if (!trial.TryAdd(output.Item, output.Quantity)) return CraftResult.BackpackFull;
        if (commit)
        {
            Array.Copy(trial._slots, _slots, Capacity);
            if(notify)Changed?.Invoke();
        }
        return CraftResult.Success;
    }

    // Internal cross-model purchase: preflight both costs, then mutate without
    // notification so the owning purchase can commit coins/tier before observers run.
    internal bool TryConsumePair(string first,int firstCount,string second,int secondCount)
    {
        if(string.IsNullOrWhiteSpace(first)||string.IsNullOrWhiteSpace(second)||first==second||
            firstCount<=0||secondCount<=0||Count(first)<firstCount||Count(second)<secondCount)return false;
        for(int i=0;i<Capacity;i++)
        {
            if(_slots[i] is not ItemStack stack)continue;
            if(stack.Item.Id==first&&firstCount>0){int n=Math.Min(firstCount,stack.Quantity);RemoveUnchecked(i,stack,n);firstCount-=n;}
            else if(stack.Item.Id==second&&secondCount>0){int n=Math.Min(secondCount,stack.Quantity);RemoveUnchecked(i,stack,n);secondCount-=n;}
        }
        return true;
    }
    internal void PublishChanged()=>Changed?.Invoke();

    public bool TryRemove(string itemId, int quantity)
    {
        if(!TryConsume(itemId,quantity))return false;
        Changed?.Invoke();return true;
    }

    internal bool TryConsume(string itemId, int quantity)
    {
        if (string.IsNullOrWhiteSpace(itemId) || quantity <= 0 || Count(itemId) < quantity) return false;
        for (int i = 0; i < Capacity && quantity > 0; i++)
        {
            if (_slots[i] is not ItemStack stack || stack.Item.Id != itemId) continue;
            int removed = Math.Min(quantity, stack.Quantity);
            RemoveUnchecked(i, stack, removed);
            quantity -= removed;
        }
        return true;
    }

    public bool TryRemoveAt(int index, int quantity)
    {
        if (!ValidIndex(index) || _slots[index] is not ItemStack stack ||
            quantity <= 0 || quantity > stack.Quantity) return false;
        RemoveUnchecked(index, stack, quantity);
        Changed?.Invoke();
        return true;
    }

    public bool TryTransferTo(int index, InventoryModel destination, int quantity)
    {
        if (destination is null || ReferenceEquals(this, destination) || !ValidIndex(index) ||
            _slots[index] is not ItemStack stack || quantity <= 0 || quantity > stack.Quantity ||
            !destination.CanAdd(stack.Item, quantity)) return false;
        // Finish both mutations before publishing any event.
        destination.AddUnchecked(stack.Item, quantity);
        RemoveUnchecked(index, stack, quantity);
        Changed?.Invoke();
        destination.Changed?.Invoke();
        return true;
    }

    public int TransferMatchingTo(InventoryModel destination, int keepFirst = 0, Func<string,bool> allow=null)
    {
        if (destination == null || ReferenceEquals(this,destination) || keepFirst < 0 || keepFirst > Capacity) return 0;
        int moved = 0;
        for (int i = keepFirst; i < Capacity; i++)
        {
            if (_slots[i] is not ItemStack stack || destination.Count(stack.Item.Id) == 0 || allow?.Invoke(stack.Item.Id)==false) continue;
            int amount = stack.Quantity;
            while (amount > 0 && !destination.CanAdd(stack.Item,amount)) amount--;
            if (amount == 0) continue;
            destination.AddUnchecked(stack.Item,amount);
            RemoveUnchecked(i,stack,amount);
            moved += amount;
        }
        if (moved > 0) { Changed?.Invoke(); destination.Changed?.Invoke(); }
        return moved;
    }

    // Move to an explicit slot, merge as much as fits, or swap different stacks.
    // Validate before changing either inventory; observers see the committed pair.
    public bool CanMoveToSlot(int source, InventoryModel destination, int target)
    {
        if(destination==null||!ValidIndex(source)||!destination.ValidIndex(target)||
            (ReferenceEquals(this,destination)&&source==target)||_slots[source] is not ItemStack from)return false;
        if(destination._slots[target] is not ItemStack to)return true;
        return from.Item.Id!=to.Item.Id||
            (from.Item.MaxStack==to.Item.MaxStack&&to.Quantity<to.Item.MaxStack);
    }

    public bool TryMoveToSlot(int source,InventoryModel destination,int target)
    {
        if(!CanMoveToSlot(source,destination,target))return false;
        ItemStack from=_slots[source].Value;
        if(destination._slots[target] is ItemStack to&&from.Item.Id==to.Item.Id)
        {
            int moved=Math.Min(from.Quantity,to.Item.MaxStack-to.Quantity);
            destination._slots[target]=new ItemStack(to.Item,to.Quantity+moved);
            RemoveUnchecked(source,from,moved);
        }
        else
        {
            _slots[source]=destination._slots[target];
            destination._slots[target]=from;
        }
        Changed?.Invoke();
        if(!ReferenceEquals(this,destination))destination.Changed?.Invoke();
        return true;
    }

    // Compact and sort by stable ID, preserving the first N slots (hotbar).
    public bool Sort(int keepFirst=0, Func<ItemDefinition,int> category=null)
    {
        if(keepFirst<0||keepFirst>Capacity)return false;
        var groups=new System.Collections.Generic.SortedDictionary<string,(ItemDefinition Item,int Quantity)>(StringComparer.Ordinal);
        for(int i=keepFirst;i<Capacity;i++)if(_slots[i] is ItemStack stack)
        {
            if(groups.TryGetValue(stack.Item.Id,out var group))
            {
                if(group.Item.MaxStack!=stack.Item.MaxStack)return false;
                groups[stack.Item.Id]=(group.Item,group.Quantity+stack.Quantity);
            }
            else groups.Add(stack.Item.Id,(stack.Item,stack.Quantity));
        }
        int index=keepFirst;
        var next=(ItemStack?[])_slots.Clone();Array.Clear(next,keepFirst,Capacity-keepFirst);
        foreach(var entry in System.Linq.Enumerable.OrderBy(groups.Values,e=>category?.Invoke(e.Item)??0))
        {
            int remain=entry.Quantity;
            while(remain>0){if(index>=Capacity)return false;int n=Math.Min(remain,entry.Item.MaxStack);next[index++]=new(entry.Item,n);remain-=n;}
        }
        Array.Copy(next,_slots,Capacity);Changed?.Invoke();return true;
    }
    // Explicit split, never swaps or overfills the target.
    public bool TrySplit(int source, InventoryModel destination, int target, int quantity)
    {
        if(destination==null||!ValidIndex(source)||!destination.ValidIndex(target)||(ReferenceEquals(this,destination)&&source==target)||
           _slots[source] is not ItemStack from||quantity<=0||quantity>=from.Quantity)return false;
        if(destination._slots[target] is ItemStack to)
        {
            if(to.Item.Id!=from.Item.Id||to.Item.MaxStack!=from.Item.MaxStack||quantity>to.Item.MaxStack-to.Quantity)return false;
            destination._slots[target]=new(to.Item,to.Quantity+quantity);
        }
        else destination._slots[target]=new(from.Item,quantity);
        RemoveUnchecked(source,from,quantity);
        Changed?.Invoke();if(!ReferenceEquals(this,destination))destination.Changed?.Invoke();return true;
    }
    public bool Swap(int a,int b)
    {
        if(!ValidIndex(a)||!ValidIndex(b)||a==b)return false;
        (_slots[a],_slots[b])=(_slots[b],_slots[a]);Changed?.Invoke();return true;
    }
    private bool ValidIndex(int index) => index >= 0 && index < Capacity;

    private void AddUnchecked(ItemDefinition item, int quantity)
    {
        for (int i = 0; i < Capacity && quantity > 0; i++)
        {
            if (_slots[i] is not ItemStack stack || stack.Item.Id != item.Id) continue;
            int added = Math.Min(quantity, item.MaxStack - stack.Quantity);
            _slots[i] = new ItemStack(stack.Item, stack.Quantity + added);
            quantity -= added;
        }
        for (int i = 0; i < Capacity && quantity > 0; i++)
        {
            if (_slots[i] is not null) continue;
            int added = Math.Min(quantity, item.MaxStack);
            _slots[i] = new ItemStack(item, added);
            quantity -= added;
        }
    }

    private void RemoveUnchecked(int index, ItemStack stack, int quantity)
    {
        int remaining = stack.Quantity - quantity;
        _slots[index] = remaining == 0 ? null : new ItemStack(stack.Item, remaining);
    }
}
