using Godot;
namespace PixelFantasy.World;

// Pixel foundation and entry path; drawn behind the original building sprite.
public partial class BuildingFootprint : Node2D
{
    public int Width {get;set;}=32;
    public override void _Draw()
    {
        int half=Width/2;
        DrawRect(new Rect2(-half,-4,Width,7),new Color(.12f,.17f,.13f,.27f));
        DrawRect(new Rect2(-half+3,3,Width-6,2),new Color("82816a"));
        for(int i=0;i<3;i++)
        {
            int x=-6+(i%2)*2,y=6+i*4;
            DrawRect(new Rect2(x,y,12,3),new Color("786b55"));
            DrawRect(new Rect2(x+1,y,10,1),new Color("b9aa82"));
        }
    }
}
