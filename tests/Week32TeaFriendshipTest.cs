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

public partial class Week32TeaFriendshipTest : Node
{
    private int _failures;
    private readonly string _path="user://week32_"+Guid.NewGuid().ToString("N")+".json";
    private readonly string _prefs="user://week32_prefs_"+Guid.NewGuid().ToString("N")+".json";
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
        ItemDefinition Item(string id)=>GD.Load<ItemDefinition>($"res://resources/items/{id}.tres");
        var model=new TeaGardenModel();var friends=new FriendshipModel();var bag=new InventoryModel(8);const FriendNpc e=FriendNpc.Elara,g=FriendNpc.Garrick;
        bag.TryAdd(Item("jade_tea"),4);
        Check("TC-1162",model.Share(e,1,bag,friends,out _)==FriendshipResult.Unavailable&&!model.CanClaim(friends));
        bag.TryAdd(Item("wooden_plank"),3);bag.TryAdd(Item("stone_fitting"),1);model.Build(bag);
        Check("TC-1163",model.Share(e,1,bag,friends,out int gained)==FriendshipResult.Success&&gained==6&&friends.Get(e).LastTeaDay==1&&bag.Count("jade_tea")==3);
        Check("TC-1164",model.Share(e,1,bag,friends,out _)==FriendshipResult.AlreadyToday&&bag.Count("jade_tea")==3&&friends.Talk(e,1,out _)==FriendshipResult.Success);
        Check("TC-1165",!model.CanClaim(friends)&&model.Share(g,1,bag,friends,out gained)==FriendshipResult.Success&&gained==6&&model.CanClaim(friends));
        var tiny=new InventoryModel(1);tiny.TryAdd(Item("wood"),1);
        Check("TC-1166",model.Claim(tiny,friends)==CareResult.BackpackFull&&!model.CharmClaimed);
        Check("TC-1167",model.Claim(bag,friends)==CareResult.Success&&bag.Count("garden_charm")==1&&!model.CanClaim(friends)&&model.Claim(bag,friends)==CareResult.Unavailable);
        Check("TC-1168",model.Share(e,2,bag,friends,out gained)==FriendshipResult.Success&&gained==6&&friends.Get(e).Points==14);
        Check("TC-1169",FriendshipModel.Valid(friends.Get(e),2)&&!FriendshipModel.Valid(friends.Get(e),1)&&TeaGardenModel.Valid(model.Capture(),friends.Get(e),friends.Get(g))&&!TeaGardenModel.Valid(new(true,true),default,default));
        var save=tree.Root.GetNode<SaveSession>("SaveSession");save.ActivePath=_path;var prefs=tree.Root.GetNode<PreferenceSession>("PreferenceSession");prefs.ActivePath=_prefs;prefs.TryCommit(PlayerPreferences.Defaults with{Language="en"});
        var npc=tree.Root.GetNode<NpcSession>("NpcSession");var inv=tree.Root.GetNode<SessionInventory>("SessionInventory");var scenes=tree.Root.GetNode<SceneManager>("SceneManager");save.NewGame();tree.Root.GetNode<GameManager>("GameManager").StartGame();model=npc.TeaGarden;friends=npc.Friendship;
        inv.Bag.TryAdd(Item("wooden_plank"),3);inv.Bag.TryAdd(Item("stone_fitting"),1);inv.Bag.TryAdd(Item("jade_tea"),2);model.Build(inv.Bag);
        tree.ChangeSceneToFile(GreenwoodWorld.VillagePath);await Wait(tree,scenes,GreenwoodWorld.VillagePath);
        var village=(GreenhavenWorld)tree.CurrentScene;var player=village.Entities.GetNode<PlayerController>("Player");var site=village.Entities.GetNode<Node2D>("TeaGardenSite");player.GlobalPosition=site.GlobalPosition;var hud=village.GetNode<TeaGardenHud>("TeaGardenHud");
        Check("TC-1170",village.TryInteract()&&hud.IsOpen&&!village.GetNode<AdventureHud>("AdventureHud").OpenJournal());
        Check("TC-1171",hud.TryShare(e,out gained)==FriendshipResult.Success&&gained==6&&hud.GetNode<Button>("Root/Panel/ShareElara").Disabled);
        Check("TC-1172",hud.TryShare(g,out gained)==FriendshipResult.Success&&hud.TryClaim()==CareResult.Success&&site.GetNode<Sprite2D>("Charm").Visible);
        prefs.TryCommit(prefs.Current with{Language="vi"});Check("TC-1173",hud.GetNode<Label>("Root/Panel/Title").Text.Contains("VƯỜN TRÀ"));hud.Close();
        Check("TC-1174",save.TrySave("greenhaven",out _)&&save.TryRead(out var data,out _)&&data.TeaGarden.CharmClaimed&&data.ElaraFriendship.LastTeaDay==1);
        save.NewGame();Check("TC-1175",!site.GetNode<Sprite2D>("Charm").Visible&&save.TryRead(out data,out _)&&save.TryRestore(data)&&site.GetNode<Sprite2D>("Charm").Visible&&friends.Get(g).LastTeaDay==1);
        string path=ProjectSettings.GlobalizePath(_path),original=File.ReadAllText(path);var json=JsonNode.Parse(original).AsObject();json["ElaraFriendship"]["LastTeaDay"]=2;File.WriteAllText(path,json.ToJsonString());Check("TC-1176",!save.TryRead(out _,out _));File.WriteAllText(path,original);
        Check("TC-1177",npc.State.Quest==FirstFlowStage.NotStarted);
    }
    private void Check(string id,bool pass){GD.Print(id+(pass?" PASS":" FAIL"));if(!pass)_failures++;}
}
