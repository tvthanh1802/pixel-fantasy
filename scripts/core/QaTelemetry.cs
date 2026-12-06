using System;
using System.Diagnostics;
using Godot;

namespace PixelFantasy.Core;

// Opt-in QA only. No files or personal data transmitted; no gameplay changes.
public partial class QaTelemetry : Node
{
    private readonly Stopwatch _clock = Stopwatch.StartNew();
    private readonly double[] _frames = new double[4096];
    private int _count, _cursor;
    private double _last, _next = 5;
    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Always;
        _last = _clock.Elapsed.TotalSeconds;
        GD.Print($"QA_PLAY_START gpu={RenderingServer.GetVideoAdapterName()} display={DisplayServer.GetName()}");
    }
    public override void _Process(double delta)
    {
        double now = _clock.Elapsed.TotalSeconds;
        _frames[_cursor] = (now - _last) * 1000;
        _last = now;
        _cursor = (_cursor + 1) % _frames.Length;
        _count = Math.Min(_count + 1, _frames.Length);
        if (now < _next) return;
        _next = now + 5;
        var samples = new double[_count];
        Array.Copy(_frames, samples, _count);
        Array.Sort(samples);
        double total = 0;
        foreach(double value in samples) total += value;
        using var process = System.Diagnostics.Process.GetCurrentProcess();
        GD.Print(FormattableString.Invariant($"QA_PLAY elapsed_s={now:F1} scene={GetTree().CurrentScene?.Name} paused={GetTree().Paused} fps={1000*_count/Math.Max(total,0.001):F2} p95_ms={samples[(int)Math.Ceiling(_count*.95)-1]:F2} p99_ms={samples[(int)Math.Ceiling(_count*.99)-1]:F2} ram_bytes={process.WorkingSet64} vram_bytes={Performance.GetMonitor(Performance.Monitor.RenderVideoMemUsed)} draw_calls={Performance.GetMonitor(Performance.Monitor.RenderTotalDrawCallsInFrame)} nodes={GetTree().GetNodeCount()}"));
        _count = _cursor = 0;
    }
    public override void _ExitTree() => GD.Print(FormattableString.Invariant($"QA_PLAY_END elapsed_s={_clock.Elapsed.TotalSeconds:F1}"));
}
