using Godot;
using PixelFantasy.Core;
using PixelFantasy.Player;
using PixelFantasy.Systems;
using L = PixelFantasy.Systems.LocaleText;

namespace PixelFantasy.UI;

public partial class SaveHud : CanvasLayer
{
    private Control _root;
    private Label _status;
    private Button _menu;
    private Button _saveButton;
    private PlayerController _player;
    private SceneManager _scenes;
    private GameManager _game;
    private SaveSession _save;
    private string _region;
    private bool _confirm;
    private bool _confirmSave;
    private double _time;

    public void Configure(PlayerController player,string region)
    {
        _player=player;_region=region;
        _game=GetNode<GameManager>("/root/GameManager");
        _scenes=GetNode<SceneManager>("/root/SceneManager");
        _save=GetNode<SaveSession>("/root/SaveSession");
        Layer=5;
        _root=new Control{Name="Root",MouseFilter=Control.MouseFilterEnum.Ignore};AddChild(_root);
        _root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        var slot = new Label { Name="ActiveSlot", Text=L.F("Slot {0}",_save.ActiveSlot), Position=new Vector2(8,295),
            Size=new Vector2(100,17), MouseFilter=Control.MouseFilterEnum.Ignore };
        slot.AddThemeFontSizeOverride("font_size",11);
        slot.AddThemeColorOverride("font_color",new Color("fbe3a6"));
        _root.AddChild(slot);
        _saveButton=MakeButton("Save","Save",8,314,Save);
        _menu=MakeButton("Menu","Menu",8,338,Menu);
        _status=new Label{Name="Status",Position=new Vector2(8,235),Size=new Vector2(310,42),AutowrapMode=TextServer.AutowrapMode.WordSmart,MouseFilter=Control.MouseFilterEnum.Ignore};
        _status.AddThemeFontSizeOverride("font_size",13);
        _status.AddThemeColorOverride("font_color",new Color("f7dc93"));_root.AddChild(_status);
    }
    private Button MakeButton(string name,string value,int x,int y,System.Action action)
    {
        Button b=new(){Name=name,Text=L.T(value),Position=new Vector2(x,y),Size=new Vector2(100,21),FocusMode=Control.FocusModeEnum.None};
        b.AddThemeFontSizeOverride("font_size",11);b.Pressed+=action;_root.AddChild(b);return b;
    }
    public override void _Process(double delta)
    {
        _root.Visible=!_player.InputLocked && !_scenes.IsTransitioning;
        if((_confirm||_confirmSave)&&!_root.Visible){_time=0;_status.Text="";_confirm=false;_confirmSave=false;_menu.Text=L.T("Menu");_menu.ThemeTypeVariation=AetherButtonSkin.Secondary;_saveButton.Text=L.T("Save");_saveButton.ThemeTypeVariation=AetherButtonSkin.Primary;}
        if(_time>0 && (_time-=delta)<=0){_status.Text="";_confirm=false;_confirmSave=false;_menu.Text=L.T("Menu");_menu.ThemeTypeVariation=AetherButtonSkin.Secondary;_saveButton.Text=L.T("Save");_saveButton.ThemeTypeVariation=AetherButtonSkin.Primary;}
    }
    private void Save()
    {
        if(_player.InputLocked || _scenes.IsTransitioning || !_game.IsPlaying || GetTree().Paused)return;
        // Explicit second click before overwriting any existing disk save.
        _confirm=false;_menu.Text=L.T("Menu");_menu.ThemeTypeVariation=AetherButtonSkin.Secondary;
        if(!_confirmSave && FileAccess.FileExists(_save.ActivePath))
        {
            _confirmSave=true;_saveButton.Text=L.T("Overwrite?");_saveButton.ThemeTypeVariation=AetherButtonSkin.Danger;_status.Text=L.T("Click Overwrite again to replace save.");_time=5;return;
        }
        _save.TrySave(_region,out string message,_save.ActivePath);_status.Text=message;_time=4;
        _confirmSave=false;_saveButton.Text=L.T("Save");_saveButton.ThemeTypeVariation=AetherButtonSkin.Primary;_confirm=false;_menu.Text=L.T("Menu");_menu.ThemeTypeVariation=AetherButtonSkin.Secondary;
    }
    private void Menu()
    {
        if(_player.InputLocked || _scenes.IsTransitioning || !_game.IsPlaying || GetTree().Paused)return;
        _confirmSave=false;_saveButton.Text=L.T("Save");_saveButton.ThemeTypeVariation=AetherButtonSkin.Primary;
        if(!_confirm){_confirm=true;_menu.Text=L.T("Leave?");_menu.ThemeTypeVariation=AetherButtonSkin.Danger;_status.Text=L.T("Unsaved changes will be lost. Click Leave.");_time=5;return;}
        _scenes.ChangeScene(SaveSession.MenuPath);
    }
}
