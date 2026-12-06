using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using Godot;
using PixelFantasy.Core;
using PixelFantasy.Player;
using PixelFantasy.Systems;
using PixelFantasy.UI;
using PixelFantasy.World;

namespace PixelFantasy.Tests;

public partial class Week23MineTest : Node
{
    private int _failures;
    private readonly string _path="user://week23_"+Guid.NewGuid().ToString("N")+".json";
    private readonly string _prefs="user://week23_prefs_"+Guid.NewGuid().ToString("N")+".json";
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
    private static ItemDefinition Item(string id)=>GD.Load<ItemDefinition>($"res://resources/items/{id}.tres");
    private async Task Wait(SceneTree tree,SceneManager scenes,string path)
    {
        for(int i=0;i<240;i++){await ToSignal(tree,SceneTree.SignalName.ProcessFrame);if(tree.CurrentScene?.SceneFilePath==path&&!scenes.IsTransitioning)return;}
        throw new Exception("Scene transition timed out: "+path);
    }
    private async Task Cases(SceneTree tree)
    {
        const string c1="ancientmine/copper1",c2="ancientmine/copper2",a="ancientmine/aether";
        var bag=new InventoryModel(4);var chest=new InventoryModel(4);var gather=new GatheringModel(bag);
        Check("TC-901",GatheringModel.TryKind(c1,out var kind)&&kind==GatherKind.Copper&&GatheringModel.TryKind(a,out kind)&&kind==GatherKind.Aether);
        Check("TC-902",GatheringModel.RecoveryDays(GatherKind.Copper)==3&&GatheringModel.RecoveryDays(GatherKind.Aether)==4);
        Check("TC-903",gather.Gather(c1,1,out int n)==GatherResult.Success&&n==1&&bag.Count("copper_ore")==1);
        Check("TC-904",gather.Gather(c1,1,out n)==GatherResult.Recovering&&n==0&&gather.Remaining(c1,3)==1);
        Check("TC-905",gather.Gather(c2,1,out n)==GatherResult.Success&&n==1&&bag.Count("copper_ore")==2);
        Check("TC-906",gather.Gather(a,1,out n)==GatherResult.Success&&n==1&&bag.Count("aether_crystal")==1&&gather.Remaining(a,4)==1);
        Check("TC-907",gather.Remaining(c1,4)==0&&gather.Remaining(a,5)==0);
        bag.TryAdd(Item(GatheringModel.PickaxeId),1);
        Check("TC-908",gather.Gather(c1,4,out n)==GatherResult.Success&&n==3&&bag.Count("copper_ore")==5);
        Check("TC-909",gather.Gather(a,5,out n)==GatherResult.Success&&n==3&&bag.Count("aether_crystal")==4);
        var full=new InventoryModel(1);full.TryAdd(Item("wood"),99);var blocked=new GatheringModel(full);
        Check("TC-910",blocked.Gather(c1,1,out n)==GatherResult.BackpackFull&&blocked.Remaining(c1,1)==0&&n==0);
        Check("TC-911",GatheringModel.Validate(gather.Capture(),5)&&!GatheringModel.Validate(gather.Capture(),1)&&!GatheringModel.Validate(new[]{new GatherStamp(a,1),new GatherStamp(a,1)},1));
        var craft=new CraftingModel(bag,chest);
        Check("TC-912",craft.Output(5).Item.Id=="aether_lantern"&&craft.Preview(5)==CraftResult.Success);
        Check("TC-913",craft.Craft(5)==CraftResult.Success&&bag.Count("aether_lantern")==1&&bag.Count("copper_ore")==3&&bag.Count("aether_crystal")==3);
        Check("TC-914",craft.Craft(5)==CraftResult.AlreadyOwned);
        bag.TryTransferTo(Enumerable.Range(0,bag.Capacity).First(i=>bag.GetSlot(i)?.Item.Id=="aether_lantern"),chest,1);
        Check("TC-915",craft.Craft(5)==CraftResult.AlreadyOwned&&chest.Count("aether_lantern")==1);
        var save=tree.Root.GetNode<SaveSession>("SaveSession");save.ActivePath=_path;
        var prefs=tree.Root.GetNode<PreferenceSession>("PreferenceSession");prefs.ActivePath=_prefs;prefs.TryCommit(PlayerPreferences.Defaults with{Language="vi"});
        var inv=tree.Root.GetNode<SessionInventory>("SessionInventory");var farm=tree.Root.GetNode<FarmingSession>("FarmingSession").Farm;
        var scenes=tree.Root.GetNode<SceneManager>("SceneManager");var npc=tree.Root.GetNode<NpcSession>("NpcSession").State;
        save.NewGame();tree.Root.GetNode<GameManager>("GameManager").StartGame();
        tree.ChangeSceneToFile(GreenwoodWorld.VillagePath);await Wait(tree,scenes,GreenwoodWorld.VillagePath);
        var village=(GreenhavenWorld)tree.CurrentScene;var player=village.Entities.GetNode<PlayerController>("Player");
        var gate=village.Entities.GetNode<Node2D>("MineGate");var water=village.GetNode<TileMapLayer>("Environment/Water");
        Check("TC-916",gate.GetNode<Sprite2D>("Sprite2D").Texture.GetSize()==new Vector2(56,56)&&water.GetCellSourceId(water.LocalToMap(water.ToLocal(gate.GlobalPosition)))==-1);
        Check("TC-917",!village.Entities.GetNode<Sprite2D>("WorkshopLantern/Sprite2D").Visible&&npc.Quest==FirstFlowStage.NotStarted);
        player.GlobalPosition=gate.GlobalPosition+new Vector2(0,16);
        Check("TC-918",village.FindNearest(player.GlobalPosition)==gate&&village.TryInteract());
        await Wait(tree,scenes,AncientMineWorld.Path);
        var mine=(AncientMineWorld)tree.CurrentScene;player=mine.Entities.GetNode<PlayerController>("Player");
        var floor=mine.GetNode<TileMapLayer>("Ground");var walls=mine.GetNode<TileMapLayer>("Walls");
        var mineCamera=player.GetNode<Camera2D>("Camera2D");
        Check("TC-V76-PIXEL-09",floor.TextureFilter==CanvasItem.TextureFilterEnum.Nearest
            && walls.TextureFilter==CanvasItem.TextureFilterEnum.Nearest && mineCamera.GlobalPosition==mineCamera.GlobalPosition.Round());
        Check("TC-919",mine.CameraBounds.Size==new Vector2I(640,352)&&floor.GetUsedCells().Count+walls.GetUsedCells().Count==880&&walls.CollisionEnabled&&!floor.CollisionEnabled);
        Check("TC-V76-ART-03",walls.GetNode<Node2D>("TimberSupports").GetChildCount()>=4);
        var reachable=new HashSet<Vector2I>();var queue=new Queue<Vector2I>();var start=floor.LocalToMap(floor.ToLocal(player.GlobalPosition));queue.Enqueue(start);reachable.Add(start);
        while(queue.Count>0){var cell=queue.Dequeue();foreach(var d in new[]{Vector2I.Up,Vector2I.Down,Vector2I.Left,Vector2I.Right}){var next=cell+d;if(floor.GetCellSourceId(next)>=0&&reachable.Add(next))queue.Enqueue(next);}}
        Check("TC-920",floor.GetCellSourceId(start)>=0&&reachable.Count==floor.GetUsedCells().Count);
        Check("TC-921",new[]{"Copper1","Copper2","Aether","VillageExit"}.All(id=>reachable.Contains(floor.LocalToMap(floor.ToLocal(mine.Entities.GetNode<Node2D>(id).GlobalPosition)))));
        Check("TC-V76-ART-02",mine.Entities.GetNodeOrNull<Sprite2D>("CrystalNook/Marker")?.Texture.ResourcePath.EndsWith("/polish/crystal_nook.png")==true);
        var map=mine.GetNode<AdventureHud>("AdventureHud");var region=map.GetNode<RegionMap>("Journal/RegionMap");
        Check("TC-922",map.OpenJournal()&&region.LandmarkCount==7&&region.Target=="VillageExit"&&!mine.TryInteract());
        double time=farm.MinuteOfDay;mine.GetNode<DayNightCycle>("DayNightCycle").Tick(10);Check("TC-923",farm.MinuteOfDay==time);map.Close();
        Check("TC-924",!player.InputLocked&&mine.GetNode<DayNightCycle>("DayNightCycle").WorldTint==new Color("8e99b0")&&mine.GetNode<WorldAudio>("WorldAudio").AmbiencePath==null);
        var site=mine.Entities.GetNode<GatheringSite>("Copper1");player.GlobalPosition=site.GlobalPosition;
        Check("TC-925",site.Prompt().Contains("Mạch đồng")&&mine.TryInteract()&&!site.Available&&inv.Bag.Count("copper_ore")==1);
        Check("TC-926",!mine.TryInteract()&&site.GetNode<Sprite2D>("Sprite2D").Texture.ResourcePath.EndsWith("mine_depleted.png"));
        player.GlobalPosition=mine.Entities.GetNode<Node2D>("Copper2").GlobalPosition;Check("TC-927",mine.TryInteract()&&inv.Bag.Count("copper_ore")==2);
        player.GlobalPosition=mine.Entities.GetNode<Node2D>("Aether").GlobalPosition;Check("TC-928",mine.TryInteract()&&inv.Bag.Count("aether_crystal")==1&&npc.Quest==FirstFlowStage.NotStarted);
        mine._UnhandledInput(new InputEventAction{Action=InputActions.Inventory,Pressed=true});
        Check("TC-929",player.InputLocked&&mine.GetNode<InventoryHud>("InventoryHud").IsOpen&&!mine.TryInteract()&&!mine.TryEat());
        mine._UnhandledInput(new InputEventKey{Keycode=Key.Escape,Pressed=true});
        Check("TC-930",!player.InputLocked&&save.TrySave("ancientmine",out _)&&save.PreviewSlot(1).Summary.Contains("Mỏ cổ"));
        Check("TC-931",save.TryRead(out var snap,out _)&&snap.Region=="ancientmine"&&snap.Gathered.Length==3&&SaveSession.RegionPath(snap.Region)==AncientMineWorld.Path);
        string file=ProjectSettings.GlobalizePath(_path),original=File.ReadAllText(file);
        var json=JsonNode.Parse(original).AsObject();json["Gathered"][0]["Day"]=99;File.WriteAllText(file,json.ToJsonString());
        Check("TC-932",!save.TryRead(out _,out _));File.WriteAllText(file,original);
        scenes.ChangeScene(SaveSession.MenuPath);await Wait(tree,scenes,SaveSession.MenuPath);
        Check("TC-933",((TitleMenu)tree.CurrentScene).ContinueGame());await Wait(tree,scenes,AncientMineWorld.Path);
        mine=(AncientMineWorld)tree.CurrentScene;player=mine.Entities.GetNode<PlayerController>("Player");
        Check("TC-934",!mine.Entities.GetNode<GatheringSite>("Copper1").Available&&inv.Bag.Count("aether_crystal")==1&&inv.Bag.Count("copper_ore")==2);
        player.GlobalPosition=mine.Entities.GetNode<Node2D>("VillageExit").GlobalPosition;Check("TC-935",mine.TryInteract());await Wait(tree,scenes,GreenwoodWorld.VillagePath);
        village=(GreenhavenWorld)tree.CurrentScene;player=village.Entities.GetNode<PlayerController>("Player");player.GlobalPosition=village.Entities.GetNode<Node2D>("Garrick").GlobalPosition;
        var workshop=village.GetNode<CraftingHud>("CraftingHud");
        Check("TC-936",village.TryInteract()&&workshop.IsOpen&&workshop.TryCraft(5)==CraftResult.Unavailable);workshop.SetPage(1);
        Check("TC-937",workshop.GetNode<Label>("Root/Panel/Recipe5").Text=="Đèn Aether"&&!workshop.GetNode<Button>("Root/Panel/Craft5").Disabled);
        Check("TC-938",workshop.TryCraft(5)==CraftResult.Success&&village.Entities.GetNode<Sprite2D>("WorkshopLantern/Sprite2D").Visible&&village.Entities.GetNode<PointLight2D>("WorkshopLantern/Glow").Enabled);
        workshop.Close();inv.Bag.TryTransferTo(Enumerable.Range(0,inv.Bag.Capacity).First(i=>inv.Bag.GetSlot(i)?.Item.Id=="aether_lantern"),inv.Chest,1);
        Check("TC-939",village.Entities.GetNode<Sprite2D>("WorkshopLantern/Sprite2D").Visible&&save.TrySave("greenhaven",out _)&&save.TryReadBackup(out var backup,out _)&&backup.Region=="ancientmine");
        farm.AdvanceDay();farm.AdvanceDay();farm.AdvanceDay();Check("TC-940",inv.Gathering.Remaining(c1,farm.Day)==0&&inv.Gathering.Remaining(a,farm.Day)==1);
        save.NewGame();Check("TC-941",!village.Entities.GetNode<Sprite2D>("WorkshopLantern/Sprite2D").Visible&&inv.Gathering.Capture().Length==0);
        Check("TC-942",save.TryRead(out snap,out _)&&save.TryRestore(snap)&&inv.Chest.Count("aether_lantern")==1&&village.Entities.GetNode<Sprite2D>("WorkshopLantern/Sprite2D").Visible);
    }
    private void Check(string id,bool pass){GD.Print(id+(pass?" PASS":" FAIL"));if(!pass)_failures++;}
}
