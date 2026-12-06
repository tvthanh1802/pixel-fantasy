using System;
using Godot;
using PixelFantasy.Systems;
using L = PixelFantasy.Systems.LocaleText;

namespace PixelFantasy.UI;

public partial class SettingsPanel : Control
{
    private PreferenceSession _preferences;
    private HSlider _volume, _sfx, _ambience, _music, _ui;
    private Label _status;
    private OptionButton _language,_resolution,_speed;
    private Panel _panel;
    public bool AllowLanguageChange { get; set; }
    private CheckButton _motion, _dialogue, _contrast, _touch, _fullscreen, _vsync;
    public event Action Closed;

    public override void _Ready()
    {
        _preferences = GetNode<PreferenceSession>("/root/PreferenceSession");
        MouseFilter = MouseFilterEnum.Stop;
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        AddChild(new ColorRect { Name="ModalShield",Color=new Color(0.08f,0.16f,0.14f,0.68f), Size=new Vector2(640,360), MouseFilter=MouseFilterEnum.Stop });
        var panel = new Panel { Name="Panel", Position=new Vector2(88,8), Size=new Vector2(464,344) };
        panel.AddThemeStyleboxOverride("panel",HubSkin.Frame("moss"));AddChild(panel);_panel=panel;
        LabelAt(panel,"SETTINGS  /  Comfort",22,12,420,30,21);
        HubSkin.Decorate(panel,"SettingsGem",new Vector2(425,20));
        LabelAt(panel,"Language",22,43,116,24,14);
        _language=new OptionButton{Name="Language",Position=new Vector2(140,41),Size=new Vector2(302,27),Disabled=!AllowLanguageChange};
        _language.AddItem("English",0);_language.AddItem("Tiếng Việt",1);panel.AddChild(_language);
        if(!AllowLanguageChange)_language.TooltipText=L.T("Language can be changed at the title menu.");
        LabelAt(panel,"Resolution",22,70,116,24,14);
        _resolution=new OptionButton{Name="Resolution",Position=new Vector2(140,70),Size=new Vector2(302,25)};
        foreach(string size in new[]{"640 × 360","1280 × 720","1920 × 1080","2560 × 1440","3200 × 1800","3840 × 2160"})_resolution.AddItem(size);
        panel.AddChild(_resolution);
        _volume=SliderAt(panel,"Volume","Master",96);
        _sfx=SliderAt(panel,"SfxVolume","Effects",116);
        _ambience=SliderAt(panel,"AmbienceVolume","Ambience",136);
        _music=SliderAt(panel,"MusicVolume","Music",156);
        _ui=SliderAt(panel,"UiVolume","UI audio",176);
        _motion=CheckAt(panel,"ReducedMotion","Reduce ambient animation",22,198);
        _dialogue=CheckAt(panel,"LargeDialogue","Larger NPC dialogue text",22,220);
        _contrast=CheckAt(panel,"HighContrastMap","High-contrast map markers",22,242);
        _touch=CheckAt(panel,"TouchControls","On-screen movement pad",250,220);
        _touch.Size=new Vector2(192,24);
        _touch.AddThemeFontSizeOverride("font_size",12);
        _motion.Size=new Vector2(420,24);
        _dialogue.Size=new Vector2(220,24);
        _dialogue.AddThemeFontSizeOverride("font_size",12);
        LabelAt(panel,"Text speed",250,242,92,24,11);
        _speed=new OptionButton{Name="DialogueSpeed",Position=new Vector2(342,242),Size=new Vector2(100,24)};
        foreach(string speed in new[]{"Slow","Normal","Fast","Instant"})_speed.AddItem(L.T(speed));
        panel.AddChild(_speed);
        _contrast.Size=new Vector2(220,24);
        _contrast.AddThemeFontSizeOverride("font_size",12);
        _fullscreen=CheckAt(panel,"Fullscreen","Fullscreen",22,264);
        _fullscreen.Size=new Vector2(200,24);
        _vsync=CheckAt(panel,"Vsync","VSync",250,264);
        _vsync.Size=new Vector2(192,24);
        _status=LabelAt(panel,"",22,290,420,14,10);
        _status.AddThemeColorOverride("font_color",new Color("ffb8a8"));
        ButtonAt(panel,"Defaults","Defaults",22,310,120,ResetDraft);
        ButtonAt(panel,"Cancel","Cancel",154,310,120,Cancel);
        ButtonAt(panel,"Apply","Apply",288,310,154,()=>Apply());
        // Explicit focus loop keeps Tab navigation inside the modal instead of reaching
        // Title actions or another UI underneath the overlay.
        var focus=new System.Collections.Generic.List<Control>();
        if(AllowLanguageChange)focus.Add(_language);
        focus.AddRange(new Control[]{_resolution,_volume,_sfx,_ambience,_music,_ui,_motion,_dialogue,_contrast,_touch,_speed,_fullscreen,_vsync,
            panel.GetNode<Button>("Defaults"),panel.GetNode<Button>("Cancel"),panel.GetNode<Button>("Apply")});
        for(int i=0;i<focus.Count;i++){
            focus[i].FocusNext=focus[i].GetPathTo(focus[(i+1)%focus.Count]);
            focus[i].FocusPrevious=focus[i].GetPathTo(focus[(i+focus.Count-1)%focus.Count]);
        }
        Hide();
    }

