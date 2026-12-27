using de_translate.Models;

namespace de_translate.Maps;

public static class ScreenTextFinder
{
    private static readonly HashSet<string> ClassNames =
        new(StringComparer.OrdinalIgnoreCase) { "point_worldtext", "env_hudhint" };

    public static List<ScreenText> Find(MapLump lump) =>
        lump.Entities
            .Where(e => ClassNames.Contains(e.ClassName))
            .Where(e => e.Message.Any(char.IsLetter))   // skip signs that are just a number
            .GroupBy(e => (e.ClassName, e.Message))
            .Select(equal => new ScreenText(equal.Key.ClassName, equal.Key.Message, equal.Key.Message.Trim(), FontOf(equal)))
            .ToList();

    // equal signs share a rule, so only resize them when the font is the same
    private static SignFont? FontOf(IEnumerable<MapEntity> signs)
    {
        var fonts = signs.Select(sign => sign.Font).Distinct().ToList();
        return fonts.Count == 1 ? fonts[0] : null;
    }
}
