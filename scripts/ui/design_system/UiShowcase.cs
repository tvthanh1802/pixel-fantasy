using Godot;
using System;

namespace PixelFantasy.UI;

public partial class UiShowcase : Control
{
    private VBoxContainer _content;
    private Label _notice;
    private PanelContainer _sample;
    private OptionButton _material;
    private OptionButton _textSize;
    public override void _Ready()
    {
        PFTheme.Apply(this);
        var background = new ColorRect { Color = new Color("172721"), MouseFilter = MouseFilterEnum.Ignore };
        AddChild(background);
        background.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        var outer = new MarginContainer();
        AddChild(outer);
        outer.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect, LayoutPresetMode.Minsize, 12);
        var shell = PFComponents.PFWindow("PIXELFANTASY / UI DESIGN LAB", out VBoxContainer body);
        outer.AddChild(shell);
        var settings = new HBoxContainer();
        body.AddChild(settings);
        _material = PFComponents.PFDropdown(Enum.GetNames<PFMaterial>());
        _textSize = PFComponents.PFDropdown("12", "14", "18", "22");
        _material.Select(0); _textSize.Select(1);
        settings.AddChild(_material); settings.AddChild(_textSize);
        _material.ItemSelected += _ => RefreshTheme();
        _textSize.ItemSelected += _ => RefreshTheme();
        var tabs = PFComponents.PFTabBar("Controls", "Icons", "Tiếng Việt");
        body.AddChild(tabs);
        _content = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        body.AddChild(PFComponents.PFScrollView(_content));
        tabs.TabChanged += index => ShowPage((int)index);
        _notice = PFComponents.PFNotification("Select any control to test focus, hover and interaction.");
        body.AddChild(_notice);
        ShowPage(0);
    }
    private void RefreshTheme()
    {
        PFTheme.Apply(this, (PFMaterial)_material.Selected, int.Parse(_textSize.GetItemText(_textSize.Selected)));
    }
    private void ShowPage(int page)
    {
        foreach (Node child in _content.GetChildren()) { _content.RemoveChild(child); child.QueueFree(); }
        if (page == 0)
        {
            var buttons = new HFlowContainer();
            _content.AddChild(buttons);
            foreach (string role in new[] { AetherButtonSkin.Primary, AetherButtonSkin.Secondary, AetherButtonSkin.Danger, AetherButtonSkin.Selected })
                buttons.AddChild(PFComponents.PFButton(role.Replace("Aether", ""), PFIcon.Star, role, () => Notify(role)));
            buttons.AddChild(new Button { Text = "Disabled", Disabled = true });
            var slots = new HBoxContainer();
            _content.AddChild(slots);
            foreach (PFIcon icon in new[] { PFIcon.Bag, PFIcon.Sword, PFIcon.Potion, PFIcon.Leaf })
                slots.AddChild(PFComponents.PFItemSlot(icon, icon.ToString(), icon == PFIcon.Bag));
            _content.AddChild(PFComponents.PFProgressBar(65));
            var slider = PFComponents.PFSlider(65);
            _content.AddChild(slider);
            slider.ValueChanged += value => Notify($"Value: {value:0}");
            _sample = PFComponents.PFWindow("Sample window / Cửa sổ mẫu", out VBoxContainer sampleBody);
            sampleBody.AddChild(new Label { Text = "Gỗ sáng • Ánh vàng • Hoa lá" });
            var actions = new HFlowContainer();
            _content.AddChild(actions);
            actions.AddChild(PFComponents.PFButton("Open", PFIcon.Home, pressed: () => PFMotion.Reveal(_sample)));
            actions.AddChild(PFComponents.PFButton("Close", PFIcon.Close, pressed: () => PFMotion.FadeOut(_sample)));
            actions.AddChild(PFComponents.PFButton("Confirm", PFIcon.Check, pressed: Confirm));
            _content.AddChild(_sample);
            _content.AddChild(PFComponents.PFInfoPanel("Nhiệm vụ", "Khôi phục nguồn nước Greenhaven."));
        }
        else if (page == 1)
        {
            foreach (PFIcon icon in Enum.GetValues<PFIcon>())
            {
                var row = new HBoxContainer();
                row.AddChild(new Label { Text = icon.ToString(), CustomMinimumSize = new Vector2(105, 0) });
                foreach (PFIconState state in Enum.GetValues<PFIconState>())
                {
                    var texture = new TextureRect { Texture = PFTheme.Icon(icon, state, 32), TooltipText = state.ToString(), MouseFilter = MouseFilterEnum.Stop };
                    row.AddChild(texture);
                }
                _content.AddChild(row);
            }
        }
        else
        {
            foreach (string text in new[] { "Tiếng Việt – English", "Greenhaven · Làng Xanh", "Hành trang, nhiệm vụ, chế tạo, rèn đồ và nấu ăn", "Ă Â Đ Ê Ô Ơ Ư · ă â đ ê ô ơ ư", "Ắ Ằ Ẳ Ẵ Ặ · ấ ầ ẩ ẫ ậ · ớ ờ ở ỡ ợ", "Tìm đường tới khu rừng huyền bí." })
                _content.AddChild(PFComponents.PFNotification(text));
        }
        PFMotion.Transition(_content);
    }
    private void Confirm()
    {
        var dialog = PFComponents.PFConfirmDialog("Confirm", "Xác nhận thao tác?", () => Notify("Confirmed / Đã xác nhận"));
        AddChild(dialog);
        dialog.Confirmed += dialog.QueueFree;
        dialog.Canceled += dialog.QueueFree;
        dialog.PopupCentered();
    }
    private void Notify(string message)
    {
        _notice.Text = message;
        PFMotion.Reveal(_notice, PFMotion.NotificationSeconds);
    }
}
