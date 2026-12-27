using System.Text.Json;
using de_translate.Output;

namespace de_translate.Translation;

public class DailyLimitException(int maxCharacters)
    : Exception($"Daily limit of {maxCharacters} characters reached. Change MaxCharactersPerDay in config.json to raise it.");

public class DailyLimit(ITranslator inner, int maxCharacters, string usageFile, TimeProvider clock) : ITranslator
{
    public IReadOnlyList<string> Translate(IReadOnlyList<string> texts)
    {
        var characters = texts.Sum(text => text.Length);

        if (characters > maxCharacters)
            throw new InvalidOperationException(
                $"It needs {characters} characters and the daily limit is {maxCharacters}. Change MaxCharactersPerDay in config.json.");

        var used = UsedToday();
        if (used + characters > maxCharacters) throw new DailyLimitException(maxCharacters);

        // count it before calling, in case it dies halfway
        Save(used + characters);

        try
        {
            return inner.Translate(texts);
        }
        catch
        {
            Save(used);
            throw;
        }
    }

    private DateOnly Today => DateOnly.FromDateTime(clock.GetLocalNow().DateTime);

    private int UsedToday()
    {
        if (!File.Exists(usageFile)) return 0;

        var usage = JsonSerializer.Deserialize<Usage>(File.ReadAllText(usageFile));
        return usage?.Day == Today ? usage.Characters : 0;
    }

    private void Save(int characters) =>
        SafeFiles.WriteAll(new Dictionary<string, string>
        {
            [Path.GetFullPath(usageFile)] = JsonSerializer.Serialize(new Usage(Today, characters))
        });

    private record Usage(DateOnly Day, int Characters);
}
