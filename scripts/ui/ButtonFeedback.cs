using Godot;
using PixelFantasy.Systems;

namespace PixelFantasy.UI;

// One registration per control. Cosmetic effects never resize the clickable region.
public partial class ButtonFeedback : Node
{
    private PreferenceSession _prefs;
    private AudioStreamPlayer _click;
    public override void _Ready()
    {
        _prefs = GetNodeOrNull<PreferenceSession>("/root/PreferenceSession");
        _click = new AudioStreamPlayer { Name = "UiClick", VolumeDb = -15 };
        AddChild(_click);
        GetTree().NodeAdded += OnNode;
    }

    public override void _ExitTree() => GetTree().NodeAdded -= OnNode;

    private void Click()
    {
        if (DisplayServer.GetName() == "headless") return;
        _click.Stream ??= GD.Load<AudioStream>("res://assets/audio/ui_click.wav");
        if (AudioServer.GetBusIndex("SFX") >= 0) _click.Bus = "SFX";
        _click.Play();
    }

    private void OnNode(Node node)
    {
        if (node is not BaseButton button || button.HasMeta("aether_feedback_registered")) return;
        button.SetMeta("aether_feedback_registered", true);
        button.MouseDefaultCursorShape = Control.CursorShape.PointingHand;
        if (button is Button textButton) AetherButtonSkin.Apply(textButton);
        Tween tween = null;
        bool hovered = false, held = false;
        void Refresh()
        {
            if (!GodotObject.IsInstanceValid(button) || !button.IsInsideTree()) return;
            if (tween != null && tween.IsValid()) tween.Kill();
            Color color = button.Disabled ? Colors.White : held ? new Color(.83f, .85f, .79f)
                : hovered ? new Color(1.06f, 1.06f, 1.06f) : Colors.White;
            if ((_prefs ??= GetNodeOrNull<PreferenceSession>("/root/PreferenceSession"))?.Current.ReducedMotion == true)
            {
                button.SelfModulate = color;
                return;
            }
            tween = button.CreateTween().SetPauseMode(Tween.TweenPauseMode.Process);
            tween.TweenProperty(button, "self_modulate", color, .085);
        }
        button.MouseEntered += () => { hovered = true; Refresh(); };
        button.MouseExited += () => { hovered = false; held = false; Refresh(); };
        button.ButtonDown += () => { held = true; Refresh(); };
        button.ButtonUp += () => { held = false; Refresh(); };
        button.VisibilityChanged += () => { if (!button.IsVisibleInTree()) { held = hovered = false; Refresh(); } };
        button.Pressed += () => { if (!button.Disabled) Click(); };
    }
}
