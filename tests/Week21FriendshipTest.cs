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

public partial class Week21FriendshipTest : Node
{
    private int _failures;
    private readonly string _path="user://week21_"+Guid.NewGuid().ToString("N")+".json";
    private readonly string _prefs="user://week21_prefs_"+Guid.NewGuid().ToString("N")+".json";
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
        var path=VillageRoute.Find(new Vector2(80,80),new Vector2(112,80),(a,b)=>!(b.X==96&&b.Y==80));
        Check("V75-route-detour",path.Count>0&&path.Any(p=>p.Y!=80)&&path.Last()==new Vector2(112,80));
        var extra=new FriendshipModel();var gifts=new InventoryModel(8);gifts.TryAdd(Item("stone"),2);
        Check("V75-Lyra",extra.Talk(FriendNpc.Lyra,1,out _) == FriendshipResult.Success&&extra.Give(FriendNpc.Lyra,1,gifts,"stone",out _)==FriendshipResult.Success&&extra.Give(FriendNpc.Lyra,1,gifts,"stone",out _)==FriendshipResult.AlreadyToday);
        Check("V75-Alden",extra.Talk(FriendNpc.Alden,1,out _)==FriendshipResult.Success&&extra.Get(FriendNpc.Alden).Points==2);
        Check("V75-mask",PersonalQuests.Valid(15)&&!PersonalQuests.Valid(16));
        Check("V75-route-unreachable",VillageRoute.Find(new Vector2(80,80),new Vector2(112,80),(a,b)=>false).Count==0);
        Check("V75-route-direct-goal",VillageRoute.Find(new Vector2(80,80),new Vector2(88,80),(a,b)=>true).Last()==new Vector2(88,80));
        var approach=VillageRoute.Find(new Vector2(80,80),new Vector2(112,80),(a,b)=>b!=new Vector2(112,80),new Rect2I(0,0,144,144),20);
        Check("V75-route-obstructed-station",approach.Count>0&&approach.Last()!=new Vector2(112,80)&&approach.Last().DistanceTo(new Vector2(112,80))<=20);
        Check("V75-route-obstructed-beyond-reach",VillageRoute.Find(new Vector2(80,80),new Vector2(112,80),(a,b)=>b.X<90,new Rect2I(0,0,144,144),20).Count==0);
        Check("V75-route-bounds",VillageRoute.Find(new Vector2(80,80),new Vector2(160,80),(a,b)=>true,new Rect2I(0,0,144,144)).Count==0);
        Check("V75-invalid-birthday",!FriendshipModel.IsBirthday((FriendNpc)99,new FarmingModel()));
        Check("V75-scenes",FirstFlowIllustration.Scene(FirstFlowStage.NotStarted,false,false,GuideFlags.None)==1
            &&FirstFlowIllustration.Scene(FirstFlowStage.NotStarted,false,false,GuideFlags.Water)==2
            &&FirstFlowIllustration.Scene(FirstFlowStage.InvestigateGreenwood,true,false,GuideFlags.Water)==3
            &&FirstFlowIllustration.Scene(FirstFlowStage.ChannelDiscovered,true,false,GuideFlags.Water)==4
            &&FirstFlowIllustration.Scene(FirstFlowStage.FlowRestored,false,false,GuideFlags.Water)==5
            &&FirstFlowIllustration.Scene(FirstFlowStage.RewardClaimed,false,true,GuideFlags.Water)==6);
        Check("V75-portrait-event",NpcDialoguePortrait.ElaraExpression(FirstFlowStage.FlowRestored,false)==DialogueExpression.Happy
            &&NpcDialoguePortrait.ElaraExpression(FirstFlowStage.NotStarted,false)==DialogueExpression.Concerned
            &&NpcDialoguePortrait.ElaraExpression(FirstFlowStage.ChannelDiscovered,false)==DialogueExpression.Curious
            &&NpcDialoguePortrait.ElaraExpression(FirstFlowStage.RewardClaimed,true)==DialogueExpression.Neutral);
        foreach(FriendNpc npc in Enum.GetValues<FriendNpc>())
        {
            var neutral=NpcDialoguePortrait.Load(npc,DialogueExpression.Neutral);
            var happy=NpcDialoguePortrait.Load(npc,DialogueExpression.Happy);
            int size=npc is FriendNpc.Elara or FriendNpc.Garrick?96:64;
            string neutralPath=NpcDialoguePortrait.Path(npc);
            Check("V75-portrait-AI00-"+npc,neutral!=null&&happy!=null&&neutral.GetSize()==new Vector2(size,size)
                &&happy.GetSize()==new Vector2(size,size)&&neutral.ResourcePath==neutralPath
                &&happy.ResourcePath==NpcDialoguePortrait.Path(npc,DialogueExpression.Happy)&&neutral.ResourcePath!=happy.ResourcePath);

            string concernedPath=NpcDialoguePortrait.Path(npc,DialogueExpression.Concerned);
            var concerned=NpcDialoguePortrait.Load(npc,DialogueExpression.Concerned);
            Check("V75-portrait-concerned-"+npc,concerned!=null
                &&concernedPath.EndsWith("/production_concerned.png",StringComparison.Ordinal)
                &&concerned.ResourcePath==concernedPath&&concerned.GetSize()==new Vector2(size,size));

            string curiousPath=NpcDialoguePortrait.Path(npc,DialogueExpression.Curious);
            var curious=NpcDialoguePortrait.Load(npc,DialogueExpression.Curious);
            Check("V75-portrait-curious-"+npc,curious!=null
                &&curiousPath.EndsWith("/production_curious.png",StringComparison.Ordinal)
                &&curious.ResourcePath==curiousPath&&curious.GetSize()==new Vector2(size,size));

            Check("V75-portrait-fallback-concerned-"+npc,
                NpcDialoguePortrait.ResolvePath(npc,DialogueExpression.Concerned,candidate=>candidate==neutralPath)==neutralPath);
            Check("V75-portrait-fallback-curious-"+npc,
                NpcDialoguePortrait.ResolvePath(npc,DialogueExpression.Curious,candidate=>candidate==neutralPath)==neutralPath);
            Check("V75-portrait-fallback-no-assets-"+npc,
                NpcDialoguePortrait.ResolvePath(npc,DialogueExpression.Curious,_=>false)==neutralPath);

            Check("TC-V75-load-null-"+npc,
                NpcDialoguePortrait.Load(npc,DialogueExpression.Curious,_=>null)==null);

            Check("TC-V75-load-concerned-fallback-"+npc,
                neutral!=null &&
                NpcDialoguePortrait.Load(npc,DialogueExpression.Concerned,
                    path=>path==neutralPath?neutral:null)==neutral);

            Check("TC-V75-load-curious-fallback-"+npc,
                neutral!=null &&
                NpcDialoguePortrait.Load(npc,DialogueExpression.Curious,
                    path=>path==neutralPath?neutral:null)==neutral);

        }
        Check("V75-wood-illustration",FirstFlowIllustration.WoodScene(false)==7&&FirstFlowIllustration.WoodScene(true)==8);
        for(int i=1;i<=8;i++)
            Check("V75-illustration-"+i,GD.Load<Texture2D>(FirstFlowIllustration.Path(i)) is Texture2D art&&art.GetWidth()==640&&art.GetHeight()==360);
        var personalSession=new NpcSession();
        try
        {
            var personalBag=new InventoryModel(12);
            foreach(FriendNpc npc in Enum.GetValues<FriendNpc>())
            {
                var spec=PersonalQuests.Spec(npc);
                personalBag.TryAdd(Item(spec.Item),spec.Quantity);
                for(int day=1;day<=5;day++)personalSession.Friendship.Talk(npc,day,out _);
                Check("V75-personal-before-flow-"+npc,!personalSession.PersonalQuests.CanDeliver(npc,personalSession,personalBag));
            }
            personalSession.State.Restore(12,FirstFlowStage.FlowRestored,1,new[]{Rune.Leaf,Rune.Water,Rune.Moon});
            Check("V75-personal-lyra-gate",!personalSession.PersonalQuests.CanDeliver(FriendNpc.Lyra,personalSession,personalBag));
            personalSession.Mistwood.Restore(new MistwoodProgress(true,7,0,0,true,true));
            foreach(FriendNpc npc in Enum.GetValues<FriendNpc>())
            {
                var spec=PersonalQuests.Spec(npc);int coins=personalSession.State.Coins,quantity=personalBag.Count(spec.Item);
                Check("V75-personal-deliver-"+npc,personalSession.PersonalQuests.Deliver(npc,personalSession,personalBag)
                    &&personalSession.State.Coins==coins+10&&personalBag.Count(spec.Item)==quantity-spec.Quantity);
                Check("V75-personal-once-"+npc,!personalSession.PersonalQuests.Deliver(npc,personalSession,personalBag)
                    &&personalSession.State.Coins==coins+10);
            }
            Check("V75-personal-mask-all",personalSession.PersonalQuests.Mask==15);
            var restored=new PersonalQuests();restored.Restore(personalSession.PersonalQuests.Mask);
            Check("V75-personal-restored-mask",Enum.GetValues<FriendNpc>().All(restored.Complete));
        }
        finally { personalSession.Free(); }
        const FriendNpc e=FriendNpc.Elara,g=FriendNpc.Garrick;
        var model=new FriendshipModel();var bag=new InventoryModel(8);
        bag.TryAdd(Item("moonroot"),3);bag.TryAdd(Item("sunberry"),2);bag.TryAdd(Item("wood"),3);bag.TryAdd(Item("stone_fitting"),2);
        int events=0;model.Changed+=()=>events++;
        Check("TC-814",model.Get(e)==default&&model.Get(g)==default&&FriendshipModel.Rank(0)=="Acquaintance");
        Check("TC-815",model.PreviewTalk(e,1)==FriendshipResult.Success&&events==0);
        Check("TC-816",model.Talk((FriendNpc)99,1,out int n)==FriendshipResult.Unavailable&&n==0&&model.Talk(e,0,out n)==FriendshipResult.Unavailable);
        Check("TC-817",model.Talk(e,1,out n)==FriendshipResult.Success&&n==2&&model.Get(e)==new FriendshipState(2,1,0)&&events==1);
        Check("TC-818",model.Talk(e,1,out n)==FriendshipResult.AlreadyToday&&n==0&&events==1);
        Check("TC-819",model.Talk(g,1,out n)==FriendshipResult.Success&&model.Get(g).Points==2);
        Check("TC-820",model.PreviewGift(e,1,bag,"wood")==FriendshipResult.Unavailable&&bag.Count("wood")==3);
        Check("TC-821",model.PreviewGift(e,1,bag,"frostbloom")==FriendshipResult.MissingGift);
        bool coherent=false;bag.Changed+=()=>coherent=model.Get(e).LastGiftDay==1&&bag.Count("sunberry")==1;
        Check("TC-822",model.Give(e,1,bag,"sunberry",out n)==FriendshipResult.Success&&n==12&&model.Get(e).Points==14&&coherent);
        Check("TC-823",model.Give(e,1,bag,"moonroot",out n)==FriendshipResult.AlreadyToday&&bag.Count("moonroot")==3&&n==0);
        Check("TC-824",model.Give(g,1,bag,"wood",out n)==FriendshipResult.Success&&n==4&&model.Get(g).Points==6&&bag.Count("wood")==2);
        Check("TC-825",model.Give(e,2,bag,"moonroot",out n)==FriendshipResult.Success&&n==8&&model.Get(e).Points==22&&FriendshipModel.Rank(22)=="Friend");
        Check("TC-826",model.Talk(e,2,out n)==FriendshipResult.Success&&model.Get(e).Points==24);
        Check("TC-827",model.Give(g,2,bag,"stone_fitting",out n)==FriendshipResult.Success&&n==12&&model.Get(g).Points==18);
        Check("TC-828",FriendshipModel.Dialogue(e,0)!=FriendshipModel.Dialogue(e,20)&&FriendshipModel.Dialogue(g,20)!=FriendshipModel.Dialogue(g,50));
        Check("TC-829",FriendshipModel.Rank(49)=="Friend"&&FriendshipModel.Rank(50)=="Trusted friend"&&FriendshipModel.Rank(80)=="Close friend");
        model.Restore(new FriendshipState(99,2,2),default);
        Check("TC-830",model.Give(e,3,bag,"sunberry",out n)==FriendshipResult.Success&&n==1&&model.Get(e).Points==100);
        int left=bag.Count("moonroot");Check("TC-831",model.Give(e,4,bag,"moonroot",out n)==FriendshipResult.MaxFriendship&&bag.Count("moonroot")==left&&n==0);
        Check("TC-832",model.Talk(e,4,out n)==FriendshipResult.MaxFriendship&&model.Get(e).Points==100);
        Check("TC-833",FriendshipModel.Valid(default,1)&&FriendshipModel.Valid(new FriendshipState(10,1,1),1));
        Check("TC-834",!FriendshipModel.Valid(new FriendshipState(101,1,1),1)&&!FriendshipModel.Valid(new FriendshipState(10,2,1),1)&&!FriendshipModel.Valid(new FriendshipState(0,1,0),1));
        Check("TC-835",!FriendshipModel.Valid(new FriendshipState(2,0,0),1)&&!FriendshipModel.Valid(new FriendshipState(10,-1,1),1));
        Check("TC-836",InputMap.HasAction(InputActions.Friendship)&&InputMap.ActionGetEvents(InputActions.Friendship).OfType<InputEventKey>().Any(x=>x.PhysicalKeycode==Key.G));
        var save=tree.Root.GetNode<SaveSession>("SaveSession");save.ActivePath=_path;
        var prefs=tree.Root.GetNode<PreferenceSession>("PreferenceSession");prefs.ActivePath=_prefs;prefs.TryCommit(PlayerPreferences.Defaults with{Language="vi"});
        string[] mistKeys={"Survey and awaken the grove","Mistbloom garden restored","E  Deliver Mistwood survey",
            "E  Awaken Canopy","E  Awaken Root","E  Awaken Seed","Survey delivered! +15 coins · Mistbloom vase unlocked",
            "Echo stone recorded","E  Record echo stone","E  Gather Mistleaf","Mistleaf regrows tomorrow",
            "E  Brew Mistleaf tea (2 leaves)","Brewed Mistleaf tea","Need 2 Mistleaf","Frostlands pass opened",
            "E  Repair Frostlands pass (2 Mistleaf + 3 stone)","Need 2 Mistleaf and 3 stone","E  Enter Frostlands",
            "E  Enter Mistwood","E  Repair trail (2 wood + 1 stone)","Mistwood trail repaired","Need 2 wood and 1 stone","Restore the flow and chart the route"};
        foreach(string key in mistKeys)Check("V75-vi-"+key,LocaleText.T(key)!=key);
        var inv=tree.Root.GetNode<SessionInventory>("SessionInventory");var scenes=tree.Root.GetNode<SceneManager>("SceneManager");
        var farm=tree.Root.GetNode<FarmingSession>("FarmingSession").Farm;
        model=tree.Root.GetNode<NpcSession>("NpcSession").Friendship;
        save.NewGame();tree.Root.GetNode<GameManager>("GameManager").StartGame();
        tree.ChangeSceneToFile(GreenwoodWorld.VillagePath);await Wait(tree,scenes,GreenwoodWorld.VillagePath);
        var village=(GreenhavenWorld)tree.CurrentScene;var player=village.GetNode<PlayerController>("Entities/Player");var hud=village.GetNode<FriendshipHud>("FriendshipHud");
        player.GlobalPosition=new Vector2(320,180);
        await ToSignal(tree,SceneTree.SignalName.PhysicsFrame);
        var schedules=new (string Name,Vector2[] Goals)[]
        {
            ("Elara",new[]{new Vector2(408,112),new Vector2(432,108),new Vector2(416,110),new Vector2(286,128)}),
            ("Garrick",new[]{new Vector2(380,273),new Vector2(392,273),new Vector2(380,261),new Vector2(310,128)}),
            ("Lyra",new[]{new Vector2(480,205),new Vector2(468,205),new Vector2(480,217),new Vector2(334,128)}),
            ("Alden",new[]{new Vector2(338,148),new Vector2(358,148),new Vector2(326,140),new Vector2(338,111)})
        };
        foreach(var schedule in schedules)
        {
            var body=village.Entities.GetNode<StaticBody2D>(schedule.Name);
            foreach(var goal in schedule.Goals)
            {
                var start=body.Position;
                var route=village.PlanNpcRoute(body,start,goal);
                bool valid=route.Count>0&&route.Last().DistanceTo(goal)<=VillageRoute.StationApproachRadius;
                foreach(var point in route){valid&=village.NpcEdgeClear(body,start,point);start=point;}
                Check("V75-map-route-"+schedule.Name+"-"+goal,valid);
            }
        }
        Check("TC-837",hud.TryTalk()==FriendshipResult.Unavailable&&hud.TryGift(0)==FriendshipResult.Unavailable);
        player.GlobalPosition=new Vector2(320,180);
        Check("TC-838",village.TryOpenFriendship()&&hud.IsOpen&&hud.Target==null&&player.InputLocked);
        Check("TC-839",!hud.GetNode<Button>("Root/Panel/Chat").Visible&&hud.TryGift(0)==FriendshipResult.Unavailable);
        Check("TC-840",!village.TryInteract()&&!village.TryEat()&&!village.GetNode<AdventureHud>("AdventureHud").OpenJournal());
        double minute=farm.MinuteOfDay;village.GetNode<DayNightCycle>("DayNightCycle").Tick(10);Check("TC-841",farm.MinuteOfDay==minute);
        village._UnhandledInput(new InputEventAction{Action=InputActions.Friendship,Pressed=true});Check("TC-842",!hud.IsOpen&&!player.InputLocked);
        player.GlobalPosition=village.Entities.GetNode<Node2D>("Elara").GlobalPosition;
        village._UnhandledInput(new InputEventAction{Action=InputActions.Friendship,Pressed=true});
        Check("TC-843",hud.IsOpen&&hud.Target==e&&hud.GetNode<Label>("Root/Panel/Title").Text.Contains("Tình bạn"));
        Check("V75-birthday-provisional-label",hud.GetNode<Label>("Root/Panel/Garrick").Text.Contains("tạm thời"));
        var chat=hud.GetNode<Button>("Root/Panel/Chat");var gift=hud.GetNode<Button>("Root/Panel/Gift1");
        Check("TC-844",!chat.Disabled&&gift.Disabled&&gift.Text.Contains("Nhật Dương"));
        chat.EmitSignal(BaseButton.SignalName.Pressed);
        Check("TC-845",model.Get(e).Points==2&&chat.Disabled&&hud.GetNode<Label>("Root/Panel/Elara").Text.Contains("2/100"));
        inv.Bag.TryAdd(Item("sunberry"),2);gift.EmitSignal(BaseButton.SignalName.Pressed);
        Check("TC-846",model.Get(e).Points==14&&inv.Bag.Count("sunberry")==1&&gift.Disabled);
        Check("TC-847",hud.TryGift(1)==FriendshipResult.AlreadyToday&&inv.Bag.Count("sunberry")==1);
        prefs.TryCommit(prefs.Current with{Language="en"});
        Check("V75-friendship-shared-portrait",hud.GetNode<TextureRect>("Root/Panel/ElaraPortrait").Texture.ResourcePath==NpcDialoguePortrait.Path(e,DialogueExpression.Happy));
        Check("TC-848",hud.GetNode<Label>("Root/Panel/Title").Text.Contains("Friendship")&&gift.Text.Contains("Sunberry"));
        hud.Close();player.GlobalPosition=village.Entities.GetNode<Node2D>("Garrick").GlobalPosition;
        Check("TC-849",village.TryOpenFriendship()&&hud.Target==g&&model.Get(g)==default);
        inv.Bag.TryAdd(Item("stone_fitting"),1);
        Check("TC-850",hud.TryGift(2)==FriendshipResult.Success&&model.Get(g).Points==12&&model.Get(e).Points==14);
        hud.Close();Check("TC-851",village.TryInteract()&&village.GetNode<CraftingHud>("CraftingHud").IsOpen);
        Check("V75-shop-shared-portrait",village.GetNode<CraftingHud>("CraftingHud").GetNode<TextureRect>("Root/Panel/Portrait").Texture.ResourcePath==NpcDialoguePortrait.Path(g));
        village.GetNode<CraftingHud>("CraftingHud").Close();
        Check("TC-852",save.TrySave("greenhaven",out _)&&save.TryRead(out var snap,out _)&&snap.ElaraFriendship.Points==14&&snap.GarrickFriendship.Points==12);
        string file=ProjectSettings.GlobalizePath(_path);string original=File.ReadAllText(file);
        var json=JsonNode.Parse(original).AsObject();json["ElaraFriendship"]["LastGiftDay"]=99;File.WriteAllText(file,json.ToJsonString());
        Check("TC-853",!save.TryRead(out _,out _));
        json.Remove("ElaraFriendship");json.Remove("GarrickFriendship");File.WriteAllText(file,json.ToJsonString());
        Check("TC-854",save.TryRead(out var old,out _)&&old.ElaraFriendship==default&&old.GarrickFriendship==default);
        File.WriteAllText(file,original);save.NewGame();
        Check("TC-855",model.Get(e)==default&&model.Get(g)==default&&save.TryRead(out snap,out _)&&save.TryRestore(snap)&&model.Get(g).Points==12&&model.Get(e).LastGiftDay==1);
        farm.AdvanceDay();player.GlobalPosition=village.Entities.GetNode<Node2D>("Elara").GlobalPosition;village.TryOpenFriendship();
        Check("TC-856",hud.Target==e&&hud.TryGift(1)==FriendshipResult.Success&&model.Get(e).Points==26&&hud.GetNode<Label>("Root/Panel/Elara").Text.Contains("Friend"));
        hud.Close();
        Check("TC-857",save.TrySave("greenhaven",out _)&&save.TryReadBackup(out var backup,out _)&&backup.ElaraFriendship.Points==14);
    }
    private async Task Wait(SceneTree tree,SceneManager scenes,string path)
    {
        for(int i=0;i<240;i++){await ToSignal(tree,SceneTree.SignalName.ProcessFrame);if(tree.CurrentScene?.SceneFilePath==path&&!scenes.IsTransitioning)return;}
        throw new Exception("Scene transition timed out: "+path);
    }
    private void Check(string id,bool pass){GD.Print(id+(pass?" PASS":" FAIL"));if(!pass)_failures++;}
}
