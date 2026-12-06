using Godot;
using PixelFantasy.Core;
using PixelFantasy.Systems;
using L = PixelFantasy.Systems.LocaleText;
using PixelFantasy.World;

namespace PixelFantasy.UI;

public partial class TitleMenu : Control
{
    [Export] public Texture2D MenuArtwork { get; set; }
    [Export] public Texture2D MenuLogo { get; set; }
    private SaveSession _save;
    private SceneManager _scenes;
    private Label _status;
    private Button _continue;
    private bool _starting;
    private double _logoTime;
    private Control _logo;
    private int _confirmedNewSlot;
    private ulong _confirmUntil;
    private AcceptDialog _help;
    private SettingsPanel _settings;
    private PreferenceSession _preferences;
    private Button _recover,_automatic;
    private readonly Button[] _slots = new Button[SaveSession.SlotCount];

    public override void _Ready()
    {
        _preferences=GetNode<PreferenceSession>("/root/PreferenceSession");
        _scenes=GetNode<SceneManager>("/root/SceneManager");
        _scenes.SceneChangeFailed+=OnSceneFailure;
        _save=GetNode<SaveSession>("/root/SaveSession");
        GameManager game=GetNode<GameManager>("/root/GameManager");
        if(!game.IsPlaying)game.StartGame();
        TextureRect background=new() { Name="Background",Texture=MenuArtwork ?? GD.Load<Texture2D>("res://assets/sprites/ui/title_background.png"),ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,StretchMode=TextureRect.StretchModeEnum.KeepAspectCovered,MouseFilter=MouseFilterEnum.Ignore };
        AddChild(background);background.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        var atmosphere = new TitleAtmosphere { Name="TitleAtmosphere" };
        AddChild(atmosphere); atmosphere.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        // Keep the scenic backdrop visible through the central gap. Panels use the shared
        // warm fantasy nine-slice frame instead of a dark full-screen overlay.
        Panel shade=new(){Name="MenuShade",Position=new Vector2(12,18),Size=new Vector2(236,324),SelfModulate=new Color(1,1,1,.86f),MouseFilter=MouseFilterEnum.Ignore};
        shade.AddThemeStyleboxOverride("panel",HubSkin.Frame("moss"));
        AddChild(shade);
        var title=AddLabel("Title","PIXELFANTASY",24,30,212,36,23,new Color("fff0d2"));
        _logo=title;
        title.AddThemeColorOverride("font_outline_color",new Color("492c1f"));title.AddThemeConstantOverride("outline_size",2);
        if (MenuLogo != null)
        {
            title.Hide();
            AddChild(new TextureRect{Name="MenuLogo",Texture=MenuLogo,Position=new Vector2(24,26),Size=new Vector2(212,42),ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,StretchMode=TextureRect.StretchModeEnum.KeepAspectCentered,MouseFilter=MouseFilterEnum.Ignore});
        }
        if(MenuLogo!=null)_logo=GetNode<Control>("MenuLogo");
        HubSkin.Decorate(this,"TitleGem",new Vector2(224,20));
        AddLabel("Subtitle","Echoes of Aetheria",24,68,212,26,16,new Color("bdedcf"));
        AddLabel("Chapter","AWAKENING  /  ADVENTURE",24,95,212,20,11,new Color("dcecc9"));
        _continue=AddButton("Continue","Continue adventure",24,124,212,37,()=>ContinueGame());
        AddButton("NewGame","New adventure",24,167,212,37,()=>StartNew());
        AddButton("Settings","Settings",24,210,104,34,()=>_settings.Open());
        AddButton("Quit","Quit",132,210,104,34,()=>ConfirmQuit());
        _status=AddLabel("Status","",24,249,212,51,11,new Color("fbe3a6"));
        _status.AutowrapMode=TextServer.AutowrapMode.WordSmart;
        AddLabel("Version",GameInfo.Version,24,319,102,18,10,new Color("dcecc9"));
        AddButton("Help","How to play",130,312,106,24,OpenHelp).AddThemeFontSizeOverride("font_size",11);
        AddButton("LatestSave","Latest save",414,112,202,26,()=>SelectLatestSave());
        var slotShade = new Panel { Name="SlotShade",
            Position=new Vector2(402,142), Size=new Vector2(226,200), SelfModulate=new Color(1,1,1,.90f), MouseFilter=MouseFilterEnum.Ignore };
        slotShade.AddThemeStyleboxOverride("panel",HubSkin.Frame("sky"));AddChild(slotShade);
        var slotArt = new TextureRect { Name="SlotArt", Position=new Vector2(414,150), Size=new Vector2(202,25),
            Texture=GD.Load<Texture2D>("res://assets/sprites/ui/adventure_profiles.png"), ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode=TextureRect.StretchModeEnum.KeepAspectCovered, MouseFilter=MouseFilterEnum.Ignore };
        AddChild(slotArt);
        AddLabel("SlotHeading","Adventure profiles",414,177,202,20,14,new Color("f9e8bc"));
        for (int i=0; i<_slots.Length; i++)
        {
            int slot=i+1;
            var button=AddButton("Slot"+slot,"",414,199+i*32,202,30,()=>SelectSlot(slot));
            button.AddThemeFontSizeOverride("font_size",12);
            button.Alignment=HorizontalAlignment.Left;
            button.TextOverrunBehavior=TextServer.OverrunBehavior.TrimEllipsis;
            _slots[i]=button;
        }
        _recover=AddButton("Recover","Recover backup",414,300,202,31,()=>RecoverGame());
        _automatic=AddButton("AutoRecovery","Rest recovery",518,300,98,31,()=>RecoverRest());
        _recover.AddThemeFontSizeOverride("font_size",11);_automatic.AddThemeFontSizeOverride("font_size",11);
        _settings=new SettingsPanel{Name="SettingsPanel",AllowLanguageChange=true};AddChild(_settings);
        _settings.VisibilityChanged+=UpdateMenuFocus;
        _help=new AcceptDialog{Name="HelpDialog",Exclusive=true};AddChild(_help);
        _help.VisibilityChanged+=UpdateMenuFocus;
        _preferences.Changed+=Refresh;
        Refresh();
        MenuMotion.Enter(shade); MenuMotion.Enter(slotShade);
        // Focus lands on the available primary action, never on a disabled Continue.
        CallDeferred(MethodName.FocusPrimary);
    }

