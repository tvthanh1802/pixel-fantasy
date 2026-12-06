using Godot;
using PixelFantasy.Core;
using PixelFantasy.Systems;
using L = PixelFantasy.Systems.LocaleText;
using PixelFantasy.World;

namespace PixelFantasy.UI;

public partial class CharacterCreation : Control
{
    public bool IsPrologue=>_page>=0;
    public int ProloguePage => _page;
    public static string CinematicArtPath(int page) => page switch
    {
        0 => "res://assets/sprites/ui/cinematic_v74/road.png",
        1 => "res://assets/sprites/ui/cinematic_v74/welcome.png",
        2 => "res://assets/sprites/ui/cinematic_v74/homestead.png",
        _ => ""
    };
    public const string Path = "res://scenes/main/character_creation.tscn";
    private static readonly string[] Outfits = ProfileSession.Outfits;
    private static readonly string[] Story =
    {
        "Each spring, the Travelling Season brings wanderers to new homes. Your caravan follows the forest road into Greenhaven.",
        "Alden lights a lantern for every newcomer. Under Hearthright, Greenhaven's council grants you a cottage and land to care for.",
        "Six garden plots await you. Take supplies from your chest, grow Moonroot, and meet Elara. Something ancient stirs in Greenwood."
    };
    private LineEdit _name;
    private Label _status, _story, _previewSummary, _directionLabel, _chapter;
    private TextureRect _preview;
    private Control _form, _prologue;
    private Button _next, _back;
    private int _outfit, _page=-1, _direction;
    private static readonly string[] Directions = {"idle_down", "idle_left", "idle_up", "idle_right"};
    private bool _starting, _walking;
    private SpriteFrames _previewFrames;
    private TextureRect _caravan,_traveller,_cinematicArt,_previousArt;
    private Tween _artFade;
    private readonly Texture2D[] _storyArt=new Texture2D[3];
    private double _cinematicTime;
    private string _previewClip="idle_down";
    private double _previewTime;
    private Button _walk;
    private PreferenceSession _preferences;
    private CharacterAppearance _appearance;
    private Button[] _appearanceButtons;
    private Button _wardrobe;
    private readonly Button[,] _swatches=new Button[3,4];
    private readonly Button[] _seasons=new Button[4];
    private readonly TextureRect[] _walkFrames=new TextureRect[4];
    private static readonly string[][] Shades={new[]{"794B32","434650","E8B85D","A34C32"},new[]{"492C1F","337378","506933","77689B"},new[]{"FFF0D2","F6D889","D9B47C","AE794C"}};
    private string _gender=ProfileSession.DefaultGender;

