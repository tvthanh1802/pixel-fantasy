using Godot;
using PixelFantasy.Systems;

namespace PixelFantasy.World;

// Read-only ward indicator, attached to player. It never grants invulnerability.
public partial class DefenseAura : Node2D
{
    private CombatModel _combat;
    private int _state;
    private int _chargeFrame=-1; private AetherStyle _lastStyle;
    private CombatSpriteSheet _cues;
    public override void _Ready(){_combat=GetNode<CombatSession>("/root/CombatSession").State;ZIndex=3;TextureFilter=TextureFilterEnum.Nearest;_cues=CombatSpriteSheet.Load("res://assets/sprites/combat/combat_cue_frames.png",32,4);}
    public override void _Process(double delta)
    {
        int state=_combat.DodgeRemaining>0?2:_combat.WardRemaining>0?1:0;
        int chargeFrame=_combat.Charging?ChargeFrame(_combat.ChargeTime,_combat.RequiredCharge):-1;
        if(state==_state&&chargeFrame==_chargeFrame&&_lastStyle==_combat.ChargeStyle)return;
        _state=state;_chargeFrame=chargeFrame;_lastStyle=_combat.ChargeStyle;QueueRedraw();
    }
    // Stepped meter, including reduced motion: no autonomous looping, always shows readiness.
    public static int ChargeFrame(double elapsed,double required)=>required<=0?0:elapsed>=required?3:Mathf.Clamp((int)(elapsed/required*3),0,2);
    public override void _Draw()
    {
        if(_chargeFrame>=0&&_cues!=null)DrawTexture(_cues.GetFrame((int)_lastStyle,_chargeFrame),new Vector2(-16,-25));
        if(_state==0)return;
        var color=_state==1?new Color(.39f,.86f,.94f,.8f):new Color(.85f,.93f,.74f,.6f);
        DrawArc(new Vector2(0,-9),18,0,Mathf.Tau,24,color,1,false);
        for(int i=0;i<4;i++){float a=i*Mathf.Pi/2;Vector2 p=(new Vector2(0,-9)+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*18).Round();DrawRect(new Rect2(p-Vector2.One,new Vector2(3,3)),color);}
    }
}

