using System;
using Godot;
using PixelFantasy.Systems;
using L = PixelFantasy.Systems.LocaleText;

namespace PixelFantasy.UI;

public partial class ElaraHud : CanvasLayer
{
    private Control _root;
    private Panel _panel;
    private ColorRect _shield;
    private Label _dialogue;
    private Label _balance;
    private Label _objective;
    private Label _feedback;
    private Button _accept;
    private Button _trade;
    private Button _back;
    private Button[] _offers;
    private Button[] _cropOffers;
    private Button _shopPrevButton;private Button _shopPageButton;
    private int _shopPage;
    private Button[] _grainOffers,_teaOffers,_orchardOffers,_livestockOffers,_fishOffers,_duckOffers,_artisanOffers;
    private NpcModel _model;
    private InventoryModel _bag;
    private ItemDefinition _seed;
    private FarmingModel _farm;
    private bool _shopping;
    private string _lastLine;
    private double _letterBudget;
    private Label _continueHint;

    public override void _Process(double delta)
    {
        if (!IsOpen || _dialogue.VisibleCharacters < 0) return;
        _letterBudget += delta * 45;
        int count = (int)_letterBudget;
        _letterBudget -= count;
        _dialogue.VisibleCharacters += count;
        if (_dialogue.VisibleCharacters >= _dialogue.GetTotalCharacterCount())
            RevealLine();
    }

    private void RevealLine()
    {
        _dialogue.VisibleCharacters = -1;
        _continueHint.Hide();
    }

    private void UpdateReveal()
    {
        if (_shopping || !IsOpen || _preferences.Current.ReducedMotion)
        {
            RevealLine();
            _lastLine = _dialogue.Text;
            return;
        }
        if (_lastLine == _dialogue.Text) return;
        _lastLine = _dialogue.Text;
        _letterBudget = 0;
        _dialogue.VisibleCharacters = 0;
        _continueHint.Text = L.T("Click to reveal");
        _continueHint.Show();
    }
    private PreferenceSession _preferences;
    public bool IsOpen => _panel is not null && _panel.Visible;
    public bool IsShopping => IsOpen && _shopping;
    public event Action Closed;

