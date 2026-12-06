using System.Collections.Generic;
using Godot;
namespace PixelFantasy.UI;

// Original Bright Cozy carved-wood nine-slice trim and hand-drawn HUD icon sheet.
public static class HubSkin
{
    private static readonly Dictionary<string, StyleBoxTexture> Frames = new();
    private static readonly Dictionary<int, AtlasTexture> Icons = new();
    private static Texture2D _gem, _iconAtlas;
    public static StyleBoxTexture Frame() => (StyleBoxTexture)GD.Load<Theme>("res://resources/ui/aether_theme.tres").GetStylebox("panel","Panel");
    public static StyleBoxTexture Frame(string kind)
    {
        kind = kind switch { "sky" => "sky", "wood" => "wood", "compact" => "compact", _ => "moss" };
        if(Frames.TryGetValue(kind,out var frame))return frame;
        string material = kind switch { "wood" => "frame_wood", "sky" => "frame_sky", "compact" => "hud_compact", _ => "frame_moss" };
        frame=new StyleBoxTexture{Texture=GD.Load<Texture2D>($"res://assets/sprites/ui/management/{material}.png")};
        foreach(var side in new[]{Side.Left,Side.Right,Side.Top,Side.Bottom})
        {
            frame.SetTextureMargin(side,10);
            frame.SetContentMargin(side,8);
        }
        Frames.Add(kind,frame);
        return frame;
    }
    public static Texture2D Icon(string name)
    {
        int index = name switch
        {
            "sun" => 0, "coin" => 1, "sprout" or "leaf" => 2,
            "cloud" => 3, "rain" => 4, "moon" => 5,
            "heart" => 6, "quest" => 7, "bolt" or "energy" => 8,
            _ => 7
        };
        if(Icons.TryGetValue(index,out var icon))return icon;
        _iconAtlas??=GD.Load<Texture2D>("res://assets/sprites/ui/bright_cozy/hud_icons.png");
        icon=new AtlasTexture{Atlas=_iconAtlas,Region=new Rect2(index*12,0,12,12)};
        Icons.Add(index,icon);
        return icon;
    }
    public static Texture2D Gem()
    {
        if(_gem!=null)return _gem;
        var image=Image.CreateEmpty(13,13,false,Image.Format.Rgba8);image.Fill(Colors.Transparent);
        for(int y=0;y<13;y++)for(int x=0;x<13;x++)
        {
            int d=System.Math.Abs(6-x)+System.Math.Abs(6-y);
            if(d<=6)image.SetPixel(x,y,d==6?new Color("473325"):d==5?new Color("d69136"):d==4?new Color("b5752e"):d==3?new Color("fff0a2"):new Color("f4c45d"));
        }
        _gem=ImageTexture.CreateFromImage(image);return _gem;
    }
    public static void Decorate(Control root,string name,Vector2 pos)
    {
        root.AddChild(new TextureRect{Name=name,Position=pos,Size=new Vector2(13,13),Texture=Gem(),ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,MouseFilter=Control.MouseFilterEnum.Ignore,TextureFilter=CanvasItem.TextureFilterEnum.Nearest});
    }
    public static Panel Plate(Control root,string name,Vector2 pos,Vector2 size,string kind="moss")
    {
        var p=new Panel{Name=name,Position=pos,Size=size,MouseFilter=Control.MouseFilterEnum.Ignore,TextureFilter=CanvasItem.TextureFilterEnum.Nearest};
        p.AddThemeStyleboxOverride("panel",Frame(kind));root.AddChild(p);return p;
    }
    public static void Caption(Label l,int size)
    {
        l.AddThemeFontSizeOverride("font_size",size);l.AddThemeColorOverride("font_color",new Color("f9e8bc"));
        l.AddThemeColorOverride("font_outline_color",new Color("30372c"));l.AddThemeConstantOverride("outline_size",1);
        l.AddThemeColorOverride("font_shadow_color",new Color("30372c"));l.AddThemeConstantOverride("shadow_offset_x",1);l.AddThemeConstantOverride("shadow_offset_y",1);
    }
}
