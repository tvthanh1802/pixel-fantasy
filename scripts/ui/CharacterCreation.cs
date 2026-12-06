using Godot;
using PixelFantasy.Core;
using PixelFantasy.Systems;
using L = PixelFantasy.Systems.LocaleText;
using PixelFantasy.World;

namespace PixelFantasy.UI;

public partial class CharacterCreation : Control
{
    public const string Path = "res://scenes/main/character_creation.tscn";
    private static readonly string[] Outfits = ProfileSession.Outfits;
    private static readonly string[] Story =
    {
        "Each spring, the Travelling Season brings wanderers to new homes. Your caravan follows the forest road into Greenhaven.",
        "Alden lights a lantern for every newcomer. Under Hearthright, Greenhaven's council grants you a cottage and land to care for.",
        "Six garden plots await you. Take supplies from your chest, grow Moonroot, and meet Elara. Something ancient stirs in Greenwood."
    };
    private LineEdit _name;
    private Label _status, _story, _previewSummary, _directionLabel;
    private TextureRect _preview;
    private Control _form, _prologue;
    private Button _next, _back;
    private int _outfit, _page=-1, _direction;
    private static readonly string[] Directions = {"idle_down", "idle_left", "idle_up", "idle_right"};
    private bool _starting;
    private string _gender=ProfileSession.DefaultGender;

    public override void _Ready()
    {
        var background=new TextureRect {Name="TravellingSeason",Texture=GD.Load<Texture2D>("res://assets/sprites/ui/travelling_season.png"),ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,StretchMode=TextureRect.StretchModeEnum.Scale,Size=new Vector2(640,360),MouseFilter=MouseFilterEnum.Ignore};
        AddChild(background);
        _form=new Control {Name="Form",Size=new Vector2(640,360)};AddChild(_form);
        Shade(_form,14,14,336,332);
        Shade(_form,360,14,266,332);
        LabelAt(_form,"CREATE YOUR WANDERER",28,24,308,30,19);
        LabelAt(_form,"Your name",28,57,308,19,14);
        _name=new LineEdit{Name="NameInput",Text=L.T(ProfileSession.DefaultName),MaxLength=20,Position=new Vector2(28,78),Size=new Vector2(308,30)};_form.AddChild(_name);
        LabelAt(_form,"Character appearance",28,111,308,18,12);
        ButtonAt(_form,"Male","Male",28,132,150,27,()=>SelectGender("male"));
        ButtonAt(_form,"Female","Female",186,132,150,27,()=>SelectGender("female"));
        LabelAt(_form,"Choose a travel outfit",28,164,308,20,14);
        for(int i=0;i<Outfits.Length;i++)
        {
            int index=i;
            ButtonAt(_form,Outfits[i],ProfileSession.OutfitNames[i],28+(i%2)*158,188+(i/2)*29,150,26,()=>SelectOutfit(index));
        }
        ButtonAt(_form,"RandomOutfit","Random outfit",186,246,150,26,()=>SelectOutfit((_outfit+GD.RandRange(1,Outfits.Length-1))%Outfits.Length));
        _status=LabelAt(_form,"",28,275,308,29,12);_status.AutowrapMode=TextServer.AutowrapMode.WordSmart;
        ButtonAt(_form,"Cancel","Back",28,308,116,29,()=>Cancel());
        ButtonAt(_form,"Confirm","Continue",158,308,178,29,()=>ConfirmProfile());
        var heading=LabelAt(_form,"Character preview",374,27,238,25,17);heading.HorizontalAlignment=HorizontalAlignment.Center;
        var stage=HubSkin.Plate(_form,"PreviewStage",new Vector2(378,58),new Vector2(230,196),"moss");
        _preview=new TextureRect{Name="Preview",Position=new Vector2(397,60),Size=new Vector2(192,192),ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,StretchMode=TextureRect.StretchModeEnum.KeepAspectCentered,TextureFilter=TextureFilterEnum.Nearest,MouseFilter=MouseFilterEnum.Ignore};_form.AddChild(_preview);
        _previewSummary=LabelAt(_form,"",374,258,238,24,13);_previewSummary.HorizontalAlignment=HorizontalAlignment.Center;
        ButtonAt(_form,"RotatePrevious","Previous view",374,286,114,30,()=>RotatePreview(-1));
        ButtonAt(_form,"Rotate","Next view",498,286,114,30,RotatePreview);
        _directionLabel=LabelAt(_form,"",374,317,238,20,11);_directionLabel.HorizontalAlignment=HorizontalAlignment.Center;
        _prologue=new Control{Name="Prologue",Size=new Vector2(640,360),Visible=false};AddChild(_prologue);
        Shade(_prologue,14,207,612,139);
        _story=LabelAt(_prologue,"",30,216,580,83,16);_story.AutowrapMode=TextServer.AutowrapMode.WordSmart;
        _back=ButtonAt(_prologue,"Back","Back",30,305,120,30,()=>Back());
        _next=ButtonAt(_prologue,"Next","Next",460,305,150,30,()=>AdvanceStory());
        SelectGender(ProfileSession.DefaultGender);
        SelectOutfit(0);
        _name.TextSubmitted+=_=>ConfirmProfile();
        _name.CallDeferred(Control.MethodName.GrabFocus);
    }

