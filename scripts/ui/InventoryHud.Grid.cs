using Godot;
using PixelFantasy.Systems;
using L=PixelFantasy.Systems.LocaleText;
namespace PixelFantasy.UI;
public partial class InventoryHud
{
    private Slot[] MakeGrid(Control parent, int x, int y, bool chest)
    {
        Slot[] slots = new Slot[PageSize];
        for (int i = 0; i < slots.Length; i++)
        {
            int index = i;
            slots[i] = MakeSlot(parent, new Vector2(x + i % 4 * 38, y + i / 4 * 32),
                () => OnSlotPressed(index+(chest?_chestPage:_bagPage)*PageSize, chest));
            slots[i].Button.FocusMode=Control.FocusModeEnum.All;
            slots[i].Button.TextureFocused=_focus;
            slots[i].Button.Name = (chest ? "ChestSlot" : "BagSlot") + i;
            WireDrag(slots[i],chest,()=>index+(chest?_chestPage:_bagPage)*PageSize);
        }
        for(int i=0;i<slots.Length;i++)
        {
            var b=slots[i].Button;
            if(i%4>0)b.FocusNeighborLeft=b.GetPathTo(slots[i-1].Button);
            if(i%4<3)b.FocusNeighborRight=b.GetPathTo(slots[i+1].Button);
            if(i>=4)b.FocusNeighborTop=b.GetPathTo(slots[i-4].Button);
            if(i+4<slots.Length)b.FocusNeighborBottom=b.GetPathTo(slots[i+4].Button);
        }
        return slots;
    }

    private Slot MakeSlot(Control parent, Vector2 position, System.Action pressed)
    {
        InventorySlotButton button = new()
        {
            Position = position, Size = new Vector2(32, 32), TextureNormal = _normal,
            TextureHover = _hover, TexturePressed = _pressed, TextureDisabled = _disabled, IgnoreTextureSize = true,
            StretchMode = TextureButton.StretchModeEnum.Scale, FocusMode = Control.FocusModeEnum.None
        };
        parent.AddChild(button);
        button.Pressed += pressed;
        TextureRect icon = new()
        {
            Position = new Vector2(5, 3), Size = new Vector2(22, 22),
            MouseFilter = Control.MouseFilterEnum.Ignore, ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered
        };
        button.AddChild(icon);
        Label count = MakeLabel(button, "", new Vector2(1, 14), new Vector2(29, 18), 11);
        count.HorizontalAlignment = HorizontalAlignment.Right;
        var mark = new ColorRect { Name="RarityMark",Position=new Vector2(5,5),Size=new Vector2(4,3),MouseFilter=Control.MouseFilterEnum.Ignore,Visible=false };
        button.AddChild(mark);
        var slot = new Slot { Button = button, Icon = icon, Count = count, Rarity=mark };
        button.FocusEntered += () => { _hovered=slot; RefreshInspector(); };
        button.FocusExited += () => { if(_hovered==slot){_hovered=null;RefreshInspector();} };
        button.MouseEntered += () => { _hovered=slot; RefreshInspector(); };
        button.MouseExited += () => { if(_hovered==slot){_hovered=null;RefreshInspector();} };
        return slot;
    }

    private void RefreshCategories()
    {
        if (_categoryLanguage == L.Language) return;
        _categoryLanguage = L.Language;
        int previous = Mathf.Max(0, _categoryFilter.Selected);
        _categoryFilter.Clear();
        _categoryFilter.AddItem(L.T("All items"));
        foreach (ItemCategory category in System.Enum.GetValues<ItemCategory>())
            _categoryFilter.AddItem(L.T(category.ToString()));
        _categoryFilter.AddItem(L.T("Favorites"));
        _categoryFilter.Select(previous);
    }

    private bool SearchActive => !string.IsNullOrWhiteSpace(_search?.Text) || _categoryFilter.Selected>0;

    private int CountMatches(InventoryModel inventory)
    {
        int count=0;
        for(int i=0;i<inventory.Capacity;i++)
            if(inventory.GetSlot(i) is ItemStack stack && MatchesCategory(stack))count++;
        return count;
    }
    private void JumpToMatches()
    {
        if(!IsOpen || _restoringFilters || !SearchActive)return;
        _dragToken=0;
        int FirstPage(InventoryModel inventory,int fallback)
        {
            for(int i=0;i<inventory.Capacity;i++)
                if(inventory.GetSlot(i) is ItemStack stack && MatchesCategory(stack))return i/PageSize;
            return fallback;
        }
        _bagPage=FirstPage(_session.Bag,_bagPage);
        if(ChestOpen)_chestPage=FirstPage(_session.Chest,_chestPage);
    }
    private bool MatchesCategory(ItemStack? stack)
        {
        string query = _search?.Text.Trim() ?? "";
        if (stack is not ItemStack item) return _categoryFilter.Selected <= 0 && query.Length == 0;
        bool category = _categoryFilter.Selected <= 0 || (_categoryFilter.Selected==_categoryFilter.ItemCount-1 ? _session.Management.IsFavorite(item.Item.Id) : (int)ItemPresentation.Category(item.Item.Id) == _categoryFilter.Selected - 1);
        return category && InventorySearch.Matches(query,L.T(item.Item.DisplayName),item.Item.DisplayName,item.Item.Id);
    }

    private void Render(Slot slot, ItemStack? stack, bool selected)
    {
        slot.Button.TextureNormal = selected ? _selected : _normal;
        slot.Button.TextureHover = selected ? _selected : _hover;
        slot.Icon.Texture = stack is ItemStack displayed ? ItemPresentation.Icon(displayed.Item) : null;
        slot.Button.TooltipItem=stack;
        slot.Count.Text = stack?.Quantity.ToString() ?? "";
        slot.Button.TooltipText=ItemPresentation.Tooltip(stack);
        if(stack is ItemStack favorite&&_session.Management.IsFavorite(favorite.Item.Id))slot.Count.Text="★"+slot.Count.Text;
        slot.Rarity.Visible=stack.HasValue;
        if(stack is ItemStack item)slot.Rarity.Color=ItemPresentation.ColorFor(ItemPresentation.Rarity(item.Item.Id));
    }

}
