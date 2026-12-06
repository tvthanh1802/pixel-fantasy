using Godot;
using PixelFantasy.Core;
using PixelFantasy.Player;
using PixelFantasy.Systems;
using L = PixelFantasy.Systems.LocaleText;

namespace PixelFantasy.UI;

public partial class SaveHud : CanvasLayer
{
    private Control _root;
    private Label _status,_slot;
    private Panel _confirmationFrame;
    private TextureRect _feedbackIcon;
    private Texture2D _savedIcon,_warningIcon,_errorIcon;
    private PreferenceSession _prefs;
    private bool? _touchLayout;
    private Button _menu;
    private Button _saveButton;
    private PlayerController _player;
    private SceneManager _scenes;
    private GameManager _game;
    private SaveSession _save;
    private string _region;
    private bool _hubExpanded;
    private bool _confirm;
    private bool _confirmSave;
    private double _time;

    public void Configure(PlayerController player,string region)
    {
        _player=player;_region=region;
        _game=GetNode<GameManager>("/root/GameManager");
        _scenes=GetNode<SceneManager>("/root/SceneManager");
        _save=GetNode<SaveSession>("/root/SaveSession");
        _prefs=GetNode<PreferenceSession>("/root/PreferenceSession");
        Layer=5;
        _root=new Control{Name="Root",MouseFilter=Control.MouseFilterEnum.Ignore};AddChild(_root);
        _root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        var slot = _slot = new Label { Name="ActiveSlot", Text=L.F("Slot {0}",_save.ActiveSlot), Position=new Vector2(8,295),
            Size=new Vector2(100,17), MouseFilter=Control.MouseFilterEnum.Ignore };
        slot.AddThemeFontSizeOverride("font_size",11);
        slot.AddThemeColorOverride("font_color",new Color("f9e8bc"));
        _confirmationFrame=new Panel{Name="SaveFeedbackFrame",Position=new Vector2(339,131),Size=new Vector2(149,78),Visible=false,MouseFilter=Control.MouseFilterEnum.Ignore};
        _confirmationFrame.AddThemeStyleboxOverride("panel",HubSkin.Frame("wood"));_root.AddChild(_confirmationFrame);
        var slotPlate=new Panel{Name="SlotPlate",Position=new Vector2(339,113),Size=new Vector2(149,23),MouseFilter=Control.MouseFilterEnum.Ignore};
        slotPlate.AddThemeStyleboxOverride("panel",HubSkin.Frame("sky"));_root.AddChild(slotPlate);
        _root.AddChild(slot);
        _saveButton=MakeButton("Save","Save",8,314,Save);
        _menu=MakeButton("Menu","Menu",8,338,Menu);
        _status=new Label{Name="Status",Position=new Vector2(8,235),Size=new Vector2(310,42),AutowrapMode=TextServer.AutowrapMode.WordSmart,MouseFilter=Control.MouseFilterEnum.Ignore};
        _savedIcon=GD.Load<Texture2D>("res://assets/sprites/ui/qa_feedback/saved.png");
        _warningIcon=GD.Load<Texture2D>("res://assets/sprites/ui/qa_feedback/warning.png");
        _errorIcon=GD.Load<Texture2D>("res://assets/sprites/ui/qa_feedback/error.png");
        _feedbackIcon=new TextureRect{Name="SaveFeedbackIcon",Position=new Vector2(344,137),Size=new Vector2(16,16),
            MouseFilter=Control.MouseFilterEnum.Ignore,TextureFilter=CanvasItem.TextureFilterEnum.Nearest};
        _root.AddChild(_feedbackIcon);
        _status.AddThemeFontSizeOverride("font_size",12);
        _status.AddThemeColorOverride("font_color",new Color("f9e8bc"));_root.AddChild(_status);
        ApplyLayout();SetHubExpanded(false);
    }
    private Button MakeButton(string name,string value,int x,int y,System.Action action)
    {
        Button b=new(){Name=name,Text=L.T(value),Position=new Vector2(x,y),Size=new Vector2(100,21),FocusMode=Control.FocusModeEnum.None};
        b.AddThemeFontSizeOverride("font_size",11);b.Pressed+=action;_root.AddChild(b);return b;
    }
    private void ApplyLayout()
    {
        bool touch=_prefs.Current.TouchControls;
        if(_touchLayout==touch)return;
        _touchLayout=touch;
        _slot.Position=new Vector2(344,116);_slot.Size=new Vector2(139,17);
        _saveButton.Text=L.T(_confirmSave?"Overwrite?":"Save");_menu.Text=L.T(_confirm?"Leave?":"Menu");
        _saveButton.Position=new Vector2(344,63);_saveButton.Size=new Vector2(139,21);
        _menu.Position=new Vector2(344,89);_menu.Size=new Vector2(139,21);
        _status.Position=new Vector2(364,137);_status.Size=new Vector2(119,68);
        _saveButton.TooltipText=L.T("Save");_menu.TooltipText=L.T("Menu");
    }
    public void SetHubExpanded(bool expanded)
    {
        _hubExpanded=expanded;_slot.Visible=_saveButton.Visible=_menu.Visible=expanded;
        _root.GetNode<Panel>("SlotPlate").Visible=expanded;
        if(!expanded){_confirmationFrame.Hide();_feedbackIcon.Hide();}
        if(!expanded){_confirm=_confirmSave=false;_saveButton.Text=L.T("Save");_menu.Text=L.T("Menu");_saveButton.ThemeTypeVariation=AetherButtonSkin.Primary;_menu.ThemeTypeVariation=AetherButtonSkin.Secondary;_status.Text="";_time=0;}
    }
    public override void _Process(double delta)
    {
        ApplyLayout();
        _root.Visible=!_player.InputLocked && !_scenes.IsTransitioning&&!(GetParent().GetNodeOrNull<InventoryHud>("InventoryHud")?.CinematicActive??false);
        if((_confirm||_confirmSave)&&!_root.Visible){_time=0;_status.Text="";_confirm=false;_confirmSave=false;_menu.Text=L.T("Menu");_menu.ThemeTypeVariation=AetherButtonSkin.Secondary;_saveButton.Text=L.T("Save");_saveButton.ThemeTypeVariation=AetherButtonSkin.Primary;}
        if(_time>0 && (_time-=delta)<=0){_status.Text="";_confirm=false;_confirmSave=false;_menu.Text=L.T("Menu");_menu.ThemeTypeVariation=AetherButtonSkin.Secondary;_saveButton.Text=L.T("Save");_saveButton.ThemeTypeVariation=AetherButtonSkin.Primary;}
        _confirmationFrame.Visible=_hubExpanded&&_status.Text.Length>0;
        _feedbackIcon.Visible=_confirmationFrame.Visible;
    }
    private void Save()
    {
        if(_player.InputLocked || _scenes.IsTransitioning || !_game.IsPlaying || GetTree().Paused)return;
        // Explicit second click before overwriting any existing disk save.
        _confirm=false;_menu.Text=L.T("Menu");_menu.ThemeTypeVariation=AetherButtonSkin.Secondary;
        if(!_confirmSave && FileAccess.FileExists(_save.ActivePath))
        {
            _confirmSave=true;_saveButton.Text=L.T("Overwrite?");_saveButton.ThemeTypeVariation=AetherButtonSkin.Danger;_feedbackIcon.Texture=_warningIcon;_status.Text=L.T("Click Overwrite again to replace save.");_time=5;return;
        }
        bool saved=_save.TrySave(_region,out string message,_save.ActivePath);_feedbackIcon.Texture=saved?_savedIcon:_errorIcon;_status.Text=message;_time=4;
        _confirmSave=false;_saveButton.Text=L.T("Save");_saveButton.ThemeTypeVariation=AetherButtonSkin.Primary;_confirm=false;_menu.Text=L.T("Menu");_menu.ThemeTypeVariation=AetherButtonSkin.Secondary;
    }
    private void Menu()
    {
        if(_player.InputLocked || _scenes.IsTransitioning || !_game.IsPlaying || GetTree().Paused)return;
        _confirmSave=false;_saveButton.Text=L.T("Save");_saveButton.ThemeTypeVariation=AetherButtonSkin.Primary;
        if(!_confirm){_confirm=true;_menu.Text=L.T("Leave?");_menu.ThemeTypeVariation=AetherButtonSkin.Danger;_feedbackIcon.Texture=_warningIcon;_status.Text=L.T("Unsaved changes will be lost. Click Leave.");_time=5;return;}
        _scenes.ChangeScene(SaveSession.MenuPath);
    }
}
