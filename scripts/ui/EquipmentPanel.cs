using System;
using Godot;
using PixelFantasy.Systems;
using L=PixelFantasy.Systems.LocaleText;

namespace PixelFantasy.UI;

// Equipment remains inventory-owned; this panel displays actual existing bonuses and prepares a hotbar slot.
public partial class EquipmentPanel : Control
{
    private static readonly (string Id,string Effect)[] Gear={
        (GatheringModel.AxeId,"Wood gathering: base x3 while carried"),
        (GatheringModel.PickaxeId,"Minerals: base x3 while carried"),
        (GatheringModel.CopperPickaxeId,"Minerals: base x4 while carried"),
        (CraftingModel.WandId,"Water adjacent plots while carried"),
        ("aether_lantern","Lights the village display when owned"),
        ("garden_charm","Friendship keepsake; no stat bonus")
    };
    private SessionInventory _session;
    private InventoryHud _inventory;
    private ProfileSession _profile;
    private CombatModel _combat;
    private Label _summary,_title;
    private Button _outfit, _wardrobe;
    private TextureRect _portrait;
    private int _direction;
    private static readonly string[] Directions={"idle_down","idle_left","idle_up","idle_right"};
    private readonly Label[] _names=new Label[Gear.Length],_states=new Label[Gear.Length];
    private readonly Button[] _ready=new Button[Gear.Length];
    private readonly TextureRect[] _icons=new TextureRect[Gear.Length];
    public event Action Closed;

