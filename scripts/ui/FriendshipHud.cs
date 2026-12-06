using System;
using Godot;
using PixelFantasy.Systems;
using L=PixelFantasy.Systems.LocaleText;

namespace PixelFantasy.UI;

public partial class FriendshipHud : CanvasLayer
{
    private Control _root;
    private Panel _panel;
    private FriendshipModel _model;
    private InventoryModel _bag;
    private FarmingModel _farm;
    private PreferenceSession _prefs;
    private Label _title,_elara,_garrick,_dialogue,_feedback;
    private Button _chat,_close,_personal;
    private Button[] _gifts;
    private TextureRect _giftArt,_leftPortrait,_rightPortrait;
    public FriendNpc? Target {get;private set;}
    public bool IsOpen=>_root is not null&&_root.Visible;
    public event Action Closed;

    public void Configure(FriendshipModel model,InventoryModel bag,FarmingModel farm)
    {
        _model=model;_bag=bag;_farm=farm;_prefs=GetNode<PreferenceSession>("/root/PreferenceSession");Layer=9;
        _root=new Control{Name="Root",MouseFilter=Control.MouseFilterEnum.Stop};AddChild(_root);_root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        _root.AddChild(new ColorRect{Size=new Vector2(640,360),Color=new Color(0,0,0,.45f),MouseFilter=Control.MouseFilterEnum.Stop});
        _panel=new Panel{Name="Panel",Position=new Vector2(28,25),Size=new Vector2(584,310)};
        _panel.AddThemeStyleboxOverride("panel",HubSkin.Frame("moss"));_root.AddChild(_panel);
        Icon("Emblem","res://assets/sprites/ui/friendship/emblem.png",14,10,42);
        _title=LabelAt("Title",66,13,495,28,19);
        HubSkin.Plate(_panel,"ElaraCard",new Vector2(8,48),new Vector2(280,54),"wood");
        HubSkin.Plate(_panel,"GarrickCard",new Vector2(294,48),new Vector2(280,54),"wood");
        HubSkin.Plate(_panel,"DialogueCard",new Vector2(8,103),new Vector2(568,69),"moss");
        _leftPortrait=Icon("ElaraPortrait",NpcDialoguePortrait.Load(FriendNpc.Elara,DialogueExpression.Neutral),14,54,44);
        _rightPortrait=Icon("GarrickPortrait",NpcDialoguePortrait.Load(FriendNpc.Garrick,DialogueExpression.Neutral),300,54,44);
        _elara=LabelAt("Elara",66,54,222,44,13);_garrick=LabelAt("Garrick",352,54,218,44,13);
        _dialogue=LabelAt("Dialogue",14,109,556,60,14);_dialogue.AutowrapMode=TextServer.AutowrapMode.WordSmart;
        _giftArt=Icon("Gift","res://assets/sprites/ui/friendship/gift.png",14,215,34);
        _chat=ButtonAt("Chat",14,174,180,()=>TryTalk());
        _gifts=new Button[3];
        for(int i=0;i<3;i++){int index=i;_gifts[i]=ButtonAt("Gift"+i,56+i*172,215,166,()=>TryGift(index));}
        _personal=ButtonAt("PersonalQuest",200,174,360,()=>{if(IsOpen&&!GetTree().Paused&&Target is FriendNpc npc){var session=GetNode<NpcSession>("/root/NpcSession");if(session.PersonalQuests.Deliver(npc,session,_bag))_feedback.Text=L.T("Personal task completed! +10 coins");Refresh();}});
        _feedback=LabelAt("Feedback",14,268,440,30,12);_feedback.AddThemeColorOverride("font_color",new Color("f7dc93"));
        _close=ButtonAt("Close",465,269,104,Close);
        _model.Changed+=Refresh;_bag.Changed+=Refresh;_farm.Changed+=Refresh;_prefs.Changed+=Refresh;_root.Hide();Refresh();
        LegacyMenuFlow.Attach(_panel);
    }

    private TextureRect Icon(string name,string path,int x,int y,int size) =>
        Icon(name,PixelFantasy.World.RuntimeTextureCache.Load(path),x,y,size);

