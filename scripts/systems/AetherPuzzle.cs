namespace PixelFantasy.Systems;

public enum Rune { Leaf, Water, Moon }

// Three independently cycling rune dials; clue reads from upstream to downstream.
public sealed class AetherPuzzle
{
    private readonly Rune[] _runes = { Rune.Water, Rune.Moon, Rune.Leaf };
    public const int DialCount = 3;
    public Rune GetRune(int index) => index >= 0 && index < DialCount ? _runes[index] : Rune.Leaf;
    public bool IsAligned => _runes[0] == Rune.Leaf && _runes[1] == Rune.Water && _runes[2] == Rune.Moon;

    internal Rune[] Capture() => (Rune[])_runes.Clone();
    internal void Restore(Rune[] runes) => System.Array.Copy(runes, _runes, DialCount);

    internal bool Rotate(int index)
    {
        if (index < 0 || index >= DialCount) return false;
        _runes[index] = (Rune)(((int)_runes[index] + 1) % DialCount);
        return true;
    }
}
