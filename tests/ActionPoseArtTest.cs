using Godot;
using PixelFantasy.Player;
using PixelFantasy.Systems;
namespace PixelFantasy.Tests;

public partial class ActionPoseArtTest : Node
{
    public override void _Ready()
    {
        int errors = 0;
        void Check(string id, bool valid)
        {
            GD.Print($"TC-V71-{id}: {(valid ? "PASS" : "FAIL")}");
            if (!valid) errors++;
        }

        foreach (string gender in new[] { "male", "female" })
        {
            int genderIndex = gender == "female" ? 1 : 0;
            var source = ProfileSession.Frames("classic", gender).GetFrameTexture("idle_down", 0);
            for (int wardrobe = 0; wardrobe < CharacterAppearance.WardrobeNames.Length; wardrobe++)
            {
                foreach (var action in System.Enum.GetValues<CharacterAction>())
                {
                    bool valid = true;
                    for (int direction = 0; direction < 4; direction++)
                    for (int phase = 0; phase < 4; phase++)
                    {
                        var texture = ActionPoseArt.Frame(source, action, phase, direction, genderIndex, wardrobe);
                        var expected = new Rect2(phase * 32, ((int)action * 4 + direction) * 32, 32, 32);
                        valid &= texture is AtlasTexture cut &&
                            cut.GetSize() == new Vector2(32, 32) && cut.Region == expected &&
                            cut.FilterClip && cut.Atlas.ResourcePath.EndsWith($"action_{genderIndex}_{wardrobe}.png");
                        valid &= ReferenceEquals(texture, ActionPoseArt.Frame(source, action, phase, direction, genderIndex, wardrobe));
                    }
                    Check($"{gender}-{wardrobe}-{action}", valid);
                }

                var plain = ActionPoseArt.Frame(source, CharacterAction.Bow, 1, 0, genderIndex, wardrobe);
                var customized = ActionPoseArt.Frame(source, CharacterAction.Bow, 1, 0, genderIndex, wardrobe,
                    new CharacterAppearance(1, 2, 3, wardrobe));
                Check($"appearance-{gender}-{wardrobe}", customized.GetSize() == new Vector2(32, 32) &&
                    customized.GetImage().GetUsedRect().HasArea() &&
                    !System.Linq.Enumerable.SequenceEqual(plain.GetImage().GetData(), customized.GetImage().GetData()));
            }
            Check($"unknown-action-{gender}", ReferenceEquals(source,
                ActionPoseArt.Frame(source, (CharacterAction)999, 0, 0, genderIndex, 0)));
        }

        foreach (string npc in new[] { "elara", "garrick", "lyra", "alden" })
        {
            var a = GD.Load<Texture2D>($"res://assets/sprites/npc/{npc}/production_neutral.png");
            var b = GD.Load<Texture2D>($"res://assets/sprites/npc/{npc}/production_happy.png");
            Check($"portrait-{npc}", a != null && b != null && a.GetSize().X >= 64 && b.GetSize() == a.GetSize() &&
                !System.Linq.Enumerable.SequenceEqual(a.GetImage().GetData(), b.GetImage().GetData()));
        }
        GetTree().Quit(errors == 0 ? 0 : 1);
    }
}
