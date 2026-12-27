namespace de_translate.Maps;

// Anyone can upload a map, so don't let "../../x" out of the output folder
public static class FileNames
{
    private static readonly char[] Forbidden = ['/', '\\', ':', '\0'];

    public static string Check(string name) =>
        name.Trim() is "" or "." or ".." || name.IndexOfAny(Forbidden) >= 0
            ? throw new InvalidOperationException($"The map has a name that is not allowed: {name}")
            : name;
}
