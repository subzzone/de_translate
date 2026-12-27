using de_translate.Models;

namespace de_translate.Output;

// Long translations went into the wall, so shrink the letters to fit
public class SignSize
{
    private const double Smallest = 0.6;

    private const double Margin = 1.15;

    private readonly Dictionary<SignFont, double> _space;

    public SignSize(IEnumerable<TranslatedMessage> messages) =>
        _space = messages
            .Select(m => m.Message)
            .OfType<ScreenText>()
            .Where(sign => sign.Font != null)
            .GroupBy(sign => sign.Font!)
            .ToDictionary(font => font.Key, font => font.Max(sign => Width(sign.Text)) * Margin);

    public double? For(ScreenText sign, string translation)
    {
        if (sign.Font == null) return null;

        var fits = _space[sign.Font] / Width(translation);
        return fits < 1 ? sign.Font.UnitsPerPixel * Math.Max(fits, Smallest) : null;
    }

    // in Chinese characters, latin ones are narrower
    private static double Width(string text) =>
        text.Split('\n').Max(line => line.Sum(c => IsWide(c) ? 1 : 0.62));

    private static bool IsWide(char c) => c is >= '\u1100' and <= '\u115F' or >= '\u2E80' and <= '\uD7A3' or >= '\uF900' and <= '\uFAFF' or >= '\uFF00' and <= '\uFF60';
}
