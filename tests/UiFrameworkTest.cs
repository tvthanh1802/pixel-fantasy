using Godot;
using System;
using PixelFantasy.UI;

namespace PixelFantasy.Tests;

public partial class UiFrameworkTest : Node
{
    public override void _Ready()
    {
        try
        {
            foreach (PFMaterial material in Enum.GetValues<PFMaterial>())
            {
                var theme = PFTheme.Get(material, 18);
                if (theme.DefaultFontSize != 18 || !theme.DefaultFont.HasChar('ệ') || theme.GetStylebox("panel", "Panel") is not StyleBoxTexture frame || frame.Texture == null)
                    throw new Exception($"Theme invalid: {material}");
                if (!theme.GetFont("font", "PFHeading").HasChar('ễ')) throw new Exception("Title font coverage");
                if (theme != PFTheme.Get(material, 18)) throw new Exception("Theme not cached");
            }
            foreach (PFIcon icon in Enum.GetValues<PFIcon>())
                foreach (PFIconState state in Enum.GetValues<PFIconState>())
                    foreach (int size in new[] { 16, 32 })
                    {
                        var tex = PFTheme.Icon(icon, state, size) as AtlasTexture;
                        if (tex.Atlas == null || tex.GetSize() != new Vector2(size, size) ||
                            tex.Region.End.X > tex.Atlas.GetWidth() || tex.Region.End.Y > tex.Atlas.GetHeight())
                            throw new Exception("Invalid icon region");
                    }
            if (Enum.GetValues<PFIcon>().Length != 100) throw new Exception("Icon count");
            var slot = PFComponents.PFItemSlot(PFIcon.Bag, "Túi đồ", true);
            AddChild(slot);
            if (!slot.ButtonPressed || slot.ThemeTypeVariation != AetherButtonSkin.Selected) throw new Exception("Slot selected state");
            slot.ButtonPressed = false;
            if (slot.ThemeTypeVariation != AetherButtonSkin.Secondary) throw new Exception("Slot normal state");
            var panel = PFComponents.PFWindow("Test", out VBoxContainer body);
            AddChild(panel);
            PFMotion.Reveal(panel);
            PFMotion.Dismiss(panel);
            if (panel.Visible) throw new Exception("Hidden panel captures input");
            PFMotion.Reveal(panel);
            if (!panel.Visible) throw new Exception("Panel did not reopen");
            var showcase = GD.Load<PackedScene>("res://scenes/ui/ui_showcase.tscn").Instantiate();
            AddChild(showcase);
            GD.Print("V2.7.1–V2.7.7 UI FRAMEWORK PASS");
            GetTree().Quit();
        }
        catch (Exception error) { GD.PushError(error.ToString()); GetTree().Quit(1); }
    }
}
