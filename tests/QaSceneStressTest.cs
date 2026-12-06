using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Godot;
using PixelFantasy.Core;
using PixelFantasy.Systems;
using PixelFantasy.World;

namespace PixelFantasy.Tests;

public partial class QaSceneStressTest : Node
{
    private int _failures;

    public override void _Ready() => CallDeferred(MethodName.Run);

    private void Check(string id, bool pass)
    {
        GD.Print($"TC-QAP-{id}: {(pass ? "PASS" : "FAIL")}");
        if (!pass) _failures++;
    }

    private async Task Switch(SceneTree tree, string path)
    {
        var scenes=tree.Root.GetNode<SceneManager>("SceneManager");
        if (scenes.ChangeScene(path) != Error.Ok)
            throw new InvalidOperationException(path);
        for (int i=0;i<240;i++)
        {
            await ToSignal(tree,SceneTree.SignalName.ProcessFrame);
            if (!scenes.IsTransitioning && tree.CurrentScene?.SceneFilePath==path)
            {
                for(int j=0;j<3;j++) await ToSignal(tree,SceneTree.SignalName.ProcessFrame);
                return;
            }
        }
        throw new TimeoutException(path);
    }

    private async void Run()
    {
        var tree=GetTree();
        try
        {
            if(tree.CurrentScene==this)tree.CurrentScene=null;
            tree.Root.GetNode<SaveSession>("SaveSession").NewGame();
            tree.Root.GetNode<GameManager>("GameManager").StartGame();
            string village=GreenwoodWorld.VillagePath, forest=SaveSession.RegionPath("greenwood");
            await Switch(tree,village);
            int baseline=tree.GetNodeCount();
            GC.Collect(); GC.WaitForPendingFinalizers(); GC.Collect();
            long managedBefore=GC.GetTotalMemory(true);
            double staticBefore=Performance.GetMonitor(Performance.Monitor.MemoryStatic);
            using var process=Process.GetCurrentProcess();
            long rssBefore=process.WorkingSet64, rssPeak=rssBefore;
            var timer=Stopwatch.StartNew();
            var durations=new System.Collections.Generic.List<double>();
            int changing=0, changed=0;
            var manager=tree.Root.GetNode<SceneManager>("SceneManager");
            manager.SceneChanging += _ => changing++;
            manager.SceneChanged += _ => changed++;
            for(int i=0;i<50;i++)
            {
                Node previous=tree.CurrentScene;
                var hop=Stopwatch.StartNew();
                await Switch(tree,forest);
                durations.Add(hop.Elapsed.TotalMilliseconds);
                Check("forest-release-"+i,!GodotObject.IsInstanceValid(previous));
                previous=tree.CurrentScene;
                hop.Restart();
                await Switch(tree,village);
                durations.Add(hop.Elapsed.TotalMilliseconds);
                Check("village-release-"+i,!GodotObject.IsInstanceValid(previous));
                Check("node-budget-"+i,tree.GetNodeCount()<=baseline+10);
                process.Refresh(); rssPeak=Math.Max(rssPeak,process.WorkingSet64);
            }
            Check("event-count",changing==100 && changed==100);
            timer.Stop();
            durations.Sort();
            GD.Print($"QA_METRIC load_p95_ms={durations[94]:F2} load_max_ms={durations[^1]:F2}");
            GD.Print($"QA_METRIC transitions=100 elapsed_ms={timer.ElapsedMilliseconds} nodes_before={baseline} nodes_after={tree.GetNodeCount()}");
            GC.Collect(); GC.WaitForPendingFinalizers(); GC.Collect();
            process.Refresh();
            GD.Print($"QA_METRIC managed_before={managedBefore} managed_after={GC.GetTotalMemory(true)} static_before={staticBefore} static_after={Performance.GetMonitor(Performance.Monitor.MemoryStatic)} rss_before={rssBefore} rss_after={process.WorkingSet64} rss_peak={rssPeak}");
        }
        catch(Exception ex){_failures++;GD.PushError(ex.ToString());}
        finally{tree.Quit(_failures==0?0:1);}
    }
}
