using Godot;
using PixelFantasy.Systems;
namespace PixelFantasy.UI;
// One registration per button; purely visual, no input or gameplay changes.
public partial class ButtonFeedback : Node
{
    private PreferenceSession _prefs;
    public override void _Ready()
    {
        _prefs=GetNodeOrNull<PreferenceSession>("/root/PreferenceSession");
        GetTree().NodeAdded+=OnNode;
    }
    public override void _ExitTree()=>GetTree().NodeAdded-=OnNode;
    private void OnNode(Node node)
    {
        if(node is not BaseButton b)return;
        Tween tween=null;
        void Shade(Color color)
        {
            if(!GodotObject.IsInstanceValid(b)||!b.IsInsideTree())return;
            if(tween!=null&&tween.IsValid())tween.Kill();
            if((_prefs??=GetNodeOrNull<PreferenceSession>("/root/PreferenceSession"))?.Current.ReducedMotion==true){b.SelfModulate=color;return;}
            tween=b.CreateTween();tween.SetPauseMode(Tween.TweenPauseMode.Process);
            tween.TweenProperty(b,"self_modulate",color,.09);
        }
        b.MouseEntered+=()=>{if(!b.Disabled)Shade(new Color(1.08f,1.08f,1.08f));};
        b.MouseExited+=()=>Shade(Colors.White);
        b.ButtonDown+=()=>Shade(new Color(.78f,.86f,.79f));
        b.ButtonUp+=()=>Shade(Colors.White);
    }
}
