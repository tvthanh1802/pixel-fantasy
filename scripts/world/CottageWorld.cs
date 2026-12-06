using Godot;
using PixelFantasy.Player;
using PixelFantasy.Systems;
using PixelFantasy.UI;
using L=PixelFantasy.Systems.LocaleText;

namespace PixelFantasy.World;

public partial class CottageWorld : QuietRegionWorld
{
    public const string Path="res://scenes/world/cottage_interior.tscn";
    private const string Art="res://assets/sprites/environment/cottage/";
    private Node2D _exit,_bed,_desk,_chest,_hearth;
    private HomeModel _home;
    private HomePanel _design;
    private CookingHud _cooking;
    private readonly Sprite2D[] _decor=new Sprite2D[HomeModel.SlotCount];
    private readonly CollisionShape2D[] _colliders=new CollisionShape2D[HomeModel.SlotCount];
    private readonly PointLight2D[] _lights=new PointLight2D[HomeModel.SlotCount];
    private readonly Texture2D[] _textures=new Texture2D[6];
    private Node2D[] _targets;
    public override void _Ready()
    {
        var floor=GetNode<TileMapLayer>("Ground");var wall=GetNode<TileMapLayer>("Water");
        for(int y=0;y<22;y++)for(int x=0;x<40;x++)
        {
            var cell=new Vector2I(x,y);
            if(x>=8&&x<=31&&y>=5&&y<=17)floor.SetCell(cell,0,new Vector2I((x+y)%4,0));
            else wall.SetCell(cell,0,new Vector2I((x+y)%4,2));
        }
        var rugTexture = GD.Load<Texture2D>("res://assets/sprites/living_seasons/floor_rug.png");
        var floorDecor = new Node2D { Name = "FixedFloorDecor" };
        floor.AddChild(floorDecor);
        foreach (Vector2 position in new[] { new Vector2(304, 248), new Vector2(320, 248), new Vector2(336, 248) })
            floorDecor.AddChild(new Sprite2D { Texture = rugTexture, Position = position });
        _exit=Prop("VillageExit",new Vector2(320,268),"res://assets/sprites/environment/island/greenhouse_door.png");
        _bed=Prop("Bed",new Vector2(180,133),Art+"bed.png",solid:true);
        _desk=Prop("DesignDesk",new Vector2(450,153),Art+"design_desk.png",solid:true);
        _chest=Prop("StorageChest",new Vector2(180,223),"res://assets/sprites/environment/greenhaven/storage_chest.png",solid:true);
        _hearth=Prop("IndoorHearth",new Vector2(450,224),"res://assets/sprites/environment/homestead/cooking_hearth.png",solid:true);
        Prop("WindowLeft",new Vector2(255,99),Art+"window.png");
        Prop("WindowRight",new Vector2(385,99),Art+"window.png");
        Prop("FruitBasket",new Vector2(215,105),"res://assets/sprites/environment/meadow/basket.png");
        _targets=new[]{_exit,_bed,_desk,_chest,_hearth};
        Vector2[] spots={new(260,143),new(380,143),new(260,220),new(380,220)};
        for(int i=1;i<_textures.Length;i++)_textures[i]=GD.Load<Texture2D>(HomePanel.Art((DecorKind)i));
        var glow=AncientMineWorld.GlowTexture();
        for(int i=0;i<spots.Length;i++)
        {
            var anchor=new StaticBody2D{Name="DecorSlot"+i,Position=spots[i],CollisionMask=0};Entities.AddChild(anchor);
            _decor[i]=new Sprite2D{Name="Sprite2D"};anchor.AddChild(_decor[i]);
            _colliders[i]=new CollisionShape2D{Name="Collider",Disabled=true,Shape=new RectangleShape2D{Size=new Vector2(18,8)}};anchor.AddChild(_colliders[i]);
            _lights[i]=new PointLight2D{Name="Glow",Texture=glow,Color=new Color("ffc681"),Energy=.6f,Position=new Vector2(0,-12),Enabled=false};anchor.AddChild(_lights[i]);
        }
        base._Ready();SetupRegion("cottage","Cottage",true);
        if(Farm.Tier != LandTier.Homestead)
        {
            Prop("UpgradedShelf",new Vector2(320,99),Art+"bookshelf.png",solid:true);
            Prop("UpgradedLamp",new Vector2(414,99),Art+"amber_lantern.png");
        }
        if(Farm.FarmsteadUnlocked)Prop("FarmsteadHerbPot",new Vector2(145,99),Art+"herb_pot.png");
        _home=Npcs.Home;_home.Changed+=RefreshDecor;
        _design=new HomePanel{Name="HomePanel"};AddChild(_design);_design.Configure(_home,Npcs.Mistwood,Inventory.Bag);_design.Closed+=()=>Player.InputLocked=false;
        _cooking=new CookingHud{Name="CookingHud"};AddChild(_cooking);_cooking.Configure(Inventory.Bag);_cooking.Closed+=()=>Player.InputLocked=false;
        RefreshDecor();
    }
    private void RefreshDecor()
    {
        for(int i=0;i<_decor.Length;i++)
        {
            var kind=_home.At(i);bool visible=kind!=DecorKind.Empty;
            _decor[i].Visible=visible;_decor[i].Texture=_textures[(int)kind];
            _decor[i].Position=new Vector2(0,kind==DecorKind.WovenRug?0:visible?-_textures[(int)kind].GetHeight()/2+3:0);
            _decor[i].ZIndex=kind==DecorKind.WovenRug?-1:0;
            _decor[i].Rotation=kind==DecorKind.WovenRug?_home.RugRotation*Mathf.Pi/2:0;
            _colliders[i].SetDeferred("disabled",!visible||kind==DecorKind.WovenRug);
            _lights[i].Enabled=kind==DecorKind.AmberLantern;
        }
    }
    public override void _Process(double delta)
    {
        if(Hud==null)return;Cycle.Tick(delta);var near=Nearest(_targets);
        Hud.SetPrompt(near==_exit?"E  Return to Greenhaven":near==_bed?"E  Rest until tomorrow":near==_desk?"E  Design your home":near==_chest?"E  Open storage chest":near==_hearth?"E  Cook meals":"",near?.GlobalPosition);
    }
    public override bool TryInteract()
    {
        if(!Active)return false;var near=Nearest(_targets);
        if(near==_exit)return Scenes.ChangeScene(GreenwoodWorld.VillagePath)==Error.Ok;
        if(near==_desk){Player.InputLocked=true;_design.Open();return true;}
        if(near==_chest){ToggleBag(true);Audio.Emit(WorldCue.Chest,_chest.GlobalPosition);return true;}
        if(near==_hearth){Player.InputLocked=true;_cooking.Open();return true;}
        if(near!=_bed||Farm.Day==int.MaxValue)return false;
        Player.GetNode<PlayerAnimation>("AnimatedSprite2D").PlayAction(Player.FacingDirection,CharacterAction.Sleep,.45f);Farm.AdvanceDay();GetNode<CombatSession>("/root/CombatSession").State.Rest();Cycle.Tick(0);
        GetNode<ProfileSession>("/root/ProfileSession").Observe(GuideFlags.Rest);
        bool saved=GetNode<SaveSession>("/root/SaveSession").TrySaveRecovery("cottage",out _);
        Hud.Notify(QuestJournal.MorningMessage(Farm,GetNode<NpcSession>("/root/NpcSession").State,saved));Audio.Emit(WorldCue.Rest,_bed.GlobalPosition);return true;
    }
    protected override bool HandleModal(InputEvent input)
    {
        if(_design.IsOpen){if(input.IsActionPressed("ui_cancel"))_design.Close();return true;}
        if(_cooking.IsOpen){if(input.IsActionPressed("ui_cancel"))_cooking.Close();return true;}
        return false;
    }
    public override void _ExitTree(){if(_home!=null)_home.Changed-=RefreshDecor;}
}
