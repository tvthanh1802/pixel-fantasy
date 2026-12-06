using System;
using System.Collections.Generic;
using Godot;

namespace PixelFantasy.UI;

public enum PFMaterial { Greenhaven, Aether, Frostlands, Moonlight, Parchment, HighContrast }
public enum PFIconState { Normal, Selected, Disabled, Locked }
public enum PFIcon { Bag, Sword, Leaf, Map, Hammer, Pot, Heart, Crystal, Sun, Person, Book, Gear, Coin, Home, Fish, Water, Moon, Flame, Lock, Check, Close, Arrow, Chest, Potion, Star, BagAdd, SwordAdd, LeafAdd, MapAdd, HammerAdd, PotAdd, HeartAdd, CrystalAdd, SunAdd, PersonAdd, BookAdd, GearAdd, CoinAdd, HomeAdd, FishAdd, WaterAdd, MoonAdd, FlameAdd, LockAdd, CheckAdd, CloseAdd, ArrowAdd, ChestAdd, PotionAdd, StarAdd, BagRemove, SwordRemove, LeafRemove, MapRemove, HammerRemove, PotRemove, HeartRemove, CrystalRemove, SunRemove, PersonRemove, BookRemove, GearRemove, CoinRemove, HomeRemove, FishRemove, WaterRemove, MoonRemove, FlameRemove, LockRemove, CheckRemove, CloseRemove, ArrowRemove, ChestRemove, PotionRemove, StarRemove, BagUpgrade, SwordUpgrade, LeafUpgrade, MapUpgrade, HammerUpgrade, PotUpgrade, HeartUpgrade, CrystalUpgrade, SunUpgrade, PersonUpgrade, BookUpgrade, GearUpgrade, CoinUpgrade, HomeUpgrade, FishUpgrade, WaterUpgrade, MoonUpgrade, FlameUpgrade, LockUpgrade, CheckUpgrade, CloseUpgrade, ArrowUpgrade, ChestUpgrade, PotionUpgrade, StarUpgrade }

/// <summary>Scoped themes keep legacy HUD layouts and other branches independent.</summary>
public static class PFTheme
{
    private const string Root = "res://assets/sprites/ui/design_system/";
    private static readonly Dictionary<(PFMaterial, int), Theme> Themes = new();
    private static readonly Dictionary<(PFIcon, PFIconState, int), AtlasTexture> Icons = new();
    public static Theme Get(PFMaterial material = PFMaterial.Greenhaven, int fontSize = 14)
    {
        if (!Enum.IsDefined(material)) throw new ArgumentOutOfRangeException(nameof(material));
        if (fontSize is < 12 or > 22) throw new ArgumentOutOfRangeException(nameof(fontSize));
        if (Themes.TryGetValue((material, fontSize), out Theme cached)) return cached;
        var theme = (Theme)GD.Load<Theme>("res://resources/ui/aether_theme.tres").Duplicate();
        theme.DefaultFontSize = fontSize;
        theme.SetTypeVariation("PFHeading", "Label");
        theme.SetFont("font", "PFHeading", GD.Load<FontFile>("res://assets/fonts/NotoSerif-Regular.ttf"));
        theme.SetFontSize("font_size", "PFHeading", fontSize + 4);
        string name = material == PFMaterial.HighContrast ? "high_contrast" : material.ToString().ToLowerInvariant();
        var frame = new StyleBoxTexture { Texture = GD.Load<Texture2D>(Root + $"frame_{name}.png") };
        foreach (Side side in new[] { Side.Left, Side.Top, Side.Right, Side.Bottom })
        {
            frame.SetTextureMargin(side, 10);
            frame.SetContentMargin(side, 10);
        }
        foreach (string type in new[] { "Panel", "PanelContainer", "PopupMenu", "TooltipPanel" })
            theme.SetStylebox("panel", type, frame);
        Color text = material == PFMaterial.HighContrast ? Colors.White : new Color("f8e8c7");
        theme.SetColor("font_color", "Label", text);
        theme.SetStylebox("background", "ProgressBar", new StyleBoxFlat { BgColor = new Color("202b25"), BorderColor = text, BorderWidthBottom = 1, BorderWidthTop = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
        theme.SetStylebox("fill", "ProgressBar", new StyleBoxFlat { BgColor = material == PFMaterial.HighContrast ? new Color("ffdf55") : new Color("83ad65") });
        Color tint = material switch
        {
            PFMaterial.Aether => new Color("a7d7ff"),
            PFMaterial.Frostlands => new Color("b7dbff"),
            PFMaterial.Moonlight => new Color("dfc4ff"),
            PFMaterial.Parchment => new Color("fff0be"),
            _ => Colors.White
        };
        foreach (string type in new[] { "Button", "OptionButton", AetherButtonSkin.Secondary })
            foreach (string state in new[] { "normal", "hover", "pressed", "hover_pressed" })
            {
                var style = (StyleBoxTexture)theme.GetStylebox(state, type).Duplicate();
                style.ModulateColor = tint;
                theme.SetStylebox(state, type, style);
            }
        if (material == PFMaterial.HighContrast)
        {
            foreach (string type in new[] { "Button", "OptionButton", AetherButtonSkin.Primary, AetherButtonSkin.Secondary, AetherButtonSkin.Danger, AetherButtonSkin.Selected })
            {
                foreach (string state in new[] { "normal", "hover", "pressed", "disabled", "hover_pressed" })
                    theme.SetStylebox(state, type, new StyleBoxFlat { BgColor = new Color(state is "pressed" or "hover_pressed" ? "524100" : state == "hover" ? "303030" : "111111"), BorderColor = state == "disabled" ? new Color("999999") : new Color("ffdf55"), BorderWidthLeft = 2, BorderWidthRight = 2, BorderWidthTop = 2, BorderWidthBottom = 2, ContentMarginLeft = 4, ContentMarginRight = 4, ContentMarginTop = 3, ContentMarginBottom = 3 });
                foreach (string color in new[] { "font_color", "font_hover_color", "font_pressed_color", "font_focus_color" }) theme.SetColor(color, type, Colors.White);
            }
        }
        Themes.Add((material, fontSize), theme);
        return theme;
    }
    public static Texture2D Icon(PFIcon icon, PFIconState state = PFIconState.Normal, int size = 16)
    {
        if (!Enum.IsDefined(icon) || !Enum.IsDefined(state) || size is not (16 or 32)) throw new ArgumentOutOfRangeException();
        if (!Icons.TryGetValue((icon, state, size), out AtlasTexture texture))
        {
            texture = new AtlasTexture { Atlas = GD.Load<Texture2D>(Root + $"icons_{size}.png"), Region = new Rect2((int)icon * size, (int)state * size, size, size) };
            Icons.Add((icon, state, size), texture);
        }
        return texture;
    }
    public static void Apply(Control root, PFMaterial material = PFMaterial.Greenhaven, int fontSize = 14)
    {
        root.Theme = Get(material, fontSize);
        root.TextureFilter = CanvasItem.TextureFilterEnum.Nearest;
    }
}
