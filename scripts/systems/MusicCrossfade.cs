using System;

namespace PixelFantasy.Systems;

// Two-deck scheduling state. No Godot stream ownership, no independent audio clock.
public sealed class MusicCrossfade
{
    public const double FadeSeconds = 1.5;
    public const float TargetGain = .40f;
    public string Track { get; private set; } = "";
    public string Source { get; private set; } = "";
    public string RequestedTrack { get; private set; } = "";
    public string RequestedSource { get; private set; } = "";
    public double Elapsed { get; private set; } = FadeSeconds;
    public bool Fading => Elapsed < FadeSeconds;

    // Always replace the queued request, even when returning to the current context.
    public bool Request(string track, string source, bool headless = false)
    {
        RequestedTrack = track;
        RequestedSource = source;
        if (Fading && !headless) return false;
        return StartLatest(headless);
    }

    // Called only after the old deck has been stopped (or for headless state).
    public bool StartLatest(bool headless = false)
    {
        if (Fading && !headless) return false;
        Track = RequestedTrack;
        if (Source == RequestedSource) return false;
        Source = RequestedSource;
        if (headless) { Elapsed = FadeSeconds; return false; }
        Elapsed = 0;
        return true;
    }

    public bool Advance(double delta)
    {
        if (!Fading || !double.IsFinite(delta) || delta <= 0) return false;
        Elapsed = Math.Min(FadeSeconds, Elapsed + delta);
        return !Fading;
    }

    public (float Incoming, float Outgoing) Gains(float outgoingStart)
    {
        double angle = Math.Clamp(Elapsed / FadeSeconds, 0, 1) * Math.PI / 2;
        return (TargetGain * (float)Math.Sin(angle), outgoingStart * (float)Math.Cos(angle));
    }
}
