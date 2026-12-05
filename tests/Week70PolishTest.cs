using System;
using System.IO;
using System.Linq;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using Godot;
using PixelFantasy.Core;
using PixelFantasy.Player;
using PixelFantasy.Systems;
using PixelFantasy.UI;
using PixelFantasy.World;

namespace PixelFantasy.Tests;

public partial class Week70PolishTest : Node
{
    private int _failures;
    private readonly string _path="user://week70_polish_"+Guid.NewGuid().ToString("N")+".json";
    private readonly string _prefs="user://week70_polish_prefs_"+Guid.NewGuid().ToString("N")+".json";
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
        var prefs=tree.Root.GetNode<PreferenceSession>("PreferenceSession");prefs.ActivePath=_prefs;
        Check("TC-1482",PlayerPreferences.Defaults.DisplayScale==3&&! (PlayerPreferences.Defaults with{DisplayScale=5}).IsValid);
        Check("TC-1483",prefs.TryCommit(PlayerPreferences.Defaults with{DisplayScale=4})&&prefs.Load()&&prefs.Current.DisplayScale==4);
        File.WriteAllText(ProjectSettings.GlobalizePath(_prefs),"{\"Schema\":3,\"MasterVolume\":80,\"ReducedMotion\":false,\"LargeDialogue\":false,\"HighContrastMap\":false,\"SfxVolume\":70,\"AmbienceVolume\":45,\"Language\":\"en\"}");
        Check("TC-1484",prefs.Load()&&prefs.Current.DisplayScale==3);
        Check("TC-1485",InputMap.ActionGetEvents(InputActions.Interact).Any(e=>e is InputEventMouseButton m&&m.ButtonIndex==MouseButton.Right));
        Check("TC-1486",InputMap.ActionGetEvents(InputActions.Attack).Any(e=>e is InputEventMouseButton m&&m.ButtonIndex==MouseButton.Left));
        Check("TC-1487",InputMap.ActionGetEvents(InputActions.Inventory).Any(e=>e is InputEventMouseButton m&&m.ButtonIndex==MouseButton.Middle));
        var theme=GD.Load<Theme>("res://resources/ui/aether_theme.tres");
        Check("TC-1488",theme.HasStylebox("hover","Button")&&theme.HasStylebox("pressed","Button")&&theme.HasStylebox("disabled","Button"));
        var bag=new InventoryModel(4);var cook=new CookingModel(bag);
        Check("TC-1489",cook.Output(11).Item.Id=="tide_elixir"&&cook.Preview(11)==CraftResult.MissingMaterials);
        bag.TryAdd(GD.Load<ItemDefinition>("res://resources/items/tideflower.tres"),1);
        bag.TryAdd(GD.Load<ItemDefinition>("res://resources/items/sunhoney.tres"),1);
        Check("TC-1490",cook.Cook(11)==CraftResult.Success&&bag.Count("tide_elixir")==1&&bag.Count("tideflower")==0);
        var combat=new CombatModel();combat.TryDamage();Check("TC-1491",CookingModel.Eat(bag,combat,"tide_elixir",out int healed)==FoodResult.Success&&healed==1&&bag.Count("tide_elixir")==0);
        var save=tree.Root.GetNode<SaveSession>("SaveSession");save.ActivePath=_path;save.NewGame();tree.Root.GetNode<GameManager>("GameManager").StartGame();
        var scenes=tree.Root.GetNode<SceneManager>("SceneManager");tree.ChangeSceneToFile(GreenwoodWorld.VillagePath);await Wait(tree,scenes,GreenwoodWorld.VillagePath);
        var world=(GreenhavenWorld)tree.CurrentScene;var hud=world.GetNode<InventoryHud>("InventoryHud");
        Check("TC-1492",hud.GetNodeOrNull<Button>("HUD/QuickInteract")!=null&&hud.GetNodeOrNull<Button>("HUD/QuickBag")!=null);
        var journal=world.GetNode<AdventureHud>("AdventureHud");Check("TC-1493",journal.OpenJournal());
        var map=journal.GetNode<RegionMap>("Journal/RegionMap");
        Check("TC-1494",map.SelectAt(map.MapPosition(world.Entities.GetNode<Node2D>("Cottage").GlobalPosition))&&map.SelectedLandmark=="Cottage");
        Check("TC-1495",!map.SelectAt(new Vector2(-100,-100))&&map.SelectedLandmark==null);journal.Close();
    }
    private void Check(string id,bool pass){GD.Print(id+(pass?" PASS":" FAIL"));if(!pass)_failures++;}
}
