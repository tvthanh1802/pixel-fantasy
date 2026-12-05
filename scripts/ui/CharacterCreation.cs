using Godot;
using PixelFantasy.Core;
using PixelFantasy.Systems;
using L = PixelFantasy.Systems.LocaleText;
using PixelFantasy.World;

namespace PixelFantasy.UI;

public partial class CharacterCreation : Control
{
    public const string Path = "res://scenes/main/character_creation.tscn";
    private static readonly string[] Outfits = {"classic","azure","ember"};
    private static readonly string[] Story =
    {
        "Each spring, the Travelling Season brings wanderers to new homes. Your caravan follows the forest road into Greenhaven.",
        "Alden lights a lantern for every newcomer. Under Hearthright, Greenhaven's council grants you a cottage and land to care for.",
        "Six garden plots await you. Take supplies from your chest, grow Moonroot, and meet Elara. Something ancient stirs in Greenwood."
    };
    private LineEdit _name;
    private Label _status, _story;
    private TextureRect _preview;
    private Control _form, _prologue;
    private Button _next, _back;
    private int _outfit, _page=-1;
    private bool _starting;

    public override void _Ready()
    {
        var background=new TextureRect {Name="TravellingSeason",Texture=GD.Load<Texture2D>("res://assets/sprites/ui/travelling_season.png"),ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,StretchMode=TextureRect.StretchModeEnum.Scale,Size=new Vector2(640,360),MouseFilter=MouseFilterEnum.Ignore};
        AddChild(background);
        _form=new Control {Name="Form",Size=new Vector2(640,360)};AddChild(_form);
        Shade(_form,14,14,300,332);
        LabelAt(_form,"CREATE YOUR WANDERER",28,25,276,30,19);
        LabelAt(_form,"Your name",28,65,260,22,14);
        _name=new LineEdit{Name="NameInput",Text=L.T(ProfileSession.DefaultName),MaxLength=20,Position=new Vector2(28,90),Size=new Vector2(260,30)};_form.AddChild(_name);
        LabelAt(_form,"Choose a travel outfit",28,126,260,24,14);
        _preview=new TextureRect{Name="Preview",Position=new Vector2(28,153),Size=new Vector2(96,96),ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,StretchMode=TextureRect.StretchModeEnum.Scale};_form.AddChild(_preview);
        for(int i=0;i<Outfits.Length;i++)
        {
            int index=i;
            ButtonAt(_form,Outfits[i],new[]{"Moss green","Azure blue","Ember red"}[i],136,155+i*31,152,28,()=>SelectOutfit(index));
        }
        _status=LabelAt(_form,"",28,254,260,35,12);_status.AutowrapMode=TextServer.AutowrapMode.WordSmart;
        ButtonAt(_form,"Cancel","Back",28,304,110,29,()=>Cancel());
        ButtonAt(_form,"Confirm","Continue",150,304,138,29,()=>ConfirmProfile());
        _prologue=new Control{Name="Prologue",Size=new Vector2(640,360),Visible=false};AddChild(_prologue);
        Shade(_prologue,14,207,612,139);
        _story=LabelAt(_prologue,"",30,216,580,83,16);_story.AutowrapMode=TextServer.AutowrapMode.WordSmart;
        _back=ButtonAt(_prologue,"Back","Back",30,305,120,30,()=>Back());
        _next=ButtonAt(_prologue,"Next","Next",460,305,150,30,()=>AdvanceStory());
        SelectOutfit(0);
    }

    public void SelectOutfit(int index)
    {
        if(index<0 || index>=Outfits.Length || _page>=0)return;
        _outfit=index;
        _preview.Texture=ProfileSession.Frames(Outfits[index]).GetFrameTexture("idle_down",0);
        _status.Text=L.F("Selected: {0}",L.T(new[]{"Moss green","Azure blue","Ember red"}[index]));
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

    public void Back(){if(_starting)return;if(_page>=0){_page--;RenderStory();}}
    public void Cancel(){if(!_starting)GetNode<SceneManager>("/root/SceneManager").ChangeScene(SaveSession.MenuPath);}
    private void RenderStory()
    {
        _form.Visible=_page<0;_prologue.Visible=_page>=0;
        if(_page>=0){_story.Text=$"{_page+1} / {Story.Length}  —  {L.T(Story[_page])}";_next.Text=L.T(_page==Story.Length-1?"Begin adventure":"Next");}
    }
    private static void Shade(Control parent,int x,int y,int w,int h)
    {
        parent.AddChild(new ColorRect{Position=new Vector2(x,y),Size=new Vector2(w,h),Color=new Color(0.025f,0.07f,0.06f,0.91f),MouseFilter=MouseFilterEnum.Ignore});
    }
    private static Label LabelAt(Control parent,string value,int x,int y,int w,int h,int font)
    {
        var label=new Label{Text=L.T(value),Position=new Vector2(x,y),Size=new Vector2(w,h),MouseFilter=MouseFilterEnum.Ignore};
        label.AddThemeFontSizeOverride("font_size",font);label.AddThemeColorOverride("font_color",new Color("fbe3a6"));parent.AddChild(label);return label;
    }
    private static Button ButtonAt(Control parent,string name,string text,int x,int y,int w,int h,System.Action action)
    {
        var button=new Button{Name=name,Text=L.T(text),Position=new Vector2(x,y),Size=new Vector2(w,h),FocusMode=FocusModeEnum.None};
        button.AddThemeFontSizeOverride("font_size",13);button.Pressed+=action;parent.AddChild(button);return button;
    }
}
