using Godot;

namespace PixelFantasy.UI;

// Read-only presentation of existing model values, snapped to logical pixels.
public partial class PixelMeter : Control
{
    private float _target, _shown;
    private static readonly Color Shadow = new("503b2e"), Edge = new("d6a66d"), Empty = new("416456");
    public Color Fill { get; set; } = new("98dfdc");
    public int Segments { get; set; } = 1;
    public bool Hearts {get;set;}
    public float Fraction => _target;
    public float DisplayFraction => _shown;

    public override void _Ready()
    {
        MouseFilter = MouseFilterEnum.Ignore;
        TextureFilter = TextureFilterEnum.Nearest;
        Resized += QueueRedraw;
        SetProcess(false);
    }

    public void SetFraction(float value, bool immediate = false)
    {
        value = float.IsFinite(value) ? Mathf.Clamp(value, 0, 1) : 0;
        if (_target == value && (!immediate || _shown == value)) return;
        _target = value;
        if (immediate || (IsInsideTree() && GetNodeOrNull<PixelFantasy.Systems.PreferenceSession>("/root/PreferenceSession")?.Current.ReducedMotion == true))
        {
            _shown = value;
            SetProcess(false);
            QueueRedraw();
        }
        else SetProcess(true);
    }

    public override void _Process(double delta)
    {
        _shown = Mathf.MoveToward(_shown, _target, (float)delta * 3.5f);
        QueueRedraw();
        if (_shown == _target) SetProcess(false);
    }

    public override void _Draw()
    {
        if(Hearts)
        {
            for(int i=0;i<Segments;i++)
            {
                float x=2+i*18,y=0;
                var c=_shown*Segments>i?new Color("dc6353"):new Color("634e3b");
                DrawRect(new Rect2(x+1,y+1,6,5),Shadow);DrawRect(new Rect2(x+8,y+1,6,5),Shadow);
                DrawRect(new Rect2(x,y+3,15,5),Shadow);DrawRect(new Rect2(x+2,y+8,11,3),Shadow);DrawRect(new Rect2(x+5,y+11,5,2),Shadow);
                DrawRect(new Rect2(x+2,y+2,4,4),c);DrawRect(new Rect2(x+9,y+2,4,4),c);
                DrawRect(new Rect2(x+1,y+4,13,3),c);DrawRect(new Rect2(x+3,y+7,9,3),c);DrawRect(new Rect2(x+6,y+10,3,1),c);
                if(_shown*Segments>i)DrawRect(new Rect2(x+3,y+3,2,2),new Color("ffd39b"));
            }
            return;
        }
        DrawRect(new Rect2(Vector2.Zero, Size), Shadow);
        DrawRect(new Rect2(1, 1, Size.X - 2, Size.Y - 2), Edge);
        int segments = Mathf.Max(1, Segments);
        int totalWidth = Mathf.Max(0, (int)Size.X - 4);
        int height = Mathf.Max(0, (int)Size.Y - 4);
        for (int i = 0; i < segments; i++)
        {
            int left = 2 + i * totalWidth / segments;
            int right = 2 + (i + 1) * totalWidth / segments - (i < segments - 1 ? 1 : 0);
            int width = Mathf.Max(0, right - left);
            DrawRect(new Rect2(left, 2, width, height), Empty);
            int filled = Mathf.RoundToInt(width * Mathf.Clamp(_shown * segments - i, 0, 1));
            if (filled <= 0) continue;
            DrawRect(new Rect2(left, 2, filled, height), Fill);
            DrawRect(new Rect2(left, 2, filled, 1), Fill.Lightened(.35f));
        }
    }
}
