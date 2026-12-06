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
    private Label _status, _story, _previewSummary, _directionLabel, _chapter;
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
    private CharacterAppearance _appearance;
    private Button[] _appearanceButtons;
    private Button _wardrobe;
    private string _gender=ProfileSession.DefaultGender;

    public override void _Ready()
    {
        _preferences=GetNode<PreferenceSession>("/root/PreferenceSession");
        var background=new TextureRect {Name="TravellingSeason",Texture=GD.Load<Texture2D>("res://assets/sprites/ui/travelling_season_v58.png"),ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,StretchMode=TextureRect.StretchModeEnum.Scale,Size=new Vector2(640,360),MouseFilter=MouseFilterEnum.Ignore};
        AddChild(background);
        _form=new Control {Name="Form",Size=new Vector2(640,360)};AddChild(_form);
        Shade(_form,14,14,336,332);
        Shade(_form,360,14,266,332);
        // Parchment inset keeps the controls readable while retaining the carved outer frame.
        var paper=new Panel{Name="AppearancePaper",Position=new Vector2(22,22),Size=new Vector2(320,316),MouseFilter=MouseFilterEnum.Ignore};
        var paperStyle=new StyleBoxFlat{BgColor=new Color("F3E2BD"),BorderColor=new Color("C99A59")};
        paperStyle.SetBorderWidthAll(1);paperStyle.SetCornerRadiusAll(4);
        paper.AddThemeStyleboxOverride("panel",paperStyle);_form.AddChild(paper);
        HubSkin.Decorate(_form,"TitleGem",new Vector2(330,30));
        HubSkin.Decorate(_form,"PreviewGem",new Vector2(600,30));
        LabelAt(_form,"CREATE YOUR WANDERER",28,24,308,30,19);
        LabelAt(_form,"Your name",28,57,308,19,14);
        _name=new LineEdit{Name="NameInput",Text=L.T(ProfileSession.DefaultName),MaxLength=20,Position=new Vector2(28,78),Size=new Vector2(308,30)};_form.AddChild(_name);
        _status=LabelAt(_form,"Character appearance",28,110,308,20,12);
        ButtonAt(_form,"Male","Male",28,132,150,27,()=>SelectGender("male"));
        ButtonAt(_form,"Female","Female",186,132,150,27,()=>SelectGender("female"));
        LabelAt(_form,"Choose a travel outfit",28,164,190,20,14);
        _wardrobe=ButtonAt(_form,"Wardrobe","",224,162,112,24,()=>CycleAppearance(3));
        _wardrobe.AddThemeFontSizeOverride("font_size",11);
        for(int i=0;i<Outfits.Length;i++)
        {
            int index=i;
            ButtonAt(_form,Outfits[i],ProfileSession.OutfitNames[i],28+i*62,188,60,58,()=>SelectOutfit(index));
        }
        ButtonAt(_form,"RandomOutfit","Random outfit",224,249,112,23,()=>SelectOutfit((_outfit+GD.RandRange(1,Outfits.Length-1))%Outfits.Length));
        _appearanceButtons=new Button[3];
        LabelAt(_form,"Character appearance",28,248,190,22,12);
        for(int i=0;i<3;i++){int index=i;_appearanceButtons[i]=ButtonAt(_form,new[]{"HairColor","EyeColor","SkinColor"}[i],"",28+104*i,275,100,27,()=>OpenColorPicker(index));_appearanceButtons[i].AddThemeFontSizeOverride("font_size",10);_appearanceButtons[i].TextOverrunBehavior=TextServer.OverrunBehavior.TrimEllipsis;}
        RefreshAppearanceLabels();
        ButtonAt(_form,"Cancel","Back",28,308,116,29,()=>Cancel());
        ButtonAt(_form,"Confirm","Continue",158,308,178,29,()=>ConfirmProfile());
        var heading=LabelAt(_form,"Character preview",374,27,238,25,17);heading.HorizontalAlignment=HorizontalAlignment.Center;
        var stage=HubSkin.Plate(_form,"PreviewStage",new Vector2(378,58),new Vector2(230,196),"moss");
        var scenery=GD.Load<Texture2D>("res://assets/sprites/ui/character_preview_glade.png");
        if(scenery!=null)_form.AddChild(new TextureRect{Name="PreviewLandscape",Texture=scenery,Position=new Vector2(386,66),Size=new Vector2(214,180),ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,StretchMode=TextureRect.StretchModeEnum.Scale,TextureFilter=TextureFilterEnum.Nearest,MouseFilter=MouseFilterEnum.Ignore});
        _preview=new TextureRect{Name="Preview",Position=new Vector2(397,60),Size=new Vector2(192,192),ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,StretchMode=TextureRect.StretchModeEnum.KeepAspectCentered,TextureFilter=TextureFilterEnum.Nearest,MouseFilter=MouseFilterEnum.Ignore};_form.AddChild(_preview);
        _previewSummary=LabelAt(_form,"",374,258,238,24,13);_previewSummary.HorizontalAlignment=HorizontalAlignment.Center;
        ButtonAt(_form,"RotatePrevious","Previous view",374,286,114,30,()=>RotatePreview(-1));
        ButtonAt(_form,"Rotate","Next view",498,286,114,30,RotatePreview);
        _directionLabel=LabelAt(_form,"",374,317,110,20,11);_directionLabel.HorizontalAlignment=HorizontalAlignment.Center;
        _walk=ButtonAt(_form,"WalkPreview","Walk preview",490,317,122,25,ToggleWalkPreview);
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
    }

    private void OpenColorPicker(int index)
    {
        if(_starting||_page>=0)return;
        var popup=new PopupMenu{Transient=true};
        string[] names=index==0?CharacterAppearance.HairNames:index==1?CharacterAppearance.EyeNames:CharacterAppearance.SkinNames;
        for(int i=0;i<names.Length;i++)popup.AddItem(L.T(names[i]),i);
        popup.IdPressed+=id=>{
            int value=(int)id;
            _appearance=index switch {0=>_appearance with {Hair=value},1=>_appearance with {Eyes=value},_=>_appearance with {Skin=value}};
            RefreshAppearanceLabels();UpdatePreview();
        };
        popup.PopupHide+=()=>popup.QueueFree();
        _form.AddChild(popup);
        popup.Position=(Vector2I)_appearanceButtons[index].GetScreenPosition()+new Vector2I(0,(int)_appearanceButtons[index].Size.Y);
        popup.Popup();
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
        _wardrobe.TooltipText=_wardrobe.Text;
        string[] labels={"Hair","Eyes","Skin"};string[] names={CharacterAppearance.HairNames[_appearance.Hair],CharacterAppearance.EyeNames[_appearance.Eyes],CharacterAppearance.SkinNames[_appearance.Skin]};
        string[][] shades={new[]{"794B32","434650","E8B85D","A34C32"},new[]{"492C1F","337378","506933","77689B"},new[]{"FFF0D2","F6D889","D9B47C","AE794C"}};
        int[] choices={_appearance.Hair,_appearance.Eyes,_appearance.Skin};
        for(int i=0;i<3;i++){
            _appearanceButtons[i].Text=L.T(labels[i])+": "+L.T(names[i]);_appearanceButtons[i].TooltipText=_appearanceButtons[i].Text;
            _appearanceButtons[i].Icon=ColorSwatch(shades[i][choices[i]]);_appearanceButtons[i].IconAlignment=HorizontalAlignment.Left;
        }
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
            button.Icon=ProfileSession.Frames(outfit,_gender).GetFrameTexture("idle_down",0);
            button.ExpandIcon=true;button.AddThemeConstantOverride("icon_max_width",32);
            button.IconAlignment=HorizontalAlignment.Center;button.VerticalIconAlignment=VerticalAlignment.Top;
            button.AddThemeFontSizeOverride("font_size",9);button.TextOverrunBehavior=TextServer.OverrunBehavior.TrimEllipsis;button.TooltipText=L.T(ProfileSession.OutfitNames[System.Array.IndexOf(Outfits,outfit)]);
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
        SetProcess(_page<0&&_walking&&!_preferences.Current.ReducedMotion);
        if(_page>=0){_chapter.Text=L.T("The Travelling Season")+"  ·  "+$"{_page+1} / {Story.Length}";_story.Text=L.T(Story[_page]);_next.Text=L.T(_page==Story.Length-1?"Begin adventure":"Next");_next.GrabFocus();MenuMotion.Enter(_prologue);}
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
