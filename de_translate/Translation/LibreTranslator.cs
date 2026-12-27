using System.Net.Http.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace de_translate.Translation;

public class LibreTranslator(string language, HttpClient http) : ITranslator
{
    private const int BatchSize = 50;

    public static LibreTranslator Create(string language)
    {
        var url = Environment.GetEnvironmentVariable("LIBRETRANSLATE_URL") ?? "http://localhost:5000";

        return new LibreTranslator(language, new HttpClient
        {
            BaseAddress = new Uri(url),
            Timeout = TimeSpan.FromMinutes(10)
        });
    }

    // it only takes one language per request
    public IReadOnlyList<string> Translate(IReadOnlyList<string> texts)
    {
        var translations = new Dictionary<string, string>();

        foreach (var group in texts.Distinct().GroupBy(LanguageOf))
        foreach (var batch in group.Chunk(BatchSize))
        {
            var translated = Send(batch, group.Key);

            for (var i = 0; i < batch.Length; i++)
                translations[batch[i]] = translated[i];
        }

        return texts.Select(text => translations[text]).ToList();
    }

    private static string LanguageOf(string text)
    {
        if (Regex.IsMatch(text, @"[\p{IsHiragana}\p{IsKatakana}]")) return "ja";
        if (Regex.IsMatch(text, @"\p{IsHangulSyllables}")) return "ko";
        if (Regex.IsMatch(text, @"\p{IsCJKUnifiedIdeographs}")) return "zh";
        return "auto";
    }

    private string[] Send(string[] texts, string source)
    {
        var body = new Request(texts, source, language);

        using var response = http.PostAsJsonAsync("/translate", body).GetAwaiter().GetResult();
        var answer = response.Content.ReadFromJsonAsync<Answer>().GetAwaiter().GetResult();

        if (answer?.TranslatedText?.Length != texts.Length)
            throw new InvalidOperationException($"LibreTranslate: {answer?.Error ?? "unexpected answer"}");

        return answer.TranslatedText;
    }

    private record Request(
        [property: JsonPropertyName("q")] string[] Texts,
        [property: JsonPropertyName("source")] string Source,
        [property: JsonPropertyName("target")] string Target);

    private record Answer(string[]? TranslatedText, string? Error);
}
