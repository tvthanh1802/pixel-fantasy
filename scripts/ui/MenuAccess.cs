using System.Collections.Generic;
using System.Linq;
using Godot;

namespace PixelFantasy.UI;

internal static class MenuAccess
{
    internal static List<Control> Targets(Control root)
    {
        var result = new List<Control>();
        Collect(root, result);
        return result;
    }

    private static void Collect(Node parent, List<Control> result)
    {
        foreach (Node child in parent.GetChildren())
        {
            if (child is Window) continue; // native popup/window owns its own focus
            if (child is Control control && (!control.IsVisibleInTree() ||
                control.FocusBehaviorRecursive == Control.FocusBehaviorRecursiveEnum.Disabled)) continue;
            if (child is BaseButton button && !button.Disabled && button.FocusMode == Control.FocusModeEnum.All)
                result.Add(button);
            else if (child is LineEdit edit && edit.Editable && edit.FocusMode == Control.FocusModeEnum.All)
                result.Add(edit);
            else if (child is Slider slider && slider.Editable && slider.FocusMode == Control.FocusModeEnum.All)
                result.Add(slider);
            Collect(child, result);
        }
    }

    // Explicit circular horizontal navigation guarantees reachability even for
    // irregular grids. Up/down prefer nearest row, then fall back to the ring.
    internal static void Link(Control root, IReadOnlyList<Control> controls)
    {
        for (int i = 0; i < controls.Count; i++)
        {
            var current = controls[i];
            var next = controls[(i + 1) % controls.Count];
            var previous = controls[(i + controls.Count - 1) % controls.Count];
            var center = current.GetGlobalRect().GetCenter();
            Control Vertical(bool down, Control fallback) => controls
                .Where(c => c != current && (down ? c.GetGlobalRect().GetCenter().Y > center.Y + 4 :
                    c.GetGlobalRect().GetCenter().Y < center.Y - 4))
                .OrderBy(c => { var offset = c.GetGlobalRect().GetCenter() - center;
                    return Mathf.Abs(offset.Y) + Mathf.Abs(offset.X) * 2; })
                .FirstOrDefault() ?? fallback;
            current.FocusNeighborRight = current.GetPathTo(next);
            current.FocusNeighborLeft = current.GetPathTo(previous);
            current.FocusNeighborTop = current.GetPathTo(Vertical(false, previous));
            current.FocusNeighborBottom = current.GetPathTo(Vertical(true, next));
            current.FocusNext = current.GetPathTo(next);
            current.FocusPrevious = current.GetPathTo(previous);
        }
    }

    public static void FocusFirst(Control root)
    {
        if (!root.IsVisibleInTree()) return;
        var targets = Targets(root);
        Link(root, targets);
        var owner = root.GetViewport().GuiGetFocusOwner();
        if (!targets.Contains(owner)) targets.FirstOrDefault()?.GrabFocus();
        if (!root.HasMeta("menu_access"))
        {
            root.SetMeta("menu_access", true);
            var watcher = new MenuAccessWatcher();
            root.AddChild(watcher);
            watcher.Initialize(root);
        }
    }
}

// Keep route valid after a page change or action disables the selected button.
internal partial class MenuAccessWatcher : Node
{
    private Control _root;
    private List<Control> _previous = new();
    public void Initialize(Control root) { _root = root; ProcessMode = ProcessModeEnum.Always; }
    public override void _Input(InputEvent input)
    {
        if (_root.HasMeta("menu_access_suspended") || !_root.IsVisibleInTree() || input is not InputEventJoypadButton { Pressed: true } joy) return;
        var owner = _root.GetViewport().GuiGetFocusOwner();
        if (owner == null || !_root.IsAncestorOf(owner)) return;
        if (owner is Slider slider && joy.ButtonIndex is JoyButton.LeftShoulder or JoyButton.RightShoulder)
        {
            slider.Value += (joy.ButtonIndex == JoyButton.RightShoulder ? 1 : -1) * (slider.Step > 0 ? slider.Step : 1);
            _root.GetViewport().SetInputAsHandled();
            return;
        }
        NodePath path = joy.ButtonIndex switch
        {
            JoyButton.DpadRight => owner.FocusNeighborRight,
            JoyButton.DpadLeft => owner.FocusNeighborLeft,
            JoyButton.DpadUp => owner.FocusNeighborTop,
            JoyButton.DpadDown => owner.FocusNeighborBottom,
            _ => null
        };
        if (string.IsNullOrEmpty(path?.ToString())) return;
        if (owner.GetNodeOrNull<Control>(path) is not Control target || !MenuAccess.Targets(_root).Contains(target)) return;
        target.GrabFocus();
        _root.GetViewport().SetInputAsHandled();
    }

    public override void _Process(double delta)
    {
        if (_root.HasMeta("menu_access_suspended") || !_root.IsVisibleInTree()) { _previous.Clear(); return; }
        var targets = MenuAccess.Targets(_root);
        if (_previous.SequenceEqual(targets)) return;
        var owner = _root.GetViewport().GuiGetFocusOwner();
        MenuAccess.Link(_root, targets);
        if (owner == null || _root.IsAncestorOf(owner))
            if (!targets.Contains(owner)) targets.FirstOrDefault()?.GrabFocus();
        _previous = targets;
    }
}
