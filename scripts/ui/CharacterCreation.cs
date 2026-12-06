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
    private Label _status, _story, _chapter;
    private TextureRect _preview;
    private Control _form, _prologue;
    private Button _next, _back;
    private int _outfit, _page=-1, _direction;
    private static readonly string[] Directions = {"idle_down", "idle_left", "idle_up", "idle_right"};
    private bool _starting, _walking;
    private SpriteFrames _previewFrames;
    private string _previewClip="idle_down";
    private double _previewTime;
    private Button _walk;
    private PreferenceSession _preferences;

    public override void _Ready()
    {
        _preferences=GetNode<PreferenceSession>("/root/PreferenceSession");
        var background=new TextureRect {Name="TravellingSeason",Texture=GD.Load<Texture2D>("res://assets/sprites/ui/travelling_season.png"),ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,StretchMode=TextureRect.StretchModeEnum.Scale,Size=new Vector2(640,360),MouseFilter=MouseFilterEnum.Ignore};
        AddChild(background);
        _form=new Control {Name="Form",Size=new Vector2(640,360)};AddChild(_form);
        Shade(_form,14,14,300,332);
        LabelAt(_form,"CREATE YOUR WANDERER",28,25,276,30,19);
        LabelAt(_form,"Your name",28,65,260,22,14);
        _name=new LineEdit{Name="NameInput",Text=L.T(ProfileSession.DefaultName),MaxLength=20,Position=new Vector2(28,90),Size=new Vector2(260,30)};_form.AddChild(_name);
        LabelAt(_form,"Choose a travel outfit",28,126,260,24,14);
        _preview=new TextureRect{Name="Preview",Position=new Vector2(28,153),Size=new Vector2(82,82),ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,StretchMode=TextureRect.StretchModeEnum.Scale};_form.AddChild(_preview);
        for(int i=0;i<Outfits.Length;i++)
        {
            int index=i;
            ButtonAt(_form,Outfits[i],ProfileSession.OutfitNames[i],136,151+i*26,152,24,()=>SelectOutfit(index));
        }
        ButtonAt(_form,"Rotate","Rotate",28,236,96,23,RotatePreview);
        ButtonAt(_form,"RandomOutfit","Random outfit",28,260,96,23,()=>SelectOutfit((_outfit+GD.RandRange(1,Outfits.Length-1))%Outfits.Length));
        Shade(_form,326,246,300,100);
        LabelAt(_form,"Preview movement",342,254,268,24,15);
        _walk=ButtonAt(_form,"WalkPreview","Walk preview",342,282,268,30,ToggleWalkPreview);
        _status=LabelAt(_form,"",28,283,260,19,12);_status.AutowrapMode=TextServer.AutowrapMode.WordSmart;
        ButtonAt(_form,"Cancel","Back",28,304,110,29,()=>Cancel());
        ButtonAt(_form,"Confirm","Continue",150,304,138,29,()=>ConfirmProfile());
        _prologue=new Control{Name="Prologue",Size=new Vector2(640,360),Visible=false};AddChild(_prologue);
        Shade(_prologue,14,207,612,139);
        _chapter=LabelAt(_prologue,"",30,214,580,24,15);
        _story=LabelAt(_prologue,"",30,241,580,61,14);_story.AutowrapMode=TextServer.AutowrapMode.WordSmart;
        _back=ButtonAt(_prologue,"Back","Back",30,305,120,30,()=>Back());
        _next=ButtonAt(_prologue,"Next","Next",460,305,150,30,()=>AdvanceStory());
        SelectOutfit(0);
        _name.TextSubmitted+=_=>ConfirmProfile();
        _name.CallDeferred(Control.MethodName.GrabFocus);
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

    public void RotatePreview()
    {
        if (_page >= 0 || _starting) return;
        _direction = (_direction + 1) % Directions.Length;
        UpdatePreview();
    }
    private void UpdatePreview()
    {
        var frames = _previewFrames = ProfileSession.Frames(Outfits[_outfit]);
        string direction = Directions[_direction];
        _preview.TooltipText=L.T(new[]{"Front","Left","Back view","Right"}[_direction]);
        string clip=_walking && !_preferences.Current.ReducedMotion ? direction.Replace("idle_", "walk_") : direction;
        _previewClip=frames.HasAnimation(clip)?clip:"idle_down";
        _previewTime=0;
        _preview.Texture=frames.GetFrameTexture(_previewClip,0);
        SetProcess(_walking&&!_preferences.Current.ReducedMotion&&_page<0);
    }
    private void ToggleWalkPreview()
    {
        _walking=!_walking;
        _walk.Text=L.T(_walking?"Idle preview":"Walk preview");
        UpdatePreview();
    }
    public override void _Process(double delta)
    {
        if(_page>=0||_preferences.Current.ReducedMotion){SetProcess(false);return;}
        _previewTime+=delta;
        int count=_previewFrames.GetFrameCount(_previewClip);
        if(count>0)_preview.Texture=_previewFrames.GetFrameTexture(_previewClip,(int)(_previewTime*6)%count);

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
        GetNode<ProfileSession>("/root/ProfileSession").Restore(_name.Text,Outfits[_outfit],GuideFlags.None,false);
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
        SetProcess(_page<0&&_walking&&!_preferences.Current.ReducedMotion);
        if(_page>=0){_chapter.Text=L.T("The Travelling Season")+"  ·  "+$"{_page+1} / {Story.Length}";_story.Text=L.T(Story[_page]);_next.Text=L.T(_page==Story.Length-1?"Begin adventure":"Next");_next.GrabFocus();MenuMotion.Enter(_prologue);}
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