    public void Configure(NpcModel model, InventoryModel bag, ItemDefinition seed, FarmingModel farm)
    {
        _preferences=GetNode<PreferenceSession>("/root/PreferenceSession");
        _preferences.Changed+=Refresh;
        _model = model;
        _bag = bag;
        _seed = seed;
        _farm = farm;
        Layer = 6;
        _root = new Control { Name = "Root", MouseFilter = Control.MouseFilterEnum.Ignore, TextureFilter = CanvasItem.TextureFilterEnum.Nearest };
        AddChild(_root);
        _root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        _objective = MakeLabel(_root, "Objective", new Vector2(340, 52), new Vector2(286, 24), 12);
        _objective.HorizontalAlignment = HorizontalAlignment.Right;
        _objective.AddThemeColorOverride("font_color", new Color("f7dc93"));

        _shield = new ColorRect { Name = "Backdrop", Color = new Color(0, 0, 0, 0.25f), Visible = false, MouseFilter = Control.MouseFilterEnum.Stop };
        _root.AddChild(_shield);
        _shield.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        _panel = new Panel { Name = "DialoguePanel", Position = new Vector2(40, 44), Size = new Vector2(560, 308), Visible = false, MouseFilter = Control.MouseFilterEnum.Stop };
        _root.AddChild(_panel);
        _panel.AddThemeStyleboxOverride("panel", HubSkin.Frame());
        _panel.AddChild(new Panel { Name="PortraitFrame", Position=new Vector2(9,10),Size=new Vector2(120,120),MouseFilter=Control.MouseFilterEnum.Ignore });
        _panel.AddChild(new Panel { Name="SpeechFrame", Position=new Vector2(132,36),Size=new Vector2(416,108),MouseFilter=Control.MouseFilterEnum.Ignore });
        TextureRect portrait = new() { Name = "Portrait", Position = new Vector2(14, 15), Size = new Vector2(110, 110),
            Texture = GD.Load<Texture2D>("res://assets/sprites/npc/elara/portrait.png"),
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            MouseFilter = Control.MouseFilterEnum.Ignore };
        _panel.AddChild(portrait);
        MakeLabel(_panel, "Title", new Vector2(138, 12), new Vector2(300, 25), 19).Text = "ELARA  /  Seed Keeper";
        _dialogue = MakeLabel(_panel, "Dialogue", new Vector2(138, 42), new Vector2(404, 100), 15);
        _dialogue.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        _dialogue.VerticalAlignment=VerticalAlignment.Top;
        _continueHint = MakeLabel(_panel, "RevealHint", new Vector2(138,145), new Vector2(404,20), 11);
        _continueHint.Hide();
        var reveal = new Button { Name = "RevealSpeech", Flat = true, Position = new Vector2(132,36), Size = new Vector2(416,108), FocusMode = Control.FocusModeEnum.None };
        _panel.AddChild(reveal);
        reveal.Pressed += RevealLine;
        _balance = MakeLabel(_panel, "Balance", new Vector2(14, 178), new Vector2(530, 22), 14);
        _feedback = MakeLabel(_panel, "Feedback", new Vector2(14, 278), new Vector2(530, 24), 13);
        _feedback.AddThemeColorOverride("font_color", new Color("f7dc93"));
        _accept = MakeButton("Accept", "Accept The First Flow", 14, 186, 220, () => AcceptQuest());
        _accept.ThemeTypeVariation=AetherButtonSkin.Primary;
        _trade = MakeButton("Trade", "Trade seeds & goods", 246, 186, 190, ShowShop);
        _back = MakeButton("Close", "Close (Esc)", 444, 186, 104, Back);
        _offers = new[] {
            MakeButton("BuySeed", "Buy seed: 3c", 14, 186, 126, () => Trade(() => _model.BuySeed(_bag, _seed))),
            MakeButton("SellCrop", "Sell Moonroot: 6c", 146, 186, 141, () => Trade(() => _model.Sell(_bag, "moonroot"))),
            MakeButton("SellWood", "Sell wood: 2c", 293, 186, 125, () => Trade(() => _model.Sell(_bag, "wood"))),
            MakeButton("SellStone", "Sell stone: 2c", 424, 186, 124, () => Trade(() => _model.Sell(_bag, "stone"))),
            MakeButton("SellPlank", "Sell plank: 5c", 14, 220, 190, () => Trade(() => _model.Sell(_bag, "wooden_plank"))),
            MakeButton("SellFitting", "Sell fitting: 5c", 210, 220, 210, () => Trade(() => _model.Sell(_bag, "stone_fitting"))) };
        _cropOffers = new[] {
            MakeButton("BuySunberry", "Buy Sunberry: 4c", 14, 186, 260, () => TradeVariety(() => BuyVariety(CropKind.Sunberry))),
            MakeButton("SellSunberry", "Sell Sunberry: 10c", 282, 186, 266, () => TradeVariety(() => _model.Sell(_bag, "sunberry"))),
            MakeButton("BuyFrostbloom", "Buy Frostbloom: 5c", 14, 220, 260, () => TradeVariety(() => BuyVariety(CropKind.Frostbloom))),
            MakeButton("SellFrostbloom", "Sell Frostbloom: 14c", 282, 220, 266, () => TradeVariety(() => _model.Sell(_bag, "frostbloom")))
        };
        _grainOffers=new[]{
            MakeButton("BuyWheat","Buy Goldenwheat: 4c",14,186,260,()=>TradeGrain(()=>BuyVariety(CropKind.Goldenwheat))),
            MakeButton("SellWheat","Sell Goldenwheat: 9c",282,186,266,()=>TradeGrain(()=>_model.Sell(_bag,"goldenwheat"))),
            MakeButton("SellFlour","Sell flour: 22c",14,220,260,()=>TradeGrain(()=>_model.Sell(_bag,"wheat_flour"))),
            MakeButton("SellThread","Sell thread: 28c",282,220,266,()=>TradeGrain(()=>_model.Sell(_bag,"aether_thread")))
        };
        _teaOffers=new[]{
            MakeButton("BuyJadeleaf","Buy Jadeleaf: 5c",14,186,260,()=>Trade(()=>BuyVariety(CropKind.Jadeleaf),3)),
            MakeButton("SellJadeleaf","Sell Jadeleaf: 12c",282,186,266,()=>Trade(()=>_model.Sell(_bag,"jadeleaf"),3)),
            MakeButton("SellTea","Sell tea: 16c",14,220,260,()=>Trade(()=>_model.Sell(_bag,"jade_tea"),3))
        };
        _orchardOffers=new[]{
            MakeButton("SellSunpear","Sell Sunpear: 12c",14,186,260,()=>Trade(()=>_model.Sell(_bag,"sunpear"),4)),
            MakeButton("SellSunhoney","Sell Sunhoney: 24c",282,186,266,()=>Trade(()=>_model.Sell(_bag,"sunhoney"),4))
        };
        _livestockOffers=new[]{
            MakeButton("SellEgg","Sell egg: 12c",14,186,260,()=>Trade(()=>_model.Sell(_bag,"farm_egg"),5)),
            MakeButton("SellMilk","Sell milk: 16c",282,186,266,()=>Trade(()=>_model.Sell(_bag,"meadow_milk"),5)),
            MakeButton("SellCheese","Sell cheese: 38c",14,220,260,()=>Trade(()=>_model.Sell(_bag,"meadow_cheese"),5)),
            MakeButton("SellOmelet","Sell omelet: 24c",282,220,266,()=>Trade(()=>_model.Sell(_bag,"golden_omelet"),5))
        };
        _fishOffers=new[]{
            MakeButton("SellSilverfin","Sell Silverfin: 15c",14,186,260,()=>Trade(()=>_model.Sell(_bag,"silverfin"),6)),
            MakeButton("SellAmberfin","Sell Amberfin: 28c",282,186,266,()=>Trade(()=>_model.Sell(_bag,"amberfin"),6)),
            MakeButton("SellHerbFish","Sell herb fish: 32c",14,220,260,()=>Trade(()=>_model.Sell(_bag,"herb_fish"),6)),
            MakeButton("SellMooncap","Sell Mooncap: 10c",282,220,266,()=>Trade(()=>_model.Sell(_bag,"mooncap"),6))
        };
        _duckOffers=new[]{
            MakeButton("SellDuckEgg","Sell duck egg: 18c",14,186,260,()=>Trade(()=>_model.Sell(_bag,"duck_egg"),7)),
            MakeButton("SellDuckPastry","Sell duck pastry: 46c",282,186,266,()=>Trade(()=>_model.Sell(_bag,"duck_pastry"),7)),
            MakeButton("SellSoup","Sell Mooncap soup: 23c",14,220,260,()=>Trade(()=>_model.Sell(_bag,"mooncap_soup"),7)),
            MakeButton("SellTideflower","Sell Tideflower: 32c",282,220,266,()=>Trade(()=>_model.Sell(_bag,"tideflower"),7))
        };
        _artisanOffers=new[]{
            MakeButton("BuyStarleaf","Buy Starleaf: 6c",14,186,260,()=>Trade(()=>BuyVariety(CropKind.Starleaf),8)),
            MakeButton("SellStarleaf","Sell Starleaf: 16c",282,186,266,()=>Trade(()=>_model.Sell(_bag,"starleaf"),8)),
            MakeButton("SellTonic","Sell tonic: 38c",14,220,260,()=>Trade(()=>_model.Sell(_bag,"starleaf_tonic"),8)),
            MakeButton("SellJuice","Sell pear juice: 30c",282,220,266,()=>Trade(()=>_model.Sell(_bag,"sunpear_juice"),8))
        };
        _shopPageButton = MakeButton("ShopPage", "New crops (2/9)", 14, 144, 230, () => { if (IsShopping) { _shopPage=(_shopPage+1)%9; Refresh(); } });
        _shopPrevButton=MakeButton("ShopPrev","Previous page",252,144,140,()=>{if(IsShopping){_shopPage=(_shopPage+8)%9;Refresh();}});
        // In shop, Escape or Back returns to dialogue; separate bottom button avoids overlap.
        MakeButton("ShopBack", "Back", 448, 12, 99, ShowDialogue).Hide();
        _model.Changed += Refresh;
        _bag.Changed += Refresh;
        _farm.Changed += Refresh;
        Refresh();
    }

