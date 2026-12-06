using Godot;

namespace PixelFantasy.UI;

internal static class MenuAccess
{
    // Native focus navigation uses Godot's spatial neighbors; only visible, enabled
    // modal controls participate. Do not call on the gameplay HUD.
    public static void FocusFirst(Control root)
    {
        Control first = Find(root);
        first?.GrabFocus();
    }

    private static Control Find(Node parent)
    {
        foreach (Node child in parent.GetChildren())
        {
            if (child is Control control && !control.IsVisibleInTree()) continue;
            if (child is BaseButton button && !button.Disabled && button.FocusMode == Control.FocusModeEnum.All)
                return button;
            if (child is LineEdit edit && edit.Editable && edit.FocusMode == Control.FocusModeEnum.All)
                return edit;
            Control found = Find(child);
            if (found != null) return found;
        }
        return null;
    }
}