    public override void _Ready()
    {
        _preferences=GetNode<PreferenceSession>("/root/PreferenceSession");
        var background=new TextureRect {Name="TravellingSeason",Texture=GD.Load<Texture2D>("res://assets/sprites/ui/travelling_season_v58.png"),ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,StretchMode=TextureRect.StretchModeEnum.Scale,Size=new Vector2(640,360),MouseFilter=MouseFilterEnum.Ignore};
        AddChild(background);
        _previousArt=new TextureRect{Name="PreviousCinematicArt",Size=new Vector2(640,208),ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,StretchMode=TextureRect.StretchModeEnum.Scale,TextureFilter=TextureFilterEnum.Nearest,MouseFilter=MouseFilterEnum.Ignore,Visible=false};
        AddChild(_previousArt);
        _cinematicArt=new TextureRect{Name="CinematicArt",Size=new Vector2(640,208),ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,StretchMode=TextureRect.StretchModeEnum.Scale,TextureFilter=TextureFilterEnum.Nearest,MouseFilter=MouseFilterEnum.Ignore,Visible=false};
        AddChild(_cinematicArt);
        for(int i=0;i<_storyArt.Length;i++)_storyArt[i]=GD.Load<Texture2D>(CinematicArtPath(i));
        _caravan=new TextureRect{Name="MovingCaravan",Texture=GD.Load<Texture2D>("res://assets/sprites/environment/awakening/caravan.png"),Size=new Vector2(96,72),ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,StretchMode=TextureRect.StretchModeEnum.KeepAspectCentered,MouseFilter=MouseFilterEnum.Ignore,Visible=false};AddChild(_caravan);
        _traveller=new TextureRect{Name="MovingTraveller",Size=new Vector2(48,48),ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,StretchMode=TextureRect.StretchModeEnum.KeepAspectCentered,MouseFilter=MouseFilterEnum.Ignore,Visible=false};AddChild(_traveller);
        var atmosphere=new TitleAtmosphere{Name="CinematicAtmosphere"};AddChild(atmosphere);atmosphere.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        _form=new Control {Name="Form",Size=new Vector2(640,360)};AddChild(_form);
        var plate=GD.Load<Texture2D>("res://assets/sprites/ui/character_creator_backplate.png");
        _form.AddChild(new TextureRect{Name="CreatorBackplate",Texture=plate,Size=new Vector2(640,360),ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,StretchMode=TextureRect.StretchModeEnum.Scale,MouseFilter=MouseFilterEnum.Ignore});
        var title=LabelAt(_form,"CREATE YOUR WANDERER",190,29,260,24,16);title.HorizontalAlignment=HorizontalAlignment.Center;title.AddThemeColorOverride("font_color",new Color("492C1F"));
        LabelAt(_form,"Your name",35,65,90,22,12);
        _name=new LineEdit{Name="NameInput",Text=L.T(ProfileSession.DefaultName),MaxLength=20,Position=new Vector2(132,64),Size=new Vector2(164,25)};_form.AddChild(_name);
        _status=LabelAt(_form,"Character appearance",35,90,261,17,10);
        ButtonAt(_form,"Male","Male",35,108,127,25,()=>SelectGender("male"));
        ButtonAt(_form,"Female","Female",169,108,127,25,()=>SelectGender("female"));
        LabelAt(_form,"Choose a travel outfit",35,135,155,20,11);
        _wardrobe=ButtonAt(_form,"Wardrobe","",193,135,103,21,()=>CycleAppearance(3));_wardrobe.AddThemeFontSizeOverride("font_size",10);
        for(int i=0;i<Outfits.Length;i++)
        {
            int index=i;var card=ButtonAt(_form,Outfits[i],"",35+i*53,158,50,54,()=>SelectOutfit(index));
            var art=new TextureRect{Name="OutfitArt",Position=new Vector2(5,2),Size=new Vector2(40,36),ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,StretchMode=TextureRect.StretchModeEnum.KeepAspectCentered,TextureFilter=TextureFilterEnum.Nearest,MouseFilter=MouseFilterEnum.Ignore};card.AddChild(art);
            var caption=LabelAt(card,ProfileSession.OutfitNames[i],2,37,46,15,8);caption.HorizontalAlignment=HorizontalAlignment.Center;caption.TextOverrunBehavior=TextServer.OverrunBehavior.TrimEllipsis;
            card.TooltipText=L.T(ProfileSession.OutfitNames[i]);
        }
        ButtonAt(_form,"RandomOutfit","Random outfit",194,214,102,20,()=>SelectOutfit((_outfit+GD.RandRange(1,Outfits.Length-1))%Outfits.Length)).AddThemeFontSizeOverride("font_size",10);
        _appearanceButtons=new Button[3];
        for(int i=0;i<3;i++)
        {
            int index=i;int y=214+i*22;
            _appearanceButtons[i]=ButtonAt(_form,new[]{"HairColor","EyeColor","SkinColor"}[i],"",35,y,55,20,()=>CycleAppearance(index));_appearanceButtons[i].AddThemeFontSizeOverride("font_size",10);
            for(int j=0;j<4;j++)
            {
                int choice=j;var swatch=ButtonAt(_form,$"Swatch{i}_{j}","",93+j*24,y,22,20,()=>SelectColor(index,choice));
                swatch.Icon=ColorSwatch(Shades[i][j]);swatch.TooltipText=L.T((i==0?CharacterAppearance.HairNames:i==1?CharacterAppearance.EyeNames:CharacterAppearance.SkinNames)[j]);swatch.IconAlignment=HorizontalAlignment.Center;_swatches[i,j]=swatch;
            }
        }
        for(int i=0;i<4;i++)
        {
            int season=i+4;_seasons[i]=ButtonAt(_form,$"Season{i}",CharacterAppearance.WardrobeNames[season],35+i*66,282,63,25,()=>{_appearance=_appearance with {Wardrobe=season};RefreshAppearanceLabels();UpdatePreview();});
            _seasons[i].AddThemeFontSizeOverride("font_size",10);
        }
        ButtonAt(_form,"Cancel","Back",35,311,100,27,()=>Cancel());
        ButtonAt(_form,"Confirm","Continue",142,311,154,27,()=>ConfirmProfile());
        _preview=new TextureRect{Name="Preview",Position=new Vector2(370,54),Size=new Vector2(192,192),ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,StretchMode=TextureRect.StretchModeEnum.KeepAspectCentered,TextureFilter=TextureFilterEnum.Nearest,MouseFilter=MouseFilterEnum.Ignore};_form.AddChild(_preview);
        _previewSummary=LabelAt(_form,"",330,249,270,17,11);_previewSummary.HorizontalAlignment=HorizontalAlignment.Center;_previewSummary.AddThemeColorOverride("font_color",new Color("492C1F"));
        for(int i=0;i<4;i++){_walkFrames[i]=new TextureRect{Name=$"WalkFrame{i}",Position=new Vector2(367+i*49,267),Size=new Vector2(32,32),ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,StretchMode=TextureRect.StretchModeEnum.KeepAspectCentered,TextureFilter=TextureFilterEnum.Nearest,MouseFilter=MouseFilterEnum.Ignore};_form.AddChild(_walkFrames[i]);}
        ButtonAt(_form,"RotatePrevious","Previous view",337,306,114,25,()=>RotatePreview(-1));
        ButtonAt(_form,"Rotate","Next view",492,306,114,25,RotatePreview);
        _directionLabel=LabelAt(_form,"",337,333,110,18,10);_directionLabel.HorizontalAlignment=HorizontalAlignment.Center;
        _walk=ButtonAt(_form,"WalkPreview","Walk preview",492,333,114,20,ToggleWalkPreview);
        RefreshAppearanceLabels();
        _prologue=new Control{Name="Prologue",Size=new Vector2(640,360),Visible=false};AddChild(_prologue);
        Shade(_prologue,14,207,612,139);
        _chapter=LabelAt(_prologue,"",30,214,580,24,15);
        _story=LabelAt(_prologue,"",30,241,580,61,14);_story.AutowrapMode=TextServer.AutowrapMode.WordSmart;
        _back=ButtonAt(_prologue,"Back","Back",30,305,120,30,()=>Back());
        ButtonAt(_prologue,"SkipIntro","Skip intro",205,305,230,30,()=>SkipIntro());
        _next=ButtonAt(_prologue,"Next","Next",460,305,150,30,()=>AdvanceStory());
        SelectGender(ProfileSession.DefaultGender);
        SelectOutfit(0);
        _name.TextSubmitted+=_=>ConfirmProfile();
        _name.CallDeferred(Control.MethodName.GrabFocus);
        _preferences.Changed+=OnPreferencesChanged;
        OnPreferencesChanged();
    }