    private Label AddLabel(string name,string value,int x,int y,int w,int h,int font,Color color)
    {
        Label label=new(){Name=name,Text=L.T(value),Position=new Vector2(x,y),Size=new Vector2(w,h),MouseFilter=MouseFilterEnum.Ignore};
        label.SetMeta("locale_key",value);label.AddThemeFontSizeOverride("font_size",font);label.AddThemeColorOverride("font_color",color);AddChild(label);return label;
    }
    private Button AddButton(string name,string value,int x,int y,int w,int h,System.Action action)
    {
        Button button=new(){Name=name,Text=L.T(value),Position=new Vector2(x,y),Size=new Vector2(w,h),FocusMode=FocusModeEnum.All};
        button.SetMeta("locale_key",value);button.AddThemeFontSizeOverride("font_size",16);button.Pressed+=action;AddChild(button);AetherButtonSkin.Apply(button);return button;
    }
    private void Refresh()
    {
        foreach(Node node in GetChildren())
        {
            if(!node.HasMeta("locale_key"))continue;
            string value=L.T(node.GetMeta("locale_key").AsString());
            if(node is Label label)label.Text=value;
            else if(node is Button button)button.Text=value;
        }
        for (int i=0; i<_slots.Length; i++)
        {
            AdventureSlotPreview preview=_save.PreviewSlot(i+1);
            bool selected=i+1==_save.ActiveSlot;
            _slots[i].Text=(selected?"◆ ":"")+L.F("Slot {0}",i+1)+" · "+preview.Summary+"\n"+preview.Milestone;
            _slots[i].Icon=preview.Data is null ? null : ProfileSession.Frames(preview.Data.Outfit ?? ProfileSession.DefaultOutfit,preview.Data.Gender,preview.Data.Appearance).GetFrameTexture("idle_down",0);
            _slots[i].AddThemeConstantOverride("icon_max_width",24);
            _slots[i].TooltipText=preview.Summary+"\n"+preview.Milestone;
            _slots[i].ThemeTypeVariation=selected?AetherButtonSkin.Selected:"";
        }
        _continue.Disabled=!_save.TryRead(out _,out string message,_save.ActivePath);
        _recover.Visible=_continue.Disabled&&_save.TryReadBackup(out _,out _,_save.ActivePath);
        _automatic.Visible=_save.TryReadRecovery(out var auto,out _);_automatic.TooltipText=_automatic.Visible?$"Day {auto.Day} · {SaveSession.RegionName(auto.Region)}":"";
        _automatic.Position=new Vector2(_recover.Visible?518:414,300);_automatic.Size=new Vector2(_recover.Visible?98:202,31);_recover.Size=new Vector2(_automatic.Visible?100:202,31);
        _status.Text=message+(_recover.Visible?"\n"+L.T("Backup available."):_continue.Disabled?"":"\n"+L.T("New adventure preserves the save until you save again."));
    }
    private void OpenHelp()
    {
        if (_starting || _settings.Visible) return;
        _help.Title=L.T("How to play");
        _help.DialogText=L.T("WASD / arrows: move • E / right click: interact\nI: inventory • Esc: pause • H: field guide\nStart by opening your chest, planting and watering Moonroot.\nRest at your cottage, then meet Elara in Greenhaven.");
        _help.GetOkButton().Text=L.T("Close");
        _help.PopupCentered(new Vector2I(440,180));
    }

