using de_translate.Maps;
using de_translate.Models;
using de_translate.Output;
using de_translate.Translation;

namespace de_translate.Core;

public class MapTranslator(ITranslator translator, IOutputWriter writer)
{
    public void Run(IEnumerable<GameMap> maps, string outputFolder, bool force)
    {
        foreach (var map in maps)
        {
            if (!force && writer.Exists(outputFolder, map.Name))
            {
                Console.WriteLine($"[SKIP] {map.Name}: already translated (use --force to overwrite)");
                continue;
            }

            try
            {
                Translate(map, outputFolder);
            }
            catch (DailyLimitException ex)
            {
                Console.WriteLine($"[STOP] {ex.Message}");
                Environment.ExitCode = 1;
                return;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] {map.Name}: {ex.Message}");
                Environment.ExitCode = 1;
            }
        }
    }

    public void Translate(GameMap map, string outputFolder)
    {
        var messages = TextFinder.Find(map);

        OutputCheck.EnsureWritable(outputFolder);

        var translated = MessageTranslator.Translate(messages, translator);
        writer.Write(outputFolder, map.Name, translated);

        Console.WriteLine($"[OK]   {map.Name}: {translated.Count} messages");
    }
}