    public void Configure(SessionInventory session,InventoryHud inventory,ProfileSession profile,CombatModel combat)
    {
        _session=session;_inventory=inventory;_profile=profile;_combat=combat;
        MouseFilter=MouseFilterEnum.Stop;
        AddChild(new ColorRect{Size=new Vector2(640,360),Color=new Color(0,0,0,.5f),MouseFilter=MouseFilterEnum.Stop});
        var panel=new Panel{Name="Panel",Position=new Vector2(28,18),Size=new Vector2(584,324)};AddChild(panel);
        _title=LabelAt(panel,"Title",12,8,555,25,18);
        _portrait=new TextureRect{Name="Character",Position=new Vector2(13,40),Size=new Vector2(50,50),TextureFilter=TextureFilterEnum.Nearest,ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,StretchMode=TextureRect.StretchModeEnum.KeepAspectCentered,MouseFilter=MouseFilterEnum.Ignore};panel.AddChild(_portrait);
        _summary=LabelAt(panel,"Summary",72,42,365,46,12);
        var rotate=new Button{Name="RotatePortrait",Position=new Vector2(440,45),Size=new Vector2(128,32),Text=L.T("Next view")};
        panel.AddChild(rotate);rotate.Pressed+=()=>{_direction=(_direction+1)%Directions.Length;Refresh();};
        for(int i=0;i<Gear.Length;i++)
        {
            int index=i,y=94+i*31;
            HubSkin.Plate(panel,"GearFrame"+i,new Vector2(10,y),new Vector2(564,30),"moss");
            var item=GD.Load<ItemDefinition>($"res://resources/items/{Gear[i].Id}.tres");
            _icons[i]=new TextureRect{Name="GearIcon"+i,Texture=ItemPresentation.Icon(item),Position=new Vector2(16,y+3),Size=new Vector2(24,24),ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,StretchMode=TextureRect.StretchModeEnum.KeepAspectCentered,MouseFilter=MouseFilterEnum.Ignore};panel.AddChild(_icons[i]);
            _names[i]=LabelAt(panel,"GearName"+i,47,y+1,414,15,12);_names[i].Text=item.DisplayName;
            _states[i]=LabelAt(panel,"GearEffect"+i,47,y+14,414,15,10);
            _ready[i]=new Button{Name="Ready"+i,Position=new Vector2(467,y+3),Size=new Vector2(100,24),FocusMode=FocusModeEnum.All};
            _ready[i].AddThemeFontSizeOverride("font_size",10);panel.AddChild(_ready[i]);_ready[i].Pressed+=()=>ReadyGear(index);
        }
        _outfit=new Button{Name="Outfit",Position=new Vector2(13,289),Size=new Vector2(280,26)};panel.AddChild(_outfit);_outfit.Pressed+=()=>CycleOutfit();
        _wardrobe=new Button{Name="Wardrobe",Position=new Vector2(300,289),Size=new Vector2(145,26)};panel.AddChild(_wardrobe);_wardrobe.Pressed+=()=>{_profile.TrySetAppearance(_profile.Appearance with {Wardrobe=(_profile.Appearance.Wardrobe+1)%8});Refresh();};
        var close=new Button{Name="Close",Position=new Vector2(455,289),Size=new Vector2(119,26),Text=L.T("Close (Esc)")};panel.AddChild(close);close.Pressed+=()=>Closed?.Invoke();
        Hide();
    }
    private static Label LabelAt(Control parent,string name,int x,int y,int w,int h,int font)
    {
        var label=new Label{Name=name,Position=new Vector2(x,y),Size=new Vector2(w,h),MouseFilter=MouseFilterEnum.Ignore,TextOverrunBehavior=TextServer.OverrunBehavior.TrimEllipsis};
        label.AddThemeFontSizeOverride("font_size",font);parent.AddChild(label);return label;
    }
    public void Open(){_direction=0;Refresh();PFMotion.Reveal(this);MenuAccess.FocusFirst(this);_outfit.GrabFocus();}
    public bool ReadyGear(int index)
    {
        if(!Visible||index<0||index>=Gear.Length||!_inventory.ReadyCarriedItem(Gear[index].Id))return false;
        Refresh();return true;
    }
    public bool CycleOutfit()
    {
        if(!Visible)return false;
        int index=Array.IndexOf(ProfileSession.Outfits,_profile.Outfit);
        if(!_profile.TrySetOutfit(ProfileSession.Outfits[(index+1)%ProfileSession.Outfits.Length]))return false;
        Refresh();return true;
    }
    public void Refresh()
    {
        _title.Text=L.T("Character / Equipment");
        _wardrobe.Text=L.T(CharacterAppearance.WardrobeNames[_profile.Appearance.Wardrobe]);
        _outfit.Text=L.F("Outfit: {0}",L.T(ProfileSession.OutfitNames[Math.Max(0,Array.IndexOf(ProfileSession.Outfits,_profile.Outfit))]));
        _portrait.Texture=ProfileSession.Frames(_profile.Outfit,_profile.Gender,_profile.Appearance).GetFrameTexture(Directions[_direction],0);
        _summary.Text=_profile.PlayerName+"  |  "+L.F("HP {0}/{1}",_combat.Health,CombatModel.MaxHealth)+"\n"+L.T("Carry tools in your bag to activate their effects.");
        for(int i=0;i<Gear.Length;i++)
        {
            string id=Gear[i].Id;
            bool carried=_session.Bag.Count(id)>0,stored=_session.Chest.Count(id)>0;
            var item=GD.Load<ItemDefinition>($"res://resources/items/{id}.tres");
            _names[i].Text=L.T(item.DisplayName)+"  •  "+L.T(carried?"Carried":stored?"Stored":"Not owned");
            _names[i].Modulate=carried?ItemPresentation.ColorFor(ItemPresentation.Rarity(id)):new Color("bbc2af");
            _states[i].Text=L.T(Gear[i].Effect);
            if(EquipmentComparison.Compare(id,_session.Bag) is string comparison)_states[i].Text=comparison;
            _icons[i].Modulate=carried||stored?Colors.White:new Color(.47f,.47f,.47f);
            _ready[i].Text=L.T("To hotbar");_ready[i].Disabled=!_inventory.CanReadyCarriedItem(id);
            _ready[i].TooltipText=ItemPresentation.Tooltip(new ItemStack(item,1))+"\n"+(EquipmentComparison.Compare(id,_session.Bag)??"")+"\n"+L.T(carried&&_ready[i].Disabled?"Hotbar full":"Select in hotbar or move to an empty hotbar slot.");
        }
    }
}
