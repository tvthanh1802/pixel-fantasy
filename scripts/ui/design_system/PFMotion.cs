using Godot;
using PixelFantasy.Systems;

namespace PixelFantasy.UI;

/// <summary>Only animates opacity: anchors, hit targets and layout remain unchanged.</summary>
public static class PFMotion
{
    public const double HoverSeconds = .10, PressSeconds = .08, OpenSeconds = .20, CloseSeconds = .15, TabSeconds = .15, TooltipSeconds = .20, NotificationSeconds = .30;
    private const string TweenKey = "pf_motion";
    private static bool Reduced(Control control) => control.GetNodeOrNull<PreferenceSession>("/root/PreferenceSession")?.Current.ReducedMotion == true;
    public static void Reveal(Control control, double duration = OpenSeconds)
    {
        Stop(control);
        control.Show();
        if (!control.IsInsideTree() || Reduced(control)) { control.Modulate = new Color(control.Modulate, 1); return; }
        control.Modulate = new Color(control.Modulate, 0);
        Animate(control, 1, duration);
    }
    public static void Dismiss(Control control, double duration = CloseSeconds)
    {
        Stop(control);
        // Modal panels close immediately to avoid leaving hidden interactive controls.
        control.Hide();
        control.Modulate = new Color(control.Modulate, 1);
    }
    // For non-modal visual panels: fade without accepting additional input.
    public static void FadeOut(Control control, double duration = CloseSeconds)
    {
        if (!control.Visible || control.HasMeta("pf_restore_mouse")) return;
        Stop(control);
        if (!control.IsInsideTree() || Reduced(control)) { Dismiss(control); return; }
        var focused=control.GetViewport().GuiGetFocusOwner();
        if(focused!=null&&(focused==control||control.IsAncestorOf(focused)))focused.ReleaseFocus();
        var mouse = control.MouseBehaviorRecursive;
        var focus = control.FocusBehaviorRecursive;
        control.MouseBehaviorRecursive = Control.MouseBehaviorRecursiveEnum.Disabled;
        control.FocusBehaviorRecursive = Control.FocusBehaviorRecursiveEnum.Disabled;
        control.SetMeta("pf_restore_mouse", (int)mouse);
        control.SetMeta("pf_restore_focus", (int)focus);
        var tween = control.CreateTween().SetPauseMode(Tween.TweenPauseMode.Process);
        control.SetMeta(TweenKey, tween);
        tween.TweenProperty(control, "modulate:a", 0f, duration);
        tween.TweenCallback(Callable.From(() => { control.Hide(); control.Modulate = new Color(control.Modulate, 1); RestoreInput(control); }));
    }
    private static void RestoreInput(Control control)
    {
        if (!control.HasMeta("pf_restore_mouse")) return;
        control.MouseBehaviorRecursive = (Control.MouseBehaviorRecursiveEnum)control.GetMeta("pf_restore_mouse").AsInt32();
        control.FocusBehaviorRecursive = (Control.FocusBehaviorRecursiveEnum)control.GetMeta("pf_restore_focus").AsInt32();
        control.RemoveMeta("pf_restore_mouse");
        control.RemoveMeta("pf_restore_focus");
    }
    public static void Transition(Control control, double duration = TabSeconds) => Reveal(control, duration);
    private static void Animate(Control control, float alpha, double duration)
    {
        var tween = control.CreateTween().SetPauseMode(Tween.TweenPauseMode.Process);
        control.SetMeta(TweenKey, tween);
        tween.TweenProperty(control, "modulate:a", alpha, duration);
    }
    private static void Stop(Control control)
    {
        if (!control.HasMeta(TweenKey)) return;
        if (control.GetMeta(TweenKey).AsGodotObject() is Tween tween && GodotObject.IsInstanceValid(tween)) tween.Kill();
        control.RemoveMeta(TweenKey);
        RestoreInput(control);
    }
}
