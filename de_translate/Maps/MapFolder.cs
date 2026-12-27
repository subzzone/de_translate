using System.Text.RegularExpressions;
using de_translate.Models;

namespace de_translate.Maps;

public static class MapFolder
{
    public static IEnumerable<GameMap> ReadAll(string folder)
    {
        var files = FindFiles(folder);
        Console.WriteLine($"Found {files.Count} maps in {folder}");

        foreach (var file in files)
        foreach (var map in ReadOne(file))
            yield return map;
    }


    public static string FindById(string folder, string id)
    {
        string[] names = [$"{id}.vpk", $"{id}_dir.vpk"];

        return FindFiles(folder).FirstOrDefault(file => names.Contains(Path.GetFileName(file)))
            ?? throw new InvalidOperationException($"Map '{id}' not found in {folder}");
    }

    public static List<string> FindFiles(string folder)
    {
        if (!Directory.Exists(folder))
            throw new InvalidOperationException($"Maps folder does not exist: {folder}");

        var everywhere = new EnumerationOptions { RecurseSubdirectories = true, IgnoreInaccessible = true };

        return Directory.GetFiles(folder, "*.vpk", everywhere)
            .Where(file => !Regex.IsMatch(file, @"_\d{3}\.vpk$", RegexOptions.IgnoreCase))
            .Order()
            .ToList();
    }

    public static List<GameMap> ReadOne(string file)
    {
        var name = Path.GetFileName(file);

        try
        {
            var maps = MapReader.Read(file);
            if (maps.Count == 0) Console.WriteLine($"[SKIP] {name}: no map found inside");
            return maps;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ERROR] {name}: {ex.Message}");
            Environment.ExitCode = 1;
            return [];
        }
    }
}
