using System;
using System.Collections.Generic;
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
    private PreferenceSession _preferences;
    private Panel _portraitFrame, _speechFrame;
    private TextureRect _portrait;
    private Label _title;
    private readonly Dictionary<Button, (string ItemId, string Caption)> _offerInfo = new();
    private float _revealedCharacters;
    private bool _compact;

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
        // InventoryHud already carries the active objective; retain this node for legacy callers.
        _objective.Hide();

        _shield = new ColorRect { Name = "Backdrop", Color = new Color(0.12f, 0.20f, 0.15f, 0.18f), Visible = false, MouseFilter = Control.MouseFilterEnum.Stop };
        _root.AddChild(_shield);
        _shield.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        _panel = new Panel { Name = "DialoguePanel", Position = new Vector2(40, 44), Size = new Vector2(560, 308), Visible = false, MouseFilter = Control.MouseFilterEnum.Stop };
        _root.AddChild(_panel);
        _panel.AddThemeStyleboxOverride("panel", HubSkin.Frame("moss"));
        _portraitFrame = HubSkin.Plate(_panel, "PortraitFrame", new Vector2(9,10), new Vector2(120,120));
        _portraitFrame.AddThemeStyleboxOverride("panel", HubSkin.Frame("sky"));
        _speechFrame = HubSkin.Plate(_panel, "SpeechFrame", new Vector2(132,36), new Vector2(416,108));
        _speechFrame.AddThemeStyleboxOverride("panel", HubSkin.Frame("moss"));
        _portrait = new TextureRect { Name = "Portrait", Position = new Vector2(14, 15), Size = new Vector2(110, 110),
            Texture = GD.Load<Texture2D>("res://assets/sprites/npc/elara/portrait.png"),
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            MouseFilter = Control.MouseFilterEnum.Ignore };
        _panel.AddChild(_portrait);
        _title = MakeLabel(_panel, "Title", new Vector2(138, 12), new Vector2(300, 25), 19);
        _title.Text = "ELARA  /  Seed Keeper";
        HubSkin.Caption(_title, 19);
        _dialogue = MakeLabel(_panel, "Dialogue", new Vector2(138, 42), new Vector2(404, 100), 15);
        _dialogue.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        _dialogue.AddThemeColorOverride("font_color",new Color("fff3d6"));
        _panel.GuiInput += input => {
            if (IsOpen && !_shopping && input is InputEventMouseButton { ButtonIndex: MouseButton.Left, Pressed: true })
                RevealDialogue();
        };
        _dialogue.VerticalAlignment=VerticalAlignment.Top;
        _balance = MakeLabel(_panel, "Balance", new Vector2(14, 178), new Vector2(530, 22), 14);
        HubSkin.Caption(_balance, 14);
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
        // Starter shop is a consistent three-column grid with room for pixel icons.
        for (int i = 0; i < _offers.Length; i++)
        {
            _offers[i].Position = new Vector2(14 + (i % 3) * 180,204 + i / 3 * 34);
            _offers[i].Size = new Vector2(174,32);
        }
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
        SetProcess(false);
        Refresh();
    }

    // Reflow the same controls instead of constructing new nodes per conversation.
    private void LayoutDialogue(bool compact)
    {
        if (_compact == compact) return;
        _compact = compact;
        _panel.Position = compact ? new Vector2(40,152) : new Vector2(40,44);
        _panel.Size = compact ? new Vector2(560,200) : new Vector2(560,308);
        _portraitFrame.Size = compact ? new Vector2(104,104) : new Vector2(120,120);
        _portrait.Position = new Vector2(14,15);
        _portrait.Size = compact ? new Vector2(94,94) : new Vector2(110,110);
        _title.Position = compact ? new Vector2(122,12) : new Vector2(138,12);
        _speechFrame.Position = compact ? new Vector2(116,36) : new Vector2(132,36);
        _speechFrame.Size = compact ? new Vector2(432,108) : new Vector2(416,108);
        _dialogue.Position = compact ? new Vector2(122,42) : new Vector2(138,42);
        _dialogue.Size = compact ? new Vector2(420,100) : new Vector2(404,100);
        _feedback.Position = compact ? new Vector2(14,143) : new Vector2(14,278);
        _feedback.Size = compact ? new Vector2(530,18) : new Vector2(530,24);
        _feedback.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
        _balance.Visible = !compact;
        foreach (var button in new[] {_accept, _trade, _back})
            button.Position = new Vector2(button.Position.X, compact ? 160 : 204);
        _shield.Color = new Color(0.12f,0.20f,0.15f,compact ? .10f : .25f);
    }

    private void RevealDialogue()
    {
        _dialogue.VisibleCharacters = -1;
        _revealedCharacters = 0;
        SetProcess(false);
    }

    private void SetDialogue(string message)
    {
        if (_dialogue.Text == message) return;
        _dialogue.Text = message;
        if (!IsOpen || _shopping || _preferences.Current.ReducedMotion) { RevealDialogue(); return; }
        _revealedCharacters = 0;
        _dialogue.VisibleCharacters = 0;
        SetProcess(true);
    }

    public override void _Process(double delta)
    {
        if (!IsOpen || _shopping || _preferences.Current.ReducedMotion) { RevealDialogue(); return; }
        _revealedCharacters += (float)(delta * 66);
        if (_revealedCharacters >= _dialogue.GetTotalCharacterCount()) RevealDialogue();
        else _dialogue.VisibleCharacters = (int)_revealedCharacters;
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
        if (ShopItemId(name) is string itemId)
        {
            button.Icon = GD.Load<Texture2D>($"res://assets/sprites/ui/inventory/{itemId}.png");
            button.ExpandIcon = true;
            button.AddThemeConstantOverride("icon_max_width", 18);
            button.IconAlignment = HorizontalAlignment.Left;
            button.ThemeTypeVariation = name.StartsWith("Buy", StringComparison.Ordinal) ? AetherButtonSkin.Primary : AetherButtonSkin.Secondary;
            _offerInfo[button] = (itemId,text);
            // Localized labels may be longer than the narrow starter-page tiles.
            button.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
        }
        _panel.AddChild(button);
        return button;
    }

    private static string ShopItemId(string name) => name switch
    {
        "BuySeed" => "moonroot_seed", "SellCrop" => "moonroot", "SellWood" => "wood", "SellStone" => "stone",
        "SellPlank" => "wooden_plank", "SellFitting" => "stone_fitting",
        "BuySunberry" => "sunberry_seed", "SellSunberry" => "sunberry",
        "BuyFrostbloom" => "frostbloom_seed", "SellFrostbloom" => "frostbloom",
        "BuyWheat" => "goldenwheat_seed", "SellWheat" => "goldenwheat", "SellFlour" => "wheat_flour", "SellThread" => "aether_thread",
        "BuyJadeleaf" => "jadeleaf_seed", "SellJadeleaf" => "jadeleaf", "SellTea" => "jade_tea",
        "SellSunpear" => "sunpear", "SellSunhoney" => "sunhoney",
        "SellEgg" => "farm_egg", "SellMilk" => "meadow_milk", "SellCheese" => "meadow_cheese", "SellOmelet" => "golden_omelet",
        "SellSilverfin" => "silverfin", "SellAmberfin" => "amberfin", "SellHerbFish" => "herb_fish", "SellMooncap" => "mooncap",
        "SellDuckEgg" => "duck_egg", "SellDuckPastry" => "duck_pastry", "SellSoup" => "mooncap_soup", "SellTideflower" => "tideflower",
        "BuyStarleaf" => "starleaf_seed", "SellStarleaf" => "starleaf", "SellTonic" => "starleaf_tonic", "SellJuice" => "sunpear_juice",
        _ => null
    };

    public void Open()
    {
        _shield.Show();
        _panel.Show();
        // Reveal a new conversation even if the underlying quest stage hasn't changed.
        _dialogue.Text = "";
        ShowDialogue();
    }

    public void Close()
    {
        if (!IsOpen) return;
        _panel.Hide();
        _shield.Hide();
        RevealDialogue();
        LayoutDialogue(false);
        Closed?.Invoke();
    }

    public void Back()
    {
        if (_shopping) ShowDialogue();
        else Close();
    }

    public void Advance()
    {
        if (!IsOpen || _shopping) return;
        if (_dialogue.VisibleCharacters >= 0) { RevealDialogue(); return; }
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
        LayoutDialogue(false);
        RevealDialogue();
        _shopPage=0;
        _feedback.Text = L.T("Trade one item at a time.");
        Refresh();
    }

    private void ShowDialogue()
    {
        _shopping = false;
        LayoutDialogue(true);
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
        _feedback.Text = L.T(action() switch {
            TradeResult.Success => "Trade complete!",
            TradeResult.InsufficientCoins => "Not enough coins.",
            TradeResult.BackpackFull => "Backpack is full.",
            TradeResult.MissingItem => "You don't have that item.",
            _ => "Trade unavailable."
        });
        Refresh();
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
        SetDialogue(L.T(_shopping
            ? (_shopPage==8 ? "Starleaf grows in spring and winter; the greenhouse grows crops out of season." : _shopPage==7 ? "Reed ducks live near the island fishpond." : _shopPage==6 ? "I buy fish and cooked fish from Willow Isle." : _shopPage==5 ? "I buy eggs, milk, cheese and omelets from your island farm." : _shopPage==4 ? "Sunpear trees and honey come from Willow Isle. I buy both." : _shopPage==3 ? "Jadeleaf grows in spring and autumn, in 3 watered days. Brew tea at the garden." : _shopPage==2 ? "Goldenwheat grows in spring, summer and autumn, in 3 watered days. Grind at the village mill." : _shopPage==1 ? "Sunberry: spring/summer, 3 watered days. Frostbloom: autumn/winter, 4 watered days." : "I buy your harvest, raw resources and crafted components. What would you like?")
            : _model.Quest == FirstFlowStage.NotStarted
            ? "Welcome, traveller! My research garden is drying out. The old channel runs from Greenwood. Could you find out why the water stopped?"
            : _model.Quest == FirstFlowStage.ChannelDiscovered
            ? "You found the old channel! Align the ancient runes to restore its Aether mechanism."
            : _model.Quest == FirstFlowStage.FlowRestored
            ? "Listen! Water is flowing again. Please take these three Moonroot seeds as thanks."
            : _model.Quest == FirstFlowStage.RewardClaimed
            ? (_model.HasNewGarden(_farm.Day) ? "Look at the new Moonroot seedlings! The garden is recovering." : "Thank you! Come back tomorrow to see what grows.")
            : "The source is in Greenwood. Look for the old water channel; the rare plants need its flow. Come back when you know more."));
        _accept.Visible = !_shopping && (_model.Quest == FirstFlowStage.NotStarted || _model.Quest == FirstFlowStage.FlowRestored);
        _accept.Text = L.T(_model.Quest == FirstFlowStage.FlowRestored ? "Claim 3 Moonroot seeds" : "Accept The First Flow");
        _trade.Visible = !_shopping;
        _back.Visible = !_shopping;
        foreach (Button offer in _offers) offer.Visible = _shopping && _shopPage==0;
        foreach (Button offer in _cropOffers) offer.Visible = _shopping && _shopPage==1;
        foreach(Button offer in _grainOffers)offer.Visible=_shopping&&_shopPage==2;
        foreach(Button offer in _teaOffers)offer.Visible=_shopping&&_shopPage==3;
        foreach(Button offer in _orchardOffers)offer.Visible=_shopping&&_shopPage==4;
        foreach(Button offer in _livestockOffers)offer.Visible=_shopping&&_shopPage==5;
        foreach(Button offer in _fishOffers)offer.Visible=_shopping&&_shopPage==6;
        foreach(Button offer in _duckOffers)offer.Visible=_shopping&&_shopPage==7;
        foreach(Button offer in _artisanOffers)offer.Visible=_shopping&&_shopPage==8;
        _shopPageButton.Visible = _shopPrevButton.Visible = _shopping;_shopPrevButton.Text=L.T("Previous page");
        _shopPageButton.Text = L.T(_shopPage==0?"New crops (2/9)":_shopPage==1?"Grain & flour (3/9)":_shopPage==2?"Tea crops (4/9)":_shopPage==3?"Orchard goods (5/9)":_shopPage==4?"Livestock goods (6/9)":_shopPage==5?"Fishing goods (7/9)":_shopPage==6?"Duck goods (8/9)":_shopPage==7?"Artisan goods (9/9)":"General goods (1/9)");
        _panel.GetNode<Button>("ShopBack").Visible = _shopping;
        _title.Text = L.T(_shopping ? "ELARA  /  Trade" : "ELARA  /  Seed Keeper");
        _trade.Text = L.T("Trade seeds & goods");
        _back.Text = L.T("Close (Esc)");
        _panel.GetNode<Button>("ShopBack").Text = L.T("Back");
        foreach (var entry in _offerInfo)
        {
            var offer = entry.Key;
            var info = entry.Value;
            offer.Text = L.T(info.Caption);
            offer.TooltipText = offer.Text + "\n" + L.T("Backpack") + ": " + _bag.Count(info.ItemId);
        }
        if (_preferences.Current.ReducedMotion) RevealDialogue();
    }
}
