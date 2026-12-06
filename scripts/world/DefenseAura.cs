using Godot;
using PixelFantasy.Systems;

namespace PixelFantasy.World;

// Read-only ward indicator, attached to player. It never grants invulnerability.
public partial class DefenseAura : Node2D
{
    private CombatModel _combat;
    private int _state;
    public override void _Ready(){_combat=GetNode<CombatSession>("/root/CombatSession").State;ZIndex=3;}
    public override void _Process(double delta)
    {
        int state=_combat.DodgeRemaining>0?2:_combat.WardRemaining>0?1:0;
        if(state==_state)return;_state=state;QueueRedraw();
    }
    public override void _Draw()
    {
        if(_state==0)return;
        var color=_state==1?new Color(.39f,.86f,.94f,.8f):new Color(.85f,.93f,.74f,.6f);
        DrawArc(new Vector2(0,-9),18,0,Mathf.Tau,24,color,1,false);
        for(int i=0;i<4;i++){float a=i*Mathf.Pi/2;Vector2 p=(new Vector2(0,-9)+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*18).Round();DrawRect(new Rect2(p-Vector2.One,new Vector2(3,3)),color);}
    }
}
