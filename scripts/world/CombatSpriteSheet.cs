using System;
using System.Collections.Generic;
using Godot;

namespace PixelFantasy.World;

// Shared immutable source regions. Animation presentation does not alter hit timing or colliders.
public sealed class CombatSpriteSheet
{
    public const int Columns=4;
    private static readonly Dictionary<(string,int,int),CombatSpriteSheet> Cache=new();
    private readonly AtlasTexture[,] _frames;
    public int Rows => _frames.GetLength(0);

    private CombatSpriteSheet(Texture2D texture,int cell,int rows)
    {
        _frames=new AtlasTexture[rows,Columns];
        for(int row=0;row<rows;row++)
            for(int frame=0;frame<Columns;frame++)
                _frames[row,frame]=new AtlasTexture
                {
                    Atlas=texture,
                    Region=new Rect2(frame*cell,row*cell,cell,cell),
                    FilterClip=true
                };
    }

    public static CombatSpriteSheet Load(string resourcePath,int cell,int rows)
    {
        var key=(resourcePath,cell,rows);
        if(Cache.TryGetValue(key,out var cached))return cached;
        var texture=GD.Load<Texture2D>(resourcePath);
        if(texture==null||texture.GetWidth()!=Columns*cell||texture.GetHeight()!=rows*cell)
            return null;
        var sheet=new CombatSpriteSheet(texture,cell,rows);
        Cache[key]=sheet;
        return sheet;
    }

    public AtlasTexture GetFrame(int row,int frame)
        => _frames[Math.Clamp(row,0,Rows-1),Math.Clamp(frame,0,Columns-1)];

    public static string SlimeSeasonPath(int season) => "res://assets/sprites/combat/slime_enemy_"+ (season switch {1=>"summer",2=>"autumn",3=>"winter",_=>"frames"})+".png";

    public static int LoopFrame(double seconds,double fps,bool reduced)
    {
        if(reduced||!double.IsFinite(seconds)||!double.IsFinite(fps)||seconds<0||fps<=0)return 0;
        return (int)(Math.Floor((seconds%(Columns/fps))*fps)%Columns);
    }

    public static int ProgressFrame(double progress,bool reduced,int staticFrame=0)
    {
        if(reduced)return Math.Clamp(staticFrame,0,Columns-1);
        if(!double.IsFinite(progress))return 0;
        return Math.Clamp((int)(Math.Clamp(progress,0,1)*Columns),0,Columns-1);
    }
}