    public override void _ExitTree()
    {
        if (_preferences is not null) _preferences.Changed -= Refresh;
        if (_model is not null) _model.Changed -= Refresh;
        if (_bag is not null) _bag.Changed -= Refresh;
        if (_farm is not null) _farm.Changed -= Refresh;
    }

    private static Label MakeLabel(Control parent, string name, Vector2 pos, Vector2 size, int fontSize)
    {
        Label label = new() { Name = name, Position = pos, Size = size, MouseFilter = Control.MouseFilterEnum.Ignore };
        label.AddThemeFontSizeOverride("font_size", fontSize);
        parent.AddChild(label);
        return label;
    }

    private Button MakeButton(string name, string text, float x, float y, float width, Action action)
    {
        Button button = new() { Name = name, Text = L.T(text), Position = new Vector2(x,y>=186?y+18:y), Size = new Vector2(width,32), FocusMode = Control.FocusModeEnum.None };
        button.AddThemeFontSizeOverride("font_size", 13);
        button.Pressed += action;
        _panel.AddChild(button);
        return button;
    }

    public void Open()
    {
        _shield.Show();
        _panel.Show();
        _lastLine = null;
        ShowDialogue();
    }

    public void Close()
    {
        if (!IsOpen) return;
        _panel.Hide();
        _shield.Hide();
        Closed?.Invoke();
    }

