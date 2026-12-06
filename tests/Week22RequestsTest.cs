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

public partial class Week22RequestsTest : Node
{
    private int _failures;
    private readonly string _path="user://week22_"+Guid.NewGuid().ToString("N")+".json";
    private readonly string _prefs="user://week22_prefs_"+Guid.NewGuid().ToString("N")+".json";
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
    private async Task Cases(SceneTree tree)
    {
        var requests=new CommunityRequests();var bag=new InventoryModel(8);var npc=new NpcModel();var friends=new FriendshipModel();
        Check("TC-860",CommunityRequests.Count==3&&requests.Capture()==default);
        Check("TC-861",!requests.Accept(-1)&&!requests.Accept(3)&&requests.Preview(8,1,bag,npc,friends)==RequestResult.Unavailable);
        Check("TC-862",requests.Complete(0,1,bag,npc,friends,out int points)==RequestResult.NotAccepted&&points==0);
        int notifications=0;requests.Changed+=()=>notifications++;
        Check("TC-863",requests.Accept(0)&&requests.Status(0)==RequestStatus.Accepted&&notifications==1);
        Check("TC-864",!requests.Accept(0)&&notifications==1&&requests.Preview(0,1,bag,npc,friends)==RequestResult.MissingItems);
        bag.TryAdd(Item("moonroot"),1);
        Check("TC-865",requests.Complete(0,1,bag,npc,friends,out points)==RequestResult.MissingItems&&bag.Count("moonroot")==1&&npc.Coins==12&&friends.Get(FriendNpc.Elara)==default);
        bag.TryAdd(Item("moonroot"),2);
        bool coherent=false;bag.Changed+=()=>coherent=requests.Status(0)==RequestStatus.Completed&&npc.Coins==28&&friends.Get(FriendNpc.Elara).Points==6&&bag.Count("moonroot")==1;
        Check("TC-866",requests.Complete(0,1,bag,npc,friends,out points)==RequestResult.Success&&points==6&&coherent&&notifications==2);
        Check("TC-867",requests.Complete(0,2,bag,npc,friends,out points)==RequestResult.NotAccepted&&!requests.Accept(0)&&npc.Coins==28&&points==0);
        Check("TC-868",friends.Get(FriendNpc.Elara)==new FriendshipState(6,0,0,1)&&FriendshipModel.Valid(friends.Get(FriendNpc.Elara),1));
        Check("TC-869",friends.Talk(FriendNpc.Elara,1,out points)==FriendshipResult.Success&&points==2&&friends.Give(FriendNpc.Elara,1,bag,"moonroot",out points)==FriendshipResult.Success&&points==8);
        Check("TC-870",npc.Quest==FirstFlowStage.NotStarted&&friends.Get(FriendNpc.Garrick)==default&&requests.Status(1)==RequestStatus.Available);
        bag.TryAdd(Item("wood"),3);requests.Accept(1);
        npc.Restore(int.MaxValue,FirstFlowStage.NotStarted,0,new[]{Rune.Water,Rune.Moon,Rune.Leaf});
        Check("TC-871",requests.Complete(1,2,bag,npc,friends,out points)==RequestResult.CoinLimit&&bag.Count("wood")==3&&requests.Status(1)==RequestStatus.Accepted);
        npc.Restore(28,FirstFlowStage.NotStarted,0,new[]{Rune.Water,Rune.Moon,Rune.Leaf});
        friends.Restore(friends.Get(FriendNpc.Elara),new FriendshipState(99,1,1));
        Check("TC-872",requests.Complete(1,10,bag,npc,friends,out points)==RequestResult.Success&&points==1&&npc.Coins==37&&friends.Get(FriendNpc.Garrick).Points==100);
        requests.Accept(2);bag.TryAdd(Item("stone_fitting"),2);
        Check("TC-873",requests.Complete(2,10,bag,npc,friends,out points)==RequestResult.Success&&points==0&&npc.Coins==51&&bag.Count("stone_fitting")==0);
        Check("TC-874",CommunityRequests.Valid(requests.Capture(),friends.Get(FriendNpc.Elara),friends.Get(FriendNpc.Garrick)));
        Check("TC-875",!CommunityRequests.Valid(new RequestProgress((RequestStatus)8,0,0),default,default)&&!CommunityRequests.Valid(default,friends.Get(FriendNpc.Elara),default));
        Check("TC-876",!FriendshipModel.Valid(new FriendshipState(6,0,0,2),1)&&!FriendshipModel.Valid(new FriendshipState(0,0,0,1),1));
        var save=tree.Root.GetNode<SaveSession>("SaveSession");save.ActivePath=_path;
        var prefs=tree.Root.GetNode<PreferenceSession>("PreferenceSession");prefs.ActivePath=_prefs;prefs.TryCommit(PlayerPreferences.Defaults with{Language="vi"});
        var inv=tree.Root.GetNode<SessionInventory>("SessionInventory");var farm=tree.Root.GetNode<FarmingSession>("FarmingSession").Farm;var session=tree.Root.GetNode<NpcSession>("NpcSession");
        requests=session.Requests;friends=session.Friendship;npc=session.State;
        save.NewGame();tree.Root.GetNode<GameManager>("GameManager").StartGame();
        tree.ChangeSceneToFile(GreenwoodWorld.VillagePath);
        for(int i=0;i<240&&tree.CurrentScene?.SceneFilePath!=GreenwoodWorld.VillagePath;i++)await ToSignal(tree,SceneTree.SignalName.ProcessFrame);
        var village=(GreenhavenWorld)tree.CurrentScene;var player=village.GetNode<PlayerController>("Entities/Player");var hud=village.GetNode<RequestHud>("RequestHud");
        var board=village.Entities.GetNode<StaticBody2D>("CommunityBoard");
        var water=village.GetNode<TileMapLayer>("Environment/Water");
        Check("TC-877",board.GetNode<Sprite2D>("Sprite2D").Texture.GetSize()==new Vector2(40,40)&&board.GetNode<CollisionShape2D>("Collider").Shape!=null&&water.GetCellSourceId(water.LocalToMap(water.ToLocal(board.GlobalPosition)))==-1);
        Check("TC-878",!hud.Act(0)&&!hud.IsOpen);
        var alden=village.Entities.GetNode<StaticBody2D>("Alden");player.GlobalPosition=alden.GlobalPosition;
        Check("V65-alden",alden.GetNode<Sprite2D>("Sprite2D").Texture!=null&&village.TryInteract()&&hud.IsOpen);hud.Close();
        player.GlobalPosition=board.GlobalPosition+new Vector2(0,18);
        Check("TC-879",village.FindNearest(player.GlobalPosition)==board&&village.TryInteract()&&hud.IsOpen&&player.InputLocked);
        Check("V75-Alden-portrait-neutral",hud.GetNode<TextureRect>("Root/Panel/Portrait").Texture.ResourcePath==NpcDialoguePortrait.Path(FriendNpc.Alden));
        Check("TC-880",hud.GetNode<Label>("Root/Panel/Title").Text.Contains("Yêu cầu dân làng")&&!village.TryOpenFriendship()&&!village.TryEat()&&!village.TryInteract());
        double minute=farm.MinuteOfDay;village.GetNode<DayNightCycle>("DayNightCycle").Tick(10);Check("TC-881",farm.MinuteOfDay==minute);
        var action=hud.GetNode<Button>("Root/Panel/Action0");var detail=hud.GetNode<Label>("Root/Panel/Request0");
        Check("TC-882",action.Text=="Nhận yêu cầu"&&detail.Text.Contains("0/2"));
        action.EmitSignal(BaseButton.SignalName.Pressed);
        Check("TC-883",requests.Status(0)==RequestStatus.Accepted&&action.Disabled&&action.Text=="Thu thập thêm");
        inv.Chest.TryAdd(Item("moonroot"),2);
        Check("TC-884",action.Disabled&&!hud.Act(0)&&inv.Chest.Count("moonroot")==2);
        inv.Bag.TryAdd(Item("moonroot"),2);
        Check("TC-885",!action.Disabled&&detail.Text.Contains("2/2"));
        action.EmitSignal(BaseButton.SignalName.Pressed);
        Check("TC-886",requests.Status(0)==RequestStatus.Completed&&action.Disabled&&action.Text=="Đã giao"&&friends.Get(FriendNpc.Elara).Points==6);
        Check("V75-Alden-portrait-happy",hud.GetNode<TextureRect>("Root/Panel/Portrait").Texture.ResourcePath==NpcDialoguePortrait.Path(FriendNpc.Alden,DialogueExpression.Happy));
        Check("TC-887",hud.Act(1)&&requests.Status(1)==RequestStatus.Accepted&&npc.Coins==28&&inv.Bag.Count("moonroot")==0);
        prefs.TryCommit(prefs.Current with{Language="en"});
        Check("TC-888",hud.GetNode<Label>("Root/Panel/Title").Text.Contains("Community requests")&&action.Text=="Delivered");
        village._UnhandledInput(new InputEventKey{Keycode=Key.Escape,Pressed=true});
        Check("TC-889",!hud.IsOpen&&!player.InputLocked);
        farm.AdvanceDay();Check("TC-890",requests.Status(0)==RequestStatus.Completed&&requests.Status(1)==RequestStatus.Accepted);
        Check("TC-891",save.TrySave("greenhaven",out _)&&save.TryRead(out var snap,out _)&&snap.Requests==new RequestProgress(RequestStatus.Completed,RequestStatus.Accepted,RequestStatus.Available)&&snap.ElaraFriendship.LastRequestDay==1);
        string file=ProjectSettings.GlobalizePath(_path),original=File.ReadAllText(file);
        var json=JsonNode.Parse(original).AsObject();json["Requests"]["Garden"]=99;File.WriteAllText(file,json.ToJsonString());
        Check("TC-892",!save.TryRead(out _,out _));
        json["Requests"]["Garden"]=0;File.WriteAllText(file,json.ToJsonString());
        Check("TC-893",!save.TryRead(out _,out _));
        json.Remove("Requests");json.Remove("ElaraFriendship");json.Remove("GarrickFriendship");File.WriteAllText(file,json.ToJsonString());
        Check("TC-894",save.TryRead(out var old,out _)&&old.Requests==default&&old.ElaraFriendship==default);
        File.WriteAllText(file,original);save.NewGame();
        Check("TC-895",requests.Capture()==default&&friends.Get(FriendNpc.Elara)==default&&save.TryRead(out snap,out _)&&save.TryRestore(snap)&&requests.Status(0)==RequestStatus.Completed);
        Check("TC-896",requests.Status(1)==RequestStatus.Accepted&&friends.Get(FriendNpc.Elara).LastRequestDay==1&&npc.Coins==28);
        Check("TC-897",village.TryInteract()&&hud.IsOpen&&hud.GetNode<Button>("Root/Panel/Action0").Disabled&&!hud.Act(0));hud.Close();
        Check("TC-898",save.TrySave("greenhaven",out _)&&save.TryReadBackup(out var backup,out _)&&backup.Requests==new RequestProgress(RequestStatus.Completed,RequestStatus.Accepted,RequestStatus.Available));
    }
    private void Check(string id,bool pass){GD.Print(id+(pass?" PASS":" FAIL"));if(!pass)_failures++;}
}
