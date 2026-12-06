using System;
using Godot;

namespace PixelFantasy.UI;

/// <summary>Original 16px UI-only seasonal accent. Game calendar remains authoritative.</summary>
public static class SeasonalUi
{
    public const int CellSize = 16;
    public const int FrameCount = 4;
    public const double FrameSeconds = 0.15;
    private static readonly AtlasTexture[,] Frames = new AtlasTexture[4, FrameCount];
    private static Texture2D _atlas;
    public static int FrameAt(double elapsed, bool reducedMotion)
    {
        if (reducedMotion || !double.IsFinite(elapsed) || elapsed < 0 || elapsed >= FrameCount * FrameSeconds)
            return 0;
        return Math.Clamp((int)(elapsed / FrameSeconds), 0, FrameCount - 1);
    }
    public static Rect2 Region(int season, int frame)
    {
        if (season < 0 || season > 3 || frame < 0 || frame >= FrameCount)
            throw new ArgumentOutOfRangeException();
        return new Rect2(frame * CellSize, season * CellSize, CellSize, CellSize);
    }
    public static Color Accent(int season) => season switch
    {
        0 => new Color("AFD485"), // spring / fresh leaf
        1 => new Color("EBC56F"), // summer / warm sunlight
        2 => new Color("E6A184"), // autumn / warm terracotta
        _ => new Color("98DFDC") // winter / mint frost, wood stays warm
    };
    public static Texture2D Seal(int season, int frame)
    {
        Rect2 region = Region(season, frame);
        _atlas ??= GD.Load<Texture2D>("res://assets/sprites/ui/v72/season_seals.png");
        return Frames[season, frame] ??= new AtlasTexture { Atlas = _atlas, Region = region };
    }
}
