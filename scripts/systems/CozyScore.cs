using System;
using Godot;

namespace PixelFantasy.Systems;

// Original deterministic placeholder soundtrack. No external samples or network access.
public static class CozyScore
{
    public const int Rate = 22050;
    public static readonly string[] Tracks = { "menu", "village", "farm", "forest", "mine", "cottage", "mistwood", "frostlands", "island", "ancient", "evening", "rain", "combat", "festival", "restore", "forest_night", "island_night" };
    private static readonly int[][] Motifs =
    {
        new[]{0,4,7,9,7,4,2,7}, new[]{0,2,4,7,9,7,4,2},
        new[]{0,4,2,7,4,9,7,2}, new[]{0,7,3,10,5,3,7,2},
        new[]{0,3,7,1,5,3,10,2}, new[]{0,4,7,4,2,5,9,7},
        new[]{0,5,3,7,10,5,2,3}, new[]{0,7,12,9,4,2,7,4},
        new[]{0,4,7,12,9,7,4,2}, new[]{0,3,7,10,12,7,5,3},
        new[]{0,7,4,2,5,9,7,2}, new[]{0,2,7,4,9,5,2,4},
        new[]{0,3,7,10,7,3,5,2}, new[]{0,4,7,12,9,7,4,7}, new[]{0,2,4,7,12,9,7,4},
        new[]{0,3,7,5,3,2,7,0}, new[]{0,7,9,4,2,4,7,0}
    };

    public static AudioStreamWav Create(string track)
    {
        int index = Array.IndexOf(Tracks, track);
        if (index < 0) index = 0;
        int beat = (int)(Rate * (index >= 15 ? .78 : index == 12 ? .32 : index is 3 or 4 or 6 or 9 ? .64 : .54));
        int length = beat * 32;
        float[] samples = new float[length];
        int root = 48 + index % 5;
        bool minor = index is 3 or 4 or 6 or 9 or 12 or 15;
        int[] chords = { 0, 5, 7, 0 };
        for (int bar = 0; bar < 8; bar++)
        {
            int chord = chords[bar % 4];
            int start = bar * 4 * beat;
            Note(samples, start, 4 * beat, root + chord, .12, false);
            Note(samples, start, 4 * beat, root + chord + (minor ? 3 : 4), .065, false);
            Note(samples, start, 4 * beat, root + chord + 7, .06, false);
            for (int step = 0; step < 4; step++)
            {
                int pitch = root + 12 + Motifs[index][(bar * 4 + step) % 8];
                Note(samples, start + step * beat, 2 * beat, pitch, .12, true);
                if (step % 2 == 0) Note(samples, start + step * beat, beat, root + chord + 12, .055, true);
            }
        }
        byte[] data = new byte[length * 2];
        for (int i = 0; i < length; i++)
        {
            short value = (short)(Math.Clamp(samples[i], -.9f, .9f) * 32767);
            data[2*i] = (byte)value;
            data[2*i+1] = (byte)(value >> 8);
        }
        return new AudioStreamWav { Format = AudioStreamWav.FormatEnum.Format16Bits, MixRate = Rate,
            Stereo = false, Data = data, LoopMode = AudioStreamWav.LoopModeEnum.Forward, LoopBegin = 0, LoopEnd = length };
    }

    private static void Note(float[] samples, int start, int duration, int midi, double volume, bool pluck)
    {
        double frequency = 440 * Math.Pow(2, (midi - 69) / 12.0);
        double phaseStep = 2 * Math.PI * frequency / Rate;
        for (int i = 0; i < duration; i++)
        {
            double t = (double)i / Rate;
            double envelope = Math.Min(1, t / (pluck ? .018 : .12)) * Math.Min(1, (duration-i)/(Rate*.12));
            if (pluck) envelope *= Math.Exp(-3*t);
            double phase = i * phaseStep;
            double tone = Math.Sin(phase) + .20 * Math.Sin(2*phase) + .06 * Math.Sin(3*phase);
            samples[(start+i)%samples.Length] += (float)(volume * envelope * tone);
        }
    }
}
