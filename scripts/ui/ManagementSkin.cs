using System.Collections.Generic;
using Godot;
namespace PixelFantasy.UI;
public static class ManagementSkin
{
    public const string Root="res://assets/sprites/ui/management/";
    private static readonly Dictionary<string,StyleBoxTexture> Frames=new();
    public static StyleBoxTexture Frame(string name)
    {
        if(Frames.TryGetValue(name,out var cached))return cached;
        var box=new StyleBoxTexture{Texture=GD.Load<Texture2D>(Root+name+".png")};
        foreach(var side in new[]{Side.Left,Side.Right,Side.Top,Side.Bottom})
        {box.SetTextureMargin(side,10);box.SetContentMargin(side,8);}
        return Frames[name]=box;
    }
    public static Label Header(Control parent,string name,string title,PFIcon icon,Vector2 position,Vector2 size)
    {
        var plaque=new Panel{Name=name,Position=position,Size=size,MouseFilter=Control.MouseFilterEnum.Ignore};
        plaque.AddThemeStyleboxOverride("panel",Frame("header_plaque"));parent.AddChild(plaque);
        plaque.AddChild(new TextureRect{Position=new(10,4),Size=new(17,17),Texture=PFTheme.Icon(icon),ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,MouseFilter=Control.MouseFilterEnum.Ignore});
        var label=new Label{Position=new(31,1),Size=new(size.X-39,size.Y-2),Text=title,VerticalAlignment=VerticalAlignment.Center,MouseFilter=Control.MouseFilterEnum.Ignore};
        label.AddThemeFontSizeOverride("font_size",15);label.AddThemeColorOverride("font_color",new Color("fff1c1"));plaque.AddChild(label);return label;
    }
}
