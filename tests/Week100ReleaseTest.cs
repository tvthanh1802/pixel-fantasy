using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using PixelFantasy.Core;
using PixelFantasy.Player;
using PixelFantasy.Systems;
using PixelFantasy.UI;
using PixelFantasy.World;

namespace PixelFantasy.Tests;

public partial class Week100ReleaseTest : Node
{
    private int _failures,_number=1713;
    private readonly string _path="user://week100_"+Guid.NewGuid().ToString("N")+".json";
    public override void _Ready(){ProcessMode=ProcessModeEnum.Always;CallDeferred(MethodName.Run);}
    private async void Run()
    {
        var tree=GetTree();
        try{if(tree.CurrentScene==this)tree.CurrentScene=null;await Cases(tree);}
        catch(Exception ex){_failures++;GD.PushError(ex.ToString());}
        finally
        {
            File.Delete(ProjectSettings.GlobalizePath(_path));
            File.Delete(ProjectSettings.GlobalizePath(_path+".save"));
            if(tree.Paused)tree.Root.GetNode<GameManager>("GameManager").ResumeGame();
            if(tree.CurrentScene is Node current&&current!=this)
            {
                tree.CurrentScene=null;current.QueueFree();
                await ToSignal(tree,SceneTree.SignalName.ProcessFrame);
                await ToSignal(tree,SceneTree.SignalName.ProcessFrame);
            }
            GC.Collect();GC.WaitForPendingFinalizers();GC.Collect();
            await ToSignal(tree,SceneTree.SignalName.ProcessFrame);
            tree.Quit(_failures==0?0:1);
        }
    }
    private void Check(bool ok,string subject)
    {
        GD.Print($"TC-{++_number}: {(ok?"PASS":"FAIL")} {subject}");
        if(!ok)_failures++;
    }
    private static ItemDefinition Item(string id)=>GD.Load<ItemDefinition>($"res://resources/items/{id}.tres");
    private async Task Wait(SceneTree tree,string path)
    {
        for(int i=0;i<240;i++){await ToSignal(tree,SceneTree.SignalName.ProcessFrame);if(tree.CurrentScene?.SceneFilePath==path)return;}
        throw new Exception("Scene timed out: "+path);
    }
    private async Task Cases(SceneTree tree)
    {
        // All five outfits have independently authored diagonal sprite regions.
        foreach(string outfit in ProfileSession.Outfits)
        {
            var frames=ProfileSession.Frames(outfit);
            bool valid=frames.GetAnimationNames().Length==16;
            foreach(string mode in new[]{"idle","walk"})
            foreach(string direction in new[]{"up_left","up_right","down_left","down_right"})
            {
                string name=mode+"_"+direction;
                valid&=frames.HasAnimation(name)&&frames.GetFrameCount(name)==4;
                for(int i=0;i<4;i++)
                {
                    var tex=frames.GetFrameTexture(name,i) as AtlasTexture;
                    valid&=tex!=null&&tex.Region.Position.Y>=256&&tex.GetSize()==new Vector2(32,32)&&tex.GetImage().GetPixel(0,0).A==0;
                }
            }
            Check(valid,"eight-direction "+outfit);
        }
        Check(PlayerAnimation.ResolveAnimation(new Vector2(1,1),true)=="walk_down_right","SE");
        Check(PlayerAnimation.ResolveAnimation(new Vector2(-1,1),true)=="walk_down_left","SW");
        Check(PlayerAnimation.ResolveAnimation(new Vector2(1,-1),false)=="idle_up_right","NE idle");
        Check(PlayerAnimation.ResolveAnimation(new Vector2(-1,-1),false)=="idle_up_left","NW idle");
        Check(PlayerAnimation.ResolveAnimation(new Vector2(.1f,1),true)=="walk_down","axis stability");
        var wood=Item("wood");var stone=Item("stone");
        var a=new InventoryModel(4);var b=new InventoryModel(4);
        a.TryAdd(wood,110);b.TryAdd(stone,3);b.TryAdd(wood,95);
        int ac=0,bc=0;a.Changed+=()=>ac++;b.Changed+=()=>bc++;
        Check(!a.TryMoveToSlot(-1,b,0)&&!a.TryMoveToSlot(0,b,4)&&ac==0&&bc==0,"invalid drop atomic");
        Check(!a.TryMoveToSlot(0,a,0)&&ac==0,"same slot rejected");
        Check(a.TryMoveToSlot(1,b,1)&&b.GetSlot(1)?.Quantity==99&&a.GetSlot(1)?.Quantity==7&&ac==1&&bc==1,"bounded merge");
        Check(!a.TryMoveToSlot(1,b,1)&&ac==1&&bc==1,"full stack unchanged");
        Check(a.TryMoveToSlot(1,b,0)&&a.GetSlot(1)?.Item.Id=="stone"&&b.GetSlot(0)?.Quantity==7&&a.Count("wood")+b.Count("wood")==205,"cross swap");
        Check(a.TryMoveToSlot(1,a,3)&&a.GetSlot(1)==null&&a.GetSlot(3)?.Quantity==3&&ac==3&&bc==2,"same bag move");
        Check(a.TryMoveToSlot(0,b,2)&&a.GetSlot(0)==null&&b.GetSlot(2)?.Quantity==99,"empty chest slot");
        Check(a.Sort(1)&&a.GetSlot(1)?.Item.Id=="stone","sort remains valid");
        var prefs=tree.Root.GetNode<PreferenceSession>("PreferenceSession");prefs.ActivePath=_path;
        Check(prefs.TryCommit(PlayerPreferences.Defaults with{TouchControls=true})&&prefs.Load()&&prefs.Current.TouchControls,"new setting round-trip");
        File.WriteAllText(ProjectSettings.GlobalizePath(_path),"{\"Schema\":4,\"MasterVolume\":80,\"ReducedMotion\":false,\"LargeDialogue\":false,\"HighContrastMap\":false,\"SfxVolume\":70,\"AmbienceVolume\":45,\"Language\":\"en\",\"DisplayScale\":3}");
        Check(prefs.Load()&&!prefs.Current.TouchControls,"schema 4 compatible");
        var save=tree.Root.GetNode<SaveSession>("SaveSession");save.ActivePath=_path+".save";save.NewGame();
        var game=tree.Root.GetNode<GameManager>("GameManager");game.StartGame();
        tree.ChangeSceneToFile(GreenwoodWorld.VillagePath);await Wait(tree,GreenwoodWorld.VillagePath);
        var world=(GreenhavenWorld)tree.CurrentScene;var player=world.Entities.GetNode<PlayerController>("Player");
        var inv=tree.Root.GetNode<SessionInventory>("SessionInventory");var hud=world.GetNode<InventoryHud>("InventoryHud");
        var pad=hud.GetNode<MovementPad>("HUD/MovementPad");
        Check(!pad.Visible&&player.TouchDirection==Vector2.Zero,"pad opt-in");
        var adventure=world.GetNode<AdventureHud>("AdventureHud");
        adventure.OpenSettings();var settings=adventure.GetNode<SettingsPanel>("SettingsPanel");
        settings.GetNode<CheckButton>("Panel/TouchControls").ButtonPressed=true;
        Check(settings.Apply()&&prefs.Current.TouchControls&&!tree.Paused,"settings apply");
        pad.SetAvailable(true);pad._Process(0);
        Check(pad.Visible&&MovementPad.Resolve(new Vector2(50,50),new Vector2(50,50),34)==Vector2.Zero,"dead zone");
        pad.Steer(new Vector2(84,84));Check(player.TouchDirection.X>0&&player.TouchDirection.Y>0&&Mathf.IsEqualApprox(player.TouchDirection.Length(),1),"normalized diagonal");
        Vector2 start=player.GlobalPosition;
        for(int i=0;i<6;i++)await ToSignal(tree,SceneTree.SignalName.PhysicsFrame);
        Check(player.GlobalPosition.DistanceTo(start)>1&&player.GetNode<PlayerAnimation>("AnimatedSprite2D").Animation=="walk_down_right","pad moves player");
        pad.Release();Check(player.TouchDirection==Vector2.Zero,"release clears movement");
        pad.Steer(new Vector2(84,50));world.OpenInventory(false);pad._Process(0);
        Check(player.InputLocked&&!pad.Visible&&player.TouchDirection==Vector2.Zero,"bag locks pad");
        inv.Bag.TryAdd(wood,5);int source=Enumerable.Range(0,inv.Bag.Capacity).First(i=>inv.Bag.GetSlot(i)?.Item.Id=="wood");
        int free=Enumerable.Range(8,8).First(i=>inv.Bag.GetSlot(i)==null);
        int token=hud.BeginSlotDrag(false,source);Check(token>0&&hud.CanDropSlot(token,false,free)&&!hud.CanDropSlot(token,true,0),"drag gate");
        Check(hud.DropSlot(token,false,free)&&inv.Bag.GetSlot(free)?.Item.Id=="wood"&&hud.SelectedItem?.Id=="wood"&&!hud.DropSlot(token,false,source),"drop commits once");
        token=hud.BeginSlotDrag(false,free);Check(hud.TurnPage(false,1)&&!hud.CanDropSlot(token,false,0),"page change cancels drag");
        world.CloseInventory();pad.SetAvailable(true);pad._Process(0);
        Check(hud.BeginSlotDrag(false,free)==0&&pad.Visible,"bag closure cancels drag");
        Check(inv.Bag.Swap(free,0),"prepare live hotbar");
        token=hud.BeginSlotDrag(false,0,true);
        Check(token>0&&!hud.CanDropSlot(token,false,free)&&!hud.CanDropSlot(token,true,0),"live hotbar restricts destinations");
        Check(hud.DropSlot(token,false,1)&&inv.Bag.GetSlot(1)?.Item.Id=="wood","live hotbar drop");
        Check(inv.Bag.Swap(1,free),"restore bag test stack");
        world.OpenInventory(true);int chestFree=Enumerable.Range(0,inv.Chest.Capacity).First(i=>inv.Chest.GetSlot(i)==null);
        token=hud.BeginSlotDrag(false,free);Check(token>0&&hud.DropSlot(token,true,chestFree)&&inv.Chest.GetSlot(chestFree)?.Item.Id=="wood","chest drag");
        token=hud.BeginSlotDrag(true,chestFree);inv.Chest.TryRemoveAt(chestFree,1);
        Check(!hud.CanDropSlot(token,false,free),"stale source rejected");world.CloseInventory();
        pad.SetAvailable(true);pad._Process(0);pad.Steer(new Vector2(84,50));game.PauseGame();pad._Process(0);
        Check(!pad.Visible&&player.TouchDirection==Vector2.Zero,"pause releases pad");game.ResumeGame();
        // Bindings are checked with actual Godot event matching, not just string presence.
        bool Bind(string action,JoyButton button)=>new InputEventJoypadButton{ButtonIndex=button,Pressed=true}.IsActionPressed(action);
        Check(Bind(InputActions.Interact,JoyButton.A)&&Bind(InputActions.Inventory,JoyButton.Y)&&Bind(InputActions.Attack,JoyButton.X),"A/Y/X");
        Check(Bind(InputActions.Pulse,JoyButton.RightShoulder)&&Bind(InputActions.Eat,JoyButton.LeftShoulder),"shoulder mapping");
        Check(Bind(InputActions.Dodge,JoyButton.LeftStick)&&Bind(InputActions.Ward,JoyButton.RightStick),"stick buttons");
        Check(Bind(InputActions.Journal,JoyButton.Start)&&Bind("ui_cancel",JoyButton.B),"journal/cancel");
        Check(new InputEventJoypadMotion{Axis=JoyAxis.LeftX,AxisValue=.9f}.IsActionPressed(InputActions.MoveRight)&&
              new InputEventJoypadMotion{Axis=JoyAxis.LeftY,AxisValue=-.9f}.IsActionPressed(InputActions.MoveUp),"analog axes");
        Check(Bind(InputActions.MoveLeft,JoyButton.DpadLeft)&&Bind(InputActions.MoveDown,JoyButton.DpadDown),"D-pad");
        world._UnhandledInput(new InputEventJoypadButton{ButtonIndex=JoyButton.Y,Pressed=true});
        Check(hud.IsOpen&&player.InputLocked,"controller opens inventory");
        world._UnhandledInput(new InputEventJoypadButton{ButtonIndex=JoyButton.B,Pressed=true});
        Check(!hud.IsOpen&&!player.InputLocked,"controller closes inventory");
        var motes=world.GetNode<AmbientMotes>("AmbientMotes");var farm=tree.Root.GetNode<FarmingSession>("FarmingSession").Farm;
        motes._Process(0);int redraws=motes.RedrawCount;motes._Process(.01);
        Check(motes.Visible&&motes.ParticleCount==24&&motes.RedrawCount==redraws,"bounded accents");
        motes._Process(.13);Check(motes.RedrawCount==redraws+1,"8Hz accents");
        farm.Restore(15,new FarmPlotState[FarmingModel.PlotCount],1150);motes._Process(0);
        Check(motes.Season==1&&motes.NightGlow&&AmbientMotes.Palette(0,false)!=AmbientMotes.Palette(1,false),"season and evening glow");
        farm.Restore(6,new FarmPlotState[FarmingModel.PlotCount]);motes._Process(0);Check(!motes.Visible&&motes.ParticleCount==0,"rain suppresses flecks");
        farm.Restore(1,new FarmPlotState[FarmingModel.PlotCount]);prefs.TryCommit(prefs.Current with{ReducedMotion=true});motes._Process(0);
        redraws=motes.RedrawCount;motes._Process(1);Check(!motes.Visible&&motes.RedrawCount==redraws,"reduced motion suppresses redraw");
        prefs.TryCommit(prefs.Current with{ReducedMotion=false,TouchControls=true});
        var saveHud=world.GetNode<SaveHud>("SaveHud");
        saveHud._Process(0);pad.SetAvailable(true);pad._Process(0);
        Check(!pad.GetGlobalRect().Intersects(saveHud.GetNode<Button>("Root/Save").GetGlobalRect())&&
              !pad.GetGlobalRect().Intersects(saveHud.GetNode<Button>("Root/Menu").GetGlobalRect()),"touch pad does not overlap save buttons");
        Check(GameInfo.Version=="6.0.0-alpha"&&save.TrySave("greenhaven",out _)&&save.TryRead(out _,out _),"version and save round trip");
    }
}
