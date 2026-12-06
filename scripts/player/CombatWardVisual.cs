using Godot;
using PixelFantasy.Systems;
namespace PixelFantasy.Player;

// Presentation only: shield exactly follows the authoritative ward timer.
public partial class CombatWardVisual : Node2D
{
    private CombatModel _combat;
    private PreferenceSession _prefs;
    private Texture2D _texture;
    private bool _wasActive;
    private float _phase;
    public override void _Ready()
    {
        _combat=GetNode<CombatSession>("/root/CombatSession").State;
        _prefs=GetNode<PreferenceSession>("/root/PreferenceSession");
        _texture=GD.Load<Texture2D>("res://assets/sprites/combat/ward.svg");
        TextureFilter=TextureFilterEnum.Nearest;
        ZIndex=2;
    }
    public override void _Process(double delta)
    {
        bool active=_combat.WardRemaining>0;
        if(active)_phase=_prefs.Current.ReducedMotion?0:(_phase+(float)delta)%2;
        if(active||_wasActive)QueueRedraw();
        _wasActive=active;
    }
    public override void _Draw()
    {
        if(_combat.WardRemaining<=0||_texture==null)return;
        float alpha=_prefs.Current.ReducedMotion?.85f:.82f+.12f*Mathf.Sin(_phase*Mathf.Pi);
        DrawTextureRect(_texture,new Rect2(-23,-34,46,46),false,new Color(1,1,1,alpha));
    }
}
