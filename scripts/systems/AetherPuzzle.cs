namespace PixelFantasy.Systems;

public enum Rune { Leaf, Water, Moon }

// Three independently cycling rune dials; clue reads from upstream to downstream.
public sealed class AetherPuzzle
{
    private readonly Rune[] _runes = { Rune.Water, Rune.Moon, Rune.Leaf };
    public const int DialCount = 3;
    public Rune GetRune(int index) => index >= 0 && index < DialCount ? _runes[index] : Rune.Leaf;
    public bool IsCorrect(int index) => index >= 0 && index < DialCount && (int)_runes[index] == index;
    public int AlignedCount => (IsCorrect(0)?1:0)+(IsCorrect(1)?1:0)+(IsCorrect(2)?1:0);
    public bool IsAligned => AlignedCount == DialCount;

    internal Rune[] Capture() => (Rune[])_runes.Clone();
    internal void Restore(Rune[] runes) => System.Array.Copy(runes, _runes, DialCount);

    internal bool Rotate(int index)
    {
        if (index < 0 || index >= DialCount) return false;
        _runes[index] = (Rune)(((int)_runes[index] + 1) % DialCount);
        return true;
    }
}
