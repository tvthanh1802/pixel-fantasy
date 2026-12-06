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
                for(int d=0;d<4;d++)for(int i=0;i<4;i++)
                {
                    var texture=ActionPoseArt.Frame(source,action,i,d,gender=="female"?1:0,0);
                    valid &= texture.GetSize()==new Vector2(32,32)&&texture.GetImage().GetUsedRect().HasArea();
                    valid &= ReferenceEquals(texture,ActionPoseArt.Frame(source,action,i,d,gender=="female"?1:0,0));
                }
                GD.Print($"TC-V71-{gender}-{outfit}-{action}: {(valid?"PASS":"FAIL")}");
                if(!valid)errors++;
            }
        }
        foreach(string npc in new[]{"elara","garrick","lyra","alden"})
        {
            var a=GD.Load<Texture2D>($"res://assets/sprites/npc/{npc}/production_neutral.png");
            var b=GD.Load<Texture2D>($"res://assets/sprites/npc/{npc}/production_happy.png");
            bool valid=a!=null&&b!=null&&a.GetSize().X>=64&&b.GetSize()==a.GetSize()&&!System.Linq.Enumerable.SequenceEqual(a.GetImage().GetData(),b.GetImage().GetData());
            GD.Print($"TC-V71-portrait-{npc}: {(valid?"PASS":"FAIL")}");if(!valid)errors++;
        }
        var idle=ProfileSession.Frames("classic").GetFrameTexture("idle_down",0);
        var customized=ActionPoseArt.Frame(idle,CharacterAction.Bow,1,0,1,7,new CharacterAppearance(1,2,3,7));
        bool custom=customized.GetSize()==new Vector2(32,32)&&customized.GetImage().GetUsedRect().HasArea();
        GD.Print($"TC-V71-customized: {(custom?"PASS":"FAIL")}");if(!custom)errors++;
        GetTree().Quit(errors==0?0:1);
    }
}
