using System;
using Godot;
using PixelFantasy.Systems;
using L=PixelFantasy.Systems.LocaleText;

namespace PixelFantasy.UI;

public partial class MasteryPanel : Control
{
    private MasteryModel _model;
    private NpcModel _quest;
    private readonly Label[] _levels=new Label[3];
    private readonly PixelMeter[] _meters=new PixelMeter[3];
    private Label _title,_spell,_note;
    private Button _close;
    public event Action Closed;
    public void Configure(MasteryModel model,NpcModel quest)
    {
        _model=model;_quest=quest;MouseFilter=MouseFilterEnum.Stop;
        AddChild(new ColorRect{Size=new Vector2(640,360),Color=new Color(0,0,0,.55f),MouseFilter=MouseFilterEnum.Stop});
        var panel=new Panel{Name="Panel",Position=new Vector2(60,35),Size=new Vector2(520,290)};AddChild(panel);
        _title=Make(panel,"Title",18,12,484,25,20);
        _note=Make(panel,"Note",18,40,484,22,11);
        for(int i=0;i<3;i++)
        {
            int y=67+i*47;
            panel.AddChild(new Panel{Name="SkillFrame"+i,Position=new Vector2(14,y),Size=new Vector2(492,43),MouseFilter=MouseFilterEnum.Ignore});
            _levels[i]=Make(panel,"Skill"+i,24,y+2,470,21,13);
            _meters[i]=new PixelMeter{Name="Xp"+i,Position=new Vector2(24,y+26),Size=new Vector2(472,8),Segments=10,Fill=i==0?new Color("97cb76"):i==1?new Color("d9b675"):new Color("7fded8")};panel.AddChild(_meters[i]);
        }
        _spell=Make(panel,"Spell",18,209,484,42,12);_spell.AutowrapMode=TextServer.AutowrapMode.WordSmart;
        _close=new Button{Name="Close",Position=new Vector2(374,250),Size=new Vector2(132,28)};panel.AddChild(_close);_close.Pressed+=()=>Closed?.Invoke();Hide();
    }
    private static Label Make(Control parent,string name,int x,int y,int w,int h,int font)
    {
        var label=new Label{Name=name,Position=new Vector2(x,y),Size=new Vector2(w,h),MouseFilter=MouseFilterEnum.Ignore,TextOverrunBehavior=TextServer.OverrunBehavior.TrimEllipsis};label.AddThemeFontSizeOverride("font_size",font);parent.AddChild(label);return label;
    }
    public void Open()
    {
        _title.Text=L.T("Mastery / Skills");_note.Text=L.T("Earn XP from harvests, gathering, discovery and hits.");
        for(int i=0;i<3;i++)
        {
            var k=(MasteryKind)i;_levels[i].Text=L.F("{0}  |  Lv {1}  |  {2} XP",L.T(k.ToString()),_model.Level(k),_model.Xp(k));_meters[i].SetFraction(_model.Fraction(k),true);
        }
        _spell.Text=L.T(_quest.IsFlowRestored?"Aether Pulse (Q): ranged strike, 3s recovery.":"Aether Pulse: restore the ancient channel to unlock.");
        _close.Text=L.T("Close (Esc)");Show();
    }
}
