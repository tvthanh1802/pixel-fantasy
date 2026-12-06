using System;
using Godot;
using PixelFantasy.Systems;
using L=PixelFantasy.Systems.LocaleText;

namespace PixelFantasy.UI;

public partial class RequestHud : CanvasLayer
{
    private Control _root;
    private Panel _panel;
    private CommunityRequests _model;
    private NpcSession _npc;
    private InventoryModel _bag;
    private FarmingModel _farm;
    private PreferenceSession _prefs;
    private Label _title,_hint,_feedback;
    private Button _close;
    private TextureRect _portrait;
    private readonly Label[] _details=new Label[CommunityRequests.Count];
    private readonly Button[] _actions=new Button[CommunityRequests.Count];
    public bool IsOpen=>_root is not null&&_root.Visible;
    public event Action Closed;
    public event Action Delivered;

    public void Configure(NpcSession npc,InventoryModel bag,FarmingModel farm)
    {
        _npc=npc;_model=npc.Requests;_bag=bag;_farm=farm;_prefs=GetNode<PreferenceSession>("/root/PreferenceSession");Layer=9;
        _root=new Control{Name="Root",MouseFilter=Control.MouseFilterEnum.Stop};AddChild(_root);_root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        _root.AddChild(new ColorRect{Size=new Vector2(640,360),Color=new Color(0,0,0,.45f),MouseFilter=Control.MouseFilterEnum.Stop});
        _panel=new Panel{Name="Panel",Position=new Vector2(28,22),Size=new Vector2(584,316)};
        _panel.AddThemeStyleboxOverride("panel",HubSkin.Frame("moss"));_root.AddChild(_panel);
        _portrait=new TextureRect{Name="Portrait",Position=new Vector2(14,10),Size=new Vector2(40,40),Texture=NpcDialoguePortrait.Load(FriendNpc.Alden,DialogueExpression.Neutral),ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,StretchMode=TextureRect.StretchModeEnum.KeepAspectCentered,TextureFilter=CanvasItem.TextureFilterEnum.Nearest,MouseFilter=Control.MouseFilterEnum.Ignore};
        _panel.AddChild(_portrait);
        _title=LabelAt("Title",62,8,500,30,19);_hint=LabelAt("Hint",62,36,508,22,12);
        for(int i=0;i<CommunityRequests.Count;i++)
        {
            int index=i,y=65+i*67;
            HubSkin.Plate(_panel,"RequestRow"+i,new Vector2(12,y),new Vector2(560,61),"sky");
            _details[i]=LabelAt("Request"+i,22,y+5,402,51,13);
            _actions[i]=ButtonAt("Action"+i,428,y+14,134,()=>Act(index));
        }
        _feedback=LabelAt("Feedback",14,273,440,32,12);_feedback.AutowrapMode=TextServer.AutowrapMode.WordSmart;_feedback.AddThemeColorOverride("font_color",new Color("f7dc93"));
        _close=ButtonAt("Close",465,273,104,Close);
        _model.Changed+=Refresh;_bag.Changed+=Refresh;_npc.State.Changed+=Refresh;_prefs.Changed+=Refresh;_root.Hide();Refresh();
        LegacyMenuFlow.Attach(_panel);
    }
    private Label LabelAt(string name,int x,int y,int w,int h,int size)
    {
        var l=new Label{Name=name,Position=new Vector2(x,y),Size=new Vector2(w,h),MouseFilter=Control.MouseFilterEnum.Ignore};l.AddThemeFontSizeOverride("font_size",size);_panel.AddChild(l);return l;
    }
    private Button ButtonAt(string name,int x,int y,int width,Action action)
    {
        var b=new Button{Name=name,Position=new Vector2(x,y),Size=new Vector2(width,32),FocusMode=Control.FocusModeEnum.All};b.AddThemeFontSizeOverride("font_size",12);b.Pressed+=action;_panel.AddChild(b);return b;
    }
    public void Open(){_portrait.Texture=NpcDialoguePortrait.Load(FriendNpc.Alden,DialogueExpression.Neutral);_feedback.Text=L.T(LeylineProgress.AldenMessage(_npc,_farm));_root.Show();PFMotion.Reveal(_panel);Refresh();MenuAccess.FocusFirst(_root);}
    public void Close(){if(!IsOpen)return;_root.Hide();Closed?.Invoke();}
    public bool Act(int index)
    {
        if(!IsOpen||GetTree().Paused||index<0||index>=CommunityRequests.Count)return false;
        if(_model.Status(index)==RequestStatus.Available)
        {
            if(!_model.Accept(index))return false;
            _feedback.Text=L.T("Request accepted. Take your time.");return true;
        }
        var result=_model.Complete(index,_farm.Day,_bag,_npc.State,_npc.Friendship,out int gained);
        _feedback.Text=result switch
        {
            RequestResult.Success=>L.F("Delivered! +{0} coins · +{1} friendship",CommunityRequests.Spec(index).Coins,gained),
            RequestResult.MissingItems=>L.T("Bring the requested items in your bag."),
            _=>L.T("Unavailable")
        };
        if(result!=RequestResult.Success)return false;
        _portrait.Texture=NpcDialoguePortrait.Load(FriendNpc.Alden,DialogueExpression.Happy);Delivered?.Invoke();return true;
    }
    private void Refresh()
    {
        _title.Text=L.T("GREENHAVEN  /  Community requests");_hint.Text=L.T("Optional requests · no deadline · deliver here");
        _close.Text=L.T("Close (Esc)");
        for(int i=0;i<CommunityRequests.Count;i++)
        {
            var spec=CommunityRequests.Spec(i);var state=_model.Status(i);
            var item=GD.Load<ItemDefinition>($"res://resources/items/{spec.Item}.tres");
            int progress=state==RequestStatus.Completed?spec.Quantity:Math.Min(_bag.Count(spec.Item),spec.Quantity);
            _details[i].AddThemeFontSizeOverride("font_size",_prefs.Current.LargeDialogue?15:13);
            _details[i].Text=spec.Npc+": "+L.T(spec.Title)+"\n"+L.F("{0} {1}/{2} · {3} coins · +{4} friendship",L.T(item.DisplayName),progress,spec.Quantity,spec.Coins,spec.Friendship);
            _actions[i].Text=L.T(state switch{RequestStatus.Available=>"Accept request",RequestStatus.Completed=>"Delivered",_=>_model.Preview(i,_farm.Day,_bag,_npc.State,_npc.Friendship)==RequestResult.Success?"Deliver":"Gather items"});
            if(i==0)_actions[i].TooltipText=L.T("After restoring the channel, garden supplies let it water two dry plots each morning.");
            _actions[i].Disabled=state==RequestStatus.Completed||state==RequestStatus.Accepted&&_model.Preview(i,_farm.Day,_bag,_npc.State,_npc.Friendship)!=RequestResult.Success;
        }
    }
    public override void _ExitTree()
    {
        if(_model!=null)_model.Changed-=Refresh;if(_bag!=null)_bag.Changed-=Refresh;if(_npc!=null)_npc.State.Changed-=Refresh;if(_prefs!=null)_prefs.Changed-=Refresh;
    }
}
