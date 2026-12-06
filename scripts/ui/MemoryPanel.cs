using System;
using Godot;
using PixelFantasy.Systems;
using L=PixelFantasy.Systems.LocaleText;

namespace PixelFantasy.UI;

// Presented by AdventureHud, sharing its pause and movement lock.
public partial class MemoryPanel : Control
{
    private MemoryJournal _model;
    private PreferenceSession _prefs;
    private Label _title,_hint;
    private TextureRect _art;
    private readonly Label[] _names=new Label[MemoryJournal.Count];
    private readonly Label[] _details=new Label[MemoryJournal.Count];
    private readonly Button[] _review=new Button[MemoryJournal.Count];
    private bool _withLyra;
    public bool WithLyra=>Visible&&_withLyra;
    public event Action Closed;
    public event Action Reviewed;

    public void Configure(MemoryJournal model)
    {
        _model=model;_prefs=GetNode<PreferenceSession>("/root/PreferenceSession");
        MouseFilter=MouseFilterEnum.Stop;SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        HubSkin.Plate(this,"MemoryFrame",new Vector2(4,4),new Vector2(632,352),"sky").MouseFilter=MouseFilterEnum.Stop;
        _art=new TextureRect{Name="Portrait",Position=new Vector2(20,12),Size=new Vector2(60,60),ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,StretchMode=TextureRect.StretchModeEnum.KeepAspectCentered,TextureFilter=TextureFilterEnum.Nearest,MouseFilter=MouseFilterEnum.Ignore};AddChild(_art);
        _title=LabelAt("Title",92,14,526,27,20);
        _hint=LabelAt("Hint",92,43,526,30,12);_hint.AutowrapMode=TextServer.AutowrapMode.WordSmart;
        for(int i=0;i<MemoryJournal.Count;i++)
        {
            int index=i,y=80+i*112;
            HubSkin.Plate(this,"ClueFrame"+i,new Vector2(16,y),new Vector2(608,105),"moss");
            _names[i]=LabelAt("Clue"+i,26,y+5,582,21,15);
            _details[i]=LabelAt("Evidence"+i,26,y+29,444,70,13);
            _details[i].AutowrapMode=TextServer.AutowrapMode.WordSmart;
            _details[i].VerticalAlignment=VerticalAlignment.Top;
            _review[i]=ButtonAt("Review"+i,480,y+43,134,()=>TryInterpret(index));
        }
        ButtonAt("Close",506,317,116,()=>Closed?.Invoke()).Text=L.T("Close (Esc)");
        _model.Changed+=Refresh;_prefs.Changed+=Refresh;Hide();Refresh();
    }
    private Label LabelAt(string name,int x,int y,int w,int h,int size)
    {
        var label=new Label{Name=name,Position=new Vector2(x,y),Size=new Vector2(w,h),MouseFilter=MouseFilterEnum.Ignore};
        label.AddThemeFontSizeOverride("font_size",size);label.AddThemeColorOverride("font_color",new Color("fbe3a6"));AddChild(label);return label;
    }
    private Button ButtonAt(string name,int x,int y,int w,Action action)
    {
        var b=new Button{Name=name,Position=new Vector2(x,y),Size=new Vector2(w,32),FocusMode=FocusModeEnum.All};
        b.AddThemeFontSizeOverride("font_size",12);b.Pressed+=action;AddChild(b);return b;
    }
    public void Open(bool withLyra){_withLyra=withLyra;PFMotion.Reveal(this);Refresh();MenuAccess.FocusFirst(this);}
    public void Dismiss(){_withLyra=false;Hide();}
    public bool TryInterpret(int index)
    {
        if(!WithLyra||index<0||index>=MemoryJournal.Count)return false;
        if(!_model.Interpret(MemoryJournal.Spec(index).Id))return false;
        Reviewed?.Invoke();return true;
    }
    private void Refresh()
    {
        _title.Text=L.T(_withLyra?"LYRA  /  Research":"MEMORY JOURNAL");
        _hint.Text=_withLyra?L.T("Bring discoveries to me. We will compare the evidence."):L.T("Record clues in the world; speak to Lyra to interpret them.");
        if(_model.ReviewedCount==MemoryJournal.Count)
            _hint.Text=L.T(LeylineProgress.StoryLead(GetNode<NpcSession>("/root/NpcSession")));
        _art.Texture=_withLyra?NpcDialoguePortrait.Load(FriendNpc.Lyra,_model.ReviewedCount>0?DialogueExpression.Happy:DialogueExpression.Curious):GD.Load<Texture2D>("res://assets/sprites/ui/memory/journal.png");
        for(int i=0;i<MemoryJournal.Count;i++)
        {
            var spec=MemoryJournal.Spec(i);bool found=_model.Found(spec.Id),reviewed=_model.Reviewed(spec.Id);
            _names[i].Text=L.T(found?spec.Title:"Undiscovered record")+" · "+L.T(spec.Location);
            _details[i].Text=!found?L.T(spec.Hint):reviewed?L.T(spec.Evidence)+"\n"+L.T(spec.Interpretation):L.T(spec.Evidence)+"\n"+L.T("Not yet interpreted");
            _details[i].AddThemeFontSizeOverride("font_size",_prefs.Current.LargeDialogue?14:13);
            _review[i].Text=L.T(reviewed?"Interpreted":found?"Interpret":"Undiscovered");
            _review[i].Disabled=!_withLyra||!found||reviewed;
        }
    }
    public override void _ExitTree(){if(_model!=null)_model.Changed-=Refresh;if(_prefs!=null)_prefs.Changed-=Refresh;}
}
