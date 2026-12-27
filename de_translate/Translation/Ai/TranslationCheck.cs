using System.Text.RegularExpressions;

namespace de_translate.Translation.Ai;

public static class TranslationCheck
{
    private const string Seconds = @"(?:s(?![a-z])|sec|seg|sek|秒|초|с(?![а-я])|сек)";

    public static bool IsValid(string original, string translation)
    {
        original = NormalDigits(original);
        translation = NormalDigits(translation);

        return translation.Trim() != ""
            && Contains(Numbers(translation), Numbers(original))
            && Contains(Times(translation), Times(original));
    }

    private static List<string> Numbers(string text) => Find(text, @"\d+");

    // "20s" can't come back as "20 years"
    private static List<string> Times(string text) => Find(text, $@"(\d+)\s*{Seconds}");

    public static string Repair(string original, string translation)
    {
        var from = NormalDigits(original);
        var to = NormalDigits(translation);

        var times = Missing(Times(to), Times(from));
        var numbers = Missing(Numbers(to), Numbers(from)).Except(times);
        var missing = times.Select(time => $"{time} s").Concat(numbers).ToList();

        return missing.Count == 0 ? translation : $"{translation.TrimEnd()} ({string.Join(", ", missing)})";
    }

    private static List<string> Missing(List<string> all, List<string> needed) =>
        needed.Distinct().Where(n => all.Count(a => a == n) < needed.Count(m => m == n)).ToList();

    private static List<string> Find(string text, string pattern) =>
        Regex.Matches(text, pattern, RegexOptions.IgnoreCase)
            .Select(m => m.Groups[^1].Value.TrimStart('0'))
            .ToList();

    private static bool Contains(List<string> all, List<string> needed) => Missing(all, needed).Count == 0;

    // full-width digits: "２０" -> "20"
    private static string NormalDigits(string text) =>
        string.Concat(text.Select(c => char.IsDigit(c) ? (char)('0' + (int)char.GetNumericValue(c)) : c));
}
