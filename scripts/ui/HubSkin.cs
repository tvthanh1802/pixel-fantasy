using Godot;
namespace PixelFantasy.UI;

// Original nine-slice rustic wood trim, shared by the compact exploring HUD.
public static class HubSkin
{
    private static StyleBoxTexture _frame;
    private static Texture2D _gem;
    public static StyleBoxTexture Frame()
    {
        if(_frame!=null)return _frame;
        // Share the global theme's botanical nine-slice rather than a second palette.
        _frame=GD.Load<Theme>("res://resources/ui/aether_theme.tres")
            .GetStylebox("panel","Panel") as StyleBoxTexture;
        return _frame;
    }
    public static Texture2D Gem()
    {
        if(_gem!=null)return _gem;
        var image=Image.CreateEmpty(13,13,false,Image.Format.Rgba8);image.Fill(Colors.Transparent);
        for(int y=0;y<13;y++)for(int x=0;x<13;x++)
        {
            int d=System.Math.Abs(6-x)+System.Math.Abs(6-y);
            if(d<=6)image.SetPixel(x,y,d==6?new Color("34251e"):d==5?new Color("d69136"):d==4?new Color("8c562c"):d==3?new Color("fff0a2"):new Color("e7ab47"));
        }
        _gem=ImageTexture.CreateFromImage(image);return _gem;
    }
    public static void Decorate(Control root,string name,Vector2 pos)
    {
        root.AddChild(new TextureRect{Name=name,Position=pos,Size=new Vector2(13,13),Texture=Gem(),ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,MouseFilter=Control.MouseFilterEnum.Ignore});
    }
    public static Panel Plate(Control root,string name,Vector2 pos,Vector2 size)
    {
        var p=new Panel{Name=name,Position=pos,Size=size,MouseFilter=Control.MouseFilterEnum.Ignore};
        p.AddThemeStyleboxOverride("panel",Frame());root.AddChild(p);return p;
    }
    public static void Caption(Label l,int size)
    {
        l.AddThemeFontSizeOverride("font_size",size);l.AddThemeColorOverride("font_color",new Color("f9e8bc"));
        l.AddThemeColorOverride("font_shadow_color",new Color("252117"));l.AddThemeConstantOverride("shadow_offset_x",1);l.AddThemeConstantOverride("shadow_offset_y",1);
    }
}