    private void SelectColor(int index,int value)
    {
        if(_starting||_page>=0)return;
        _appearance=index switch {0=>_appearance with {Hair=value},1=>_appearance with {Eyes=value},_=>_appearance with {Skin=value}};
        RefreshAppearanceLabels();UpdatePreview();
    }
    public void CycleAppearance(int index)
    {
        if(_starting||_page>=0)return;
        _appearance=index switch {0=>_appearance with {Hair=(_appearance.Hair+1)%4},1=>_appearance with {Eyes=(_appearance.Eyes+1)%4},2=>_appearance with {Skin=(_appearance.Skin+1)%4},3=>_appearance with {Wardrobe=(_appearance.Wardrobe+1)%8},_=>_appearance};
        RefreshAppearanceLabels();UpdatePreview();
    }
    private void RefreshAppearanceLabels()
    {
        _wardrobe.Text=L.T(CharacterAppearance.WardrobeNames[_appearance.Wardrobe]);
        _wardrobe.TooltipText=_wardrobe.Text;_wardrobe.Size=new Vector2(103,21);
        string[] labels={"Hair","Eyes","Skin"};string[] names={CharacterAppearance.HairNames[_appearance.Hair],CharacterAppearance.EyeNames[_appearance.Eyes],CharacterAppearance.SkinNames[_appearance.Skin]};
        int[] choices={_appearance.Hair,_appearance.Eyes,_appearance.Skin};
        for(int i=0;i<3;i++)
        {
            _appearanceButtons[i].Text=L.T(labels[i]);_appearanceButtons[i].Size=new Vector2(55,20);_appearanceButtons[i].TooltipText=L.T(names[i]);
            for(int j=0;j<4;j++)_swatches[i,j].ThemeTypeVariation=choices[i]==j?AetherButtonSkin.Selected:AetherButtonSkin.Secondary;
        }
        for(int i=0;i<4;i++)_seasons[i].ThemeTypeVariation=_appearance.Wardrobe==i+4?AetherButtonSkin.Selected:AetherButtonSkin.Secondary;
    }
    public void SelectGender(string gender)
    {
        if(_page>=0||_starting||!ProfileSession.ValidGender(gender))return;
        _gender=gender;
        _form.GetNode<Button>("Male").ThemeTypeVariation=gender=="male"?AetherButtonSkin.Selected:AetherButtonSkin.Secondary;
        _form.GetNode<Button>("Female").ThemeTypeVariation=gender=="female"?AetherButtonSkin.Selected:AetherButtonSkin.Secondary;
        foreach(string outfit in Outfits)
        {
            var button=_form.GetNode<Button>(outfit);
            button.GetNode<TextureRect>("OutfitArt").Texture=ProfileSession.Frames(outfit,_gender).GetFrameTexture("idle_down",0);
        }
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
        var frames = _previewFrames = ProfileSession.Frames(Outfits[_outfit],_gender,_appearance);
        string direction = Directions[_direction];
        _preview.TooltipText=L.T(new[]{"Front","Left","Back view","Right"}[_direction]);
        string clip=_walking && !_preferences.Current.ReducedMotion ? direction.Replace("idle_", "walk_") : direction;
        _previewClip=frames.HasAnimation(clip)?clip:"idle_down";
        _previewSummary.Text=L.T(_gender=="female"?"Female":"Male")+" · "+L.T(ProfileSession.OutfitNames[_outfit]);
        _directionLabel.Text=L.T(new[]{"Front view","Left view","Back view","Right view"}[_direction]);
        _previewTime=0;
        _preview.Texture=frames.GetFrameTexture(_previewClip,0);
        for(int i=0;i<4;i++)_walkFrames[i].Texture=frames.GetFrameTexture(direction.Replace("idle_","walk_"),i);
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
        if(_preferences.Current.ReducedMotion){SetProcess(false);return;}
        if(_page>=0){_cinematicTime+=delta;UpdateCinematic();return;}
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
        return BeginAdventure();
    }

