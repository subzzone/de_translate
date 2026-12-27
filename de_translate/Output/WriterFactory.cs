namespace de_translate.Output;

public static class WriterFactory
{
    private static readonly Dictionary<string, Func<IOutputWriter>> Formats =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["stripper"] = () => new StripperWriter(),
        };

    public static IOutputWriter Create(string format)
    {
        if (!Formats.TryGetValue(format, out var create))
            throw new InvalidOperationException(
                $"Unknown format '{format}'. Available: {string.Join(", ", Formats.Keys)}.");

        return create();
    }
}