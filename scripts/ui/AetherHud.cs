using System;
using Godot;
using PixelFantasy.Systems;
using L = PixelFantasy.Systems.LocaleText;

namespace PixelFantasy.UI;

public partial class AetherHud : CanvasLayer
{
    private Control _root;
    private Panel _panel;
    private ColorRect _shade;
    private readonly Button[] _dials = new Button[AetherPuzzle.DialCount];
    private readonly Texture2D[] _icons = new Texture2D[AetherPuzzle.DialCount];
    private Label _feedback;
    private PixelMeter _alignment;
    private Label _alignmentLabel;
    private NpcModel _quest;
    private FarmingModel _farm;
    public bool IsOpen => _panel is not null && _panel.Visible;
    public event Action Closed;
    public event Action Restored;

    public void Configure(NpcModel quest, FarmingModel farm)
    {
        _quest = quest;
        _farm = farm;
        Layer = 6;
        _root = new Control { Name = "Root", MouseFilter = Control.MouseFilterEnum.Ignore, TextureFilter = CanvasItem.TextureFilterEnum.Nearest };
        AddChild(_root);
        _root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        _shade = new ColorRect { Color = new Color(0,0,0,0.45f), Visible = false, MouseFilter = Control.MouseFilterEnum.Stop };
        _root.AddChild(_shade);
        _shade.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        _panel = new Panel { Name = "PuzzlePanel", Position = new Vector2(64,47), Size = new Vector2(512,266), Visible = false };
        _root.AddChild(_panel);
        _panel.AddThemeStyleboxOverride("panel",HubSkin.Frame("sky"));
        HubSkin.Plate(_panel,"RunePlinth",new Vector2(42,86),new Vector2(428,87),"moss");
        MakeLabel("Title", "AETHERCRAFT / THE FIRST FLOW", 18, 12, 476, 20);
        MakeLabel("Clue", "Inscription: Roots drink rain beneath the night sky.", 18, 41, 476, 14);
        MakeLabel("Hint", "From source to garden: roots first, rain next, night last.", 18, 62, 476, 13);
        string[] names = {"leaf","water","moon"};
        for (int i=0; i<_icons.Length; i++) _icons[i]=PixelFantasy.World.RuntimeTextureCache.Load("res://assets/sprites/aethercraft/rune_" + names[i] + ".png");
        for (int i=0; i<_dials.Length; i++)
        {
            int index=i;
            Button button=MakeButton("Dial"+i, "", 58+i*135, 91, 120, 77, () => Rotate(index));
            button.IconAlignment=HorizontalAlignment.Center;
            button.VerticalIconAlignment=VerticalAlignment.Top;
            button.ExpandIcon=true;
            _dials[i]=button;
        }
        _alignmentLabel=MakeLabel("Alignment","",18,169,476,12);
        _alignment=new PixelMeter{Name="AlignmentMeter",Position=new Vector2(58,190),Size=new Vector2(396,9),Segments=3,Fill=new Color("74dccc")};_panel.AddChild(_alignment);
        MakeButton("Activate","Activate channel", 18, 206, 216, 32, () => Submit()).ThemeTypeVariation=AetherButtonSkin.Primary;
        MakeButton("Close","Close (Esc)", 278, 206, 216, 32, Close);
        _feedback=MakeLabel("Feedback","",18,239,476,13);
        _feedback.AddThemeColorOverride("font_color", new Color("f7dc93"));
        Refresh();
    }

    private Label MakeLabel(string name,string text,int x,int y,int width,int font)
    {
        Label label = new() { Name=name, Text=L.T(text), Position=new Vector2(x,y), Size=new Vector2(width,22), HorizontalAlignment=HorizontalAlignment.Center, MouseFilter=Control.MouseFilterEnum.Ignore };
        label.AddThemeFontSizeOverride("font_size",font);
        _panel.AddChild(label);
        return label;
    }
    private Button MakeButton(string name,string title,int x,int y,int w,int h,Action action)
    {
        Button b=new() { Name=name, Text=L.T(title), Position=new Vector2(x,y), Size=new Vector2(w,h), FocusMode=Control.FocusModeEnum.All };
        b.AddThemeFontSizeOverride("font_size",14);
        b.Pressed+=action;
        _panel.AddChild(b);
        return b;
    }
    public void Open()
    {
        if (_quest.Quest!=FirstFlowStage.ChannelDiscovered) return;
        _shade.Show(); _panel.Show(); _feedback.Text=L.T("Rotate each rune, then activate."); Refresh(); MenuAccess.FocusFirst(_panel);
    }
    public void Close()
    {
        if(!IsOpen) return;
        _panel.Hide(); _shade.Hide(); Closed?.Invoke();
    }
    public bool Rotate(int index)
    {
        if(!IsOpen || !_quest.RotateRune(index)) return false;
        _feedback.Text=L.T("The stone rune turns."); Refresh(); return true;
    }
    public bool Submit()
    {
        if(!IsOpen) return false;
        if(!_quest.RestoreFlow(_farm.Day)) { _feedback.Text=L.T("The runes do not align. Read the inscription."); return false; }
        Restored?.Invoke();Close(); return true;
    }
    private void Refresh()
    {
        int aligned=0;
        for(int i=0;i<_dials.Length;i++)
        {
            Rune rune=_quest.Puzzle.GetRune(i);
            _dials[i].Text=L.T(rune.ToString());
            _dials[i].Icon=_icons[(int)rune];
            bool correct=_quest.Puzzle.IsCorrect(i);if(correct)aligned++;
            _dials[i].ThemeTypeVariation=correct?AetherButtonSkin.Selected:"";
        }
        _alignment.SetFraction(aligned/3f,true);
        _alignmentLabel.Text=L.F("Runes aligned: {0}/3",aligned);
        _panel.GetNode<Button>("Activate").TooltipText=L.T(_quest.Puzzle.IsAligned
            ? "All runes aligned. Activate the channel."
            : "Rotate the incorrect runes before activating.");
        _feedback.Text=L.T(_quest.Puzzle.IsAligned ? "All runes aligned. Activate the channel." : "Rotate the incorrect runes before activating.");
    }
}
