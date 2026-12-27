using Google.Cloud.Translation.V2;

namespace de_translate.Translation;

public class GoogleTranslator(string language, TranslationClient? client = null) : ITranslator
{
    private const int BatchSize = 100;

    private TranslationClient? _client = client;

    public IReadOnlyList<string> Translate(IReadOnlyList<string> texts)
    {
        _client ??= TranslationClient.CreateFromApiKey(ApiKey.Read("GOOGLE_API_KEY"));

        var result = new List<string>();

        foreach (var batch in texts.Chunk(BatchSize))
        {
            var translations = _client.TranslateText(batch, language);
            result.AddRange(translations.Select(t => t.TranslatedText));
        }

        return result;
    }
}
