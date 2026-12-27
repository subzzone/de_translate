using System.Text.RegularExpressions;

namespace de_translate.Translation;

public static class ChatText
{
    // CS2Fixes uses a 256 byte buffer for each message
    private const int MaxLength = 200;

    public static string Clean(string text, string original) =>
        Shorten(Clean(text), Math.Max(MaxLength, original.Length));

    private static string Shorten(string text, int max)
    {
        if (text.Length <= max) return text;

        var lastSpace = text.LastIndexOf(' ', max - 3);
        return text[..(lastSpace > max / 2 ? lastSpace : max - 3)] + "...";
    }

    public static string Clean(string text) => ShortenTimes(RemoveSeparators(text)).Trim();

    // anything after a ; or a new line would run as a command
    private static string RemoveSeparators(string text) =>
        Regex.Replace(text, @"\s*[\r\n]+\s*", " ").Replace(';', ',');

    // CS2Fixes only shows the timer with "30 s" or "20 min"
    private static string ShortenTimes(string text)
    {
        text = Regex.Replace(text, @"(\d+)\s*(segundos|segs?)\b", "$1 s", RegexOptions.IgnoreCase);
        return Regex.Replace(text, @"(\d+)\s*(minutos?|mins?)\b", "$1 min", RegexOptions.IgnoreCase);
    }
}
