using Godot;
using System.Collections.Generic;

namespace PixelFantasy.Systems;

// Cosmetic-only palette indices; zero is the original V4.0 appearance.
public readonly record struct CharacterAppearance(int Hair, int Eyes, int Skin, int Wardrobe=0)
{
    [System.Text.Json.Serialization.JsonIgnore]
    public bool IsValid => Hair is >=0 and <4 && Eyes is >=0 and <4 && Skin is >=0 and <4 && Wardrobe is >=0 and <8;
    public static readonly string[] WardrobeNames={"Travel","Farmer","Miner","Fisher","Spring","Summer","Autumn","Winter"};
    public static readonly string[] HairNames={"Chestnut","Midnight","Golden","Copper"};
    public static readonly string[] EyeNames={"Brown","Ocean","Forest","Amethyst"};
    public static readonly string[] SkinNames={"Ivory","Warm","Tan","Deep"};
}

public static class AppearanceFrames
{
    private static readonly string[][] Hair=new string[][]{new[]{"794B32","AE794C"},new[]{"434650","676A70"},new[]{"AE794C","E8B85D"},new[]{"A34C32","D96E41"}};
    private static readonly string[] Eyes={"492C1F","337378","506933","77689B"};
    private static readonly string[][] Skin=new string[][]{new[]{"FFF0D2","D9B47C","F0A16A"},new[]{"F6D889","D9B47C","AE794C"},new[]{"D9B47C","AE794C","A34C32"},new[]{"AE794C","794B32","A34C32"}};
    private static readonly Dictionary<(string,string,CharacterAppearance),SpriteFrames> Cache=new();
    private static readonly Queue<(string,string,CharacterAppearance)> Order=new();
    public static SpriteFrames Apply(SpriteFrames source,string outfit,string gender,CharacterAppearance appearance)
    {
        if(!appearance.IsValid||appearance==default)return source;
        var key=(outfit,gender,appearance);
        if(Cache.TryGetValue(key,out var cached))return cached;
        var first=(AtlasTexture)source.GetFrameTexture("idle_down",0);
        string maskPath=first.Atlas.ResourcePath.Replace(".png","_appearance_mask.png");
        var mask=GD.Load<Texture2D>(maskPath).GetImage();
        var image=first.Atlas.GetImage();
        var colors=new Dictionary<uint,Color>{
            [new Color("FF00FF").ToRgba32()]=new Color(Hair[appearance.Hair][0]),
            [new Color("FF0080").ToRgba32()]=new Color(Hair[appearance.Hair][1]),
            [new Color("FF8000").ToRgba32()]=new Color(Eyes[appearance.Eyes]),
            [new Color("00FFFF").ToRgba32()]=new Color(Skin[appearance.Skin][0]),
            [new Color("0080FF").ToRgba32()]=new Color(Skin[appearance.Skin][1]),
            [new Color("00FF80").ToRgba32()]=new Color(Skin[appearance.Skin][2])
        };
        for(int y=0;y<mask.GetHeight();y++)for(int x=0;x<mask.GetWidth();x++)
        {
            Color marker=mask.GetPixel(x,y);
            if(marker.A>0 && colors.TryGetValue(marker.ToRgba32(),out var replacement))image.SetPixel(x,y,replacement);
        }
        var map=GD.Load<Texture2D>(first.Atlas.ResourcePath.Replace(".png","_layer_map.png"))?.GetImage();
        if(map!=null)image=CharacterLayers.Compose(CharacterLayers.Split(image,map,appearance.Wardrobe));
        var texture=ImageTexture.CreateFromImage(image);
        var frames=new SpriteFrames();frames.RemoveAnimation("default");
        foreach(string name in source.GetAnimationNames())
        {
            frames.AddAnimation(name);frames.SetAnimationSpeed(name,source.GetAnimationSpeed(name));frames.SetAnimationLoopMode(name,source.GetAnimationLoopMode(name));
            for(int i=0;i<source.GetFrameCount(name);i++)
            {
                var old=(AtlasTexture)source.GetFrameTexture(name,i);
                frames.AddFrame(name,new AtlasTexture{Atlas=texture,Region=old.Region,FilterClip=true},source.GetFrameDuration(name,i));
            }
        }
        Cache[key]=frames;Order.Enqueue(key);
        if(Order.Count>8)Cache.Remove(Order.Dequeue());
        return frames;
    }
}
