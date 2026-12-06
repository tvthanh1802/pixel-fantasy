using System;
using Godot;
using PixelFantasy.Systems;
using L=PixelFantasy.Systems.LocaleText;

namespace PixelFantasy.UI;

public partial class MasteryPanel : Control
{
    private MasteryModel _model;
    private NpcModel _quest;
    private readonly Label[] _levels=new Label[3],_perks=new Label[3];
    private readonly Button[] _upgrade=new Button[3];
    private readonly PixelMeter[] _meters=new PixelMeter[3];
    private Label _title,_spell,_note;
    private readonly TextureRect[,] _rankNodes = new TextureRect[3,2];
    private Button _close;
    public event Action Closed;
    public void Configure(MasteryModel model,NpcModel quest)
    {
        _model=model;_quest=quest;MouseFilter=MouseFilterEnum.Stop;
        AddChild(new ColorRect{Size=new Vector2(640,360),Color=new Color(0,0,0,.55f),MouseFilter=MouseFilterEnum.Stop});
        var panel=new Panel{Name="Panel",Position=new Vector2(60,35),Size=new Vector2(520,290)};AddChild(panel);
        panel.AddThemeStyleboxOverride("panel", HubSkin.Frame());
        _title=Make(panel,"Title",18,12,484,25,20);
        _note=Make(panel,"Note",18,40,484,22,11);
        for(int i=0;i<3;i++)
        {
            int index=i,y=67+i*47;
            HubSkin.Plate(panel,"SkillFrame"+i,new Vector2(14,y),new Vector2(492,43),"moss");
            _levels[i]=Make(panel,"Skill"+i,24,y+1,355,18,12);
            _meters[i]=new PixelMeter{Name="Xp"+i,Position=new Vector2(24,y+33),Size=new Vector2(345,6),Segments=10,Fill=i==0?new Color("97cb76"):i==1?new Color("d9b675"):new Color("7fded8")};panel.AddChild(_meters[i]);
            _perks[i]=Make(panel,"Perk"+i,24,y+17,345,16,10);
            for(int rank=0;rank<2;rank++)
            {
                var node = new TextureRect { Name=$"Rank{i}_{rank}", Position=new Vector2(344+rank*16,y+2), Size=new Vector2(12,12), ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize, MouseFilter=MouseFilterEnum.Ignore, TextureFilter=CanvasItem.TextureFilterEnum.Nearest };
                panel.AddChild(node); _rankNodes[i,rank]=node;
            }
            _upgrade[i]=new Button{Name="Upgrade"+i,Position=new Vector2(383,y+7),Size=new Vector2(115,29)};_upgrade[i].AddThemeFontSizeOverride("font_size",10);panel.AddChild(_upgrade[i]);_upgrade[i].Pressed+=()=>TryUpgrade((MasteryKind)index);
        }
        _spell=Make(panel,"Spell",18,209,484,42,12);_spell.AutowrapMode=TextServer.AutowrapMode.WordSmart;
        _close=new Button{Name="Close",Position=new Vector2(374,250),Size=new Vector2(132,28)};panel.AddChild(_close);_close.Pressed+=()=>Closed?.Invoke();Hide();
    }
    private static Label Make(Control parent,string name,int x,int y,int w,int h,int font)
    {
        var label=new Label{Name=name,Position=new Vector2(x,y),Size=new Vector2(w,h),MouseFilter=MouseFilterEnum.Ignore,TextOverrunBehavior=TextServer.OverrunBehavior.TrimEllipsis};label.AddThemeFontSizeOverride("font_size",font);parent.AddChild(label);return label;
    }
    public void Open(){Refresh();PFMotion.Reveal(this);MenuAccess.FocusFirst(this);_close.GrabFocus();}
    public bool TryUpgrade(MasteryKind kind){if(!Visible||!_model.TryUpgrade(kind))return false;Refresh();return true;}
    private void Refresh()
    {
        _title.Text=L.T("Mastery / Skills");_note.Text=L.T("Earn XP from harvests, gathering, discovery and hits.");
        for(int i=0;i<3;i++)
        {
            var k=(MasteryKind)i;_levels[i].Text=L.F("{0}  |  Lv {1}  |  {2} XP",L.T(k.ToString()),_model.Level(k),_model.Xp(k));_meters[i].SetFraction(_model.Fraction(k),true);
            int rank=_model.Rank(k);
            for(int node=0;node<2;node++)
                _rankNodes[i,node].Texture = PFTheme.Icon(rank>node ? PFIcon.Star : PFIcon.Lock, rank>node ? PFIconState.Selected : PFIconState.Disabled);
            _perks[i].Text=L.F(i==0?"Seedkeeper: +{0} seeds":i==1?"Prospector: +{0} resources":"Guardian: +{0}s ward",i==2?rank*.5:rank);
            _upgrade[i].Text=rank==2?L.T("Max rank"):L.F("Rank {0}/2 · + ({1})",rank,_model.Points(k));_upgrade[i].Disabled=!_model.CanUpgrade(k);
            _upgrade[i].TooltipText=_perks[i].Text;
        }
        _spell.Text=L.T(_quest.IsFlowRestored?"Aether Pulse (Q): ranged strike, 3s recovery.":"Aether Pulse: restore the ancient channel to unlock.");
        _close.Text=L.T("Close (Esc)");
    }
}
