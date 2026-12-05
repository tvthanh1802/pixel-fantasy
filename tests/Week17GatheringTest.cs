using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Text.Json.Nodes;
using Godot;
using PixelFantasy.Core;
using PixelFantasy.Player;
using PixelFantasy.Systems;
using PixelFantasy.UI;
using PixelFantasy.World;

namespace PixelFantasy.Tests;

public partial class Week17GatheringTest : Node
{
    private int _failures;
    private readonly string _path="user://week17_"+Guid.NewGuid().ToString("N")+".json";
    private readonly string _prefs="user://week17_prefs_"+Guid.NewGuid().ToString("N")+".json";
    public override void _Ready(){ProcessMode=ProcessModeEnum.Always;CallDeferred(MethodName.Run);}
    private async void Run()
    {
        var tree=GetTree();
        try {if(tree.CurrentScene==this)tree.CurrentScene=null;await Cases(tree);}
        catch(Exception ex){_failures++;GD.PushError(ex.ToString());}
        finally
        {
            foreach(string suffix in new[]{"",".bak",".tmp",".bak.tmp"})File.Delete(ProjectSettings.GlobalizePath(_path+suffix));
            File.Delete(ProjectSettings.GlobalizePath(_prefs));tree.Quit(_failures==0?0:1);
        }
    }
    private async Task Cases(SceneTree tree)
    {
        const string woodSite="greenhaven/deadwood",stoneSite="greenhaven/slate",forestWood="greenwood/deadwood";
        var wood=GD.Load<ItemDefinition>("res://resources/items/wood.tres");
        var stone=GD.Load<ItemDefinition>("res://resources/items/stone.tres");
        var plank=GD.Load<ItemDefinition>("res://resources/items/wooden_plank.tres");
        var fitting=GD.Load<ItemDefinition>("res://resources/items/stone_fitting.tres");
        var axe=GD.Load<ItemDefinition>($"res://resources/items/{GatheringModel.AxeId}.tres");
        var pick=GD.Load<ItemDefinition>($"res://resources/items/{GatheringModel.PickaxeId}.tres");
        var bag=new InventoryModel(4);var chest=new InventoryModel(3);var model=new GatheringModel(bag);
        Check("TC-625",model.Remaining(woodSite,1)==0&&model.Remaining("fake",1)==-1);
        Check("TC-626",model.Gather("fake",1,out _)==GatherResult.Unavailable&&model.Gather(woodSite,0,out _)==GatherResult.Unavailable);
        bool reentryBlocked=false;bag.Changed+=()=>reentryBlocked=model.Remaining(woodSite,1)==2;
        Check("TC-627",model.Gather(woodSite,1,out int n)==GatherResult.Success&&n==1&&bag.Count("wood")==1&&reentryBlocked);
        Check("TC-628",model.Gather(woodSite,1,out n)==GatherResult.Recovering&&n==0&&bag.Count("wood")==1);
        Check("TC-629",model.Remaining(woodSite,2)==1&&model.Remaining(woodSite,3)==0);
        Check("TC-630",model.Gather(stoneSite,1,out n)==GatherResult.Success&&n==1&&model.Remaining(stoneSite,3)==1&&model.Remaining(stoneSite,4)==0);
        Check("TC-631",model.Gather(forestWood,1,out n)==GatherResult.Success&&n==1);
        bag.TryAdd(axe,1);Check("TC-632",model.Gather(woodSite,3,out n)==GatherResult.Success&&n==3&&bag.Count("wood")==5);
        Check("TC-633",model.Yield(GatherKind.Stone)==1&&model.Yield(GatherKind.Wood)==3);
        bag.TryAdd(pick,1);Check("TC-634",model.Gather(stoneSite,4,out n)==GatherResult.Success&&n==3&&bag.Count("stone")==4);
        bag.TryTransferTo(Enumerable.Range(0,bag.Capacity).First(i=>bag.GetSlot(i)?.Item.Id==axe.Id),chest,1);
        Check("TC-635",model.Gather(woodSite,5,out n)==GatherResult.Success&&n==1);
        var tiny=new InventoryModel(1);tiny.TryAdd(plank,1);var full=new GatheringModel(tiny);
        Check("TC-636",full.Gather(woodSite,1,out n)==GatherResult.BackpackFull&&n==0&&full.Remaining(woodSite,1)==0&&tiny.Count(plank.Id)==1);
        tiny.TryRemove(plank.Id,1);Check("TC-637",full.Gather(woodSite,1,out n)==GatherResult.Success&&n==1);
        Check("TC-638",GatheringModel.Validate(model.Capture(),5)&&!GatheringModel.Validate(model.Capture(),1));
        Check("TC-639",!GatheringModel.Validate(new[]{new GatherStamp(woodSite,1),new GatherStamp(woodSite,1)},1)&&!GatheringModel.Validate(new[]{new GatherStamp("fake",1)},1));
        Check("TC-640",!GatheringModel.Validate(null,1)&&!GatheringModel.Validate(new[]{new GatherStamp(woodSite,0)},1));
        var max=new GatheringModel(new InventoryModel(2));max.Gather(woodSite,int.MaxValue,out _);
        Check("TC-641",max.Remaining(woodSite,int.MaxValue)==2);
        var craftBag=new InventoryModel(5);var craft=new CraftingModel(craftBag,chest);
        craftBag.TryAdd(plank,2);craftBag.TryAdd(fitting,2);
        Check("TC-642",craft.Preview(3)==CraftResult.AlreadyOwned&&craft.Craft(4)==CraftResult.Success&&craftBag.Count(pick.Id)==1);
        chest.TryRemove(axe.Id,1);Check("TC-643",craft.Craft(3)==CraftResult.Success&&craftBag.Count(axe.Id)==1&&craftBag.Count(plank.Id)==0);
        Check("TC-644",craft.Craft(4)==CraftResult.AlreadyOwned&&craft.Craft(3)==CraftResult.AlreadyOwned);
        var shop=new NpcModel();craftBag.TryAdd(plank,1);craftBag.TryAdd(fitting,1);
        Check("TC-645",shop.Sell(craftBag,plank.Id)==TradeResult.Success&&shop.Coins==17&&craftBag.Count(plank.Id)==0);
        Check("TC-646",shop.Sell(craftBag,fitting.Id)==TradeResult.Success&&shop.Coins==22&&shop.Sell(craftBag,axe.Id)==TradeResult.Unavailable);
        Check("TC-647",shop.Sell(craftBag,fitting.Id)==TradeResult.MissingItem&&shop.Coins==22);
        var save=tree.Root.GetNode<SaveSession>("SaveSession");save.ActivePath=_path;
        var prefs=tree.Root.GetNode<PreferenceSession>("PreferenceSession");prefs.ActivePath=_prefs;prefs.TryCommit(PlayerPreferences.Defaults with{Language="vi"});
        var session=tree.Root.GetNode<SessionInventory>("SessionInventory");var scenes=tree.Root.GetNode<SceneManager>("SceneManager");
        var farm=tree.Root.GetNode<FarmingSession>("FarmingSession").Farm;
        save.NewGame();tree.Root.GetNode<GameManager>("GameManager").StartGame();
        tree.ChangeSceneToFile(GreenwoodWorld.VillagePath);await Wait(tree,scenes,GreenwoodWorld.VillagePath);
        var village=(GreenhavenWorld)tree.CurrentScene;var player=village.GetNode<PlayerController>("Entities/Player");
        var node=village.GetNode<GatheringSite>("Entities/DeadwoodSite");
        var sprite=node.GetNode<Sprite2D>("Sprite2D");var ready=sprite.Texture;
        Check("TC-648",node.Available&&node.Prompt().Contains("Khai thác")&&ready.GetSize()==new Vector2(36,28));
        player.GlobalPosition=node.GlobalPosition;
        Check("TC-649",village.TryInteract()&&session.Bag.Count("wood")==1&&!node.Available&&sprite.Texture!=ready);
        Check("TC-650",!village.TryInteract()&&node.Prompt().Contains("2 ngày"));
        Check("TC-651",village.GetNode<WorldAudio>("WorldAudio").LastCue==WorldCue.Pickup);
        player.GlobalPosition=village.GetNode<Node2D>("Entities/SlateSite").GlobalPosition;
        Check("TC-652",village.TryInteract()&&session.Bag.Count("stone")==1);
        session.Bag.TryAdd(plank,2);session.Bag.TryAdd(fitting,2);
        player.GlobalPosition=village.GetNode<Node2D>("Entities/Garrick").GlobalPosition;var hud=village.GetNode<CraftingHud>("CraftingHud");
        Check("TC-653",village.TryInteract()&&hud.Page==0&&!hud.GetNode<Button>("Root/Panel/Craft3").Visible);
        hud.SetPage(1);Check("TC-654",hud.Page==1&&hud.GetNode<Button>("Root/Panel/Craft3").Visible&&!hud.GetNode<Button>("Root/Panel/Craft0").Visible);
        Check("TC-655",hud.TryCraft(0)==CraftResult.Unavailable&&hud.TryCraft(3)==CraftResult.Success&&hud.TryCraft(4)==CraftResult.Success);
        hud.Close();Check("TC-656",!player.InputLocked&&session.Bag.Count(axe.Id)==1&&session.Bag.Count(pick.Id)==1);
        farm.AdvanceDay();Check("TC-657",!node.Available);farm.AdvanceDay();Check("TC-658",node.Available&&sprite.Texture==ready);
        player.GlobalPosition=node.GlobalPosition;Check("TC-659",village.TryInteract()&&session.Bag.Count("wood")==4);
        player.GlobalPosition=village.GetNode<Node2D>("Entities/ForestGate").GlobalPosition;Check("TC-660",village.TryInteract());await Wait(tree,scenes,GreenwoodWorld.Path);
        var forest=(GreenwoodWorld)tree.CurrentScene;player=forest.GetNode<PlayerController>("Entities/Player");
        var forestSite=forest.GetNode<GatheringSite>("Entities/DeadwoodSite");player.GlobalPosition=forestSite.GlobalPosition;
        Check("TC-661",forest.TryInteract()&&session.Bag.Count("wood")==7&&!forestSite.Available);
        var forestSlate=forest.GetNode<GatheringSite>("Entities/SlateSite");
        var water=forest.GetNode<TileMapLayer>("Water");
        Check("TC-674",new[]{forestSite,forestSlate}.All(site=>water.GetCellSourceId(water.LocalToMap(water.ToLocal(site.GlobalPosition)))<0));
        player.GlobalPosition=forestSlate.GlobalPosition;
        Check("TC-675",forest.TryInteract()&&session.Bag.Count("stone")==4&&!forestSlate.Available);
        Check("TC-662",save.TrySave("greenwood",out _)&&save.TryRead(out var snap,out _)&&snap.Gathered.Length==4);
        save.NewGame();Check("TC-663",session.Gathering.Remaining(woodSite,1)==0&&session.Bag.Count(axe.Id)==0);
        Check("TC-664",save.TryRead(out snap,out _)&&save.TryRestore(snap)&&farm.Day==3&&session.Gathering.Remaining(forestWood,3)==2&&session.Bag.Count(pick.Id)==1);
        string file=ProjectSettings.GlobalizePath(_path);string original=File.ReadAllText(file);
        var json=JsonNode.Parse(original).AsObject();json.Remove("Gathered");File.WriteAllText(file,json.ToJsonString());
        Check("TC-665",save.TryRead(out var old,out _)&&old.Gathered.Length==0);
        json["Gathered"]=JsonNode.Parse("[{\"Id\":\"greenhaven/deadwood\",\"Day\":99}]");File.WriteAllText(file,json.ToJsonString());
        Check("TC-666",!save.TryRead(out _,out _));File.WriteAllText(file,original);
        player.GlobalPosition=forest.Entities.GetNode<Node2D>("VillageExit").GlobalPosition;Check("TC-667",forest.TryInteract());await Wait(tree,scenes,GreenwoodWorld.VillagePath);
        village=(GreenhavenWorld)tree.CurrentScene;node=village.GetNode<GatheringSite>("Entities/DeadwoodSite");
        Check("TC-668",!node.Available&&node.Prompt().Contains("2 ngày"));
        player=village.GetNode<PlayerController>("Entities/Player");session.Bag.TryAdd(plank,1);player.GlobalPosition=village.Entities.GetNode<Node2D>("Elara").GlobalPosition;
        Check("TC-669",village.TryInteract());var elara=village.GetNode<ElaraHud>("ElaraHud");elara.ShowShop();
        var btn=elara.GetNode<Button>("Root/DialoguePanel/SellPlank");int coins=tree.Root.GetNode<NpcSession>("NpcSession").State.Coins;
        Check("TC-670",btn.Visible&&btn.Text=="Bán ván gỗ: 5");btn.EmitSignal(BaseButton.SignalName.Pressed);
        Check("TC-671",tree.Root.GetNode<NpcSession>("NpcSession").State.Coins==coins+5&&session.Bag.Count(plank.Id)==0);elara.Close();
        water=village.GetNode<TileMapLayer>("Environment/Water");
        Check("TC-676",new[]{node,village.GetNode<GatheringSite>("Entities/SlateSite")}.All(site=>water.GetCellSourceId(water.LocalToMap(water.ToLocal(site.GlobalPosition)))<0));
        prefs.TryCommit(prefs.Current with{Language="en"});Check("TC-677",node.Prompt().Contains("recovers in 2 day(s)"));
        Check("TC-678",save.TrySave("greenhaven",out _)&&save.TryReadBackup(out var backup,out _)&&backup.Gathered.Length==4);
    }
    private async Task Wait(SceneTree tree,SceneManager scenes,string path)
    {
        for(int i=0;i<240;i++){await ToSignal(tree,SceneTree.SignalName.ProcessFrame);if(tree.CurrentScene?.SceneFilePath==path&&!scenes.IsTransitioning)return;}
        throw new Exception("Scene transition timed out: "+path);
    }
    private void Check(string id,bool pass){GD.Print(id+(pass?" PASS":" FAIL"));if(!pass)_failures++;}
}
