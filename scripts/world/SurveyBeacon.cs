using Godot;
using PixelFantasy.Systems;
using PixelFantasy.UI;
using L=PixelFantasy.Systems.LocaleText;

namespace PixelFantasy.World;

public partial class SurveyBeacon : Node2D
{
    [Export] public SurveySite Site {get;set;}
    private CartographyModel _model;
    private Sprite2D _sprite;
    public override void _Ready()
    {
        _model=GetNode<NpcSession>("/root/NpcSession").Cartography;_sprite=GetNode<Sprite2D>("Sprite2D");
        _model.Changed+=Refresh;Refresh();
    }
    private void Refresh()=>_sprite.Modulate=_model.Surveyed(Site)?Colors.White:new Color("849698");
    public string Prompt()=>L.T(!_model.Calibrated?"Echo Compass required":_model.Surveyed(Site)?"Survey recorded":"E  Survey beacon");
    public bool Inspect(InventoryHud hud,WorldAudio audio)
    {
        if(!_model.Survey(Site)){hud.Notify(Prompt());return false;}
        hud.Notify("Survey recorded. Return to Lyra.");audio.Emit(WorldCue.Pickup,GlobalPosition);return true;
    }
    public override void _ExitTree(){if(_model!=null)_model.Changed-=Refresh;}
}
