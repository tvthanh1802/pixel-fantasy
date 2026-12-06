using Godot;
using PixelFantasy.Systems;
using PixelFantasy.UI;
using L=PixelFantasy.Systems.LocaleText;

namespace PixelFantasy.World;

// A renewable resource prop. The scene never owns the authoritative cooldown.
public partial class GatheringSite : Node2D
{
    [Export] public string SiteId {get;set;}="";
    private GatheringModel _model;
    private FarmingModel _farm;
    private GatherKind _kind;
    private Sprite2D _sprite;
    private Texture2D _ready,_depleted;
    public bool Available => _model.Remaining(SiteId,_farm.Day)==0;
    public override void _Ready()
    {
        _model=GetNode<SessionInventory>("/root/SessionInventory").Gathering;
        _farm=GetNode<FarmingSession>("/root/FarmingSession").Farm;
        if(!GatheringModel.TryKind(SiteId,out _kind)){GD.PushError("Invalid gathering site: "+SiteId);return;}
        string prefix=_kind switch {GatherKind.Wood=>"deadwood",GatherKind.Stone=>"slate",GatherKind.Copper=>"copper",_=>"aether"};
        _ready=GD.Load<Texture2D>($"res://assets/sprites/environment/gathering/{prefix}_ready.png");
        _depleted=GD.Load<Texture2D>($"res://assets/sprites/environment/gathering/{(_kind is GatherKind.Copper or GatherKind.Aether?"mine":prefix)}_depleted.png");
        _sprite=new Sprite2D{Name="Sprite2D",Position=new Vector2(0,-10)};
        AddChild(_sprite);_farm.Changed+=Refresh;Refresh();
    }
    public override void _ExitTree(){if(_farm!=null)_farm.Changed-=Refresh;}
    public void Refresh(){if(_sprite!=null)_sprite.Texture=Available?_ready:_depleted;}
    public string Prompt()
    {
        string name=L.T(GatheringModel.SiteName(_kind));
        int remaining=_model.Remaining(SiteId,_farm.Day);
        return remaining==0?L.F("E  Gather {0} (+{1})",name,_model.Yield(_kind)):L.F("{0} recovers in {1} day(s)",name,remaining);
    }
    public bool Interact(InventoryHud hud,WorldAudio audio)
    {
        var result=_model.Gather(SiteId,_farm.Day,out int quantity);
        Refresh();
        if(result==GatherResult.Success)
        {
            hud.Notify(L.F("Gathered: {0} x{1}",L.T(GD.Load<ItemDefinition>($"res://resources/items/{GatheringModel.ItemId(_kind)}.tres").DisplayName),quantity));
            audio.Emit(WorldCue.Pickup,GlobalPosition,_kind switch {GatherKind.Wood=>"axe",GatherKind.Stone=>"stone",GatherKind.Copper=>"copper",_=>"aether"});
            hud.PlayTool(_kind==GatherKind.Wood?PixelFantasy.Player.ToolPose.Chop:PixelFantasy.Player.ToolPose.Mine,GlobalPosition);
            return true;
        }
        hud.Notify(result==GatherResult.Recovering?Prompt():result==GatherResult.BackpackFull?"Backpack is full":"Unavailable");
        return false;
    }
}
