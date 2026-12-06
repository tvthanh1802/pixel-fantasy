using Godot;
using System;
using PixelFantasy.UI;

namespace PixelFantasy.Tests;

public partial class UiDesignSystemTest : Node
{
    public override void _Ready()
    {
        try
        {
            var theme = GD.Load<Theme>("res://resources/ui/aether_theme.tres");
            if (theme.DefaultFont == null) throw new Exception("Bundled font missing");
            foreach (char glyph in "ăâđêôơưĂÂĐÊÔƠƯàáảãạằắẳẵặầấẩẫậèéẻẽẹềếểễệìíỉĩịòóỏõọồốổỗộờớởỡợùúủũụừứửữựỳýỷỹỵ".ToUpperInvariant()
                + "ăâđêôơưàáảãạằắẳẵặầấẩẫậèéẻẽẹềếểễệìíỉĩịòóỏõọồốổỗộờớởỡợùúủũụừứửữựỳýỷỹỵ")
                if (!theme.DefaultFont.HasChar(glyph)) throw new Exception($"Missing glyph: {glyph}");
            foreach (string role in new[] { "Button", "OptionButton", AetherButtonSkin.Primary, AetherButtonSkin.Secondary, AetherButtonSkin.Danger, AetherButtonSkin.Selected })
                foreach (string state in new[] { "normal", "hover", "pressed", "disabled", "focus", "hover_pressed" })
                    if (theme.GetStylebox(state, role) is not StyleBoxTexture) throw new Exception($"{role}/{state}");
            if (HubSkin.Frame() != theme.GetStylebox("panel", "Panel")) throw new Exception("HUD theme diverged");
            if (GD.Load<Texture2D>("res://assets/sprites/ui/aether/icon_atlas.png").GetSize() != new Vector2(180, 12))
                throw new Exception("Icon atlas dimensions");
            GD.Print("V2.7 UI DESIGN SYSTEM PASS");
            GetTree().Quit();
        }
        catch (Exception error)
        {
            GD.PushError(error.ToString());
            GetTree().Quit(1);
        }
    }
}
