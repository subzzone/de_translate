using de_translate.Maps;
using de_translate.Models;
using de_translate.Output;

namespace de_translate.Core;

public class MapScanner(IOutputWriter writer)
{
    public void Run(IEnumerable<GameMap> maps, string outputFolder)
    {
        var pending = 0;

        foreach (var map in maps)
        {
            var texts = TextFinder.Find(map)
                .SelectMany(lump => lump.Value)
                .Select(message => message.Text)
                .ToList();

            var characters = texts.Distinct().Sum(text => text.Length);
            var done = writer.Exists(outputFolder, map.Name);

            if (!done) pending += characters;

            var status = done ? "done" : texts.Count == 0 ? "empty" : "pending";
            Console.WriteLine($"{map.Name,-40} {texts.Count,5} messages {characters,7} characters   {status}");
        }

        Console.WriteLine($"Pending: {pending} characters per language");
    }
}
