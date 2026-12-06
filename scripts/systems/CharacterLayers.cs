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
            // Original season-specific embroidered trim, clipped to garment ownership.
            if(index==(int)Layer.Clothing&&wardrobe>=4&&wardrobe<=7&&pixel.A>0)
            {
                int lx=x%32,ly=y%32;
                if(ly>=18&&ly<=23&&lx>=11&&lx<=20&&pixel.ToRgba32()!=new Color("492C1F").ToRgba32())
                {
                    bool stitch=wardrobe switch {4=>ly==19&&lx%3==0,5=>ly==22&&lx%2==0,6=>ly==18&&(lx+ly)%3==0,7=>ly==19||ly==22,_=>false};
                    if(stitch)pixel=new Color(wardrobe==4?"B5C66B":wardrobe==5?"F6D889":wardrobe==6?"D96E41":"FFF0D2");
                }
            }
            layers[index].SetPixel(x,y,pixel);
        }
        // Seasonal tailoring uses additional geometry on the same 32px foot grid.
        // Only transparent pixels may be added, so hair, hands and boots keep ownership.
        if(wardrobe>=4&&wardrobe<=7)
        for(int cy=0;cy<source.GetHeight();cy+=32)for(int cx=0;cx<source.GetWidth();cx+=32)
        {
            var cloth=layers[(int)Layer.Clothing];
            for(int ly=16;ly<=25;ly++)
            {
                if(cy+ly>=source.GetHeight())continue;
                int left=32,right=-1;
                for(int lx=0;lx<32&&cx+lx<source.GetWidth();lx++)
                    if(cloth.GetPixel(cx+lx,cy+ly).A>0){left=Math.Min(left,lx);right=Math.Max(right,lx);}
                if(right<left)continue;
                bool widened=wardrobe switch {4=>ly>=16&&ly<=19,5=>ly==19,6=>ly>=22&&ly<=25,7=>ly>=16&&ly<=23,_=>false};
                if(!widened)continue;
                Color trim=new Color(Wardrobes[wardrobe][ly==19||ly==23?2:0]);
                foreach(int lx in new[]{left-1,right+1})
                    if(lx>=0&&lx<32&&cx+lx<source.GetWidth()&&source.GetPixel(cx+lx,cy+ly).A==0)
                        cloth.SetPixel(cx+lx,cy+ly,trim);
            }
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
