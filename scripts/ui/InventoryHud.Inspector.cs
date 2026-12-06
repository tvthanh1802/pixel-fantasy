using Godot;
using PixelFantasy.Systems;
using L=PixelFantasy.Systems.LocaleText;
namespace PixelFantasy.UI;
public partial class InventoryHud
{
    private void RefreshInspector()
    {
        if(_inspectPanel==null)return;
        _inspectPanel.Visible=!ChestOpen;
        ItemStack? stack=_session.Bag.GetSlot(_selectedIndex);
        if(_hovered!=null)
        {
            int index=System.Array.IndexOf(_bag,_hovered);
            int hot=System.Array.IndexOf(_hotbar,_hovered);
            if(index>=0)stack=_session.Bag.GetSlot(index+_bagPage*PageSize);
            else if(hot>=0)stack=_session.Bag.GetSlot(hot);
        }
        _inspectIcon.Texture=stack is ItemStack iconStack?ItemPresentation.Icon(iconStack.Item):null;
        _inspectName.Text=stack is ItemStack item?L.T(item.Item.DisplayName):L.T("Empty slot");
        _inspectName.Modulate=stack is ItemStack named?ItemPresentation.ColorFor(ItemPresentation.Rarity(named.Item.Id)):Colors.White;
        _inspectType.Text=stack is ItemStack typed?ItemPresentation.Summary(typed):"";
        _inspectName.TooltipText=ItemPresentation.Tooltip(stack);
        _inspectDetail.Text=stack is ItemStack detail?ItemPresentation.Detail(detail)+"\n"+ItemPresentation.ValueLine(detail):L.T("Select or hover an item.");
    }

}
