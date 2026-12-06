using Godot;
using PixelFantasy.Player;
using PixelFantasy.Systems;
namespace PixelFantasy.Tests;
public partial class ActionPoseArtTest:Node
{
    public override void _Ready()
    {
        int errors=0;
        foreach(string gender in new[]{"male","female"})
        foreach(string outfit in ProfileSession.Outfits)
        {
            var frames=ProfileSession.Frames(outfit,gender);
            foreach(var action in System.Enum.GetValues<CharacterAction>())
            {
                var source=frames.GetFrameTexture("idle_down",0);
                bool valid=true;
                for(int i=0;i<4;i++)
                {
                    var texture=ActionPoseArt.Frame(source,action,i,false);
                    valid &= texture.GetSize()==new Vector2(32,32)&&texture.GetImage().GetUsedRect().HasArea();
                    valid &= ReferenceEquals(texture,ActionPoseArt.Frame(source,action,i,false));
                }
                GD.Print($"TC-V68-{gender}-{outfit}-{action}: {(valid?"PASS":"FAIL")}");
                if(!valid)errors++;
            }
        }
        GetTree().Quit(errors==0?0:1);
    }
}