    public void Back()
    {
        if (_shopping) ShowDialogue();
        else Close();
    }

    public void Advance()
    {
        if (!IsOpen) return;
        if (!_shopping && _dialogue.VisibleCharacters >= 0) { RevealLine(); return; }
        if (!_shopping && (_model.Quest == FirstFlowStage.NotStarted || _model.Quest == FirstFlowStage.FlowRestored)) AcceptQuest();
        else if (!_shopping) Close();
    }

    private void AcceptQuest()
    {
        if (!IsOpen || _shopping) return;
        if (_model.Quest == FirstFlowStage.FlowRestored)
            _feedback.Text = L.T(_model.ClaimFlowReward(_bag, _seed) ? "+3 Moonroot seeds! The First Flow complete." : "Backpack full. Make room and return.");
        else if (_model.AcceptFirstFlow()) _feedback.Text = L.T("Quest started: The First Flow");
        Refresh();
    }

    public void ShowShop()
    {
        if (!IsOpen) return;
        _shopping = true;
        _shopPage=0;
        _feedback.Text = L.T("Click: trade one · Shift + click: up to 5");
        Refresh();
    }

    private void ShowDialogue()
    {
        _shopping = false;
        _lastLine = null;
        _feedback.Text = "";
        Refresh();
    }

    private TradeResult BuyVariety(CropKind kind) => _model.BuySeed(_bag,
        GD.Load<ItemDefinition>($"res://resources/items/{CropCatalog.Get(kind).SeedId}.tres"));

    private void TradeVariety(Func<TradeResult> action)
    {
        if (_shopPage==1) Trade(action, 1);
    }

    private void TradeGrain(Func<TradeResult> action){if(_shopPage==2)Trade(action,2);}

    private void Trade(Func<TradeResult> action, int page = 0)
    {
        if (!IsShopping || _shopPage != page) return;
        int limit=Input.IsKeyPressed(Key.Shift)?5:1;
        int completed=0;
        TradeResult result=TradeResult.Unavailable;
        for(int i=0;i<limit;i++)
        {
            result=action();
            if(result!=TradeResult.Success)break;
            completed++;
        }
        _feedback.Text = L.T(result switch {
            TradeResult.Success => "Trade complete!",
            TradeResult.InsufficientCoins => "Not enough coins.",
            TradeResult.BackpackFull => "Backpack is full.",
            TradeResult.MissingItem => "You don't have that item.",
            _ => "Trade unavailable."
        });
        if(limit>1 && completed>0) _feedback.Text=L.F("Traded {0} items",completed);
        Refresh();
    }

