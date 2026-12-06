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
}