    public bool SkipIntro()
    {
        if(_page<0||_starting)return false;
        return BeginAdventure();
    }

    private bool BeginAdventure()
    {
        var scenes=GetNode<SceneManager>("/root/SceneManager");
        if(scenes.IsTransitioning)return false;
        if(scenes.ChangeScene(GreenwoodWorld.VillagePath)!=Error.Ok)return false;
        _starting=true;
        GetNode<SaveSession>("/root/SaveSession").NewGame();
        GetNode<ProfileSession>("/root/ProfileSession").Restore(_name.Text,Outfits[_outfit],GuideFlags.None,false,_gender,_appearance);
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
        SetProcess((_page==0||(_page<0&&_walking))&&!_preferences.Current.ReducedMotion);
        _cinematicTime=0;UpdateCinematic();
        ShowStoryArt();
        if(_page>=0)
        {
            _chapter.Text=L.T("The Travelling Season")+"  ·  "+$"{_page+1} / {Story.Length}";
            _story.Text=L.T(Story[_page]);_next.Text=L.T(_page==Story.Length-1?"Begin adventure":"Next");_next.GrabFocus();
        }
        GetNodeOrNull<AudioManager>("/root/AudioManager")?.Refresh();
    }
    private void ShowStoryArt()
    {
        _artFade?.Kill();
        if (_page < 0)
        {
            _cinematicArt.Hide(); _previousArt.Hide(); return;
        }
        _previousArt.Texture=_cinematicArt.Visible?_cinematicArt.Texture:null;
        _previousArt.Visible=_previousArt.Texture!=null;
        _cinematicArt.Texture=_storyArt[_page];
        _cinematicArt.Visible=_cinematicArt.Texture!=null;
        _cinematicArt.Modulate=Colors.White;
        if (_preferences.Current.ReducedMotion || !_cinematicArt.Visible)
        {
            _previousArt.Hide(); return;
        }
        _cinematicArt.Modulate=new Color(1,1,1,0);
        _artFade=CreateTween();
        _artFade.TweenProperty(_cinematicArt,"modulate",Colors.White,.35);
        _artFade.TweenCallback(Callable.From(_previousArt.Hide));
    }