    private void UpdateOffers()
    {
        string[][] ids = {
            new[]{"moonroot_seed","moonroot","wood","stone","wooden_plank","stone_fitting"},
            new[]{"sunberry_seed","sunberry","frostbloom_seed","frostbloom"},
            new[]{"goldenwheat_seed","goldenwheat","wheat_flour","aether_thread"},
            new[]{"jadeleaf_seed","jadeleaf","jade_tea"},
            new[]{"sunpear","sunhoney"},
            new[]{"farm_egg","meadow_milk","meadow_cheese","golden_omelet"},
            new[]{"silverfin","amberfin","herb_fish","mooncap"},
            new[]{"duck_egg","duck_pastry","mooncap_soup","tideflower"},
            new[]{"starleaf_seed","starleaf","starleaf_tonic","sunpear_juice"}
        };
        Button[][] pages = {_offers,_cropOffers,_grainOffers,_teaOffers,_orchardOffers,_livestockOffers,_fishOffers,_duckOffers,_artisanOffers};
        for (int i=0;i<pages[_shopPage].Length;i++)
        {
            Button button=pages[_shopPage][i];
            string id=ids[_shopPage][i];
            var item=GD.Load<ItemDefinition>($"res://resources/items/{id}.tres");
            if (item == null) continue;
            var seed=CropCatalog.BySeed(id);
            int owned=_bag.Count(id);
            button.Icon=item.Icon;
            button.ExpandIcon=true;
            button.AddThemeConstantOverride("icon_max_width",20);
            button.TooltipText=L.F("Owned: {0}",owned)+"\n"+L.T("Shift + click: up to 5");
            string blocked=seed.HasValue
                ? (_model.Coins<seed.Value.SeedPrice?"Not enough coins.":!_bag.CanAdd(item,1)?"Backpack is full.":"")
                : (owned==0?"You don't have that item.":"");
            button.Disabled=blocked.Length>0;
            if(button.Disabled)button.TooltipText+="\n"+L.T(blocked);
            button.ThemeTypeVariation=seed.HasValue?AetherButtonSkin.Primary:AetherButtonSkin.Secondary;
        }
    }

