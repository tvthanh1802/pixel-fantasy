using System;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using PixelFantasy.Core;
using PixelFantasy.Systems;
using PixelFantasy.World;

namespace PixelFantasy.Tests;

// Manual-only: use a real graphics device and an isolated user-data directory.
public partial class QaRenderProbe : Node
{
    public override void _Ready()=>CallDeferred(MethodName.Run);

    private async Task Frames(SceneTree tree,int count)
    {
        for(int i=0;i<count;i++)await ToSignal(tree,SceneTree.SignalName.ProcessFrame);
    }

    private async void Run()
    {
        var tree=GetTree();
        int result=0;
        try
        {
            if(DisplayServer.GetName()=="headless")throw new InvalidOperationException("Rendered probe needs a graphics display.");
            if(tree.CurrentScene==this)tree.CurrentScene=null;
            tree.Root.GetNode<SaveSession>("SaveSession").NewGame();
            tree.Root.GetNode<GameManager>("GameManager").StartGame();
            tree.Root.Mode=Window.ModeEnum.Windowed;
            var scenes=tree.Root.GetNode<SceneManager>("SceneManager");
            if(scenes.ChangeScene(GreenwoodWorld.VillagePath)!=Error.Ok)throw new InvalidOperationException("Scene transition failed.");
            for(int i=0;i<240&&tree.CurrentScene?.SceneFilePath!=GreenwoodWorld.VillagePath;i++)await Frames(tree,1);
            if(tree.CurrentScene?.SceneFilePath!=GreenwoodWorld.VillagePath)throw new TimeoutException("Greenhaven");
            foreach(int scale in new[]{2,3,4,6})
            {
                var size=new Vector2I(640*scale,360*scale);
                tree.Root.Size=size;
                DisplayServer.WindowSetVsyncMode(DisplayServer.VSyncMode.Disabled);
                Engine.MaxFps=0;
                await Frames(tree,120);
                var samples=new double[300];
                var draws=new double[300];
                var vram=new double[300];
                long peakWorkingSet=0;
                using var process=System.Diagnostics.Process.GetCurrentProcess();
                var timer=Stopwatch.StartNew();
                for(int i=0;i<samples.Length;i++)
                {
                    timer.Restart();
                    await Frames(tree,1);
                    samples[i]=timer.Elapsed.TotalMilliseconds;
                    draws[i]=Performance.GetMonitor(Performance.Monitor.RenderTotalDrawCallsInFrame);
                    vram[i]=Performance.GetMonitor(Performance.Monitor.RenderVideoMemUsed);
                    if(i%30==0){process.Refresh();peakWorkingSet=Math.Max(peakWorkingSet,process.WorkingSet64); }
                }
                Array.Sort(samples);
                var texture=tree.Root.GetTexture();
                var image=texture.GetImage();
                if(image==null||image.IsEmpty())throw new InvalidOperationException("Empty rendered frame.");
                string path=$"user://qa-render-{size.X}x{size.Y}.png";
                if(image.SavePng(path)!=Error.Ok)throw new InvalidOperationException("Screenshot write failed.");
                // Both actual window and capture size are recorded; a capped display is not a full-resolution pass.
                GD.Print($"QA_RENDER requested={size.X}x{size.Y} actual={tree.Root.Size.X}x{tree.Root.Size.Y} capture={image.GetWidth()}x{image.GetHeight()} fps={1000/samples.Average():F2} mean_ms={samples.Average():F2} p95_ms={samples[284]:F2} p99_ms={samples[296]:F2} max_ms={samples[^1]:F2} draw_calls_mean={draws.Average():F2} draw_calls_max={draws.Max()} vram_peak_bytes={vram.Max()} working_set_sample_peak_bytes={peakWorkingSet} nodes={tree.GetNodeCount()} managed_bytes={GC.GetTotalMemory(false)} static_bytes={Performance.GetMonitor(Performance.Monitor.MemoryStatic)} screenshot={path}");
                if(tree.Root.Size!=size||image.GetSize()!=size)result=1;
            }
        }
        catch(Exception ex){result=1;GD.PushError(ex.ToString());}
        finally{tree.Quit(result);}
    }
}
