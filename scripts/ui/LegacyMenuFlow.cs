using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

namespace PixelFantasy.UI;

/// <summary>Reflows legacy modal controls without changing their node paths or callbacks.
/// Content keeps its semantic reading order; the panel clips only the scroll viewport.</summary>
internal static class LegacyMenuFlow
{
    public static void Attach(Panel panel)
    {
        if (panel.HasMeta("legacy_flow")) return;
        panel.SetMeta("legacy_flow", true);
        var flow = new LegacyMenuFlowDriver();
        panel.AddChild(flow);
        flow.Initialize(panel);
    }
}

internal partial class LegacyMenuFlowDriver : Node
{
    private Panel _panel;
    private VScrollBar _scroll;
    private readonly List<(Control Control, Vector2 Origin, float Width)> _items = new();
    private readonly Dictionary<Control, Vector2> _positions = new();
    private string _signature;
    private readonly Dictionary<Button, Label> _wrappedButtons = new();
    private bool _layingOut;
    public void Initialize(Panel panel)
    {
        _panel = panel;
        ProcessMode = ProcessModeEnum.Always;
        panel.ClipContents = true;
        foreach (Node node in panel.GetChildren())
        {
            if (node is Panel decoration) { decoration.Hide(); continue; }
            if (node is not (Label or Button or TextureRect) || node is not Control item) continue;
            _items.Add((item, item.Position, item.Size.X));
            if (item is Label label)
            {
                label.AutowrapMode = TextServer.AutowrapMode.WordSmart;
                label.TextOverrunBehavior = TextServer.OverrunBehavior.NoTrimming;
                label.VerticalAlignment = VerticalAlignment.Top;
                label.MinimumSizeChanged += () => { if (!_layingOut) _signature = null; };
            }
            if (item is Button button)
            {
                button.TextOverrunBehavior = TextServer.OverrunBehavior.NoTrimming;
                button.FocusEntered += () => EnsureVisible(button);
            }
        }
        _scroll = new VScrollBar { Name = "ContentScroll", FocusMode = Control.FocusModeEnum.None, Step = 1 };
        panel.AddChild(_scroll);
        _scroll.ValueChanged += _ => ApplyOffset();
        panel.GuiInput += input =>
        {
            if (input is InputEventMouseButton m && m.Pressed && (m.ButtonIndex == MouseButton.WheelDown || m.ButtonIndex == MouseButton.WheelUp))
            {
                _scroll.Value += m.ButtonIndex == MouseButton.WheelDown ? 40 : -40;
                panel.AcceptEvent();
            }
            if (input is InputEventScreenDrag drag) { _scroll.Value -= drag.Relative.Y; panel.AcceptEvent(); }
        };
    }

    public override void _Process(double delta)
    {
        if (!_panel.IsVisibleInTree()) { _signature = null; return; }
        foreach (var decoration in _panel.GetChildren().OfType<Panel>()) decoration.Hide();
        string signature = _panel.Size + string.Join("|", _items.Select(x =>
            x.Control.Visible ? x.Control switch
            {
                Label label => label.Text + ":" + label.GetThemeFontSize("font_size"),
                Button button => button.Text + ":" + button.Disabled,
                _ => "image"
            } : "-"));
        if (_signature != signature) { _signature = signature; Reflow(); }
    }

