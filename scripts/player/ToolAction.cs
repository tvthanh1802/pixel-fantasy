using Godot;
using PixelFantasy.Systems;
namespace PixelFantasy.Player;

public enum ToolPose { Plant, Harvest, Water, Chop, Mine }

// Short, scene-local presentation of successful transactions. No hit/collision logic.
public partial class ToolAction : Node2D
{
    public const double Duration=.30;
    private double _remaining;
    private Texture2D[] _icons;
    private Texture2D _copper,_wand;
    private InventoryModel _bag;
    private PlayerController _player;
    private PreferenceSession _prefs;
    private ToolPose _pose;
    private Vector2 _direction;
    private Texture2D _activeIcon;
    public bool Active=>_remaining>0;
    public ToolPose Pose=>_pose;
    public int PlayCount {get;private set;}
    public override void _Ready()
    {
        _player=GetParent<PlayerController>();_prefs=GetNode<PreferenceSession>("/root/PreferenceSession");
        _icons=new Texture2D[5];
        string[] names={"moonroot_seed","moonroot","watering_can","field_axe","field_pickaxe"};
        for(int i=0;i<names.Length;i++)_icons[i]=GD.Load<Texture2D>($"res://assets/sprites/ui/inventory/{names[i]}.png");
        _bag=GetNode<SessionInventory>("/root/SessionInventory").Bag;
        _copper=GD.Load<Texture2D>("res://assets/sprites/ui/inventory/copper_pickaxe.png");
        _wand=GD.Load<Texture2D>("res://assets/sprites/ui/inventory/watering_wand.png");
        ZIndex=3;SetProcess(false);
    }
    public void Play(ToolPose pose,Vector2 target)
    {
        _pose=pose;_activeIcon=pose==ToolPose.Water&&_bag.Count(CraftingModel.WandId)>0?_wand:pose==ToolPose.Mine&&_bag.Count(GatheringModel.CopperPickaxeId)>0?_copper:_icons[(int)pose];_direction=(target-_player.GlobalPosition).Normalized();
        if(_direction.IsZeroApprox())_direction=_player.FacingDirection;
        _remaining=Duration;PlayCount++;_player.GetNode<PlayerAnimation>("AnimatedSprite2D").PlayAction(_direction,pose switch {ToolPose.Plant=>CharacterAction.Plant,ToolPose.Harvest=>CharacterAction.Harvest,ToolPose.Water=>CharacterAction.Water,ToolPose.Chop=>CharacterAction.Chop,_=>CharacterAction.Mine},(float)Duration);
        SetProcess(true);QueueRedraw();
    }
    public override void _Process(double delta)
    {
        _remaining=System.Math.Max(0,_remaining-delta);QueueRedraw();if(!Active)SetProcess(false);
    }
    public override void _Draw()
    {
        if(!Active)return;
        float t=(float)(1-_remaining/Duration);bool reduced=_prefs.Current.ReducedMotion;
        float arc=reduced?0:Mathf.Sin(t*Mathf.Pi)*8;
        float reach=reduced?14:10+8*Mathf.Sin(t*Mathf.Pi);
        Vector2 center=(_direction*reach+new Vector2(0,-11-arc)).Round();
        DrawTextureRect(_activeIcon,new Rect2(center-new Vector2(8,8),new Vector2(16,16)),false);
        Color c=_pose==ToolPose.Water?new Color("83d8ec"):_pose==ToolPose.Mine?new Color("e9cf9e"):new Color("c9d594");
        for(int i=0;i<(reduced?3:5);i++)
        {
            Vector2 p=(_direction*(18+(reduced?0:t*7))+new Vector2(i*3-6,-3-i%2*4)).Round();
            DrawRect(new Rect2(p,new Vector2(2,2)),new Color(c,1-t));
        }
    }
}
