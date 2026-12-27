namespace de_translate.Output;

public static class SafeFiles
{
    public static void WriteAll(IReadOnlyDictionary<string, string> files)
    {
        try
        {
            foreach (var (path, content) in files)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                File.WriteAllText(TempOf(path), content);
            }

            foreach (var path in files.Keys)
                File.Move(TempOf(path), path, overwrite: true);
        }
        catch
        {
            foreach (var path in files.Keys.Where(p => File.Exists(TempOf(p))))
                File.Delete(TempOf(path));

            throw;
        }
    }

    private static string TempOf(string path) => path + ".tmp";
}