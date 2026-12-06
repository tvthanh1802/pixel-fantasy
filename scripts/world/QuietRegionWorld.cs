using Godot;
using PixelFantasy.Core;
using PixelFantasy.Player;
using PixelFantasy.Systems;
using PixelFantasy.UI;

namespace PixelFantasy.World;

// Shared scene input/presentation for peaceful optional regions.
public partial class QuietRegionWorld : World
{
    protected PlayerController Player;
    protected SessionInventory Inventory;
    protected NpcSession Npcs;
    protected FarmingModel Farm;
    protected InventoryHud Hud;
    protected GameManager Game;
    protected SceneManager Scenes;
    protected DayNightCycle Cycle;
    protected WorldAudio Audio;
    protected bool Active=>Game.IsPlaying&&!Scenes.IsTransitioning&&!GetTree().Paused&&!Player.InputLocked&&!Hud.IsOpen;

    protected void SetupRegion(string region,string name,bool indoor,string ambience=null)
    {
        Player=Entities.GetNode<PlayerController>("Player");
        Inventory=GetNode<SessionInventory>("/root/SessionInventory");Npcs=GetNode<NpcSession>("/root/NpcSession");
        Farm=GetNode<FarmingSession>("/root/FarmingSession").Farm;Game=GetNode<GameManager>("/root/GameManager");Scenes=GetNode<SceneManager>("/root/SceneManager");
        Hud=new InventoryHud{Name="InventoryHud"};AddChild(Hud);Hud.Configure(Inventory);
        foreach(Node n in Hud.GetNode<Control>("HUD").GetChildren())if(n is Label l&&l.Text.StartsWith("GREENHAVEN"))l.Text=LocaleText.T(name).ToUpperInvariant()+" / "+GetNode<ProfileSession>("/root/ProfileSession").PlayerName;
        var save=new SaveHud{Name="SaveHud"};AddChild(save);save.Configure(Player,region);
        var tools=new AdventureHud{Name="AdventureHud"};AddChild(tools);tools.Configure(this,Player,true);
        Cycle=new DayNightCycle{Name="DayNightCycle"};AddChild(Cycle);Cycle.Configure(Player,Hud,true,indoor:indoor);
        Audio=new WorldAudio{Name="WorldAudio"};AddChild(Audio);Audio.Configure(Player,Npcs.State,true,Vector2.Zero,ambientVariant:ambience??(indoor?"cottage":"mistwood"),localFlow:false);
    }
    protected Node2D Prop(string name,Vector2 p,string art,int height=0,bool solid=false)
    {
        Node2D n=solid?new StaticBody2D{CollisionMask=0}:new Node2D();
        n.Name=name;n.Position=p;Entities.AddChild(n);
        var t=GD.Load<Texture2D>(art);
        n.AddChild(new Sprite2D{Name="Sprite2D",Texture=t,Position=new Vector2(0,height==0?-t.GetHeight()/2+3:height)});
        if(solid)n.AddChild(new CollisionShape2D{Name="Collider",Position=new Vector2(0,-3),Shape=new RectangleShape2D{Size=new Vector2(Mathf.Min(26,t.GetWidth()-4),10)}});
        return n;
    }
    protected Node2D Nearest(params Node2D[] targets)
    {
        Node2D best=null;float distance=24*24;
        foreach(var n in targets){float d=Player.GlobalPosition.DistanceSquaredTo(n.GlobalPosition);if(d<distance){distance=d;best=n;}}
        return best;
    }
    protected void ToggleBag(bool chest=false)
    {
        if(Hud.IsOpen){Hud.Close();Player.InputLocked=false;}
        else if(Active){Hud.Open(chest);Player.InputLocked=true;}
    }
    public virtual bool TryInteract()=>false;
    protected virtual bool HandleModal(InputEvent input)=>false;
    public override void _UnhandledInput(InputEvent input)
    {
        if(Game==null||!Game.IsPlaying||GetTree().Paused||Scenes.IsTransitioning)return;
        if(HandleModal(input)){GetViewport().SetInputAsHandled();return;}
        if(input.IsActionPressed(InputActions.Inventory)||(Hud.IsOpen&&input.IsActionPressed("ui_cancel")))ToggleBag();
        else if(input.IsActionPressed(InputActions.Interact))TryInteract();
        else if(input.IsActionPressed(InputActions.Eat)&&Active)Hud.TryEatSelected(GetNode<CombatSession>("/root/CombatSession").State);
        else if(input is InputEventKey k&&k.Pressed&&!k.Echo&&(long)k.PhysicalKeycode>=49&&(long)k.PhysicalKeycode<=56)Hud.Select((int)k.PhysicalKeycode-49);
        else return;
        GetViewport().SetInputAsHandled();
    }
}
