using Godot;
using PixelFantasy.Systems;
using L=PixelFantasy.Systems.LocaleText;
namespace PixelFantasy.UI;
public partial class InventoryHud
{
    private void OnSlotPressed(int index, bool chest)
    {
        if (!IsOpen) return;
        if(Input.IsKeyPressed(Key.Ctrl)){var item=(chest?_session.Chest:_session.Bag).GetSlot(index);if(item.HasValue){_session.Management.Toggle(item.Value.Item.Id);Refresh();}return;}
        if (!ChestOpen) { Select(index); return; }
        if(!chest&&index<8&&_hotbarLocked)return;
        InventoryModel source = chest ? _session.Chest : _session.Bag;
        InventoryModel destination = chest ? _session.Bag : _session.Chest;
        if (source.GetSlot(index) is not ItemStack stack) return;
        int quantity = _halfTransfer ? (stack.Quantity+1)/2 : stack.Quantity;
        Notify(source.TryTransferTo(index, destination, quantity)
            ? L.F(chest?"Taken: {0} x{1}":"Stored: {0} x{1}",L.T(stack.Item.DisplayName),quantity)
            : "Destination is full");
    }

    private Button SmallButton(Control parent,string name,int x,int y,int width,string text,System.Action action)
    {
        var button=new Button{Name=name,Position=new Vector2(x,y),Size=new Vector2(width,26),Text=text,TextOverrunBehavior=TextServer.OverrunBehavior.TrimEllipsis,FocusMode=Control.FocusModeEnum.All};
        button.AddThemeFontSizeOverride("font_size",11);parent.AddChild(button);button.Pressed+=action;return button;
    }
    public bool SplitSelected()
    {
        if(!IsOpen||ChestOpen||(_selectedIndex<8&&_hotbarLocked)||_session.Bag.GetSlot(_selectedIndex) is not ItemStack stack||stack.Quantity<2)return false;
        for(int i=8;i<_session.Bag.Capacity;i++)if(_session.Bag.GetSlot(i)==null)
        { _dragToken=0;return _session.Bag.TrySplit(_selectedIndex,_session.Bag,i,stack.Quantity/2); }
        Notify("Destination is full");return false;
    }
    private void SortInventory(bool chest)
    {
        _dragToken=0;_hovered=null;
        var model=chest?_session.Chest:_session.Bag;
        string id=SelectedItem?.Id;
        if(!model.Sort(chest?0:8,item=>(int)ItemPresentation.Category(item.Id)))return;
        if(!chest&&_selectedIndex>=8){for(int i=8;i<model.Capacity;i++)if(model.GetSlot(i)?.Item.Id==id){_bagPage=i/PageSize;Select(i);return;}_bagPage=0;Select(0);}
        Refresh();
    }
    public bool TurnPage(bool chest,int delta)
    {
        if(!IsOpen||(chest&&!ChestOpen)||delta is not (-1 or 1))return false;
        int current=chest?_chestPage:_bagPage,max=((chest?_session.Chest.Capacity:_session.Bag.Capacity)-1)/PageSize;
        int next=Mathf.Clamp(current+delta,0,max);if(next==current)return false;
        _hovered=null;_dragToken=0;
        if(chest)_chestPage=next;else _bagPage=next;Refresh();return true;
    }
    public bool MoveSelectedToHotbar(int slot)
    {
        if(_hotbarLocked||!IsOpen||ChestOpen||slot<0||slot>=8||_selectedIndex<8||_session.Bag.GetSlot(_selectedIndex)==null)return false;
        if(!_session.Bag.Swap(_selectedIndex,slot))return false;Select(slot);return true;
    }
    private void WireDrag(Slot slot,bool chest,System.Func<int> index,bool hotbar=false)
    {
        slot.Button.BeginDrag=()=>BeginSlotDrag(chest,index(),hotbar);
        slot.Button.CanDrop=token=>CanDropSlot(token,chest,index());
        slot.Button.Drop=token=>DropSlot(token,chest,index());
        slot.Button.DragIcon=()=>slot.Icon.Texture;
    }

    internal int BeginSlotDrag(bool chest,int index,bool hotbar=false)
    {
        _dragToken=0;
        if(!chest&&index<8&&_hotbarLocked)return 0;
        if(CinematicActive||GetTree().Paused)return 0;
        if((!IsOpen&&(!hotbar||chest||index<0||index>=8||!CanDragInWorld()))||(chest&&!ChestOpen))return 0;
        _hotbarDrag=!IsOpen;
        var source=chest?_session.Chest:_session.Bag;
        if(source.GetSlot(index) is not ItemStack stack)return 0;
        _dragChest=chest;_dragIndex=index;_dragStack=stack;
        _nextDragToken=_nextDragToken==int.MaxValue?1:_nextDragToken+1;
        return _dragToken=_nextDragToken;
    }

    private bool CanDragInWorld()=>_player?.InputLocked!=true&&!GetTree().Paused&&!GetNode<PixelFantasy.Core.SceneManager>("/root/SceneManager").IsTransitioning;

    internal bool CanDropSlot(int token,bool chest,int index)
    {
        if(CinematicActive||GetTree().Paused)return false;
        if(token==0||token!=_dragToken||((chest||_dragChest)&&!ChestOpen))return false;
        if(_hotbarLocked&&(!chest&&index<8||!_dragChest&&_dragIndex<8))return false;
        if(_hotbarDrag ? IsOpen||chest||index<0||index>=8||!CanDragInWorld() : !IsOpen)return false;
        var source=_dragChest?_session.Chest:_session.Bag;
        return source.GetSlot(_dragIndex)==_dragStack&&source.CanMoveToSlot(_dragIndex,chest?_session.Chest:_session.Bag,index);
    }

    internal bool DropSlot(int token,bool chest,int index)
    {
        if(!CanDropSlot(token,chest,index))return false;
        _dragToken=0;
        var source=_dragChest?_session.Chest:_session.Bag;
        if(!source.TryMoveToSlot(_dragIndex,chest?_session.Chest:_session.Bag,index))return false;
        if(!chest)Select(index);
        Notify("Stack moved.");
        return true;
    }

}