    private void Refresh()
    {
        _dialogue.AddThemeFontSizeOverride("font_size",_preferences.Current.LargeDialogue?18:15);
        _objective.Text = L.T(_model.Quest switch {
            FirstFlowStage.NotStarted => "Visit Elara near the dry trough",
            FirstFlowStage.ChannelDiscovered => "THE FIRST FLOW: Align the runes",
            FirstFlowStage.FlowRestored => "THE FIRST FLOW: Return to Elara",
            FirstFlowStage.RewardClaimed => "THE FIRST FLOW: Complete",
            _ => "THE FIRST FLOW: Find Greenwood's source"
        });
        _balance.Text = L.F("Coins: {0}    |    Seeds: {1}    Moonroot: {2}",_model.Coins,_bag.Count("moonroot_seed"),_bag.Count("moonroot"));
        _dialogue.Text = L.T(_shopping
            ? (_shopPage==8 ? "Starleaf grows in spring and winter; the greenhouse grows crops out of season." : _shopPage==7 ? "Reed ducks live near the island fishpond." : _shopPage==6 ? "I buy fish and cooked fish from Willow Isle." : _shopPage==5 ? "I buy eggs, milk, cheese and omelets from your island farm." : _shopPage==4 ? "Sunpear trees and honey come from Willow Isle. I buy both." : _shopPage==3 ? "Jadeleaf grows in spring and autumn, in 3 watered days. Brew tea at the garden." : _shopPage==2 ? "Goldenwheat grows in spring, summer and autumn, in 3 watered days. Grind at the village mill." : _shopPage==1 ? "Sunberry: spring/summer, 3 watered days. Frostbloom: autumn/winter, 4 watered days." : "I buy your harvest, raw resources and crafted components. What would you like?")
            : _model.Quest == FirstFlowStage.NotStarted
            ? "Welcome, traveller! My research garden is drying out. The old channel runs from Greenwood. Could you find out why the water stopped?"
            : _model.Quest == FirstFlowStage.ChannelDiscovered
            ? "You found the old channel! Align the ancient runes to restore its Aether mechanism."
            : _model.Quest == FirstFlowStage.FlowRestored
            ? "Listen! Water is flowing again. Please take these three Moonroot seeds as thanks."
            : _model.Quest == FirstFlowStage.RewardClaimed
            ? (_model.HasNewGarden(_farm.Day) ? "Look at the new Moonroot seedlings! The garden is recovering." : "Thank you! Come back tomorrow to see what grows.")
            : "The source is in Greenwood. Look for the old water channel; the rare plants need its flow. Come back when you know more.");
        UpdateReveal();
        _accept.Visible = !_shopping && (_model.Quest == FirstFlowStage.NotStarted || _model.Quest == FirstFlowStage.FlowRestored);
        _accept.Text = L.T(_model.Quest == FirstFlowStage.FlowRestored ? "Claim 3 Moonroot seeds" : "Accept The First Flow");
        _trade.Visible = !_shopping;
        _back.Visible = !_shopping;
        foreach (Button offer in _offers) offer.Visible = _shopping && _shopPage==0;
        foreach (Button offer in _cropOffers) offer.Visible = _shopping && _shopPage==1;
        foreach(Button offer in _grainOffers)offer.Visible=_shopping&&_shopPage==2;
        _grainOffers[0].Text=L.T("Buy Goldenwheat: 4c");_grainOffers[1].Text=L.T("Sell Goldenwheat: 9c");_grainOffers[2].Text=L.T("Sell flour: 22c");_grainOffers[3].Text=L.T("Sell thread: 28c");
        foreach(Button offer in _teaOffers)offer.Visible=_shopping&&_shopPage==3;
        _teaOffers[0].Text=L.T("Buy Jadeleaf: 5c");_teaOffers[1].Text=L.T("Sell Jadeleaf: 12c");_teaOffers[2].Text=L.T("Sell tea: 16c");
        foreach(Button offer in _orchardOffers)offer.Visible=_shopping&&_shopPage==4;
        _orchardOffers[0].Text=L.T("Sell Sunpear: 12c");_orchardOffers[1].Text=L.T("Sell Sunhoney: 24c");
        foreach(Button offer in _livestockOffers)offer.Visible=_shopping&&_shopPage==5;
        string[] livestockLabels={"Sell egg: 12c","Sell milk: 16c","Sell cheese: 38c","Sell omelet: 24c"};for(int i=0;i<_livestockOffers.Length;i++)_livestockOffers[i].Text=L.T(livestockLabels[i]);
        foreach(Button offer in _fishOffers)offer.Visible=_shopping&&_shopPage==6;
        string[] fishLabels={"Sell Silverfin: 15c","Sell Amberfin: 28c","Sell herb fish: 32c","Sell Mooncap: 10c"};for(int i=0;i<_fishOffers.Length;i++)_fishOffers[i].Text=L.T(fishLabels[i]);
        foreach(Button offer in _duckOffers)offer.Visible=_shopping&&_shopPage==7;
        string[] duckLabels={"Sell duck egg: 18c","Sell duck pastry: 46c","Sell Mooncap soup: 23c","Sell Tideflower: 32c"};for(int i=0;i<_duckOffers.Length;i++)_duckOffers[i].Text=L.T(duckLabels[i]);
        foreach(Button offer in _artisanOffers)offer.Visible=_shopping&&_shopPage==8;
        string[] artisanLabels={"Buy Starleaf: 6c","Sell Starleaf: 16c","Sell tonic: 38c","Sell pear juice: 30c"};for(int i=0;i<_artisanOffers.Length;i++)_artisanOffers[i].Text=L.T(artisanLabels[i]);
        _shopPageButton.Visible = _shopPrevButton.Visible = _shopping;_shopPrevButton.Text=L.T("Previous page");
        _shopPageButton.Text = L.T(_shopPage==0?"New crops (2/9)":_shopPage==1?"Grain & flour (3/9)":_shopPage==2?"Tea crops (4/9)":_shopPage==3?"Orchard goods (5/9)":_shopPage==4?"Livestock goods (6/9)":_shopPage==5?"Fishing goods (7/9)":_shopPage==6?"Duck goods (8/9)":_shopPage==7?"Artisan goods (9/9)":"General goods (1/9)");
        string[] newLabels = {"Buy Sunberry: 4c","Sell Sunberry: 10c","Buy Frostbloom: 5c","Sell Frostbloom: 14c"};
        for (int i=0;i<_cropOffers.Length;i++) _cropOffers[i].Text=L.T(newLabels[i]);
        _panel.GetNode<Button>("ShopBack").Visible = _shopping;
        _balance.Position = new Vector2(14, 175);
        UpdateOffers();
        _panel.GetNode<Label>("Title").Text = L.T(_shopping ? "ELARA  /  Trade" : "ELARA  /  Seed Keeper");
    }
}
