using Godot;
using System.Collections.Generic;
using System;
namespace PixelFantasy.Player;

// Pixel-space pose synthesis. Only presentation changes: the collision root stays fixed.
// Four poses per action, generated from the customized idle sprite with integer coordinates.
public static class ActionPoseArt
{
    private static readonly Dictionary<(Texture2D,CharacterAction,int,bool),ImageTexture> Cache=new();
    private static readonly Queue<(Texture2D,CharacterAction,int,bool)> Order=new();
    public static Texture2D Frame(Texture2D source,CharacterAction action,int phase,bool left)
    {
        phase=Math.Clamp(phase,0,3);
        var key=(source,action,phase,left);
        if(Cache.TryGetValue(key,out var cached))return cached;
        var image=source.GetImage();
        if(source is AtlasTexture atlas)image=atlas.Atlas.GetImage().GetRegion(new Rect2I((Vector2I)atlas.Region.Position,(Vector2I)atlas.Region.Size));
        if(image==null||image.GetWidth()!=32||image.GetHeight()!=32)return source;
        var output=Image.CreateEmpty(32,32,false,Image.Format.Rgba8);
        int sign=left?-1:1;
        int intensity=phase==1||phase==2?2:1;
        for(int y=0;y<32;y++)for(int x=0;x<32;x++)
        {
            var c=image.GetPixel(x,y);if(c.A==0)continue;
            int nx=x,ny=y;
            switch(action)
            {
                case CharacterAction.Sleep:
                    nx=16+(y-16)*sign;ny=25-(x-16)/2;break;
                case CharacterAction.Sit:
                    ny=29-(29-y)*3/4;break;
                case CharacterAction.Dodge:
                    ny=29-(29-y)* (phase==1||phase==2?2:3)/4;nx=x+sign*(29-y)/12;break;
                case CharacterAction.Hit:
                    nx=x-sign*(29-y)*intensity/24;break;
                case CharacterAction.Plant:
                case CharacterAction.Harvest:
                    ny=y+(y<17?intensity:0);nx=x+sign*(y<17?intensity:0);break;
                case CharacterAction.Mine:
                case CharacterAction.Chop:
                case CharacterAction.Attack:
                    nx=x+sign*(y<23?(phase==1?-1:phase==2?2:0):0);
                    ny=y+(y<17&&phase==2?1:0);break;
                case CharacterAction.Water:
                case CharacterAction.Fish:
                    nx=x+sign*(y<24?intensity:0);break;
                default:
                    ny=y+(y<20&&phase==2?1:0);break;
            }
            if(nx>=0&&nx<32&&ny>=0&&ny<32)output.SetPixel(nx,ny,c);
        }
        var texture=ImageTexture.CreateFromImage(output);Cache[key]=texture;Order.Enqueue(key);
        if(Order.Count>96)Cache.Remove(Order.Dequeue());
        return texture;
    }
}