    private void Reflow()
    {
        _layingOut = true;
        float available = Math.Max(100, _panel.Size.X - 42), y = 12, x = 12, rowHeight = 0;
        float originalY = float.MinValue;
        _positions.Clear();
        foreach (var entry in _items.OrderBy(e => e.Origin.Y).ThenBy(e => e.Origin.X))
        {
            var item = entry.Control;
            if (!item.Visible) continue;
            float width = Math.Clamp(entry.Width, 44, available);
            if (item is Button button)
            {
                // Restore native caption metrics before deciding whether it needs a
                // wrapped visual label. Native Text remains the accessible caption.
                button.ClipText = false;
                float natural = button.GetMinimumSize().X + 6;
                width = Math.Clamp(Math.Max(width, natural), 44, available);
                ConfigureCaption(button, natural > available, width);
            }
            if (item is Label label && entry.Width >= available * .55f) width = available;
            if (originalY != float.MinValue && (entry.Origin.Y - originalY > 9 || x + width > available + 12))
            { y += rowHeight + 6; x = 12; rowHeight = 0; originalY = float.MinValue; }
            if (originalY == float.MinValue) originalY = entry.Origin.Y;
            if (item is TextureRect) item.Size = new Vector2(width, Math.Min(width, 110));
            else
            {
                item.Size = new Vector2(width, 0);
                var min = item.GetMinimumSize();
                float height = Math.Max(item is Button ? 32 : 18, min.Y);
                if (item is Button b && _wrappedButtons.TryGetValue(b, out var caption) && caption.Visible)
                    height = Math.Max(height, caption.GetMinimumSize().Y + 12);
                item.Size = new Vector2(width, height);
            }
            _positions[item] = new Vector2(x, y);
            rowHeight = Math.Max(rowHeight, item.Size.Y);
            x += item.Size.X + 6;
        }
        _scroll.Position = new Vector2(_panel.Size.X - 22, 8);
        _scroll.Size = new Vector2(14, _panel.Size.Y - 16);
        _scroll.MaxValue = Math.Max(_panel.Size.Y, y + rowHeight + 12);
        _scroll.Page = _panel.Size.Y;
        _scroll.Visible = _scroll.MaxValue > _scroll.Page;
        _layingOut = false;
        ApplyOffset();
        MenuAccess.FocusFirst(_panel.GetParent() is Control parent && parent.HasMeta("menu_access") ? parent : _panel);
        if (_panel.GetViewport().GuiGetFocusOwner() is Control focused && _positions.ContainsKey(focused)) EnsureVisible(focused);
    }

    private void ConfigureCaption(Button button, bool wrap, float width)
    {
        if (!_wrappedButtons.TryGetValue(button, out var caption))
        {
            if (!wrap) return;
            caption = new Label { Name = "WrappedCaption", MouseFilter = Control.MouseFilterEnum.Ignore,
                AutowrapMode = TextServer.AutowrapMode.WordSmart, HorizontalAlignment = HorizontalAlignment.Center };
            button.AddChild(caption);
            caption.MinimumSizeChanged += () => { if (!_layingOut) _signature = null; };
            _wrappedButtons[button] = caption;
        }
        caption.Visible = wrap;
        button.ClipText = wrap;
        foreach (var key in new[] { "font_color", "font_hover_color", "font_pressed_color", "font_focus_color", "font_disabled_color", "font_hover_pressed_color" })
        {
            if (wrap) button.AddThemeColorOverride(key, Colors.Transparent);
            else button.RemoveThemeColorOverride(key);
        }
        if (!wrap) return;
        caption.Text = button.Text;
        caption.AddThemeFontSizeOverride("font_size", button.GetThemeFontSize("font_size"));
        caption.AddThemeColorOverride("font_color", button.Disabled ? new Color("adad99") : new Color("fff2cf"));
        float inset = button.Icon == null ? 8 : 30;
        caption.Position = new Vector2(inset, 6);
        caption.Size = new Vector2(width - inset - 8, 0);
    }

    private void ApplyOffset()
    {
        if (_layingOut) return;
        foreach (var pair in _positions) pair.Key.Position = pair.Value - new Vector2(0, (float)_scroll.Value);
    }

    private void EnsureVisible(Control item)
    {
        if (!_positions.TryGetValue(item, out var pos)) return;
        if (pos.Y < _scroll.Value + 8) _scroll.Value = Math.Max(0, pos.Y - 8);
        else if (pos.Y + item.Size.Y > _scroll.Value + _panel.Size.Y - 8)
            _scroll.Value = pos.Y + item.Size.Y - _panel.Size.Y + 8;
    }
}
