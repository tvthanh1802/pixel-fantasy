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

public partial class Week24MemoryTest : Node
{
    private int _failures;
    private readonly string _path="user://week24_"+Guid.NewGuid().ToString("N")+".json";
    private readonly string _prefs="user://week24_prefs_"+Guid.NewGuid().ToString("N")+".json";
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
        const MemoryClue f=MemoryClue.ForestInscription,m=MemoryClue.MineRecord;
        var model=new MemoryJournal();int events=0;model.Changed+=()=>events++;
        Check("TC-945",MemoryJournal.Count==2&&model.Capture()==default&&model.ReviewedCount==0);
        Check("TC-946",!model.Discover((MemoryClue)4)&&!model.Discover(f|m)&&!model.Interpret(f)&&events==0);
        Check("TC-947",model.Discover(m)&&model.Found(m)&&!model.Reviewed(m)&&events==1);
        Check("TC-948",!model.Discover(m)&&!model.Interpret(f)&&events==1);
        Check("TC-949",model.Interpret(m)&&model.ReviewedCount==1&&events==2);
        Check("TC-950",!model.Interpret(m)&&model.Discover(f)&&model.ReviewedCount==1&&events==3);
        Check("TC-951",model.Interpret(f)&&model.ReviewedCount==2&&MemoryJournal.Valid(model.Capture()));
        Check("TC-952",!MemoryJournal.Valid(new MemoryProgress(f,m))&&!MemoryJournal.Valid(new MemoryProgress((MemoryClue)4,0))&&!MemoryJournal.Valid(new MemoryProgress(f,(MemoryClue)4)));
        var save=tree.Root.GetNode<SaveSession>("SaveSession");save.ActivePath=_path;
        var prefs=tree.Root.GetNode<PreferenceSession>("PreferenceSession");prefs.ActivePath=_prefs;prefs.TryCommit(PlayerPreferences.Defaults with{Language="vi"});
        var farm=tree.Root.GetNode<FarmingSession>("FarmingSession").Farm;var scenes=tree.Root.GetNode<SceneManager>("SceneManager");var npc=tree.Root.GetNode<NpcSession>("NpcSession");
        model=npc.Memory;save.NewGame();tree.Root.GetNode<GameManager>("GameManager").StartGame();
        tree.ChangeSceneToFile(GreenwoodWorld.VillagePath);await Wait(tree,scenes,GreenwoodWorld.VillagePath);
        var village=(GreenhavenWorld)tree.CurrentScene;var player=village.Entities.GetNode<PlayerController>("Player");var tools=village.GetNode<AdventureHud>("AdventureHud");
        var panel=tools.GetNode<MemoryPanel>("MemoryPanel");var lyra=village.Entities.GetNode<StaticBody2D>("Lyra");var book=village.Entities.GetNode<Sprite2D>("ResearchJournal");
        var water=village.GetNode<TileMapLayer>("Environment/Water");
        Check("TC-953",lyra.GetNode<Sprite2D>("Sprite2D").Texture.GetSize()==new Vector2(32,32)&&lyra.GetNode<CollisionShape2D>("Collider").Shape!=null&&water.GetCellSourceId(water.LocalToMap(water.ToLocal(lyra.GlobalPosition)))==-1);
        Check("TC-954",!book.Visible&&!panel.TryInterpret(0)&&!tools.OpenLyra());
        tools._Input(new InputEventKey{Keycode=Key.J,Pressed=true});
        Check("TC-955",tools.IsOpen&&panel.Visible&&!panel.WithLyra&&player.InputLocked&&panel.GetNode<Label>("Title").Text=="NHẬT KÝ KÝ ỨC");
        Check("TC-956",panel.GetNode<Button>("Review0").Disabled&&!panel.TryInterpret(0)&&panel.GetNode<Label>("Evidence0").Text.Contains("Greenwood"));
        double minute=farm.MinuteOfDay;village.GetNode<DayNightCycle>("DayNightCycle").Tick(10);Check("TC-957",farm.MinuteOfDay==minute&&!village.TryInteract()&&!tools.OpenJournal());
        tools._Input(new InputEventKey{Keycode=Key.J,Pressed=true});Check("TC-958",!tools.IsOpen&&!panel.Visible&&!player.InputLocked);
        player.GlobalPosition=lyra.GlobalPosition+new Vector2(0,15);
        Check("TC-959",village.TryInteract()&&panel.WithLyra&&panel.GetNode<Label>("Title").Text.Contains("Nghiên cứu"));
        Check("V75-Lyra-portrait-curious",panel.GetNode<TextureRect>("Portrait").Texture.ResourcePath==NpcDialoguePortrait.Path(FriendNpc.Lyra,DialogueExpression.Curious));
        Check("TC-960",!panel.TryInterpret(0)&&panel.GetNode<Button>("Review0").Disabled&&!book.Visible);tools.Close();
        player.GlobalPosition=village.Entities.GetNode<Node2D>("MineGate").GlobalPosition;Check("TC-961",village.TryInteract());await Wait(tree,scenes,AncientMineWorld.Path);
        var mine=(AncientMineWorld)tree.CurrentScene;player=mine.Entities.GetNode<PlayerController>("Player");tools=mine.GetNode<AdventureHud>("AdventureHud");panel=tools.GetNode<MemoryPanel>("MemoryPanel");
        var tablet=mine.Entities.GetNode<MemoryTablet>("MineTablet");var floor=mine.GetNode<TileMapLayer>("Ground");
        Check("TC-962",tablet.Clue==m&&floor.GetCellSourceId(floor.LocalToMap(floor.ToLocal(tablet.GlobalPosition)))>=0);
        player.GlobalPosition=tablet.GlobalPosition;Check("TC-963",mine.TryInteract()&&model.Found(m)&&!model.Found(f)&&npc.State.Quest==FirstFlowStage.NotStarted);
        Check("TC-964",!mine.TryInteract()&&tablet.Prompt().Contains("đã ghi"));
        Check("TC-965",tools.OpenMemory()&&panel.GetNode<Label>("Clue1").Text.Contains("Mạng lưới ngủ yên")&&panel.GetNode<Label>("Evidence1").Text.Contains("Chưa được giải nghĩa"));
        Check("TC-966",!panel.TryInterpret(1)&&panel.GetNode<Button>("Review1").Disabled&&!tools.OpenLyra());tools.Close();
        Check("TC-967",save.TrySave("ancientmine",out _)&&save.TryRead(out var snap,out _)&&snap.Memories==new MemoryProgress(m,0));
        string file=ProjectSettings.GlobalizePath(_path),original=File.ReadAllText(file);
        var json=JsonNode.Parse(original).AsObject();json["Memories"]["Interpreted"]=1;File.WriteAllText(file,json.ToJsonString());
        Check("TC-968",!save.TryRead(out _,out _));json.Remove("Memories");File.WriteAllText(file,json.ToJsonString());
        Check("TC-969",save.TryRead(out var legacy,out _)&&legacy.Memories==default);File.WriteAllText(file,original);
        player.GlobalPosition=mine.Entities.GetNode<Node2D>("VillageExit").GlobalPosition;Check("TC-970",mine.TryInteract());await Wait(tree,scenes,GreenwoodWorld.VillagePath);
        village=(GreenhavenWorld)tree.CurrentScene;player=village.Entities.GetNode<PlayerController>("Player");tools=village.GetNode<AdventureHud>("AdventureHud");panel=tools.GetNode<MemoryPanel>("MemoryPanel");book=village.Entities.GetNode<Sprite2D>("ResearchJournal");
        player.GlobalPosition=village.Entities.GetNode<Node2D>("Lyra").GlobalPosition;
        Check("TC-971",village.TryInteract()&&panel.WithLyra&&!panel.GetNode<Button>("Review1").Disabled&&!book.Visible);
        panel.GetNode<Button>("Review1").EmitSignal(BaseButton.SignalName.Pressed);
        Check("TC-972",model.Reviewed(m)&&book.Visible&&panel.GetNode<Label>("Evidence1").Text.Contains("chủ động ngừng"));
        Check("V75-Lyra-portrait-happy",panel.GetNode<TextureRect>("Portrait").Texture.ResourcePath==NpcDialoguePortrait.Path(FriendNpc.Lyra,DialogueExpression.Happy));
        Check("TC-973",!panel.TryInterpret(1)&&panel.GetNode<Button>("Review1").Disabled&&npc.State.Coins==NpcModel.StarterCoins);tools.Close();
        player.GlobalPosition=village.Entities.GetNode<Node2D>("ForestGate").GlobalPosition;Check("TC-974",village.TryInteract());await Wait(tree,scenes,GreenwoodWorld.Path);
        var forest=(GreenwoodWorld)tree.CurrentScene;player=forest.Entities.GetNode<PlayerController>("Player");tablet=forest.Entities.GetNode<MemoryTablet>("ForestTablet");
        water=forest.GetNode<TileMapLayer>("Water");Check("TC-975",tablet.Clue==f&&water.GetCellSourceId(water.LocalToMap(water.ToLocal(tablet.GlobalPosition)))==-1);
        player.GlobalPosition=tablet.GlobalPosition;Check("TC-976",forest.TryInteract()&&model.Found(f)&&model.Reviewed(m));
        player.GlobalPosition=forest.Entities.GetNode<Node2D>("VillageExit").GlobalPosition;Check("TC-977",forest.TryInteract());await Wait(tree,scenes,GreenwoodWorld.VillagePath);
        village=(GreenhavenWorld)tree.CurrentScene;player=village.Entities.GetNode<PlayerController>("Player");tools=village.GetNode<AdventureHud>("AdventureHud");panel=tools.GetNode<MemoryPanel>("MemoryPanel");book=village.Entities.GetNode<Sprite2D>("ResearchJournal");
        prefs.TryCommit(prefs.Current with{Language="en"});player.GlobalPosition=village.Entities.GetNode<Node2D>("Lyra").GlobalPosition;
        Check("TC-978",village.TryInteract()&&panel.GetNode<Label>("Title").Text=="LYRA  /  Research"&&panel.TryInterpret(0)&&model.ReviewedCount==2);
        Check("TC-979",panel.GetNode<Label>("Evidence0").Text.Contains("Worldheart")&&npc.State.Quest==FirstFlowStage.NotStarted);tools.Close();
        Check("TC-980",save.TrySave("greenhaven",out _)&&save.TryReadBackup(out var backup,out _)&&backup.Memories==new MemoryProgress(m,0));
        save.NewGame();Check("TC-981",model.Capture()==default&&!book.Visible);
        Check("TC-982",save.TryRead(out snap,out _)&&save.TryRestore(snap)&&model.ReviewedCount==2&&book.Visible);
        Check("TC-983",tools.OpenMemory()&&panel.GetNode<Button>("Review0").Disabled&&panel.GetNode<Label>("Clue0").Text.Contains("The local channels"));tools.Close();
    }
    private void Check(string id,bool pass){GD.Print(id+(pass?" PASS":" FAIL"));if(!pass)_failures++;}
}
