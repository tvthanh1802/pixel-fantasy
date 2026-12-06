using System;
using System.IO;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using Godot;
using PixelFantasy.Core;
using PixelFantasy.Player;
using PixelFantasy.Systems;
using PixelFantasy.UI;
using PixelFantasy.World;

namespace PixelFantasy.Tests;

public partial class Week27ConstructTest : Node
{
    private int _failures;
    private readonly string _path="user://week27_"+Guid.NewGuid().ToString("N")+".json";
    private readonly string _prefs="user://week27_prefs_"+Guid.NewGuid().ToString("N")+".json";
    public override void _Ready(){ProcessMode=ProcessModeEnum.Always;CallDeferred(MethodName.Run);}
    private async void Run()
    {
        var tree=GetTree();
        try{if(tree.CurrentScene==this)tree.CurrentScene=null;await Cases(tree);}
        catch(Exception ex){_failures++;GD.PushError(ex.ToString());}
        finally
        {
            foreach(string suffix in new[]{"",".bak",".tmp",".bak.tmp"})File.Delete(ProjectSettings.GlobalizePath(_path+suffix));
            File.Delete(ProjectSettings.GlobalizePath(_prefs));tree.Quit(_failures==0?0:1);
        }
    }
    private async Task Wait(SceneTree tree,SceneManager scenes,string path)
    {
        for(int i=0;i<240;i++){await ToSignal(tree,SceneTree.SignalName.ProcessFrame);if(tree.CurrentScene?.SceneFilePath==path&&!scenes.IsTransitioning)return;}
        throw new Exception("Scene transition timed out: "+path);
    }
    private async Task Cases(SceneTree tree)
    {
        var c=new ConstructModel();var combat=new CombatModel();var bag=new InventoryModel(1);
        Check("TC-1038",c.Health==4&&!c.Awake&&!c.Defeated&&!c.Claim(bag)&&!c.Strike(combat,true));
        Check("TC-1039",!c.Tick(4,true,combat)&&combat.Health==5&&c.Awaken()&&!c.Awaken());
        Check("TC-1040",!c.Tick(.1,true,combat)&&c.Charge==ConstructModel.Windup);
        Check("TC-1041",!c.Tick(.5,true,combat)&&c.Charge>0&&combat.Health==5);
        Check("TC-1042",!c.Tick(.5,false,combat)&&c.Charge==0&&combat.Health==5);
        c.Tick(2,true,combat);c.Tick(.1,true,combat);
        Check("TC-1043",c.Tick(1,true,combat)&&combat.Health==4&&combat.SlimeHealth==3);
        Check("TC-1044",c.Strike(combat,false)&&c.Health==4&&!c.Strike(combat,true));
        combat.Tick(1);Check("TC-1045",c.Strike(combat,true)&&c.Health==3);c.Sleep();
        Check("TC-1046",!c.Awake&&!c.Strike(combat,true)&&c.Awaken()&&c.Health==3);
        for(int i=0;i<3;i++){combat.Tick(1);c.Strike(combat,true);}
        Check("TC-1047",c.Defeated&&!c.Awake&&!c.Awaken()&&combat.SlimeHealth==3);
        bag.TryAdd(GD.Load<ItemDefinition>("res://resources/items/wood.tres"),1);
        Check("TC-1048",!c.Claim(bag)&&!c.Claimed);
        bag.TryRemove("wood",1);bool reentered=false;void Observer(){reentered=c.Claim(bag);}
        bag.Changed+=Observer;Check("TC-1049",c.Claim(bag)&&c.Claimed&&bag.Count("ancient_core")==1&&!c.Claim(bag));
        bag.Changed-=Observer;Check("V58-core-reentrancy",!reentered&&bag.Count("ancient_core")==1);
        Check("TC-1050",ConstructModel.Valid(c.Capture())&&!ConstructModel.Valid(new(0,true))&&!ConstructModel.Valid(new(5,false))&&!ConstructModel.Valid(new(-1,false)));
        var save=tree.Root.GetNode<SaveSession>("SaveSession");save.ActivePath=_path;
        var prefs=tree.Root.GetNode<PreferenceSession>("PreferenceSession");prefs.ActivePath=_prefs;prefs.TryCommit(PlayerPreferences.Defaults with{Language="vi"});
        var session=tree.Root.GetNode<CombatSession>("CombatSession");var inv=tree.Root.GetNode<SessionInventory>("SessionInventory");var scenes=tree.Root.GetNode<SceneManager>("SceneManager");
        save.NewGame();tree.Root.GetNode<GameManager>("GameManager").StartGame();c=session.Construct;combat=session.State;
        tree.ChangeSceneToFile(AncientMineWorld.Path);await Wait(tree,scenes,AncientMineWorld.Path);
        var mine=(AncientMineWorld)tree.CurrentScene;var p=mine.Entities.GetNode<PlayerController>("Player");var sentinel=mine.Entities.GetNode<Node2D>("AncientSentinel");var art=sentinel.GetNode<Sprite2D>("Sprite2D");
        Check("TC-1051",art.Texture is AtlasTexture dormant&&dormant.Region.Position.Y==0&&AncientMineWorld.IsFloor((int)sentinel.Position.X/16,(int)sentinel.Position.Y/16)&&!mine.TryAttack());
        p.GlobalPosition=sentinel.GlobalPosition;Check("TC-1052",mine.TryInteract()&&c.Awake&&art.Texture is AtlasTexture awake&&awake.Region.Position.Y==48);
        var hud=mine.GetNode<AdventureHud>("AdventureHud");Check("TC-1053",hud.OpenJournal()&&!mine.TryAttack()&&!mine.TryInteract());hud.Close();
        Check("TC-1054a",mine.TryAttack()&&c.Health==4&&!mine.TryAttack());
        combat.Action.Advance(.16);Check("TC-1054",c.Health==3);
        for(int i=0;i<3;i++){combat.Tick(1);mine.TryAttack();combat.Action.Advance(.16);}
        Check("TC-1055",c.Defeated&&!c.Awake&&art.Texture is AtlasTexture restored&&restored.Region.Position.Y==192);
        Check("TC-1056",mine.TryInteract()&&c.Claimed&&inv.Bag.Count("ancient_core")==1&&!mine.TryInteract());
        Check("TC-1057",save.TrySave("ancientmine",out _)&&save.TryRead(out var snap,out _)&&snap.Construct==new ConstructProgress(4,true));
        tree.ChangeSceneToFile(GreenwoodWorld.VillagePath);await Wait(tree,scenes,GreenwoodWorld.VillagePath);
        var village=(GreenhavenWorld)tree.CurrentScene;var display=village.Entities.GetNode<Sprite2D>("SentinelCoreDisplay");
        Check("TC-1058",display.Visible&&combat.Health==5);
        save.NewGame();Check("TC-1059",!display.Visible&&c.Health==4);
        Check("TC-1060",save.TryRead(out snap,out _)&&save.TryRestore(snap)&&display.Visible&&c.Claimed&&inv.Bag.Count("ancient_core")==1);
        var path=ProjectSettings.GlobalizePath(_path);string original=File.ReadAllText(path);var json=JsonNode.Parse(original).AsObject();json["Construct"]["Hits"]=2;File.WriteAllText(path,json.ToJsonString());
        Check("TC-1061",!save.TryRead(out _,out _));
        json["Construct"]["Hits"]=4;json["Construct"]["Claimed"]=false;File.WriteAllText(path,json.ToJsonString());Check("TC-1062",!save.TryRead(out _,out _));File.WriteAllText(path,original);
        Check("TC-1063",tree.Root.GetNode<NpcSession>("NpcSession").State.Quest==FirstFlowStage.NotStarted);
    }
    private void Check(string id,bool pass){GD.Print(id+(pass?" PASS":" FAIL"));if(!pass)_failures++;}
}


