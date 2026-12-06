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

public partial class Week25CartographyTest : Node
{
    private int _failures;
    private readonly string _path="user://week25_"+Guid.NewGuid().ToString("N")+".json";
    private readonly string _prefs="user://week25_prefs_"+Guid.NewGuid().ToString("N")+".json";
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
        var model=new CartographyModel();var mem=new MemoryJournal();int changes=0;model.Changed+=()=>changes++;
        Check("TC-986",model.Capture()==default&&!model.Calibrate(mem)&&!model.Survey(SurveySite.Greenwood)&&!model.Chart());
        mem.Discover(MemoryClue.ForestInscription);mem.Interpret(MemoryClue.ForestInscription);
        Check("TC-987",!model.CanCalibrate(mem)&&changes==0);
        mem.Discover(MemoryClue.MineRecord);mem.Interpret(MemoryClue.MineRecord);
        Check("TC-988",model.Calibrate(mem)&&!model.Calibrate(mem)&&changes==1);
        Check("TC-989",!model.Survey((SurveySite)4)&&!model.Survey(CartographyModel.All)&&!model.Chart());
        Check("TC-990",model.Survey(SurveySite.Greenwood)&&!model.Survey(SurveySite.Greenwood)&&!model.CanChart);
        Check("TC-991",model.Survey(SurveySite.AncientMine)&&model.CanChart&&model.Chart()&&!model.Chart()&&changes==4);
        Check("TC-992",CartographyModel.Valid(model.Capture(),mem.Capture())&&!CartographyModel.Valid(model.Capture(),default));
        Check("TC-993",!CartographyModel.Valid(new(true,SurveySite.Greenwood,true),mem.Capture())&&!CartographyModel.Valid(new(false,SurveySite.Greenwood,false),mem.Capture())&&!CartographyModel.Valid(new(true,(SurveySite)8,false),mem.Capture()));
        Check("TC-994",CartographyModel.Direction(Vector2.Zero)=="Nearby"&&CartographyModel.Direction(new(100,0))=="East"&&CartographyModel.Direction(new(100,100))=="Southeast"&&CartographyModel.Direction(new(0,100))=="South");
        Check("TC-995",CartographyModel.Direction(new(-100,100))=="Southwest"&&CartographyModel.Direction(new(-100,0))=="West"&&CartographyModel.Direction(new(-100,-100))=="Northwest"&&CartographyModel.Direction(new(0,-100))=="North"&&CartographyModel.Direction(new(100,-100))=="Northeast");
        var save=tree.Root.GetNode<SaveSession>("SaveSession");save.ActivePath=_path;
        var prefs=tree.Root.GetNode<PreferenceSession>("PreferenceSession");prefs.ActivePath=_prefs;prefs.TryCommit(PlayerPreferences.Defaults with{Language="en"});
        var scenes=tree.Root.GetNode<SceneManager>("SceneManager");var npc=tree.Root.GetNode<NpcSession>("NpcSession");save.NewGame();tree.Root.GetNode<GameManager>("GameManager").StartGame();
        model=npc.Cartography;mem=npc.Memory;
        if(scenes.ChangeScene(GreenwoodWorld.VillagePath)!=Error.Ok)throw new InvalidOperationException("Initial village route");await Wait(tree,scenes,GreenwoodWorld.VillagePath);
        var village=(GreenhavenWorld)tree.CurrentScene;var player=village.Entities.GetNode<PlayerController>("Player");var hud=village.GetNode<AdventureHud>("AdventureHud");var panel=hud.GetNode<CartographyPanel>("CartographyPanel");var chart=village.Entities.GetNode<Sprite2D>("RouteChart");
        Check("TC-996",!chart.Visible&&hud.OpenCartography()&&!panel.WithLyra&&!panel.TryAdvance());hud.Close();
        player.GlobalPosition=village.Entities.GetNode<Node2D>("Lyra").GlobalPosition;
        Check("TC-997",hud.OpenCartography()&&panel.WithLyra&&panel.GetNode<Button>("Action").Disabled);hud.Close();
        foreach(var clue in new[]{MemoryClue.ForestInscription,MemoryClue.MineRecord}){mem.Discover(clue);mem.Interpret(clue);}
        Check("TC-998",hud.OpenCartography()&&panel.TryAdvance()&&model.Calibrated&&panel.GetNode<Button>("Action").Disabled);hud.Close();
        prefs.TryCommit(prefs.Current with{Language="vi"});
        Check("TC-999",hud.OpenCartography()&&panel.GetNode<Label>("Title").Text.Contains("LA BÀN"));hud.Close();
        if(scenes.ChangeScene(GreenwoodWorld.Path)!=Error.Ok)throw new InvalidOperationException("Greenwood route");await Wait(tree,scenes,GreenwoodWorld.Path);
        var forest=(GreenwoodWorld)tree.CurrentScene;player=forest.Entities.GetNode<PlayerController>("Player");hud=forest.GetNode<AdventureHud>("AdventureHud");panel=hud.GetNode<CartographyPanel>("CartographyPanel");
        var beacon=forest.Entities.GetNode<SurveyBeacon>("SurveyBeacon");
        Check("TC-1000",beacon.Site==SurveySite.Greenwood&&beacon.GetNode<Sprite2D>("Sprite2D").Texture!=null);
        prefs.TryCommit(prefs.Current with{Language="en"});
        Check("TC-1001",hud.OpenCartography()&&panel.GetNode<Label>("Bearing").Text.Contains("Signal:")&&!panel.TryAdvance());hud.Close();
        player.GlobalPosition=beacon.GlobalPosition;
        Check("TC-1002",forest.TryInteract()&&model.Surveyed(SurveySite.Greenwood)&&!model.CanChart);
        Check("TC-1003",!forest.TryInteract()&&save.TrySave("greenwood",out _)&&save.TryRead(out var snap,out _)&&snap.Cartography==model.Capture());
        if(scenes.ChangeScene(AncientMineWorld.Path)!=Error.Ok)throw new InvalidOperationException("Mine route");await Wait(tree,scenes,AncientMineWorld.Path);
        var mine=(AncientMineWorld)tree.CurrentScene;player=mine.Entities.GetNode<PlayerController>("Player");beacon=mine.Entities.GetNode<SurveyBeacon>("SurveyBeacon");
        Check("TC-1004",beacon.Site==SurveySite.AncientMine);
        player.GlobalPosition=beacon.GlobalPosition;
        Check("TC-1005",mine.TryInteract()&&model.CanChart);
        if(scenes.ChangeScene(GreenwoodWorld.VillagePath)!=Error.Ok)throw new InvalidOperationException("Village route");await Wait(tree,scenes,GreenwoodWorld.VillagePath);
        village=(GreenhavenWorld)tree.CurrentScene;player=village.Entities.GetNode<PlayerController>("Player");hud=village.GetNode<AdventureHud>("AdventureHud");panel=hud.GetNode<CartographyPanel>("CartographyPanel");chart=village.Entities.GetNode<Sprite2D>("RouteChart");
        player.GlobalPosition=village.Entities.GetNode<Node2D>("Lyra").GlobalPosition;
        Check("TC-1006",hud.OpenCartography()&&panel.TryAdvance()&&model.Charted&&chart.Visible&&!panel.TryAdvance());hud.Close();
        Check("TC-1007",npc.State.Quest==FirstFlowStage.NotStarted&&npc.State.Coins==NpcModel.StarterCoins&&save.TrySave("greenhaven",out _));
        string file=ProjectSettings.GlobalizePath(_path),original=File.ReadAllText(file);var json=JsonNode.Parse(original).AsObject();
        json["Cartography"]["Surveyed"]=8;File.WriteAllText(file,json.ToJsonString());Check("TC-1008",!save.TryRead(out _,out _));
        json.Remove("Cartography");File.WriteAllText(file,json.ToJsonString());Check("TC-1009",save.TryRead(out var legacy,out _)&&legacy.Cartography==default);File.WriteAllText(file,original);
        save.NewGame();Check("TC-1010",model.Capture()==default&&!chart.Visible);
        Check("TC-1011",save.TryRead(out snap,out _)&&save.TryRestore(snap)&&model.Charted&&chart.Visible);
    }
    private void Check(string id,bool pass){GD.Print(id+(pass?" PASS":" FAIL"));if(!pass)_failures++;}
}
