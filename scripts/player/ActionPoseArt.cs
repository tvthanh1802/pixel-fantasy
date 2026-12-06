using Godot;
using System.Collections.Generic;
using System;
using PixelFantasy.Systems;
namespace PixelFantasy.Player;

// Pre-authored independent 32px cells. Texture identity is cached, no per-tick image resampling.
public static class ActionPoseArt
{
    private static readonly Queue<(int,int,CharacterAction,int,int,CharacterAppearance)> Order=new();
    private static readonly Dictionary<(int,int,CharacterAction,int,int,CharacterAppearance),Texture2D> Cache=new();
    public static int Direction(Vector2 v)=>Mathf.Abs(v.X)>Mathf.Abs(v.Y)?(v.X<0?1:2):(v.Y<0?3:0);
    public static Texture2D Frame(Texture2D source,CharacterAction action,int phase,bool left)
        => Frame(source,action,phase,left?1:2,0,0);
    public static Texture2D Frame(Texture2D source,CharacterAction action,int phase,int direction,int gender,int wardrobe,CharacterAppearance appearance=default)
    {
        if(!appearance.IsValid)appearance=default;
        if(!Enum.IsDefined(action))return source;
        phase=Math.Clamp(phase,0,3);direction=Math.Clamp(direction,0,3);
        gender=Math.Clamp(gender,0,1);wardrobe=Math.Clamp(wardrobe,0,7);
        var key=(gender,wardrobe,action,phase,direction,appearance);
        if(Cache.TryGetValue(key,out var cached))return cached;
        var atlas=GD.Load<Texture2D>($"res://assets/sprites/player/production/action_{gender}_{wardrobe}.png");
        if(atlas==null)return source;
        var texture=new AtlasTexture{Atlas=atlas,Region=new Rect2(phase*32,((int)action*4+direction)*32,32,32),FilterClip=true};
        Texture2D result=texture;
        if(appearance.Hair!=0||appearance.Eyes!=0||appearance.Skin!=0)
        {
            var image=atlas.GetImage().GetRegion(new Rect2I(phase*32,((int)action*4+direction)*32,32,32));
            var maskAtlas=GD.Load<Texture2D>($"res://assets/sprites/player/production/action_{gender}_{wardrobe}_appearance_mask.png");
            if(maskAtlas==null||maskAtlas.GetSize()!=atlas.GetSize())return texture;
            var mask=maskAtlas.GetImage().GetRegion(new Rect2I(phase*32,((int)action*4+direction)*32,32,32));
            string[][] hair={new[]{"794B32","AE794C"},new[]{"434650","676A70"},new[]{"AE794C","E8B85D"},new[]{"A34C32","D96E41"}};
            string[] eyes={"492C1F","337378","506933","77689B"};
            string[][] skin={new[]{"FFF0D2","D9B47C","F0A16A"},new[]{"F6D889","D9B47C","AE794C"},new[]{"D9B47C","AE794C","A34C32"},new[]{"AE794C","794B32","A34C32"}};
            for(int y=0;y<32;y++)for(int x=0;x<32;x++)
            {
                uint marker=mask.GetPixel(x,y).ToRgba32();
                string replacement=marker switch {0xFF00FFFF=>hair[appearance.Hair][0],0xFF0080FF=>hair[appearance.Hair][1],0xFF8000FF=>eyes[appearance.Eyes],0x00FFFFFF=>skin[appearance.Skin][0],0x0080FFFF=>skin[appearance.Skin][1],0x00FF80FF=>skin[appearance.Skin][2],_=>null};
                if(replacement!=null&&image.GetPixel(x,y).A>0)image.SetPixel(x,y,new Color(replacement));
            }
            result=ImageTexture.CreateFromImage(image);
        }
        Cache[key]=result;Order.Enqueue(key);if(Order.Count>256)Cache.Remove(Order.Dequeue());return result;
    }
}
