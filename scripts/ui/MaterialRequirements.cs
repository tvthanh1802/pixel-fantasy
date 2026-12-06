using System;
using PixelFantasy.Systems;
using L = PixelFantasy.Systems.LocaleText;

namespace PixelFantasy.UI;

// Display-only: transactions and eligibility remain in the owning models.
public static class MaterialRequirements
{
    public static int Missing(int available, int required) => Math.Max(0, required - available);
    public static string Describe(string name, int available, int required)
    {
        string counts = L.F("{0}: {1}/{2}", name, available, required);
        int missing = Missing(available, required);
        return missing == 0 ? counts + " ✓" : counts + " · " + L.F("Missing {0}", missing);
    }
    public static bool MeadowAffordable(bool unlocked, int coins, int planks, int fittings) =>
        unlocked && coins >= AwakeningModel.MeadowPrice && planks >= 3 && fittings >= 2;
}
