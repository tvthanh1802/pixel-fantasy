using System.Globalization;
using System.Text;

namespace PixelFantasy.UI;

public static class InventorySearch
{
    // Include Vietnamese đ/Đ, which is not a combining diacritic.
    private static string Fold(string text)
    {
        var result = new StringBuilder();
        foreach (char c in (text ?? "").Normalize(NormalizationForm.FormD))
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                result.Append(c is 'đ' or 'Đ' ? 'd' : char.ToLowerInvariant(c));
        return result.ToString();
    }

    public static bool Matches(string query, params string[] values)
    {
        foreach (string word in Fold(query).Split(' ', System.StringSplitOptions.RemoveEmptyEntries))
        {
            bool found = false;
            foreach (string value in values)
                if (Fold(value).Contains(word, System.StringComparison.Ordinal)) { found = true; break; }
            if (!found) return false;
        }
        return true;
    }
}
