using Godot;
using PixelFantasy.Systems;

namespace PixelFantasy.World;

// Three pixel strokes follow the committed swing; no hit detection or physics here.
public partial class SwingArc : Node2D
{
    public Vector2 Facing { get; set; }=Vector2.Down;
    public int ComboStep {get;set;}=1;
    public bool Charged {get;set;}
    private float _age;
    private Texture2D _arc;
    private PreferenceSession _prefs;
    public const float Lifetime=.16f;
    public override void _EnterTree()
    {
        GetParent()?.GetNodeOrNull<WorldAudio>("WorldAudio")?.EmitWeaponRelease(AetherStyle.Blade);
    }
    public override void _Ready(){ZIndex=4;TextureFilter=TextureFilterEnum.Nearest;_arc=GD.Load<Texture2D>(Charged?"res://assets/sprites/combat/charged_slash.svg":$"res://assets/sprites/combat/slash_{Mathf.Clamp(ComboStep,1,3)}.svg");_prefs=GetNode<PreferenceSession>("/root/PreferenceSession");}
    public override void _Process(double delta){_age+=(float)delta;if(_age>=Lifetime)QueueFree();else QueueRedraw();}
    public override void _Draw()
    {
        float t=_age/Lifetime;
        float sign=ComboStep==2?-1:1;
        float angle=Facing.Angle()+(_prefs.Current.ReducedMotion?0:sign*(t-.5f)*.45f);
        DrawSetTransform(Vector2.Zero,angle,Vector2.One);
        float size=Charged?60:ComboStep==3?48:40;
        if(_arc!=null&&!_prefs.Current.ReducedMotion)DrawTextureRect(_arc,new Rect2(-size/2-2,-size/2-2,size+4,size+4),false,new Color(1,.74f,.35f,(1-t)*.28f));
        if(_arc!=null)DrawTextureRect(_arc,new Rect2(-size/2,-size/2,size,size),false,new Color(1,1,1,1-t));
        DrawSetTransform(Vector2.Zero,0,Vector2.One);
    }
}
