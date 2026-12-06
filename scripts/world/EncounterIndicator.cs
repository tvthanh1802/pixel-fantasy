using Godot;
using PixelFantasy.Systems;

namespace PixelFantasy.World;

// Read-only enemy HP and actual sentinel pulse timing; no damage logic.
public partial class EncounterIndicator : Node2D
{
    private int _health,_max=1;
    private float _charge,_radius;
    private bool _alert;
    private Texture2D _warning;
    private Texture2D[] _states;
    private int _state=-1;
    public void SetIntent(int state){if(_state==state)return;_state=state;QueueRedraw();}
    public override void _Ready(){TextureFilter=TextureFilterEnum.Nearest;_warning=GD.Load<Texture2D>("res://assets/sprites/combat/warning_rune.svg");_states=new[]{GD.Load<Texture2D>("res://assets/sprites/combat/state_patrol.svg"),GD.Load<Texture2D>("res://assets/sprites/combat/state_pursue.svg"),GD.Load<Texture2D>("res://assets/sprites/combat/state_return.svg"),GD.Load<Texture2D>("res://assets/sprites/combat/state_recover.svg")};}
    public int Health=>_health;
    public float Charge=>_charge;
    public void UpdateState(int health,int max,bool alert,float charge=0,float radius=0)
    {
        charge=Mathf.Clamp(charge,0,1);
        if(_health==health&&_max==max&&_alert==alert&&_charge==charge&&_radius==radius)return;
        _health=health;_max=Mathf.Max(1,max);_alert=alert;_charge=charge;_radius=radius;
        QueueRedraw();
    }
    public override void _Draw()
    {
        if(_health<=0)return;
        if(_charge<=0&&_state>=0&&_state<4&&_states!=null)DrawTextureRect(_states[_state],new Rect2(-8,-47,16,16),false);
        if(_alert)
        {
            DrawRect(new Rect2(-13,-29,26,5),new Color("262824"));
            for(int i=0;i<_max;i++)
            {
                int left=-12+i*24/_max;
                int width=24/_max-1;
                DrawRect(new Rect2(left,-28,width,3),i<_health?new Color("da9976"):new Color("4d4c44"));
            }
        }
        if(_charge>0&&_radius>0)
        {
            if(_warning!=null)DrawTextureRect(_warning,new Rect2(-8,-48,16,16),false);
            DrawCircle(Vector2.Zero,_radius,new Color(1,.72f,.36f,.08f));
            DrawArc(Vector2.Zero,_radius,0,Mathf.Tau,64,new Color("AE794C"),3,false);
            DrawArc(Vector2.Zero,_radius,0,Mathf.Tau,64,new Color("E8B85D"),1,false);
            for(int i=0;i<8;i++)
            {
                float angle=i*Mathf.Tau/8;
                Vector2 direction=new(Mathf.Cos(angle),Mathf.Sin(angle));
                DrawLine(direction*(_radius-4),direction*_radius,new Color("F6D889"),1);
            }
            DrawArc(Vector2.Zero,_radius-2,-Mathf.Pi/2,-Mathf.Pi/2+Mathf.Tau*_charge,32,new Color("f6d890"),2,false);
        }
    }
}
