using Godot;
using System.Collections.Generic;

namespace PixelFantasy.World;

internal static class RuntimeTextureCache
{
    private static readonly Dictionary<string, Texture2D> Textures = new();

    public static Texture2D Load(string path)
    {
        if (!Textures.TryGetValue(path, out var texture))
        {
            texture = GD.Load<Texture2D>(path);

            if (texture != null)
                Textures.Add(path, texture);
        }

        return texture;
    }
}
