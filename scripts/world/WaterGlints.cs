using Godot;

namespace PixelFantasy.World;

// Tiny animated highlights over the restored water, not a new terrain or collision layer.
public partial class WaterGlints : Node2D
{
    private double _phase;
    [Export] public float Length { get; set; } = 22;
    public override void _Process(double delta)
    {
        if (!Visible) return;
        _phase = (_phase + delta * 12) % Length;
        QueueRedraw();
    }
    public override void _Draw()
    {
        for(int i=0;i<3;i++)
        {
            float x=(float)((_phase+i*Length/3)%Length)-Length/2;
            DrawRect(new Rect2(Mathf.Floor(x),i%2*2,3,1),new Color("b3f4e4"));
        }
    }
}
