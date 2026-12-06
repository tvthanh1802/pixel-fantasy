using System;
using System.Collections.Generic;
using System.Linq;
namespace PixelFantasy.Systems;
// Optional presentation metadata; save migration tolerates absent or invalid identifiers.
public sealed class ManagementProgress
{
    private readonly HashSet<string> _favorites=new(StringComparer.Ordinal),_visited=new(StringComparer.Ordinal);
    public bool IsFavorite(string id)=>id!=null&&_favorites.Contains(id);
    public bool Toggle(string id)
    {
        if(string.IsNullOrWhiteSpace(id)||id.Length>80)return false;
        if(_favorites.Remove(id))return false;
        if(_favorites.Count>=256)return false;
        return _favorites.Add(id);
    }
    public void Visit(string region){if(SaveSession.RegionPath(region)!=null)_visited.Add(region);}
    public string[] Favorites()=>_favorites.OrderBy(x=>x,StringComparer.Ordinal).ToArray();
    public string[] Visited(string region){Visit(region);return _visited.OrderBy(x=>x,StringComparer.Ordinal).ToArray();}
    public void Restore(string[] favorites,string[] visited,string current)
    {
        _favorites.Clear();_visited.Clear();
        foreach(var id in (favorites??Array.Empty<string>()).Take(256))if(!string.IsNullOrWhiteSpace(id)&&id.Length<=80)_favorites.Add(id);
        foreach(var region in (visited??Array.Empty<string>()).Take(64))if(region!=null)Visit(region);
        Visit(current);
    }
}
