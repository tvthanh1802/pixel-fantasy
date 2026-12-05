using System;
using Godot;
using PixelFantasy.Systems;

namespace PixelFantasy.UI;

public partial class SettingsPanel : Control
{
    private PreferenceSession _preferences;
    private HSlider _volume;
    private Label _volumeText, _status;
    private CheckButton _motion, _dialogue, _contrast;
    public event Action Closed;

    public override void _Ready()
    {
        _preferences = GetNode<PreferenceSession>("/root/PreferenceSession");
        MouseFilter = MouseFilterEnum.Stop;
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        AddChild(new ColorRect { Color=new Color(0.02f,0.05f,0.04f,0.92f), Size=new Vector2(640,360), MouseFilter=MouseFilterEnum.Stop });
        var panel = new Panel { Name="Panel", Position=new Vector2(88,19), Size=new Vector2(464,322) };
        panel.AddThemeStyleboxOverride("panel",new StyleBoxFlat { BgColor=new Color("20372f"), BorderColor=new Color("d5b077"), BorderWidthLeft=2, BorderWidthRight=2, BorderWidthTop=2, BorderWidthBottom=2 });
        AddChild(panel);
        LabelAt(panel,"SETTINGS  /  Comfort",22,12,420,30,21);
        LabelAt(panel,"Master volume",22,51,200,25,15);
        _volumeText=LabelAt(panel,"",366,51,80,25,15);
        _volume=new HSlider{Name="Volume",Position=new Vector2(22,83),Size=new Vector2(420,24),MinValue=0,MaxValue=100,Step=1};
        _volume.ValueChanged+=value=>_volumeText.Text=$"{value:0}%";panel.AddChild(_volume);
        _motion=CheckAt(panel,"ReducedMotion","Reduce ambient animation",22,116);
        _dialogue=CheckAt(panel,"LargeDialogue","Larger NPC dialogue text",22,152);
        _contrast=CheckAt(panel,"HighContrastMap","High-contrast map markers",22,188);
        LabelAt(panel,"Map: M   |   Settings: F1   |   Close: Esc",22,224,420,22,12);
        _status=LabelAt(panel,"",22,247,420,22,12);
        ButtonAt(panel,"Defaults","Defaults",22,278,120,ResetDraft);
        ButtonAt(panel,"Cancel","Cancel",154,278,120,Cancel);
        ButtonAt(panel,"Apply","Apply",288,278,154,()=>Apply());
        Hide();
    }

    public void Open()
    {
        Fill(_preferences.Current);_status.Text="";Show();_volume.GrabFocus();
    }

    private void Fill(PlayerPreferences values)
    {
        _volume.Value=values.MasterVolume;_volumeText.Text=$"{values.MasterVolume}%";
        _motion.ButtonPressed=values.ReducedMotion;_dialogue.ButtonPressed=values.LargeDialogue;_contrast.ButtonPressed=values.HighContrastMap;
    }

    public void ResetDraft()=>Fill(PlayerPreferences.Defaults);
    public bool Apply()
    {
        if (!Visible) return false;
        if (!_preferences.TryCommit(new PlayerPreferences((int)_volume.Value,_motion.ButtonPressed,_dialogue.ButtonPressed,_contrast.ButtonPressed)))
        { _status.Text="Could not save preferences. Please try again.";return false; }
        Cancel();return true;
    }
    public void Cancel(){if(!Visible)return;Hide();Closed?.Invoke();}
    public override void _GuiInput(InputEvent input)
    {
        if(input is InputEventKey key && key.Pressed && !key.Echo && key.Keycode==Key.Escape){Cancel();AcceptEvent();}
    }

    private static Label LabelAt(Control parent,string text,int x,int y,int w,int h,int size)
    {
        var l=new Label{Text=text,Position=new Vector2(x,y),Size=new Vector2(w,h),MouseFilter=MouseFilterEnum.Ignore};
        l.AddThemeFontSizeOverride("font_size",size);l.AddThemeColorOverride("font_color",new Color("fbe3a6"));parent.AddChild(l);return l;
    }
    private static CheckButton CheckAt(Control parent,string name,string text,int x,int y)
    {
        var b=new CheckButton{Name=name,Text=text,Position=new Vector2(x,y),Size=new Vector2(420,32)};b.AddThemeFontSizeOverride("font_size",15);parent.AddChild(b);return b;
    }
    private static void ButtonAt(Control parent,string name,string text,int x,int y,int w,Action action)
    {
        var b=new Button{Name=name,Text=text,Position=new Vector2(x,y),Size=new Vector2(w,30)};b.Pressed+=action;parent.AddChild(b);
    }
}
