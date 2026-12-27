using SteamDatabase.ValvePak;

namespace de_translate.Maps;

public static class MapDownload
{
    private const ushort InsideIndex = 0x7FFF;

    public static string Fingerprint(string file) =>
        string.Join('|', PartsOf(file).Select(part => $"{part.Name}:{part.Length}:{part.LastWriteTimeUtc.Ticks}"));

    public static DateTime LastChange(string file) => PartsOf(file).Max(part => part.LastWriteTimeUtc);

    // the index knows where each part should end
    public static bool IsComplete(string file)
    {
        using var package = new Package();
        package.Read(file);

        return package.Entries!.Values
            .SelectMany(entries => entries)
            .Where(entry => entry.ArchiveIndex != InsideIndex)
            .GroupBy(entry => entry.ArchiveIndex)
            .All(part => SizeOf(PartPath(file, part.Key)) >= part.Max(entry => (long)entry.Offset + entry.Length));
    }

    private static List<FileInfo> PartsOf(string file)
    {
        var parts = new List<FileInfo> { new(file) };

        if (IsSplit(file))
        {
            var folder = new DirectoryInfo(Path.GetDirectoryName(Path.GetFullPath(file))!);
            parts.AddRange(folder.GetFiles($"{BaseName(file)}_???.vpk")
                .Where(part => part.Name != Path.GetFileName(file))
                .OrderBy(part => part.Name, StringComparer.Ordinal));
        }

        return parts;
    }

    private static string PartPath(string file, ushort number) =>
        Path.Combine(Path.GetDirectoryName(file) ?? "", $"{BaseName(file)}_{number:D3}.vpk");

    private static bool IsSplit(string file) =>
        Path.GetFileNameWithoutExtension(file).EndsWith("_dir", StringComparison.OrdinalIgnoreCase);

    private static string BaseName(string file)
    {
        var name = Path.GetFileNameWithoutExtension(file);
        return IsSplit(file) ? name[..^"_dir".Length] : name;
    }

    private static long SizeOf(string file) => File.Exists(file) ? new FileInfo(file).Length : -1;
}
