using System;
using Godot;
using PixelFantasy.Systems;
using L = PixelFantasy.Systems.LocaleText;

namespace PixelFantasy.UI;

public partial class SettingsPanel : Control
{
    private PreferenceSession _preferences;
    private HSlider _volume, _sfx, _ambience;
    private Label _status;
    private OptionButton _language,_resolution;
    private Panel _panel;
    public bool AllowLanguageChange { get; set; }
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
        AddChild(panel);_panel=panel;
        LabelAt(panel,"SETTINGS  /  Comfort",22,12,420,30,21);
        LabelAt(panel,"Language",22,43,116,24,14);
        _language=new OptionButton{Name="Language",Position=new Vector2(140,41),Size=new Vector2(302,27),Disabled=!AllowLanguageChange};
        _language.AddItem("English",0);_language.AddItem("Tiếng Việt",1);panel.AddChild(_language);
        if(!AllowLanguageChange)_language.TooltipText=L.T("Language can be changed at the title menu.");
        LabelAt(panel,"Resolution",22,70,116,24,14);
        _resolution=new OptionButton{Name="Resolution",Position=new Vector2(140,70),Size=new Vector2(302,25)};
        foreach(string size in new[]{"640 × 360","1280 × 720","1920 × 1080","2560 × 1440"})_resolution.AddItem(size);
        panel.AddChild(_resolution);
        _volume=SliderAt(panel,"Volume","Master",99);
        _sfx=SliderAt(panel,"SfxVolume","Effects",123);
        _ambience=SliderAt(panel,"AmbienceVolume","Ambience",147);
        _motion=CheckAt(panel,"ReducedMotion","Reduce ambient animation",22,170);
        _dialogue=CheckAt(panel,"LargeDialogue","Larger NPC dialogue text",22,195);
        _contrast=CheckAt(panel,"HighContrastMap","High-contrast map markers",22,220);
        _status=LabelAt(panel,"",22,248,420,22,12);
        ButtonAt(panel,"Defaults","Defaults",22,278,120,ResetDraft);
        ButtonAt(panel,"Cancel","Cancel",154,278,120,Cancel);
        ButtonAt(panel,"Apply","Apply",288,278,154,()=>Apply());
        Hide();
    }

    public void Open()
    {
        RefreshText();Fill(_preferences.Current);_status.Text="";Show();_volume.GrabFocus();
    }

    private void Fill(PlayerPreferences values)
    {
        _volume.Value=values.MasterVolume;_sfx.Value=values.SfxVolume;_ambience.Value=values.AmbienceVolume;
        _language.Select((AllowLanguageChange?values.Language:_preferences.Current.Language)=="vi"?1:0);
        _resolution.Select(values.DisplayScale-1);
        _motion.ButtonPressed=values.ReducedMotion;_dialogue.ButtonPressed=values.LargeDialogue;_contrast.ButtonPressed=values.HighContrastMap;
    }

    public void ResetDraft()=>Fill(PlayerPreferences.Defaults);
    public bool Apply()
    {
        if (!Visible) return false;
        if (!_preferences.TryCommit(new PlayerPreferences((int)_volume.Value,_motion.ButtonPressed,_dialogue.ButtonPressed,_contrast.ButtonPressed,(int)_sfx.Value,(int)_ambience.Value,AllowLanguageChange?(_language.Selected==1?"vi":"en"):_preferences.Current.Language,_resolution.Selected+1)))
        { _status.Text=L.T("Could not save preferences. Please try again.");return false; }
        Cancel();return true;
    }
    public void Cancel(){if(!Visible)return;Hide();Closed?.Invoke();}
    public override void _GuiInput(InputEvent input)
    {
        if(input is InputEventKey key && key.Pressed && !key.Echo && key.Keycode==Key.Escape){Cancel();AcceptEvent();}
    }

    private void RefreshText()
    {
        foreach(Node node in _panel.GetChildren())
        {
            if(!node.HasMeta("locale_key"))continue;
            string text=L.T(node.GetMeta("locale_key").AsString());
            if(node is Label label)label.Text=text;
            else if(node is Button button)button.Text=text;
        }
    }
    private static HSlider SliderAt(Control parent,string name,string label,int y)
    {
        LabelAt(parent,label,22,y,116,25,14);
        var percent=LabelAt(parent,"",390,y,52,25,13);
        var slider=new HSlider{Name=name,Position=new Vector2(140,y+3),Size=new Vector2(240,21),MinValue=0,MaxValue=100,Step=1};
        slider.ValueChanged+=value=>percent.Text=$"{value:0}%";parent.AddChild(slider);percent.Text="0%";return slider;
    }
    private static Label LabelAt(Control parent,string text,int x,int y,int w,int h,int size)
    {
        var l=new Label{Text=L.T(text),Position=new Vector2(x,y),Size=new Vector2(w,h),MouseFilter=MouseFilterEnum.Ignore};
        l.AddThemeFontSizeOverride("font_size",size);l.AddThemeColorOverride("font_color",new Color("fbe3a6"));if(!string.IsNullOrEmpty(text))l.SetMeta("locale_key",text);parent.AddChild(l);return l;
    }
    private static CheckButton CheckAt(Control parent,string name,string text,int x,int y)
    {
        var b=new CheckButton{Name=name,Text=L.T(text),Position=new Vector2(x,y),Size=new Vector2(420,32)};b.AddThemeFontSizeOverride("font_size",15);b.SetMeta("locale_key",text);parent.AddChild(b);return b;
    }
    private static void ButtonAt(Control parent,string name,string text,int x,int y,int w,Action action)
    {
        var b=new Button{Name=name,Text=L.T(text),Position=new Vector2(x,y),Size=new Vector2(w,30)};b.SetMeta("locale_key",text);b.Pressed+=action;parent.AddChild(b);
    }
}
