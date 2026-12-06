using System;
using System.Collections.Generic;
using Godot;
using PixelFantasy.Core;
using PixelFantasy.Systems;
using PixelFantasy.UI;
namespace PixelFantasy.World;

public partial class FrontierWorld : QuietRegionWorld
{
    public const string FarmsteadPath="res://scenes/world/farmstead.tscn",SunscarPath="res://scenes/world/sunscar.tscn",LostCityPath="res://scenes/world/lostcity.tscn";
    private const string Art="res://assets/sprites/environment/awakening/",Island="res://assets/sprites/environment/island/",Mist="res://assets/sprites/environment/mistwood/",Frost="res://assets/sprites/environment/frostlands/";
    [Export] public string RegionId {get;set;}="farmstead";
    private AwakeningModel _awakening;private CombatModel _combat;private AwakeningPanel _panel;
    private Node2D _exit,_chest,_rest,_market,_gate,_guardian,_core;
    private readonly Node2D[] _decor=new Node2D[6];private readonly Texture2D[] _decorArt=new Texture2D[4];
    private readonly Node2D[] _fragments=new Node2D[3];private readonly List<Node2D> _targets=new();private readonly List<FarmPlot> _plots=new();
    private Node2D[] _targetArray;private Label _status;private double _charge;private Control _styles;private PointLight2D _glow;
    public (string,string)[] Landmarks=>RegionId=="farmstead"?new[]{("Exit","Greenhaven exit"),("Rest","Rest and save"),("Chest","Shared chest"),("FarmPlot21","Annex plots")}:RegionId=="sunscar"?new[]{("Exit","Frostlands exit"),("Market","Caravan market"),("Gate","Lost City gate")}:new[]{("Exit","Sunscar exit"),("Fragment0","Leaf fragment"),("Fragment1","River fragment"),("Fragment2","Moon fragment"),("Guardian","Aether guardian"),("Core","Restoration core")};
    public string JournalObjective=>RegionId=="farmstead"?"Grow crops on twelve additional plots. Rest at the lodge to save.":RegionId=="sunscar"?"Complete two caravan contracts, then open the Lost City gate.":_awakening.State.Restored?"Bring the restored archive home to the guild board.":"Find three fragments. Calm the guardian or offer materials at the core.";
    public string JournalTarget=>RegionId=="farmstead"?"FarmPlot21":RegionId=="sunscar"?_awakening.TradeCount<2?"Market":"Gate":_awakening.State.Restored?"Exit":"Core";
    public override void _Ready()
    {
        var ground=GetNode<TileMapLayer>("Ground");var water=GetNode<TileMapLayer>("Water");
        for(int y=0;y<28;y++)for(int x=0;x<48;x++)
        {
            bool block=x==0||y==0||x==47||y==27||RegionId=="sunscar"&&x>=22&&x<=28&&y>=6&&y<=12;
            bool path=x>=4&&x<=43&&(y==12||y==13||y==21)||y>=4&&y<=23&&(x==5||x==6||x==35||x==36);
            (block?water:ground).SetCell(new Vector2I(x,y),0,new Vector2I((x+y*3)%4,block?2:path?1:0));
        }
        _exit=Target("Exit",new(56,224),Mist+"trail_gate.png");
        if(RegionId=="farmstead")
        {
            _rest=Target("Rest",new(180,111),Island+"island_hut.png",true);
            _chest=Target("Chest",new(252,111),"res://assets/sprites/environment/greenhaven/storage_chest.png");
            for(int i=0;i<12;i++){var p=new FarmPlot{Name="FarmPlot"+(FarmingModel.FarmsteadStart+i),PlotIndex=FarmingModel.FarmsteadStart+i,Position=new Vector2(200+(i%3)*42,176+(i/3)*42)};p.AddChild(new Sprite2D{Name="Soil",ZIndex=-1});p.AddChild(new Sprite2D{Name="Crop",Visible=false});Entities.AddChild(p);_plots.Add(p);_targets.Add(p);}
            for(int i=0;i<8;i++)Prop("Tree"+i,new Vector2(90+i*78,60+(i%2)*16),Mist+"mist_pine.png",solid:true);
            _decorArt[0]=GD.Load<Texture2D>(Island+"island_sign.png");_decorArt[1]=GD.Load<Texture2D>("res://assets/sprites/environment/greenhaven/garden_lantern.png");_decorArt[2]=GD.Load<Texture2D>(Island+"sunpear_ripe.png");_decorArt[3]=GD.Load<Texture2D>(Island+"beehive.png");
            for(int i=0;i<6;i++)_decor[i]=Target("Decor"+i,new Vector2(455+(i%3)*78,206+(i/3)*82),Island+"island_sign.png");
            Prop("WaterChannel",new(490,162),Island+"water_channel.png");
        }
        else if(RegionId=="sunscar")
        {
            _market=Target("Market",new(246,220),Art+"caravan.png",true);_gate=Target("Gate",new(690,224),Mist+"trail_gate.png");
            for(int i=0;i<10;i++)Prop("Palm"+i,new Vector2(95+i*61,i%2==0?98:340),Art+"palm.png",solid:true);
            Prop("CaravanShelter",new(505,315),Art+"caravan.png",solid:true);
        }
        else
        {
            _fragments[0]=Target("Fragment0",new(170,92),Frost+"lectern.png",true);_fragments[1]=Target("Fragment1",new(560,96),Frost+"lectern.png",true);_fragments[2]=Target("Fragment2",new(560,350),Frost+"lectern.png",true);
            _guardian=Target("Guardian",new(428,215),Art+"guardian.png");_core=Target("Core",new(380,350),Frost+"archive_core.png",true);
            for(int i=0;i<8;i++)Prop("Pillar"+i,new Vector2(120+i*78,135+(i%2)*160),Art+"pillar.png",solid:true);
            _glow=new PointLight2D{Texture=AncientMineWorld.GlowTexture(),Color=new Color("82f2d8"),Energy=.9f,Enabled=false};_core.AddChild(_glow);
        }
        _targetArray=_targets.ToArray();base._Ready();_awakening=GetNode<NpcSession>("/root/NpcSession").Awakening;
        SetupRegion(RegionId,SaveSession.RegionName(RegionId),false,RegionId=="farmstead"?"village":"mistwood");
        _combat=GetNode<CombatSession>("/root/CombatSession").State;if(RegionId=="lostcity")Hud.SetCombatRegion();
        if(RegionId=="sunscar"){_panel=new AwakeningPanel{Name="CaravanPanel"};AddChild(_panel);_panel.Configure(Npcs,Farm,Inventory.Bag,false);_panel.Closed+=()=>Player.InputLocked=false;}
        _status=new Label{Name="FrontierStatus",Position=new Vector2(155,78),Size=new Vector2(330,25),MouseFilter=Control.MouseFilterEnum.Ignore};_status.AddThemeFontSizeOverride("font_size",12);Hud.GetNode<Control>("HUD").AddChild(_status);
        if(RegionId=="lostcity")
        {
            _styles=new Control{Name="StyleButtons",Position=new Vector2(155,105),MouseFilter=Control.MouseFilterEnum.Ignore};Hud.GetNode<Control>("HUD").AddChild(_styles);
            for(int i=0;i<3;i++){var style=(AetherStyle)i;var b=new Button{Name=style.ToString(),Text=LocaleText.T(style.ToString()),Position=new Vector2(74*i,0),Size=new Vector2(70,26),FocusMode=Control.FocusModeEnum.None};_styles.AddChild(b);b.Pressed+=()=>{if(Active)_awakening.SelectStyle(style);};}
            var strike=new Button{Name="Strike",Text=LocaleText.T("Strike"),Position=new Vector2(222,0),Size=new Vector2(70,26),FocusMode=Control.FocusModeEnum.None};_styles.AddChild(strike);strike.Pressed+=Strike;
            foreach(var pair in new[]{("Dodge (Shift)",(Action)(()=>{if(Active)_combat.TryDodge();})),("Ward (R)",(Action)(()=>{if(Active)_combat.TryWard();}))}){var b=new Button{Text=pair.Item1,Position=new Vector2(pair.Item1.StartsWith("Dodge")?0:128,29),Size=new Vector2(122,26),FocusMode=Control.FocusModeEnum.None};_styles.AddChild(b);b.Pressed+=pair.Item2;}
        }
        Farm.Changed+=Refresh;_awakening.Changed+=Refresh;Refresh();
    }
    private Node2D Target(string name,Vector2 p,string art,bool solid=false){var n=Prop(name,p,art,solid:solid);_targets.Add(n);return n;}
    private void Refresh()
    {
        if(_status==null)return;
        foreach(var p in _plots)p.Render(Farm.GetPlot(p.PlotIndex));
        for(int i=0;i<6;i++)if(_decor[i]!=null){var sprite=_decor[i].GetNode<Sprite2D>("Sprite2D");sprite.Texture=_decorArt[_awakening.GardenAt(i)];sprite.Position=new Vector2(0,3-sprite.Texture.GetHeight()/2f);}
        var s=_awakening.State;
        if(_styles!=null){foreach(var style in Enum.GetValues<AetherStyle>())_styles.GetNode<Button>(style.ToString()).ThemeTypeVariation=style==s.Style?AetherButtonSkin.Selected:"";}
        if(_guardian!=null){_guardian.GetNode<Sprite2D>("Sprite2D").Modulate=s.Restored||s.GuardianHits>=6?new Color("91e4bd"):Colors.White;_glow.Enabled=s.Restored;for(int i=0;i<3;i++)_fragments[i].GetNode<Sprite2D>("Sprite2D").Modulate=(s.Fragments&(1<<i))!=0?Colors.White:new Color("889aa2");}
        _status.Text=RegionId=="farmstead"?"Farmstead  •  12/24 main plots here":RegionId=="sunscar"?$"Caravan contracts: {_awakening.TradeCount}/3":s.Restored?"Aether network restored":$"Fragments {_awakening.FragmentCount}/3  •  {s.Style}  •  Guardian {6-s.GuardianHits}/6";
    }
    public override void _Process(double delta)
    {
        if(Hud==null)return;Cycle.Tick(delta);
        var n=Nearest(_targetArray);string prompt=n==null?"":n==_exit?"E  Return":n==_chest?"E  Shared storage":n==_rest?"E  Rest + recovery autosave":n==_market?"E  Caravan contracts":n==_gate?"E  Lost City (2 contracts + 2 fittings + 1 crystal)":n==_core?_awakening.State.Restored?"Network restored":"E  Restore (3 fragments; calm guardian or 2 crystals + 2 fittings)":n==_guardian?"Select style and strike / LMB":Array.IndexOf(_decor,n)>=0?"E  Change decoration (free)":n is FarmPlot p?Farm.GetPlot(p.PlotIndex).Stage switch{CropStage.Empty=>"E  Plant selected seed",CropStage.Mature=>"E  Harvest",_=>"E  Water"}:"E  Read fragment";
        Hud.SetPrompt(prompt);
        if(_guardian==null||!Active)return;
        _combat.Tick(delta);
        if(_awakening.State.Restored||_awakening.State.GuardianHits>=6){_charge=0;return;}
        float distance=Player.GlobalPosition.DistanceTo(_guardian.GlobalPosition);
        if(distance>118){_charge=0;_guardian.GetNode<Sprite2D>("Sprite2D").Modulate=Colors.White;return;}
        _charge+=delta;_guardian.GetNode<Sprite2D>("Sprite2D").Modulate=_charge>=1.2?new Color("ffcb79"):Colors.White;
        if(_charge>=2.2){_charge=0;if(distance<100&&_combat.TryDamage())Hud.Notify("Guardian pulse! Dodge or ward.");if(_combat.NeedsRetreat){_combat.Rest();Scenes.ChangeScene(SunscarPath);}}
    }
    private void Strike()
    {
        if(!Active||_guardian==null)return;
        if(_awakening.Strike(Player.GlobalPosition.DistanceTo(_guardian.GlobalPosition),_combat)){var arc=new SwingArc{Facing=( _guardian.GlobalPosition-Player.GlobalPosition).Normalized()};AddChild(arc);arc.GlobalPosition=Player.GlobalPosition+new Vector2(0,-9);Audio.Emit(WorldCue.Hit,_guardian.GlobalPosition);GetNode<SaveSession>("/root/SaveSession").Mastery.Award(MasteryKind.Adventure);}
        else Hud.Notify("Out of reach or recovering.");
    }
    public override void _UnhandledInput(InputEvent input)
    {
        if(Active&&_guardian!=null)
        {
            if(input.IsActionPressed(InputActions.Attack)){Strike();GetViewport().SetInputAsHandled();return;}
            if(input.IsActionPressed(InputActions.Dodge)){_combat.TryDodge();GetViewport().SetInputAsHandled();return;}
            if(input.IsActionPressed(InputActions.Ward)){_combat.TryWard();GetViewport().SetInputAsHandled();return;}
        }
        base._UnhandledInput(input);
    }
    public override bool TryInteract()
    {
        if(!Active)return false;var n=Nearest(_targetArray);if(n==null)return false;
        if(n==_exit)return Scenes.ChangeScene(RegionId=="farmstead"?GreenwoodWorld.VillagePath:RegionId=="sunscar"?FrostlandsWorld.Path:SunscarPath)==Error.Ok;
        if(n==_chest){ToggleBag(true);return true;}
        if(n==_rest){if(Farm.Day==int.MaxValue)return false;Farm.AdvanceDay();_combat.Rest();var save=GetNode<SaveSession>("/root/SaveSession");bool ok=save.TrySaveRecovery(RegionId,out string message);Hud.Notify(ok?"Rested • recovery snapshot saved":message);Audio.Emit(WorldCue.Rest,n.GlobalPosition);return true;}
        if(n==_market){Player.InputLocked=true;_panel.Open();return true;}
        if(n==_gate){if(_awakening.OpenCity(Inventory.Bag))return Scenes.ChangeScene(LostCityPath)==Error.Ok;Hud.Notify("Need two contracts, 2 fittings, 1 crystal.");return false;}
        if(n==_core){bool ok=_awakening.RestoreCity(Inventory.Bag);Hud.Notify(ok?"Aether restored! Return to the guild board.":"Need three fragments and a calm guardian or offering.");if(ok)Audio.Emit(WorldCue.Restore,n.GlobalPosition);return ok;}
        if(n==_guardian){Strike();return true;}
        for(int i=0;i<3;i++)if(n==_fragments[i]){bool ok=_awakening.Discover(i);Hud.Notify(ok?"Archive fragment discovered":"Fragment already recorded");return ok;}
        int decor=Array.IndexOf(_decor,n);if(decor>=0)return _awakening.CycleGarden(decor,Farm.FarmsteadUnlocked);
        if(n is FarmPlot plot)
        {
            int i=plot.PlotIndex;var state=Farm.GetPlot(i);var seed=CropCatalog.BySeed(Hud.SelectedItem?.Id)!=null?Hud.SelectedItem:GetNode<FarmingSession>("/root/FarmingSession").Seed;
            var spec=CropCatalog.Get(state.Kind);
            bool ok=state.Stage==CropStage.Empty?Farm.TryPlant(i,Inventory.Bag,seed):state.Stage==CropStage.Mature?Farm.TryHarvest(i,Inventory.Bag,GD.Load<ItemDefinition>($"res://resources/items/{spec.Id}.tres"),GD.Load<ItemDefinition>($"res://resources/items/{spec.SeedId}.tres")):Inventory.Bag.Count(CraftingModel.WandId)>0?Farm.TryWaterWithWand(i,Inventory.Bag)>0:Farm.TryWater(i);
            Hud.Notify(ok?"Farm action complete":"Check seeds, season, water or bag space.");if(ok)Hud.PlayTool(state.Stage==CropStage.Empty?PixelFantasy.Player.ToolPose.Plant:state.Stage==CropStage.Mature?PixelFantasy.Player.ToolPose.Harvest:PixelFantasy.Player.ToolPose.Water,n.GlobalPosition);if(ok)Audio.Emit(state.Stage==CropStage.Empty?WorldCue.Plant:state.Stage==CropStage.Mature?WorldCue.Harvest:WorldCue.Water,n.GlobalPosition);return ok;
        }
        return false;
    }
    protected override bool HandleModal(InputEvent input){if(_panel?.IsOpen!=true)return false;if(input.IsActionPressed("ui_cancel"))_panel.Close();return true;}
    public override void _ExitTree(){if(Farm!=null)Farm.Changed-=Refresh;if(_awakening!=null)_awakening.Changed-=Refresh;}
}