    private TextureRect Icon(string name,Texture2D texture,int x,int y,int size)
    {
        var t=new TextureRect{Name=name,Position=new Vector2(x,y),Size=new Vector2(size,size),Texture=texture,ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,StretchMode=TextureRect.StretchModeEnum.KeepAspectCentered,TextureFilter=CanvasItem.TextureFilterEnum.Nearest,MouseFilter=Control.MouseFilterEnum.Ignore};
        _panel.AddChild(t);return t;
    }
    private Label LabelAt(string name,int x,int y,int w,int h,int size)
    {
        var l=new Label{Name=name,Position=new Vector2(x,y),Size=new Vector2(w,h),MouseFilter=Control.MouseFilterEnum.Ignore};l.AddThemeFontSizeOverride("font_size",size);_panel.AddChild(l);return l;
    }
    private Button ButtonAt(string name,int x,int y,int width,Action action)
    {
        var b=new Button{Name=name,Position=new Vector2(x,y),Size=new Vector2(width,32),FocusMode=Control.FocusModeEnum.All};b.AddThemeFontSizeOverride("font_size",12);b.Pressed+=action;_panel.AddChild(b);return b;
    }
    public void Open(FriendNpc? target){Target=target;_feedback.Text="";_root.Show();Refresh();MenuAccess.FocusFirst(_root);}
    public void Close(){if(!IsOpen)return;_root.Hide();Target=null;Closed?.Invoke();}
    public FriendshipResult TryTalk()
    {
        if(!IsOpen||GetTree().Paused||Target is not FriendNpc npc)return FriendshipResult.Unavailable;
        var result=_model.Talk(npc,_farm.Day,out int gained);Feedback(result,gained);return result;
    }
    public FriendshipResult TryGift(int index)
    {
        if(!IsOpen||GetTree().Paused||Target is not FriendNpc npc||index<0||index>=3)return FriendshipResult.Unavailable;
        var result=_model.Give(npc,_farm.Day,_bag,FriendshipModel.Gifts(npc)[index].Id,out int gained);Feedback(result,gained);return result;
    }
    private void Feedback(FriendshipResult result,int gained)
    {
        _feedback.Text=result==FriendshipResult.Success?L.F("Friendship +{0}",gained):L.T(Status(result));Refresh();
    }
    private static string Status(FriendshipResult result)=>result switch
    {
        FriendshipResult.AlreadyToday=>"Done today",
        FriendshipResult.MissingGift=>"No gift in bag",
        FriendshipResult.MaxFriendship=>"Friendship full",
        _=>"Unavailable"
    };
    private string Summary(FriendNpc npc)
    {
        var s=_model.Get(npc);
        return $"{npc}: {s.Points}/100\n"+L.T(FriendshipModel.Rank(s.Points));
    }
    private void Refresh()
    {
        _elara.Text=Summary(FriendNpc.Elara);_garrick.Text=Summary(FriendNpc.Garrick);
        _title.Text=L.T("GREENHAVEN  /  Friendship");
        _dialogue.AddThemeFontSizeOverride("font_size",_prefs.Current.LargeDialogue?16:14);
        bool active=Target is FriendNpc;
        _personal.Visible=active;_chat.Visible=active;_giftArt.Visible=active;
        foreach(var b in _gifts)b.Visible=active;
        _close.Text=L.T("Close (Esc)");
        _rightPortrait.Visible=!active;
        _leftPortrait.Texture=NpcDialoguePortrait.Load(FriendNpc.Elara,DialogueExpression.Neutral);
        _rightPortrait.Texture=NpcDialoguePortrait.Load(FriendNpc.Garrick,DialogueExpression.Neutral);
        if(Target is not FriendNpc npc){_dialogue.Text=L.T("Visit a villager and press G to chat or give a daily gift.");return;}
        var session=GetNode<NpcSession>("/root/NpcSession");
        _elara.Text=Summary(npc);_garrick.Text=L.T("Birthday (provisional)")+" : "+(FriendshipModel.Birthday(npc).Season+1)+"/"+FriendshipModel.Birthday(npc).Day;
        _leftPortrait.Texture=NpcDialoguePortrait.Load(npc,NpcDialoguePortrait.FriendshipExpression(
            npc,_farm.Day,_model.Get(npc),session.State.Quest,session.Mistwood.Delivered,session.PersonalQuests.Complete(npc)));
        var task=PersonalQuests.Spec(npc);_personal.Text=session.PersonalQuests.Complete(npc)?L.T("Personal task completed"):L.T(task.Title)+" · "+_bag.Count(task.Item)+"/"+task.Quantity+" "+L.T(task.Item);_personal.Disabled=!session.PersonalQuests.CanDeliver(npc,session,_bag);_personal.TooltipText=L.T(PersonalQuests.Motivation(npc,session.PersonalQuests.Complete(npc)))+"\n"+L.T("Restore water and reach 10 friendship; Lyra also needs the restored grove.");
        _dialogue.Text=npc+": "+L.T(_model.ContextDialogue(npc,_farm,session.State,session.Requests));
        var talk=_model.PreviewTalk(npc,_farm.Day);_chat.Disabled=talk!=FriendshipResult.Success;
        _chat.Text=L.T(talk==FriendshipResult.Success?"Chat (+2)":Status(talk));
        var gifts=FriendshipModel.Gifts(npc);
        for(int i=0;i<gifts.Length;i++)
        {
            var g=gifts[i];var item=GD.Load<ItemDefinition>($"res://resources/items/{g.Id}.tres");
            var result=_model.PreviewGift(npc,_farm.Day,_bag,g.Id);
            _gifts[i].Disabled=result!=FriendshipResult.Success;
            _gifts[i].Text=L.F("{0} x{1} (+{2})",L.T(item.DisplayName),_bag.Count(g.Id),g.Points);
            _gifts[i].TooltipText=L.T(result==FriendshipResult.Success?"Give one gift":Status(result));
        }
    }
    public override void _ExitTree()
    {
        if(_model!=null)_model.Changed-=Refresh;if(_bag!=null)_bag.Changed-=Refresh;
        if(_farm!=null)_farm.Changed-=Refresh;if(_prefs!=null)_prefs.Changed-=Refresh;
    }
}
