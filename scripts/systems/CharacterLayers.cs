using Godot;
using System;
namespace PixelFantasy.Systems;

// Visible-pixel ownership generated with the original sprite drawing commands.
// All layers share the same 32px cell, origin and frame layout.
public static class CharacterLayers
{
    public enum Layer { Body, Hair, Eyes, Clothing, Accessory }
    private static readonly Color[] Markers={new("0000FF"),new("00FF00"),new("00FFFF"),new("FFFF00"),new("FF0000")};
    private static readonly string[][] Wardrobes={
        new[]{"344D32","506933","768A43"},new[]{"344D32","768A43","B5C66B"},
        new[]{"434650","676A70","D9B47C"},new[]{"244B57","337378","75B7B7"},
        new[]{"406554","768A43","B5C66B"},new[]{"AE794C","E8B85D","F6D889"},
        new[]{"794B32","A34C32","D96E41"},new[]{"244B57","77689B","DED6BB"}};
    public static Image[] Split(Image source,Image map,int wardrobe=0)
    {
        if(source.GetSize()!=map.GetSize())throw new ArgumentException("Layer dimensions differ");
        var layers=new Image[Markers.Length];
        for(int i=0;i<layers.Length;i++)layers[i]=Image.CreateEmpty(source.GetWidth(),source.GetHeight(),false,Image.Format.Rgba8);
        for(int y=0;y<source.GetHeight();y++)for(int x=0;x<source.GetWidth();x++)
        {
            var pixel=source.GetPixel(x,y);
            if(pixel.A==0)continue;
            uint marker=map.GetPixel(x,y).ToRgba32();
            int index=marker switch {0x0000FFFF=>0,0x00FF00FF=>1,0x00FFFFFF=>2,0xFFFF00FF=>3,0xFF0000FF=>4,_=>-1};
            if(index<0)throw new ArgumentException("Unowned sprite pixel");
            if(index==(int)Layer.Clothing&&wardrobe>0&&wardrobe<Wardrobes.Length&&y%32>=16&&y%32<=24)
            {
                uint value=pixel.ToRgba32();
                if(value!=new Color("492C1F").ToRgba32()&&value!=new Color("E8B85D").ToRgba32())
                {
                    float l=pixel.R*.2126f+pixel.G*.7152f+pixel.B*.0722f;pixel=new Color(Wardrobes[wardrobe][l<.24f?0:l<.53f?1:2]);
                }
            }
            layers[index].SetPixel(x,y,pixel);
        }
        return layers;
    }
    public static Image Compose(Image[] layers)
    {
        var result=Image.CreateEmpty(layers[0].GetWidth(),layers[0].GetHeight(),false,Image.Format.Rgba8);
        foreach(var layer in layers)
            for(int y=0;y<layer.GetHeight();y++)for(int x=0;x<layer.GetWidth();x++)
            {var pixel=layer.GetPixel(x,y);if(pixel.A>0)result.SetPixel(x,y,pixel);}
        return result;
    }
}