    private void OnPreferencesChanged()
    {
        _story.AddThemeFontSizeOverride("font_size",_preferences.Current.LargeDialogue?16:14);
        if (_preferences.Current.ReducedMotion)
        {
            _artFade?.Kill(); _cinematicArt.Modulate=Colors.White; _previousArt.Hide();
            _cinematicTime=0; UpdateCinematic(); SetProcess(false);
            if (_page<0) UpdatePreview();
        }
        else if (_page==0) SetProcess(true);
        else if (_page<0) UpdatePreview();
    }

    public override void _ExitTree()
    {
        _artFade?.Kill();
        if (_preferences!=null) _preferences.Changed-=OnPreferencesChanged;
    }

    private void UpdateCinematic()
    {
        _caravan.Visible=_traveller.Visible=_page==0;
        if(_page!=0)return;
        float t=_preferences.Current.ReducedMotion?1:Mathf.Clamp((float)_cinematicTime/6,0,1);
        t=t*t*(3-2*t);
        _caravan.Position=new Vector2(Mathf.Round(82+190*t),126+(_page==0?Mathf.Round(Mathf.Sin(t*12)*2*(1-t)):0));
        _traveller.Position=new Vector2(Mathf.Round(38+190*t+(_page==2?80:0)),153);
        var frames=ProfileSession.Frames(Outfits[_outfit],_gender,_appearance);
        string clip=t>=1?"idle_right":"walk_right";
        _traveller.Texture=frames.GetFrameTexture(clip,t>=1?0:(int)(_cinematicTime*6)%frames.GetFrameCount(clip));
        if(t>=1)SetProcess(false);
    }
    private static readonly System.Collections.Generic.Dictionary<string,Texture2D> Swatches=new();
    private static Texture2D ColorSwatch(string hex)
    {
        if(Swatches.TryGetValue(hex,out var texture))return texture;
        var image=Image.CreateEmpty(10,10,false,Image.Format.Rgba8);
        image.Fill(new Color("492C1F"));image.FillRect(new Rect2I(1,1,8,8),new Color(hex));image.FillRect(new Rect2I(1,1,8,1),new Color("F6D889"));
        return Swatches[hex]=ImageTexture.CreateFromImage(image);
    }
    private static void Shade(Control parent,int x,int y,int w,int h)
    {
        var panel=new Panel{Position=new Vector2(x,y),Size=new Vector2(w,h),MouseFilter=MouseFilterEnum.Ignore};
        panel.AddThemeStyleboxOverride("panel",HubSkin.Frame("wood"));parent.AddChild(panel);
    }
    private static Label LabelAt(Control parent,string value,int x,int y,int w,int h,int font)
    {
        var label=new Label{Text=L.T(value),Position=new Vector2(x,y),Size=new Vector2(w,h),MouseFilter=MouseFilterEnum.Ignore};
        label.AddThemeFontSizeOverride("font_size",font);label.AddThemeColorOverride("font_color",new Color(parent.Name=="Form"&&x<350?"492C1F":"f9e8bc"));parent.AddChild(label);return label;
    }
    private static Button ButtonAt(Control parent,string name,string text,int x,int y,int w,int h,System.Action action)
    {
        var button=new Button{Name=name,Text=L.T(text),Position=new Vector2(x,y),Size=new Vector2(w,h),FocusMode=FocusModeEnum.All};
        button.AddThemeFontSizeOverride("font_size",13);button.Pressed+=action;parent.AddChild(button);return button;
    }
}
