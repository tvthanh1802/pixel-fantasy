using Godot;
using PixelFantasy.Systems;
using PixelFantasy.UI;

namespace PixelFantasy.World;

// The pickup is already committed when this brief, non-interactive badge exists.
public partial class PickupBadge : Node2D
{
    public ItemDefinition Item { get; set; }
    public int Quantity { get; set; }
    private PreferenceSession _prefs;
    private float _age;
    public const float Lifetime = .9f;
    public override void _Ready(){ZIndex=6;_prefs=GetNode<PreferenceSession>("/root/PreferenceSession");}
    public override void _Process(double delta)
    {
        _age+=(float)delta;
        if(_age>=Lifetime){QueueFree();return;}
        QueueRedraw();
    }
    public override void _Draw()
    {
        if(Item==null||Quantity<=0)return;
        float t=_age/Lifetime;
        float rise=_prefs?.Current.ReducedMotion==true?0:Mathf.Round(t*12);
        Color tint=ItemPresentation.ColorFor(ItemPresentation.Rarity(Item.Id));
        tint.A=1-Mathf.Clamp((t-.65f)/.35f,0,1);
        var origin=new Vector2(-15,-12-rise);
        DrawRect(new Rect2(origin,new Vector2(34,16)),new Color(.08f,.15f,.11f,tint.A*.92f));
        DrawRect(new Rect2(origin,new Vector2(34,16)),tint,false,1);
        if(Item.Icon!=null)DrawTextureRect(Item.Icon,new Rect2(origin+new Vector2(2,2),new Vector2(12,12)),false,new Color(1,1,1,tint.A));
        DrawString(ThemeDB.FallbackFont,origin+new Vector2(16,12),$"+{Quantity}",HorizontalAlignment.Left,-1,9,tint);
    }
}
