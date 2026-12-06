using System;
using Godot;
using PixelFantasy.Systems;
namespace PixelFantasy.UI;

// A shared three-project board with explicit cost/reward buttons.
public partial class AwakeningPanel : CanvasLayer
{
    private Control _root;private Label _title,_message;private readonly Button[] _actions=new Button[3];
    private NpcSession _npcs;private FarmingModel _farm;private InventoryModel _bag;private bool _guild;
    public bool IsOpen=>_root?.Visible==true;
    public event Action Closed;
    public void Configure(NpcSession npcs,FarmingModel farm,InventoryModel bag,bool guild)
    {
        _npcs=npcs;_farm=farm;_bag=bag;_guild=guild;Layer=9;
        _root=new Control{Name="Root"};AddChild(_root);_root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        _root.AddChild(new ColorRect{Size=new Vector2(640,360),Color=new Color(0,0,0,.65f)});
        var panel=new Panel{Name="Board",Position=new Vector2(36,32),Size=new Vector2(568,296)};_root.AddChild(panel);
        _title=new Label{Position=new Vector2(20,12),Size=new Vector2(528,30),Text=LocaleText.T(guild?"GREENHAVEN  /  Guild projects":"SUNSCAR  /  Caravan contracts")};_title.AddThemeFontSizeOverride("font_size",20);panel.AddChild(_title);
        for(int i=0;i<3;i++){int index=i;var b=new Button{Name="Project"+i,Position=new Vector2(20,51+56*i),Size=new Vector2(528,48),FocusMode=Control.FocusModeEnum.All};panel.AddChild(b);b.Pressed+=()=>Execute(index);_actions[i]=b;}
        _message=new Label{Position=new Vector2(20,221),Size=new Vector2(528,26),Text="Materials must be in your bag."};panel.AddChild(_message);
        if(!guild){var buy=new Button{Name="BuyDunemint",Text=LocaleText.T("Dunemint seed · 7 coins"),Position=new Vector2(20,253),Size=new Vector2(210,32)};panel.AddChild(buy);buy.Pressed+=()=>{if(IsOpen&&!GetTree().Paused){var result=_npcs.State.BuySeed(_bag,GD.Load<ItemDefinition>("res://resources/items/dunemint_seed.tres"));_message.Text=result==TradeResult.Success?"Dunemint seed acquired (summer/autumn).":result.ToString();}};var sell=new Button{Name="SellDunemint",Text=LocaleText.T("Sell mint · 19c"),Position=new Vector2(236,253),Size=new Vector2(164,32)};panel.AddChild(sell);sell.Pressed+=()=>{if(IsOpen&&!GetTree().Paused)_message.Text=_npcs.State.Sell(_bag,"dunemint").ToString();};}
        var close=new Button{Name="Close",Text=LocaleText.T("Close (Esc)"),Position=new Vector2(408,253),Size=new Vector2(140,32)};panel.AddChild(close);close.Pressed+=Close;
        _root.Hide();LegacyMenuFlow.Attach(panel);
    }
    public void Open(){_message.Text=LocaleText.T("Select a project to deliver its listed materials.");Refresh();_root.Show();MenuAccess.FocusFirst(_root);}
    public void Close(){if(!IsOpen)return;_root.Hide();Closed?.Invoke();}
    private void Execute(int i)
    {
        if(!IsOpen||GetTree().Paused)return;
        bool ok=_guild?_npcs.Awakening.SupportGuild(i,_npcs.State.IsFlowRestored,_bag,_npcs.State):_npcs.Awakening.Trade(i,_farm,_bag,_npcs.State);
        _message.Text=LocaleText.T(ok?"Delivery complete! Your contribution is recorded.":"Unavailable or missing materials in your bag.");Refresh();
    }
    private void Refresh()
    {
        var a=_npcs.Awakening;int mask=_guild?a.State.Guilds:a.State.Trades;
        for(int i=0;i<3;i++){bool done=(mask&(1<<i))!=0;_actions[i].Text=LocaleText.T(_guild?AwakeningModel.GuildNames[i]:AwakeningModel.TradeNames[i])+"  •  "+(done?"Complete":(_guild?AwakeningModel.GuildCosts[i]:AwakeningModel.TradeCosts[i])+"  →  "+(_guild?18:a.TradeReward(i,_farm.SeasonIndex))+" coins");_actions[i].Disabled=done;}
    }
}
