using System;
using Godot;
using PixelFantasy.Core;
using PixelFantasy.Systems;
using L = PixelFantasy.Systems.LocaleText;

namespace PixelFantasy.UI;

// The parent AdventureHud exclusively owns gameplay pause and Player.InputLocked.
// This panel displays commands, requests transitions, and manages save confirmation.
public partial class PausePanel : Control
{
    private GameManager _game;
    private SceneManager _scenes;
    private SaveSession _save;
    private Label _heading,_subtitle,_status;
    private Button _resume,_settings,_saveButton,_leave,_tools,_toolsBack;
    private readonly System.Collections.Generic.Dictionary<Button,string> _toolButtons=new();
    private string _region;
    private bool _confirmSave,_confirmLeave;
    private double _confirmationTime;

    public event Action ResumeRequested;
    public event Action SettingsRequested;
    public event Action LeaveRequested;
    public event Action<string> ToolRequested;

    public override void _Ready()
    {
        ProcessMode=ProcessModeEnum.Always;
        MouseFilter=MouseFilterEnum.Stop;
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        _game=GetNode<GameManager>("/root/GameManager");
        _scenes=GetNode<SceneManager>("/root/SceneManager");
        _save=GetNode<SaveSession>("/root/SaveSession");
        AddChild(new ColorRect{Name="Backdrop",Color=new Color(0.06f,0.13f,0.12f,0.55f),Size=new Vector2(640,360),MouseFilter=MouseFilterEnum.Stop});
        var panel=new Panel{Name="Panel",Position=new Vector2(184,24),Size=new Vector2(272,312)};
        panel.AddThemeStyleboxOverride("panel",HubSkin.Frame("wood"));AddChild(panel);
        _heading=LabelAt(panel,"Heading",18,16,236,31,22);
        _subtitle=LabelAt(panel,"Region",18,48,236,20,11);
        _resume=ButtonAt(panel,"Continue",18,79,236,38,()=>{if(CanAct())ResumeRequested?.Invoke();});
        _settings=ButtonAt(panel,"Settings",18,124,236,38,()=>{if(CanAct())SettingsRequested?.Invoke();});
        _saveButton=ButtonAt(panel,"Save",18,169,236,38,Save);
        _leave=ButtonAt(panel,"Menu",18,214,236,38,Leave);
        _tools=ButtonAt(panel,"Tools",18,258,236,38,()=>{if(CanAct()){ResetConfirmation();ShowTools(true);}});
        _toolsBack=ButtonAt(panel,"ToolsBack",18,79,236,38,()=>ShowTools(false));
        string[] tools={"Journal","World atlas","Gear (K)","Skills (L)","Guide (H)","Compass (C)","Memory (J)","Management"};
        for(int i=0;i<tools.Length;i++)
        {
            string key=tools[i];
            var button=ButtonAt(panel,"Tool"+i,18,124+i*45,236,38,()=>{if(CanAct())ToolRequested?.Invoke(key);});
            _toolButtons.Add(button,key);button.Hide();
        }
        _toolsBack.Hide();
        _status=LabelAt(panel,"Status",16,303,240,43,12);
        _status.AutowrapMode=TextServer.AutowrapMode.WordSmart;
        var focus=new[]{_resume,_settings,_saveButton,_leave};
        for(int i=0;i<focus.Length;i++)
        {
            focus[i].FocusNext=focus[i].GetPathTo(focus[(i+1)%focus.Length]);
            focus[i].FocusPrevious=focus[i].GetPathTo(focus[(i+focus.Length-1)%focus.Length]);
            focus[i].FocusNeighborBottom=focus[i].FocusNext;focus[i].FocusNeighborTop=focus[i].FocusPrevious;
        }
        LegacyMenuFlow.Attach(panel);
        Hide();
        SetProcess(false);
    }

