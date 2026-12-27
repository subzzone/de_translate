using System.Text.RegularExpressions;
using de_translate.Models;

namespace de_translate.Maps;

public static class SayFinder
{
    private static readonly Regex Say = new(
        @"^(?<before>;?\s*)(?<say>com say|say_team|say)\s+(?<text>\S.*?)\s*$",
        RegexOptions.IgnoreCase | RegexOptions.Singleline);

    public static Dictionary<string, List<SayMessage>> Find(GameMap map)
    {
        var commandNames = map.Lumps
            .SelectMany(lump => lump.Entities)
            .Where(e => e.ClassName.Equals("point_servercommand", StringComparison.OrdinalIgnoreCase))
            .Where(e => e.TargetName != "")
            .Select(e => e.TargetName)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var result = new Dictionary<string, List<SayMessage>>();

        foreach (var lump in map.Lumps)
        {
            var messages = lump.Entities
                .SelectMany(e => e.Connections)
                .Where(c => commandNames.Contains(c.Target))
                .Where(c => c.Input.Equals("Command", StringComparison.OrdinalIgnoreCase))
                .Select(c => c.Param)
                .Distinct()
                .SelectMany(Parse)
                .ToList();

            if (messages.Count > 0) result[lump.Name] = messages;
        }

        return result;
    }

    private static List<SayMessage> Parse(string param)
    {
        var messages = new List<SayMessage>();
        var untouched = "";

        foreach (var command in SplitCommands(param))
        {
            var say = Say.Match(command);

            if (!say.Success)
            {
                untouched += command;
                continue;
            }

            var before = untouched + say.Groups["before"].Value + say.Groups["say"].Value.ToLowerInvariant();
            messages.Add(new SayMessage(param, before.TrimStart(), say.Groups["text"].Value));
            untouched = "";
        }

        if (messages.Count > 0) messages[^1] = messages[^1] with { Rest = untouched };

        return messages;
    }

    // "say One; say Two" -> "say One", "; say Two" (a ; inside quotes doesn't count)
    private static IEnumerable<string> SplitCommands(string param)
    {
        var start = 0;
        var insideQuotes = false;

        for (var i = 0; i < param.Length; i++)
        {
            if (param[i] == '"') insideQuotes = !insideQuotes;
            if (param[i] != ';' || insideQuotes) continue;

            yield return param[start..i];
            start = i;
        }

        yield return param[start..];
    }
}
