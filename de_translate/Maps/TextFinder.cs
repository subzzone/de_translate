using de_translate.Models;

namespace de_translate.Maps;

public static class TextFinder
{
    public static Dictionary<string, List<MapText>> Find(GameMap map)
    {
        var says = SayFinder.Find(map);
        var result = new Dictionary<string, List<MapText>>();

        foreach (var lump in map.Lumps)
        {
            List<MapText> texts = [.. says.GetValueOrDefault(lump.Name, []), .. ScreenTextFinder.Find(lump)];
            if (texts.Count > 0) result[lump.Name] = texts;
        }

        return result;
    }
}
