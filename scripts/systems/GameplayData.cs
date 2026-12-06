using System;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace PixelFantasy.Systems;

// Embedded immutable definitions work in exported builds without loose JSON files.
public static class GameplayData
{
    private static readonly System.Collections.Generic.Dictionary<string,string> Lines=Read<System.Collections.Generic.Dictionary<string,string>>("dialogue.json");
    public static string Line(string id)=>Lines.TryGetValue(id,out var line)?line:"";
    internal static T Read<T>(string name)
    {
        var assembly=typeof(GameplayData).Assembly;
        string path=assembly.GetManifestResourceNames().Single(n=>n.EndsWith(".gameplay."+name,StringComparison.Ordinal));
        using Stream stream=assembly.GetManifestResourceStream(path);
        return JsonSerializer.Deserialize<T>(stream) ?? throw new InvalidDataException(name);
    }
}
