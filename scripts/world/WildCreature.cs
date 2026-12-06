using Godot;
using PixelFantasy.Systems;
using PixelFantasy.UI;
using L=PixelFantasy.Systems.LocaleText;
namespace PixelFantasy.World;
public partial class WildCreature : Node2D
{
    [Export] public SanctuaryKind Kind{get;set;}
    private SanctuaryModel _model;
    public override void _Ready(){_model=GetNode<NpcSession>("/root/NpcSession").Sanctuary;_model.Changed+=Refresh;Refresh();var idle=new AnimalIdle{Name="Idle"};AddChild(idle);idle.Configure(GetNode<Sprite2D>("Sprite2D"),(int)Kind*2f);}
    private void Refresh()=>Visible=!_model.Get(Kind).Adopted;
    public bool Available=>!_model.Get(Kind).Adopted;
    public string Prompt()=>L.F("E  Observe {0}",L.T(SanctuaryModel.Name(Kind)));
    public bool Observe(InventoryHud hud,WorldAudio audio)
    {if(!Available)return false;bool found=_model.Observe(Kind);hud.Notify(found?"Creature observed. Visit the sanctuary site.":"Creature already observed");if(found)audio.Emit(WorldCue.Talk,GlobalPosition);return found;}
    public override void _ExitTree(){if(_model!=null)_model.Changed-=Refresh;}
}
