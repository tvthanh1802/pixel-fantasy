using System;
using Godot;

namespace PixelFantasy.UI;

// Godot owns pointer capture and preview lifetime. Only the HUD may commit a drop.
public partial class InventorySlotButton : TextureButton
{
    public PixelFantasy.Systems.ItemStack? TooltipItem { get; set; }
    public override GodotObject _MakeCustomTooltip(string forText) =>
        TooltipItem is PixelFantasy.Systems.ItemStack item ? ItemPresentation.TooltipCard(item) : new Label { Text = forText };
    public Func<int> BeginDrag;
    public Func<int,bool> CanDrop;
    public Action<int> Drop;
    public Func<Texture2D> DragIcon;

    public override Variant _GetDragData(Vector2 atPosition)
    {
        int token=BeginDrag?.Invoke()??0;
        if(token==0)return default;
        var preview=new TextureRect{Texture=DragIcon?.Invoke(),Size=new Vector2(32,32),
            ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,StretchMode=TextureRect.StretchModeEnum.KeepAspectCentered,
            MouseFilter=MouseFilterEnum.Ignore,TextureFilter=CanvasItem.TextureFilterEnum.Nearest,Modulate=new Color(1,1,1,.85f)};
        SetDragPreview(preview);
        return token;
    }
    public override bool _CanDropData(Vector2 atPosition,Variant data)=>
        data.VariantType==Variant.Type.Int&&CanDrop?.Invoke(data.AsInt32())==true;
    public override void _DropData(Vector2 atPosition,Variant data)
    {
        if(_CanDropData(atPosition,data))Drop?.Invoke(data.AsInt32());
    }
}