    private bool _quitPending;
    private void ConfirmQuit()
    {
        if (_settings.Visible || _starting) return;
        if (_quitPending) { GetTree().Quit(); return; }
        _quitPending = true;
        GetNode<Button>("Quit").Text = L.T("Quit again?");
        _status.Text = L.T("Click Quit again to close the game.");
        var timer = GetTree().CreateTimer(4);
        timer.Timeout += () => { if (GodotObject.IsInstanceValid(this) && IsInsideTree()) { _quitPending = false; Refresh(); } };
    }

    private void FocusPrimary()
    {
        if(!IsInsideTree()||_settings.Visible||_help.Visible||_starting)return;
        (_continue.Disabled?GetNode<Button>("NewGame"):_continue).GrabFocus();
    }

    private void UpdateMenuFocus()
    {
        foreach(Node node in GetChildren())
            if(node is Button button)button.FocusMode=(_settings.Visible||_help.Visible)?FocusModeEnum.None:FocusModeEnum.All;
        if(!_settings.Visible&&!_help.Visible)FocusPrimary();
    }

    public override void _Process(double delta)
    {
        if(_logo==null)return;
        _logoTime+=delta;
        _logo.SelfModulate=_preferences.Current.ReducedMotion?Colors.White:new Color(1,1,1,.94f+.06f*Mathf.Sin((float)_logoTime*.8f));
    }

    public override void _ExitTree()
    {
        if(_preferences is not null)_preferences.Changed-=Refresh;
        if(_scenes is not null)_scenes.SceneChangeFailed-=OnSceneFailure;
    }
    private void OnSceneFailure(string path,Error error)
    {
        if(!_scenes.IsTransitioning)_starting=false;
    }
    public bool SelectLatestSave()
    {
        if (_starting || _settings.Visible || _help.Visible || _scenes.IsTransitioning) return false;
        int best=0;
        ulong newest=0;
        for(int slot=1;slot<=SaveSession.SlotCount;slot++)
        {
            if(_save.PreviewSlot(slot).State!=AdventureSlotState.Ready)continue;
            ulong modified=FileAccess.GetModifiedTime(_save.PathForSlot(slot));
            if(best==0||modified>newest){best=slot;newest=modified;}
        }
        if(best==0){_status.Text=L.T("No valid save available.");return false;}
        return SelectSlot(best);
    }
    public bool SelectSlot(int slot)
    {
        if (_starting || _scenes.IsTransitioning || _settings.Visible || _help.Visible || !_save.SelectSlot(slot)) return false;
        _confirmedNewSlot=0; _quitPending=false;
        Refresh();
        return true;
    }

    public bool RecoverRest()
    {
        if(_starting||_scenes.IsTransitioning||_settings.Visible||_help.Visible||!_automatic.Visible||!_save.TryReadRecovery(out var data,out _)||!_save.TryRestore(data))return false;
        _starting=_scenes.ChangeScene(SaveSession.RegionPath(data.Region))==Error.Ok;return _starting;
    }
    public bool RecoverGame()
    {
        if(_starting||_scenes.IsTransitioning||_settings.Visible||_help.Visible||!_recover.Visible)return false;
        if(!_save.TryReadBackup(out SaveData data,out string message,_save.ActivePath)){_status.Text=message;return false;}
        if(!_save.TryRestore(data))return false;
        _starting=_scenes.ChangeScene(SaveSession.RegionPath(data.Region))==Error.Ok;
        return _starting;
    }
    public override void _Input(InputEvent input)
    {
        if(_help?.Visible==true)return;
        if(input is not InputEventKey key || !key.Pressed || key.Echo || _starting || _settings is null)return;
        if(_settings.Visible && key.Keycode is Key.Escape or Key.F1)
        { _settings.Cancel();GetViewport().SetInputAsHandled(); }
        else if(!_settings.Visible && key.Keycode==Key.F1)
        { _settings.Open();GetViewport().SetInputAsHandled(); }
    }
    public bool StartNew()
    {
        if(_starting || _scenes.IsTransitioning || _settings.Visible || _help.Visible)return false;
        int slot=_save.ActiveSlot;
        bool occupied=_save.PreviewSlot(slot).State!=AdventureSlotState.Empty || _save.TryReadRecovery(out _,out _);
        if(occupied && (_confirmedNewSlot!=slot || Time.GetTicksMsec()>_confirmUntil))
        {
            _confirmedNewSlot=slot; _confirmUntil=Time.GetTicksMsec()+5000;
            _status.Text=L.T("Slot occupied. Click New adventure again to confirm.");
            return false;
        }
        _confirmedNewSlot=0;
        _starting=_scenes.ChangeScene(CharacterCreation.Path)==Error.Ok;
        return _starting;
    }
    public bool ContinueGame()
    {
        if(_starting || _scenes.IsTransitioning || _settings.Visible || _help.Visible)return false;
        if(!_save.TryRead(out SaveData data,out string message,_save.ActivePath)){_status.Text=message;return false;}
        if(!_save.TryRestore(data)){_status.Text=L.T("Unable to restore save.");return false;}
        _starting=_scenes.ChangeScene(SaveSession.RegionPath(data.Region))==Error.Ok;
        return _starting;
    }
}
