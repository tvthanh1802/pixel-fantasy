using Godot;
using PixelFantasy.Systems;
using PixelFantasy.UI;
using L=PixelFantasy.Systems.LocaleText;

namespace PixelFantasy.World;

public partial class MemoryTablet : Node2D
{
    [Export] public MemoryClue Clue {get;set;}
    private MemoryJournal _journal;
    public override void _Ready()=>_journal=GetNode<NpcSession>("/root/NpcSession").Memory;
    public string Prompt()=>L.T(_journal.Found(Clue)?"E  Read recorded inscription":"E  Study ancient inscription");
    public bool Inspect(InventoryHud hud,WorldAudio audio)
    {
        if(_journal.Discover(Clue))
        {
            hud.Notify("Memory recorded. Press J to read.");audio.Emit(WorldCue.Pickup,GlobalPosition);return true;
        }
        hud.Notify("Already recorded in Memory Journal.");return false;
    }
}
