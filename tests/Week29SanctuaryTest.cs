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

public partial class Week29SanctuaryTest : Node
{
    private int _failures;
    private readonly string _path="user://week29_"+Guid.NewGuid().ToString("N")+".json";
    private readonly string _prefs="user://week29_prefs_"+Guid.NewGuid().ToString("N")+".json";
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
        const SanctuaryKind h=SanctuaryKind.Moonhare,f=SanctuaryKind.Fernfinch;
        ItemDefinition Item(string id)=>GD.Load<ItemDefinition>($"res://resources/items/{id}.tres");
        var model=new SanctuaryModel();var bag=new InventoryModel(8);int changes=0;model.Changed+=()=>changes++;
        Check("TC-1090",model.Capture()==default&&!model.Invite(h)&&!model.Observe((SanctuaryKind)8)&&changes==0);
        Check("TC-1091",model.Observe(h)&&!model.Observe(h)&&!model.Get(h).Adopted&&changes==1);
        Check("TC-1092",!model.Invite(h)&&model.Build(bag)==CareResult.MissingMaterials);
        bag.TryAdd(Item("wooden_plank"),4);bag.TryAdd(Item("stone_fitting"),1);
        Check("TC-1093",model.Build(bag)==CareResult.MissingMaterials&&bag.Count("wooden_plank")==4&&bag.Count("stone_fitting")==1);
        bag.TryAdd(Item("stone_fitting"),1);
        Check("TC-1094",model.Build(bag)==CareResult.Success&&model.Built&&bag.Count("wooden_plank")==0&&bag.Count("stone_fitting")==0);
        Check("TC-1095",model.Build(bag)==CareResult.Unavailable&&model.Invite(h)&&!model.Invite(h)&&!model.Invite(f));
        Check("TC-1096",model.Observe(f)&&model.Invite(f)&&model.Get(f).Adopted&&SanctuaryModel.Valid(model.Capture(),1));
        Check("TC-1097",!SanctuaryModel.Valid(new(false,new(true,true,0,0,0,0),default),1)&&!SanctuaryModel.Valid(new(true,new(false,true,0,0,0,0),default),1));
        var save=tree.Root.GetNode<SaveSession>("SaveSession");save.ActivePath=_path;var prefs=tree.Root.GetNode<PreferenceSession>("PreferenceSession");prefs.ActivePath=_prefs;prefs.TryCommit(PlayerPreferences.Defaults with{Language="vi"});
        var npc=tree.Root.GetNode<NpcSession>("NpcSession");var inv=tree.Root.GetNode<SessionInventory>("SessionInventory");var scenes=tree.Root.GetNode<SceneManager>("SceneManager");save.NewGame();tree.Root.GetNode<GameManager>("GameManager").StartGame();model=npc.Sanctuary;
        tree.ChangeSceneToFile(GreenwoodWorld.Path);await Wait(tree,scenes,GreenwoodWorld.Path);
        var forest=(GreenwoodWorld)tree.CurrentScene;var player=forest.Entities.GetNode<PlayerController>("Player");var hare=forest.Entities.GetNode<WildCreature>("WildMoonhare");var finch=forest.Entities.GetNode<WildCreature>("WildFernfinch");var water=forest.GetNode<TileMapLayer>("Water");
        Check("TC-1098",hare.Available&&finch.Available&&hare.Kind==h&&finch.Kind==f&&hare.GetNode<Sprite2D>("Sprite2D").Texture!=null);
        Check("TC-1099",water.GetCellSourceId(water.LocalToMap(water.ToLocal(hare.GlobalPosition)))==-1&&water.GetCellSourceId(water.LocalToMap(water.ToLocal(finch.GlobalPosition)))==-1);
        player.GlobalPosition=hare.GlobalPosition;Check("TC-1100",forest.TryInteract()&&model.Get(h).Observed&&!forest.TryInteract());
        player.GlobalPosition=finch.GlobalPosition;Check("TC-1101",forest.TryInteract()&&model.Get(f).Observed);
        tree.ChangeSceneToFile(GreenwoodWorld.VillagePath);await Wait(tree,scenes,GreenwoodWorld.VillagePath);
        var village=(GreenhavenWorld)tree.CurrentScene;player=village.Entities.GetNode<PlayerController>("Player");var site=village.Entities.GetNode<StaticBody2D>("SanctuarySite");var hud=village.GetNode<SanctuaryHud>("SanctuaryHud");water=village.GetNode<TileMapLayer>("Environment/Water");
        Check("TC-1102",!site.GetNode<Sprite2D>("Shelter").Visible&&water.GetCellSourceId(water.LocalToMap(water.ToLocal(site.GlobalPosition)))==-1&&site.GetNode<CollisionShape2D>("Collider").Disabled);
        player.GlobalPosition=site.GlobalPosition;Check("TC-1103",village.TryInteract()&&hud.IsOpen&&player.InputLocked&&!village.TryInteract()&&!village.GetNode<AdventureHud>("AdventureHud").OpenJournal());
        Check("TC-1104",hud.GetNode<Label>("Root/Panel/Title").Text=="KHU BẢO TỒN"&&hud.GetNode<Button>("Root/Panel/Build").Disabled);
        inv.Bag.TryAdd(Item("wooden_plank"),4);inv.Bag.TryAdd(Item("stone_fitting"),2);
        Check("TC-1105",hud.TryBuild()==CareResult.Success&&site.GetNode<Sprite2D>("Shelter").Visible);
        Check("TC-1106",hud.TryCare(h,0)==CareResult.Success&&hud.TryCare(f,0)==CareResult.Success&&site.GetNode<Sprite2D>("Moonhare").Visible&&site.GetNode<Sprite2D>("Fernfinch").Visible);
        hud.Close();Check("TC-1107",!player.InputLocked&&!hud.IsOpen&&hud.TryCare(h,1)==CareResult.Unavailable);
        var farm=tree.Root.GetNode<FarmingSession>("FarmingSession").Farm;
        farm.AdvanceTime(730);Check("TC-1108",farm.Part==Daypart.Night&&site.GetNode<Sprite2D>("Moonhare").Texture.ResourcePath.Contains("sleep"));
        Check("TC-1109",save.TrySave("greenhaven",out _)&&save.TryRead(out var snap,out _)&&snap.Sanctuary==model.Capture());
        save.NewGame();Check("TC-1110",!model.Built&&!site.GetNode<Sprite2D>("Moonhare").Visible);
        Check("TC-1111",save.TryRead(out snap,out _)&&save.TryRestore(snap)&&model.Get(f).Adopted&&site.GetNode<Sprite2D>("Fernfinch").Visible);
        string path=ProjectSettings.GlobalizePath(_path),original=File.ReadAllText(path);var json=JsonNode.Parse(original).AsObject();json["Sanctuary"]["Built"]=false;File.WriteAllText(path,json.ToJsonString());Check("TC-1112",!save.TryRead(out _,out _));
        json.Remove("Sanctuary");File.WriteAllText(path,json.ToJsonString());Check("TC-1113",save.TryRead(out var old,out _)&&old.Sanctuary==default);File.WriteAllText(path,original);
        tree.ChangeSceneToFile(GreenwoodWorld.Path);await Wait(tree,scenes,GreenwoodWorld.Path);forest=(GreenwoodWorld)tree.CurrentScene;
        Check("TC-1114",!forest.Entities.GetNode<WildCreature>("WildMoonhare").Visible&&!forest.Entities.GetNode<WildCreature>("WildFernfinch").Available&&npc.State.Quest==FirstFlowStage.NotStarted);
    }
    private void Check(string id,bool pass){GD.Print(id+(pass?" PASS":" FAIL"));if(!pass)_failures++;}
}
