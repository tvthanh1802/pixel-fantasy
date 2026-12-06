using Godot;
using System;
using System.Linq;
using System.Text.Json;
using PixelFantasy.Systems;
namespace PixelFantasy.Tests;
public partial class CharacterLayersTest : Node
{
    private int failed;
    public override void _Ready()
    {
        try {
            foreach(var gender in new[]{"male","female"})
            foreach(var outfit in ProfileSession.Outfits)
            {
                var frames=ProfileSession.Frames(outfit,gender);
                var atlas=((AtlasTexture)frames.GetFrameTexture("idle_down",0)).Atlas;
                var image=atlas.GetImage();
                var map=GD.Load<Texture2D>(atlas.ResourcePath.Replace(".png","_layer_map.png")).GetImage();
                var layers=CharacterLayers.Split(image,map);
                Check(gender+"-"+outfit+"-exact",VisibleEqual(CharacterLayers.Compose(layers),image));
                Check(gender+"-"+outfit+"-wardrobe",!VisibleEqual(CharacterLayers.Compose(CharacterLayers.Split(image,map,2)),image));
            }
            var old=JsonSerializer.Deserialize<CharacterAppearance>("{\"Hair\":2,\"Eyes\":1,\"Skin\":3}");
            Check("legacy",old.IsValid&&old.Wardrobe==0);
            Check("invalid",!(old with {Wardrobe=8}).IsValid);
            var appearance=old with {Wardrobe=7};
            var a=ProfileSession.Frames("classic","female",appearance);
            Check("cache",a==ProfileSession.Frames("classic","female",appearance));
            Check("layout",a.GetAnimationNames().Length==16&&a.GetFrameTexture("idle_down",0).GetSize()==new Vector2(32,32));
        }catch(Exception ex){GD.PushError(ex.ToString());failed++;}
        GetTree().Quit(failed==0?0:1);
    }
    private static bool VisibleEqual(Image a,Image b)
    {
        if(a.GetSize()!=b.GetSize())return false;
        for(int y=0;y<a.GetHeight();y++)for(int x=0;x<a.GetWidth();x++){var p=a.GetPixel(x,y);var q=b.GetPixel(x,y);if(p.A!=q.A||(p.A>0&&p.ToRgba32()!=q.ToRgba32()))return false;}
        return true;
    }
    private void Check(string id,bool ok){GD.Print($"TC-V51-{id}: {(ok?"PASS":"FAIL")}");if(!ok)failed++;}
}
