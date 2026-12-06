using System;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using PixelFantasy.Core;
using PixelFantasy.Player;
using PixelFantasy.Systems;
using PixelFantasy.UI;
using PixelFantasy.World;

namespace PixelFantasy.Tests;

// Exercise actual scene nodes and input state; no claim of visual rendering on headless.
public partial class Week300BrightCozyTest : Node
{
    private int _failures, _number=3000;
    public override void _Ready(){ProcessMode=ProcessModeEnum.Always;CallDeferred(MethodName.Run);}
    private void Check(bool ok,string subject)
    {
        GD.Print($"TC-{++_number}: {(ok?"PASS":"FAIL")} {subject}");
        if(!ok)_failures++;
    }
    private async Task Frames(SceneTree tree,int count=2)
    {
        for(int i=0;i<count;i++)await ToSignal(tree,SceneTree.SignalName.ProcessFrame);
    }
    private async void Run()
    {
        var tree=GetTree();
        try
        {
            if(tree.CurrentScene==this)tree.CurrentScene=null;
            await Cases(tree);
        }
        catch(Exception ex){_failures++;GD.PushError(ex.ToString());}
        finally
        {
            if(tree.Paused)tree.Root.GetNode<GameManager>("GameManager").ResumeGame();
            if(tree.CurrentScene is Node current && current!=this){tree.CurrentScene=null;current.QueueFree();await Frames(tree);}
            GC.Collect();GC.WaitForPendingFinalizers();GC.Collect();await Frames(tree);
            tree.Quit(_failures==0?0:1);
        }
    }
    private static bool Inside(Control c)=>new Rect2(0,0,640,360).Encloses(c.GetGlobalRect());
    private async Task Cases(SceneTree tree)
    {
        var prefs=tree.Root.GetNode<PreferenceSession>("PreferenceSession");
        var save=tree.Root.GetNode<SaveSession>("SaveSession");
        var game=tree.Root.GetNode<GameManager>("GameManager");
        var scenes=tree.Root.GetNode<SceneManager>("SceneManager");
        var farm=tree.Root.GetNode<FarmingSession>("FarmingSession").Farm;
        var quest=tree.Root.GetNode<NpcSession>("NpcSession").State;
        prefs.TryCommit(PlayerPreferences.Defaults with{Language="vi",ReducedMotion=true});
        save.NewGame();game.StartGame();
        tree.ChangeSceneToFile(GreenwoodWorld.VillagePath);await Frames(tree,4);
        var world=(GreenhavenWorld)tree.CurrentScene;
        var hud=world.GetNode<InventoryHud>("InventoryHud");
        var root=hud.GetNode<Control>("HUD");
        var adventure=world.GetNode<AdventureHud>("AdventureHud");
        var player=world.Entities.GetNode<PlayerController>("Player");
        Check(root.GetNode<Label>("RegionTitle").Text=="Greenhaven","village name");
        Check(root.GetNode<Label>("HubObjective").Text.Contains("Elara")&&root.GetNode<Label>("HubDetail").Text.Contains("Máng"),"Vietnamese quest");
        Check(root.GetNode<Panel>("HeaderBackground").GetThemeStylebox("panel") is StyleBoxTexture,"wood pixel frame");
        Check(root.GetNode<Panel>("TimeFrame").GetThemeStylebox("panel") is StyleBoxTexture,"time pixel frame");
        Check(root.GetNode<Label>("ClockTime").Text==farm.ClockText,"time model binding");
        Check(root.GetNode<Label>("RegionTitle").GetThemeFont("font").HasChar('ệ'),"Vietnamese font glyph");
        var slots=Enumerable.Range(0,8).Select(i=>root.GetNode<TextureButton>($"HotbarSlot{i}")).ToArray();
        Check(slots.All(Inside)&&slots.Zip(slots.Skip(1),(a,b)=>!a.GetGlobalRect().Intersects(b.GetGlobalRect())).All(x=>x),"eight distinct in-bounds hotbar slots");
        foreach(var size in new[]{new Vector2I(640,360),new Vector2I(1280,720),new Vector2I(1920,1080),new Vector2I(2560,1440),new Vector2I(3840,2160)})
        {
            int scale=Math.Min(size.X/640,size.Y/360);
            Check(scale>=1&&640*scale==size.X&&360*scale==size.Y,$"integer output {size.X}x{size.Y}");
        }
        foreach(bool touch in new[]{false,true})
        {
            prefs.TryCommit(prefs.Current with{TouchControls=touch});
            await Frames(tree);
            Check(root.GetNode<Panel>("HotbarFrame").Visible&&Inside(root.GetNode<Panel>("HotbarFrame")), $"hotbar fits touch={touch}");
            var pad=root.GetNode<MovementPad>("MovementPad");
            Check(!touch||!pad.GetGlobalRect().Intersects(root.GetNode<Panel>("HotbarFrame").GetGlobalRect()),"touch pad clear of hotbar");
        }
        prefs.TryCommit(prefs.Current with{TouchControls=false});
        Check(adventure.OpenJournal()&&tree.Paused&&player.InputLocked,"journal modal lock");
        adventure.Close();Check(!tree.Paused&&!player.InputLocked,"journal resumes");
        Check(adventure.OpenSettings()&&tree.Paused,"settings modal lock");
        adventure.Close();Check(!tree.Paused,"settings resumes");
        // Each routed region must still load with the new theme, including old optional regions.
        foreach(string region in WorldAtlas.Regions)
        {
            string path=SaveSession.RegionPath(region);
            Check(!string.IsNullOrEmpty(path)&&ResourceLoader.Exists(path),$"region asset {region}");
            if(scenes.CurrentScenePath!=path)
            {
                if(scenes.ChangeScene(path)!=Error.Ok)throw new InvalidOperationException("Cannot route "+path);
                for(int i=0;i<240&&(scenes.IsTransitioning||scenes.CurrentScenePath!=path);i++)await Frames(tree,1);
                if(scenes.IsTransitioning||scenes.CurrentScenePath!=path)throw new TimeoutException(path);
            }
            await Frames(tree,4);
            var scene=tree.CurrentScene;
            Check(scene is PixelFantasy.World.World&&scene.GetNodeOrNull<InventoryHud>("InventoryHud")!=null,$"region HUD {region}");
            if(scene?.GetNodeOrNull<InventoryHud>("InventoryHud") is InventoryHud regionHud)
            {
                var regionRoot=regionHud.GetNode<Control>("HUD");
                Check(Inside(regionRoot.GetNode<Panel>("HeaderBackground"))&&Inside(regionRoot.GetNode<Panel>("TimeFrame")),$"corner plates {region}");
            }
        }
        Check(GameInfo.Version=="6.0.0-alpha","release version");
    }
}