    public void Open()
    {
        RefreshText();Fill(_preferences.Current);_status.Text="";Show();MenuMotion.Enter(_panel);MenuAccess.FocusFirst(this);_volume.GrabFocus();
    }

    private void Fill(PlayerPreferences values)
    {
        _volume.Value=values.MasterVolume;_sfx.Value=values.SfxVolume;_ambience.Value=values.AmbienceVolume;_music.Value=values.MusicVolume;_ui.Value=values.UiVolume;
        _language.Select((AllowLanguageChange?values.Language:_preferences.Current.Language)=="vi"?1:0);
        _resolution.Select(values.DisplayScale-1);
        _speed.Select(values.DialogueSpeed==0?3:values.DialogueSpeed<=24?0:values.DialogueSpeed<=48?1:2);
        _motion.ButtonPressed=values.ReducedMotion;_dialogue.ButtonPressed=values.LargeDialogue;_contrast.ButtonPressed=values.HighContrastMap;_touch.ButtonPressed=values.TouchControls;_fullscreen.ButtonPressed=values.Fullscreen;_vsync.ButtonPressed=values.Vsync;
    }

    public void ResetDraft()=>Fill(PlayerPreferences.Defaults);
    public bool Apply()
    {
        if (!Visible) return false;
        if (!_preferences.TryCommit(new PlayerPreferences((int)_volume.Value,_motion.ButtonPressed,_dialogue.ButtonPressed,_contrast.ButtonPressed,(int)_sfx.Value,(int)_ambience.Value,AllowLanguageChange?(_language.Selected==1?"vi":"en"):_preferences.Current.Language,_resolution.Selected+1,_touch.ButtonPressed,_fullscreen.ButtonPressed,_vsync.ButtonPressed,(int)_music.Value,(int)_ui.Value,new[]{24,48,96,0}[_speed.Selected])))
        { _status.Text=L.T("Could not save preferences. Please try again.");return false; }
        Cancel();return true;
    }
    public void Cancel(){if(!Visible)return;Hide();Closed?.Invoke();}
    public override void _GuiInput(InputEvent input)
    {
        if(input.IsActionPressed("ui_cancel")){Cancel();AcceptEvent();}
    }

    private void RefreshText()
    {
        for(int i=0;i<4;i++)_speed.SetItemText(i,L.T(new[]{"Slow","Normal","Fast","Instant"}[i]));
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
        var slider=new HSlider{Name=name,Position=new Vector2(140,y+3),Size=new Vector2(240,17),MinValue=0,MaxValue=100,Step=1};
        slider.ValueChanged+=value=>percent.Text=$"{value:0}%";parent.AddChild(slider);percent.Text="0%";return slider;
    }
    private static Label LabelAt(Control parent,string text,int x,int y,int w,int h,int size)
    {
        var l=new Label{Text=L.T(text),Position=new Vector2(x,y),Size=new Vector2(w,h),MouseFilter=MouseFilterEnum.Ignore};
        l.AddThemeFontSizeOverride("font_size",size);l.AddThemeColorOverride("font_color",new Color("f9e8bc"));if(!string.IsNullOrEmpty(text))l.SetMeta("locale_key",text);parent.AddChild(l);return l;
    }
    private static CheckButton CheckAt(Control parent,string name,string text,int x,int y)
    {
        var b=new CheckButton{Name=name,Text=L.T(text),Position=new Vector2(x,y),Size=new Vector2(420,24)};b.AddThemeFontSizeOverride("font_size",15);b.SetMeta("locale_key",text);parent.AddChild(b);return b;
    }
    private static void ButtonAt(Control parent,string name,string text,int x,int y,int w,Action action)
    {
        var b=new Button{Name=name,Text=L.T(text),Position=new Vector2(x,y),Size=new Vector2(w,30)};b.SetMeta("locale_key",text);b.Pressed+=action;parent.AddChild(b);
    }
}
