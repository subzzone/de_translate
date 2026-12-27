using de_translate.Translation.Ai;

namespace de_translate.Translation;

public static class TranslatorFactory
{
    private const string UsageFile = "usage.json";

    private static readonly Dictionary<string, Provider> Providers =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["google"] = new((language, _) => new GoogleTranslator(language), CostsMoney: true),
            ["libre"] = new((language, _) => LibreTranslator.Create(language), CostsMoney: false),
            ["gemini"] = new((language, model) => new AiTranslator(language,
                new GeminiClient(AiHttp.Create(), ApiKey.Read("GEMINI_API_KEY"), model ?? GeminiClient.DefaultModel)), CostsMoney: true),
            ["claude"] = new((language, model) => new AiTranslator(language,
                new ClaudeClient(AiHttp.Create(), ApiKey.Read("ANTHROPIC_API_KEY"), model ?? ClaudeClient.DefaultModel)), CostsMoney: true),
        };

    public static ITranslator Create(string name, string language, bool translate, int maxCharactersPerDay, string? model = null)
    {
        if (!translate) return new OriginalText();

        if (!Providers.TryGetValue(name, out var provider))
            throw new InvalidOperationException(
                $"Unknown translator '{name}'. Available: {string.Join(", ", Providers.Keys)}.");

        var translator = provider.Create(language, string.IsNullOrWhiteSpace(model) ? null : model);

        if (provider.CostsMoney && maxCharactersPerDay > 0)
            translator = new DailyLimit(translator, maxCharactersPerDay, UsageFile, TimeProvider.System);

        return new CachedTranslator(translator);
    }

    private record Provider(Func<string, string?, ITranslator> Create, bool CostsMoney);
}
