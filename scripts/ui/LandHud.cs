using System;
using Godot;
using PixelFantasy.Systems;
using L=PixelFantasy.Systems.LocaleText;

namespace PixelFantasy.UI;

public partial class LandHud : CanvasLayer
{
    private FarmingModel _farm;
    private InventoryModel _bag;
    private NpcModel _npc;
    private PreferenceSession _prefs;
    private Control _root;
    private Panel _panel;
    private Label _title,_tier,_benefit,_coins,_wood,_stone,_status;
    private Button _upgrade,_close;
    private TextureRect _preview;
    private bool _confirm;
    public bool IsOpen => _root is not null && _root.Visible;
    public bool Confirming => _confirm;
    public event Action Closed;
    public event Action Upgraded;
    public void Configure(FarmingModel farm,InventoryModel bag,NpcModel npc)
    {
        _farm=farm;_bag=bag;_npc=npc;_prefs=GetNode<PreferenceSession>("/root/PreferenceSession");
        Layer=8;
        _root=new Control{Name="Root",MouseFilter=Control.MouseFilterEnum.Stop};AddChild(_root);
        _root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        _root.AddChild(new ColorRect{Size=new Vector2(640,360),Color=new Color(0,0,0,.45f),MouseFilter=Control.MouseFilterEnum.Stop});
        _panel=new Panel{Name="Panel",Position=new Vector2(40,37),Size=new Vector2(560,286)};
        _panel.AddThemeStyleboxOverride("panel",ManagementSkin.Frame("frame_wood"));_root.AddChild(_panel);
        _title=LabelAt("Title",16,12,525,30,20);
        var previewCard=new Panel{Name="PreviewCard",Position=new Vector2(16,53),Size=new Vector2(158,164),MouseFilter=Control.MouseFilterEnum.Ignore};
        previewCard.AddThemeStyleboxOverride("panel",ManagementSkin.Frame("meadow_card"));_panel.AddChild(previewCard);
        _preview=new TextureRect{Name="Preview",Position=new Vector2(26,63),Size=new Vector2(138,144),Texture=GD.Load<Texture2D>("res://assets/sprites/environment/homestead/cottage_tier2.png"),ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,StretchMode=TextureRect.StretchModeEnum.KeepAspectCentered,TextureFilter=CanvasItem.TextureFilterEnum.Nearest,MouseFilter=Control.MouseFilterEnum.Ignore};_panel.AddChild(_preview);
        _tier=LabelAt("Tier",188,53,350,24,16);
        _benefit=LabelAt("Benefit",188,82,350,50,13);_benefit.AutowrapMode=TextServer.AutowrapMode.WordSmart;
        _coins=LabelAt("Coins",188,135,350,23,14);
        _wood=LabelAt("Wood",188,159,350,23,14);
        _stone=LabelAt("Stone",188,183,350,23,14);
        _status=LabelAt("Status",16,221,528,24,13);_status.AddThemeColorOverride("font_color",new Color("f7dc93"));
        _upgrade=ButtonAt("Upgrade",16,249,310,RequestUpgrade);
        _close=ButtonAt("Close",430,249,114,Close);
        _bag.Changed+=Refresh;_npc.Changed+=Refresh;_farm.Changed+=Refresh;_prefs.Changed+=Refresh;
        _root.Hide();Refresh();
        LegacyMenuFlow.Attach(_panel);
    }
    private Label LabelAt(string name,int x,int y,int w,int h,int font)
    {
        var l=new Label{Name=name,Position=new Vector2(x,y),Size=new Vector2(w,h),MouseFilter=Control.MouseFilterEnum.Ignore};l.AddThemeFontSizeOverride("font_size",font);_panel.AddChild(l);return l;
    }
    private Button ButtonAt(string name,int x,int y,int w,Action action)
    {
        var b=new Button{Name=name,Position=new Vector2(x,y),Size=new Vector2(w,30),FocusMode=Control.FocusModeEnum.All};b.AddThemeFontSizeOverride("font_size",13);b.Pressed+=action;_panel.AddChild(b);return b;
    }
    public void Open(){_confirm=false;_root.Show();PFMotion.Reveal(_panel);Refresh();MenuAccess.FocusFirst(_panel);if(_upgrade.Disabled)_close.GrabFocus();else _upgrade.GrabFocus();}
    public void Close(){if(!IsOpen)return;_confirm=false;_root.Hide();Closed?.Invoke();}
    public void RequestUpgrade()
    {
        if(!IsOpen||GetTree().Paused||Preview()!=LandUpgradeResult.Success)return;
        if(!_confirm){_confirm=true;Refresh();return;}
        _confirm=false;
        var result=_farm.Tier==LandTier.Cottage?_npc.TryUpgradeFarmstead(_farm,_bag):_npc.TryUpgradeLand(_farm,_bag);
        if(result==LandUpgradeResult.Success)Upgraded?.Invoke();
        Refresh();
    }
    private LandUpgradeResult Preview()=>_farm.Tier==LandTier.Cottage&&_npc.IsFlowRestored?_npc.PreviewFarmstead(_farm,_bag):_npc.PreviewLandUpgrade(_farm,_bag);
    private void Refresh()
    {
        bool expanded=_farm.Tier!=LandTier.Homestead;
        bool next=expanded&&_npc.IsFlowRestored&&!_farm.FarmsteadUnlocked;
        bool complete=_farm.FarmsteadUnlocked;
        _title.Text=L.T("GREEN MEADOW  /  Land management");
        _tier.Text=L.F("Tier {0}: {1}  |  {2} plots",(int)_farm.Tier,L.T(complete?"Farmstead":expanded?"Cottage":"Homestead"),_farm.ActivePlotCount);
        _benefit.Text=L.T(complete?"Farmstead complete: twelve extra plots in the annex.":next?"Upgrade to Farmstead: unlock twelve more plots in the annex.":expanded?"Your cottage is upgraded. All twelve plots are available.":"Upgrade to Cottage: unlock six more plots and renovate your house.");
        _benefit.AddThemeFontSizeOverride("font_size",_prefs.Current.LargeDialogue?16:13);
        _coins.Text=MaterialRequirements.Describe(L.T("Coins"),_npc.Coins,next?NpcModel.FarmsteadCoins:NpcModel.UpgradeCoins);
        _wood.Text=MaterialRequirements.Describe(L.T(next?"Planks":"Wood"),_bag.Count(next?"wooden_plank":"wood"),next?NpcModel.FarmsteadWood:NpcModel.UpgradeWood);
        _stone.Text=MaterialRequirements.Describe(L.T(next?"Fittings":"Stone"),_bag.Count(next?"stone_fitting":"stone"),next?NpcModel.FarmsteadStone:NpcModel.UpgradeStone);
        _coins.Visible=_wood.Visible=_stone.Visible=!expanded||next;
        _coins.AddThemeColorOverride("font_color",_npc.Coins<(next?NpcModel.FarmsteadCoins:NpcModel.UpgradeCoins)?new Color("E6A184"):new Color("D9EAD2"));
        _wood.AddThemeColorOverride("font_color",_bag.Count(next?"wooden_plank":"wood")<(next?NpcModel.FarmsteadWood:NpcModel.UpgradeWood)?new Color("E6A184"):new Color("D9EAD2"));
        _stone.AddThemeColorOverride("font_color",_bag.Count(next?"stone_fitting":"stone")<(next?NpcModel.FarmsteadStone:NpcModel.UpgradeStone)?new Color("E6A184"):new Color("D9EAD2"));
        var result=Preview();
        if(result!=LandUpgradeResult.Success)_confirm=false;
        _status.Text=L.T(result switch
        {
            LandUpgradeResult.Success=>_confirm?"Confirm to spend the listed materials and coins.":"Ready to upgrade. Keep materials in your bag.",
            LandUpgradeResult.AlreadyUpgraded=>"Cottage complete!",
            LandUpgradeResult.InsufficientCoins=>"Not enough coins.",
            LandUpgradeResult.MissingMaterials=>"Need materials",
            _=>"Unavailable"
        });
        _upgrade.Text=L.T(_confirm?"Confirm upgrade":next?"Upgrade to Farmstead":expanded?"Upgraded":"Upgrade to Cottage");
        _upgrade.Disabled=result!=LandUpgradeResult.Success;
        _close.Text=L.T("Close (Esc)");
    }
    public override void _ExitTree()
    {
        if(_bag!=null)_bag.Changed-=Refresh;
        if(_npc!=null)_npc.Changed-=Refresh;
        if(_farm!=null)_farm.Changed-=Refresh;
        if(_prefs!=null)_prefs.Changed-=Refresh;
    }
}