    public void Open(string region)
    {
        if(!_game.IsPaused||_scenes.IsTransitioning||SaveSession.RegionPath(region)==null)return;
        _region=region;ResetConfirmation();
        // The UI uses localized live data rather than fictional preview numbers.
        _heading.Text=L.T("Paused");
        _subtitle.Text=L.T(SaveSession.RegionName(region))+"  ·  "+L.F("Slot {0}",_save.ActiveSlot);
        _resume.Text=L.T("Continue");_settings.Text=L.T("Settings");_tools.Text=L.T("Tools");
        ShowTools(false);
        Show();MenuMotion.Enter(GetNode<Control>("Panel"));MenuAccess.FocusFirst(this);_resume.GrabFocus();
    }

    private void ShowTools(bool tools)
    {
        _resume.Visible=_settings.Visible=_saveButton.Visible=_leave.Visible=_tools.Visible=_status.Visible=!tools;
        _toolsBack.Text=L.T("Back");_toolsBack.Visible=tools;
        foreach(var pair in _toolButtons) {pair.Key.Text=L.T(pair.Value);pair.Key.Visible=tools;}
        if(Visible){MenuAccess.FocusFirst(this);(tools?_toolsBack:_resume).GrabFocus();}
    }

    public void Close(){ResetConfirmation();Hide();ShowTools(false);}

    private bool CanAct()=>Visible&&_game.IsPaused&&!_scenes.IsTransitioning&&SaveSession.RegionPath(_region)!=null;

    private void ResetConfirmation()
    {
        _confirmLeave=_confirmSave=false;_confirmationTime=0;
        _saveButton.Text=L.T("Save");_saveButton.ThemeTypeVariation=AetherButtonSkin.Primary;
        _leave.Text=L.T("Menu");_leave.ThemeTypeVariation=AetherButtonSkin.Secondary;
        _status.Text="";SetProcess(false);
    }

    private void Save()
    {
        if(!CanAct())return;
        _confirmLeave=false;_leave.ThemeTypeVariation=AetherButtonSkin.Secondary;_leave.Text=L.T("Menu");
        if(!_confirmSave&&FileAccess.FileExists(_save.ActivePath))
        {
            _confirmSave=true;_saveButton.Text=L.T("Overwrite?");_saveButton.ThemeTypeVariation=AetherButtonSkin.Danger;
            _status.Text=L.T("Click Overwrite again to replace save.");_confirmationTime=5;SetProcess(true);return;
        }
        _save.TrySave(_region,out var message,_save.ActivePath);
        ResetConfirmation();_status.Text=message;_confirmationTime=4;SetProcess(true);
    }

    private void Leave()
    {
        if(!CanAct())return;
        _confirmSave=false;_saveButton.ThemeTypeVariation=AetherButtonSkin.Primary;_saveButton.Text=L.T("Save");
        if(!_confirmLeave)
        {
            _confirmLeave=true;_leave.Text=L.T("Leave?");_leave.ThemeTypeVariation=AetherButtonSkin.Danger;
            _status.Text=L.T("Unsaved changes will be lost. Click Leave.");_confirmationTime=5;SetProcess(true);return;
        }
        ResetConfirmation();LeaveRequested?.Invoke();
    }

    public override void _Process(double delta)
    {
        if((_confirmationTime-=delta)<=0)ResetConfirmation();
    }

    private static Label LabelAt(Control parent,string name,int x,int y,int w,int h,int font)
    {
        var label=new Label{Name=name,Position=new Vector2(x,y),Size=new Vector2(w,h),MouseFilter=MouseFilterEnum.Ignore,HorizontalAlignment=HorizontalAlignment.Center};
        label.AddThemeColorOverride("font_color",new Color("f9e8bc"));label.AddThemeFontSizeOverride("font_size",font);parent.AddChild(label);return label;
    }
    private static Button ButtonAt(Control parent,string name,int x,int y,int w,int h,Action action)
    {
        var button=new Button{Name=name,Position=new Vector2(x,y),Size=new Vector2(w,h),FocusMode=FocusModeEnum.All};
        parent.AddChild(button);button.Pressed+=action;return button;
    }
}