    public void SelectGender(string gender)
    {
        if(_page>=0||_starting||!ProfileSession.ValidGender(gender))return;
        _gender=gender;
        _form.GetNode<Button>("Male").ThemeTypeVariation=gender=="male"?AetherButtonSkin.Selected:AetherButtonSkin.Secondary;
        _form.GetNode<Button>("Female").ThemeTypeVariation=gender=="female"?AetherButtonSkin.Selected:AetherButtonSkin.Secondary;
        UpdatePreview();
    }

    public void SelectOutfit(int index)
    {
        if(index<0 || index>=Outfits.Length || _page>=0)return;
        _outfit=index;
        UpdatePreview();
        foreach(string outfit in Outfits)
            _form.GetNode<Button>(outfit).ThemeTypeVariation=outfit==Outfits[index]?AetherButtonSkin.Selected:AetherButtonSkin.Secondary;
        _status.Text=L.F("Selected: {0}",L.T(ProfileSession.OutfitNames[index]));
    }

    public void RotatePreview()=>RotatePreview(1);
    private void RotatePreview(int step)
    {
        if (_page >= 0 || _starting) return;
        _direction = (_direction + step + Directions.Length) % Directions.Length;
        UpdatePreview();
    }
    private void UpdatePreview()
    {
        var frames = ProfileSession.Frames(Outfits[_outfit],_gender);
        string direction = Directions[_direction];
        _preview.Texture = frames.GetFrameTexture(frames.HasAnimation(direction) ? direction : "idle_down", 0);
        _previewSummary.Text=L.T(_gender=="female"?"Female":"Male")+" · "+L.T(ProfileSession.OutfitNames[_outfit]);
        _directionLabel.Text=L.T(new[]{"Front view","Left view","Back view","Right view"}[_direction]);
    }

    public bool ConfirmProfile()
    {
        if(_page>=0 || _starting)return false;
        if(!ProfileSession.ValidName(_name.Text.Trim())){_status.Text=L.T("Use 1-20 letters, digits, spaces, or hyphens.");return false;}
        _name.Text=_name.Text.Trim();_name.ReleaseFocus();
        _page=0;RenderStory();return true;
    }

    public bool AdvanceStory()
    {
        if(_page<0 || _starting)return false;
        if(_page<Story.Length-1){_page++;RenderStory();return true;}
        var scenes=GetNode<SceneManager>("/root/SceneManager");
        if(scenes.IsTransitioning)return false;
        if(scenes.ChangeScene(GreenwoodWorld.VillagePath)!=Error.Ok)return false;
        _starting=true;
        GetNode<SaveSession>("/root/SaveSession").NewGame();
        GetNode<ProfileSession>("/root/ProfileSession").Restore(_name.Text,Outfits[_outfit],GuideFlags.None,false,_gender);
        return true;
    }

    public void Back(){if(_starting)return;if(_page>=0){_page--;RenderStory();if(_page<0)_name.GrabFocus();}}
    public void Cancel(){if(!_starting)GetNode<SceneManager>("/root/SceneManager").ChangeScene(SaveSession.MenuPath);}
    public override void _UnhandledInput(InputEvent input)
    {
        if(_starting||!input.IsPressed()||input.IsEcho())return;
        if(input.IsActionPressed("ui_cancel")){
            if(_page>=0)Back();else Cancel();
            GetViewport().SetInputAsHandled();
        }
    }
    private void RenderStory()
    {
        _form.Visible=_page<0;_prologue.Visible=_page>=0;
        if(_page>=0){_story.Text=$"{_page+1} / {Story.Length}  —  {L.T(Story[_page])}";_next.Text=L.T(_page==Story.Length-1?"Begin adventure":"Next");_next.GrabFocus();MenuMotion.Enter(_prologue);}
    }
    private static void Shade(Control parent,int x,int y,int w,int h)
    {
        var panel=new Panel{Position=new Vector2(x,y),Size=new Vector2(w,h),MouseFilter=MouseFilterEnum.Ignore};
        panel.AddThemeStyleboxOverride("panel",HubSkin.Frame("wood"));parent.AddChild(panel);
    }
    private static Label LabelAt(Control parent,string value,int x,int y,int w,int h,int font)
    {
        var label=new Label{Text=L.T(value),Position=new Vector2(x,y),Size=new Vector2(w,h),MouseFilter=MouseFilterEnum.Ignore};
        label.AddThemeFontSizeOverride("font_size",font);label.AddThemeColorOverride("font_color",new Color("f9e8bc"));parent.AddChild(label);return label;
    }
    private static Button ButtonAt(Control parent,string name,string text,int x,int y,int w,int h,System.Action action)
    {
        var button=new Button{Name=name,Text=L.T(text),Position=new Vector2(x,y),Size=new Vector2(w,h),FocusMode=FocusModeEnum.All};
        button.AddThemeFontSizeOverride("font_size",13);button.Pressed+=action;parent.AddChild(button);return button;
    }
}
