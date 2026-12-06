using Godot;
using PixelFantasy.Systems;

namespace PixelFantasy.UI;

// Animation never owns visibility or input: modal transitions remain synchronous.
public static class MenuMotion
{
    public static void Enter(Control panel)
    {
        var preferences = panel.GetNode<PreferenceSession>("/root/PreferenceSession");
        panel.Modulate = Colors.White;
        if (preferences.Current.ReducedMotion) return;
        panel.Modulate = new Color(1, 1, 1, 0.65f);
        panel.CreateTween().SetPauseMode(Tween.TweenPauseMode.Process)
            .TweenProperty(panel, "modulate", Colors.White, 0.18);
    }
}

