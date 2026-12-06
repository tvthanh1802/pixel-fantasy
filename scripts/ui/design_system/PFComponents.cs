using System;
using Godot;

namespace PixelFantasy.UI;

/// <summary>Factories intentionally return native Godot controls for easy scene integration.</summary>
public static class PFComponents
{
    public static Button PFButton(string text, PFIcon? icon = null, string role = AetherButtonSkin.Secondary, Action pressed = null)
    {
        var button = new Button { Text = text, ThemeTypeVariation = role, CustomMinimumSize = new Vector2(32, 26), MouseDefaultCursorShape = Control.CursorShape.PointingHand };
        if (icon.HasValue) button.Icon = PFTheme.Icon(icon.Value);
        if (pressed != null) button.Pressed += pressed;
        return button;
    }
    public static PanelContainer PFInfoPanel(string heading, string description)
    {
        PanelContainer panel = PFWindow(heading, out VBoxContainer body);
        panel.ThemeTypeVariation = "PFInfoPanel";
        body.AddChild(PFNotification(description));
        return panel;
    }
    public static PanelContainer PFPanel() => new() { MouseFilter = Control.MouseFilterEnum.Stop };
    public static PanelContainer PFWindow(string title, out VBoxContainer body)
    {
        var panel = PFPanel();
        body = new VBoxContainer();
        panel.AddChild(body);
        body.AddChild(new Label { Text = title, ThemeTypeVariation = "PFHeading", HorizontalAlignment = HorizontalAlignment.Center, MouseFilter = Control.MouseFilterEnum.Ignore });
        return panel;
    }
    public static void PFTooltip(Control control, string description) => control.TooltipText = description;
    public static Button PFItemSlot(PFIcon icon, string tooltip, bool selected = false)
    {
        var button = PFButton("", icon, selected ? AetherButtonSkin.Selected : AetherButtonSkin.Secondary);
        button.CustomMinimumSize = new Vector2(36, 36);
        button.ToggleMode = true;
        button.ButtonPressed = selected;
        button.Toggled += active => button.ThemeTypeVariation = active ? AetherButtonSkin.Selected : AetherButtonSkin.Secondary;
        PFTooltip(button, tooltip);
        return button;
    }
    public static ProgressBar PFProgressBar(double value, double max = 100) => new() { MaxValue = Math.Max(1, max), Value = value, ShowPercentage = false, CustomMinimumSize = new Vector2(90, 10), MouseFilter = Control.MouseFilterEnum.Ignore };
    public static TabBar PFTabBar(params string[] labels)
    {
        var tabs = new TabBar();
        foreach (string label in labels) tabs.AddTab(label);
        return tabs;
    }
    public static Label PFNotification(string message) => new() { Text = message, AutowrapMode = TextServer.AutowrapMode.WordSmart, MouseFilter = Control.MouseFilterEnum.Ignore };
    public static ConfirmationDialog PFConfirmDialog(string title, string message, Action confirmed)
    {
        var dialog = new ConfirmationDialog { Title = title, DialogText = message };
        if (confirmed != null) dialog.Confirmed += confirmed;
        return dialog;
    }
    public static ScrollContainer PFScrollView(Control content)
    {
        var scroll = new ScrollContainer { HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled, SizeFlagsVertical = Control.SizeFlags.ExpandFill };
        scroll.AddChild(content);
        return scroll;
    }
    public static HSlider PFSlider(double value, double min = 0, double max = 100) => new() { MinValue = min, MaxValue = max, Value = value, Step = 1, CustomMinimumSize = new Vector2(100, 22) };
    public static OptionButton PFDropdown(params string[] labels)
    {
        var dropdown = new OptionButton();
        foreach (string label in labels) dropdown.AddItem(label);
        return dropdown;
    }
}
