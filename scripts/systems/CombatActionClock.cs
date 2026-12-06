using System;
using Godot;

namespace PixelFantasy.Systems;

// Physics owns this clock; sprites only read its immutable per-frame state.
public sealed class CombatActionClock
{
    public const double FrameSeconds = .04;
    public const double Duration = .16;
    public const int ImpactFrame = 2;
    private Action _impact;
    private double _elapsed;
    private bool _fired;
    public bool Active { get; private set; }
    public AetherStyle Style { get; private set; }
    public Vector2 Direction { get; private set; }
    public bool Charged { get; private set; }
    public int Frame => Active ? Math.Clamp((int)(_elapsed / FrameSeconds + 1e-6), 0, 3) : 0;
    public bool Begin(AetherStyle style, Vector2 direction, bool charged, Action impact)
    {
        if (Active || impact == null || !Enum.IsDefined(style) || !direction.IsFinite()) return false;
        Style = style;
        Direction = direction.IsZeroApprox() ? Vector2.Down : direction.Normalized();
        Charged = charged;
        _elapsed = 0;
        _fired = false;
        _impact = impact;
        Active = true;
        return true;
    }

    public void Advance(double delta)
    {
        if (!Active || !double.IsFinite(delta) || delta <= 0) return;
        _elapsed = Math.Min(Duration, _elapsed + delta);
        if (!_fired && Frame >= ImpactFrame)
        {
            _fired = true;
            _impact?.Invoke();
        }
        if (_elapsed >= Duration) Cancel();
    }

    public void Cancel()
    {
        Active = false;
        _impact = null;
        _elapsed = 0;
        _fired = false;
    }
}
