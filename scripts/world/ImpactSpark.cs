using Godot;
using PixelFantasy.Systems;
namespace PixelFantasy.World;
// Scene-local, bounded, non-interactive contact effect.
public partial class ImpactSpark : Node2D
{
    private Texture2D _spark;
    private CombatSpriteSheet _impactFrames,_cues;
    public bool Counter {get;set;}
    private float _age; private PreferenceSession _prefs;
    public AetherStyle Style {get;set;}=AetherStyle.Blade;
    public int Damage {get;set;}
    public Vector2 Direction {get;set;}=Vector2.Zero;
    public override void _EnterTree()
    {
        if(Damage>0)GetParent()?.GetNodeOrNull<WorldAudio>("WorldAudio")?.EmitWeaponImpact(Style);
    }
    public override void _Ready(){ZIndex=5;TextureFilter=TextureFilterEnum.Nearest;_spark=RuntimeTextureCache.Load(Style switch{AetherStyle.Bow=>"res://assets/sprites/combat/bow_impact.svg",AetherStyle.Staff=>"res://assets/sprites/combat/aether_impact.svg",_=>"res://assets/sprites/combat/impact.svg"});_prefs=GetNode<PreferenceSession>("/root/PreferenceSession");_impactFrames=CombatSpriteSheet.Load("res://assets/sprites/combat/combat_impact_frames.png",16,3);_cues=CombatSpriteSheet.Load("res://assets/sprites/combat/combat_cue_frames.png",32,4);}
    public override void _Process(double delta){_age+=(float)delta;if(_age>=(Damage>0?.65f:.22f))QueueFree();else QueueRedraw();}
    public override void _Draw()
    {
        float t=Mathf.Clamp(_age/.22f,0,1);
        bool _reduced=_prefs.Current.ReducedMotion;
        if(Damage>0)
        {
            var font=ThemeDB.FallbackFont;
            var pos=new Vector2(-5,-18-(_reduced?0:Mathf.Round(_age*12)));
            DrawString(font,pos+Vector2.One,Damage.ToString(),HorizontalAlignment.Left,-1,12,new Color("262824"));
            DrawString(font,pos,Damage.ToString(),HorizontalAlignment.Left,-1,12,new Color("fff2c5"));
        }
        float opacity=1-t;
        if(Counter&&_cues!=null&&t<1)DrawTexture(_cues.GetFrame(3,CombatSpriteSheet.ProgressFrame(t,_reduced,1)),new Vector2(-16,-16));
        if(_impactFrames!=null&&t<1)
        {
            int row=Style==AetherStyle.Bow?1:Style==AetherStyle.Staff?2:0;
            DrawTexture(_impactFrames.GetFrame(row,CombatSpriteSheet.ProgressFrame(t,_reduced,1)),new Vector2(-8,-8));
        }
        else if(_impactFrames==null&&_spark!=null)DrawTextureRect(_spark,new Rect2(-12,-12,24,24),false,new Color(1,1,1,opacity));
        DrawRect(new Rect2(-4,-1,9,3),new Color(.22f,.20f,.15f,opacity));
        DrawRect(new Rect2(-1,-4,3,9),new Color(.22f,.20f,.15f,opacity));
        DrawRect(new Rect2(-3,0,7,1),new Color(1,.94f,.70f,opacity));
        DrawRect(new Rect2(0,-3,1,7),new Color(1,.94f,.70f,opacity));
        for(int i=0;i<(_reduced?3:5);i++){float a=i*Mathf.Tau/5;Vector2 v=new(Mathf.Cos(a),Mathf.Sin(a));float d=_reduced?6:4+12*t;DrawRect(new Rect2((v*d+(_reduced?Vector2.Zero:Direction*7*t)).Round(),new Vector2(2,2)),new Color(1,.83f,.35f,1-t));}
    }
}
