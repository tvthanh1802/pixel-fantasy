using System;
using System.Threading.Tasks;
using Godot;
using PixelFantasy.Core;
using PixelFantasy.Systems;
using PixelFantasy.UI;
using PixelFantasy.World;

namespace PixelFantasy.Tests;

// Run on a graphical desktop, not --headless. Uses live gameplay nodes.
public partial class UiScreenshotMatrix : Node
{
    public override void _Ready()=>CallDeferred(MethodName.Run);
    private async Task Capture(string directory,string name)
    {
        await ToSignal(GetTree().CreateTimer(.35,true),SceneTreeTimer.SignalName.Timeout);
        await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
        var image=GetViewport().GetTexture().GetImage();
        if(image==null||image.IsEmpty())throw new Exception("No rendered framebuffer");
        if(image.GetSize()!=GetTree().Root.Size)throw new Exception("Unexpected framebuffer dimensions");
        if(image.SavePng(System.IO.Path.Combine(directory,name+".png"))!=Error.Ok)throw new Exception("PNG write failed");
        GD.Print($"UI capture {name}: {image.GetWidth()}x{image.GetHeight()}");
    }
    private async void Run()
    {
        var tree=GetTree();
        try
        {
            if(DisplayServer.GetName()=="headless")throw new Exception("Graphical renderer required");
            string dir=ProjectSettings.GlobalizePath("user://ui-matrix");
            System.IO.Directory.CreateDirectory(dir);
            var prefs=tree.Root.GetNode<PreferenceSession>("PreferenceSession");
            var original=prefs.Current;
            tree.CurrentScene=null;
            tree.Root.GetNode<SaveSession>("SaveSession").NewGame();
            tree.Root.GetNode<GameManager>("GameManager").StartGame();
            tree.Root.GetNode<SceneManager>("SceneManager").ChangeScene(GreenwoodWorld.VillagePath);
            for(int i=0;i<240&&tree.CurrentScene?.SceneFilePath!=GreenwoodWorld.VillagePath;i++)await ToSignal(tree,SceneTree.SignalName.ProcessFrame);
            await ToSignal(tree,SceneTree.SignalName.ProcessFrame);
            var world=(GreenhavenWorld)tree.CurrentScene;
            var hud=world.GetNode<InventoryHud>("InventoryHud");
            var adventure=world.GetNode<AdventureHud>("AdventureHud");
            foreach(string lang in new[]{"en","vi"})
            foreach(int scale in new[]{2,3,4,6})
            {
                prefs.TryCommit(prefs.Current with{Language=lang,ReducedMotion=true});
                tree.Root.Size=new Vector2I(640*scale,360*scale);
                string prefix=lang+"-"+360*scale+"p-";
                await Capture(dir,prefix+"gameplay");
                world.OpenInventory(false);await Capture(dir,prefix+"inventory");world.CloseInventory();
                world.OpenInventory(true);await Capture(dir,prefix+"chest");world.CloseInventory();
                foreach(var screen in new (string Name,Func<bool> Open)[]{("journal",adventure.OpenJournal),("atlas",adventure.OpenAtlas),("equipment",adventure.OpenEquipment),("guide",adventure.OpenGuide),("management",adventure.OpenManagement)})
                {
                    if(!screen.Open())throw new Exception("Cannot open "+screen.Name);
                    await Capture(dir,prefix+screen.Name);adventure.Close();
                }
                var craft=world.GetNode<CraftingHud>("CraftingHud");craft.Open();await Capture(dir,prefix+"crafting");craft.Close();
            }
            prefs.TryCommit(original);tree.Quit();
        }
        catch(Exception ex){GD.PushError(ex.ToString());tree.Quit(1);}
    }
}
