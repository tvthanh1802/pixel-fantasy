using Godot;
using PixelFantasy.Systems;

namespace PixelFantasy.World;

// Read-only enemy HP and actual sentinel pulse timing; no damage logic.
public partial class EncounterIndicator : Node2D
{
    private int _health,_max=1;
    private float _charge,_radius;
    private bool _alert;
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
            DrawArc(Vector2.Zero,_radius,0,Mathf.Tau,32,new Color(1,.72f,.36f,.65f),1,false);
            DrawArc(Vector2.Zero,_radius-2,-Mathf.Pi/2,-Mathf.Pi/2+Mathf.Tau*_charge,32,new Color("f6d890"),2,false);
        }
    }
}
