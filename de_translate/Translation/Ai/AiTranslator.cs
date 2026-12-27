using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace de_translate.Translation.Ai;

public class AiTranslator(string language, IAiClient ai) : ITranslator
{
    // each retry sends fewer texts
    private static readonly int[] BatchSizes = [150, 20, 5];

    private static readonly JsonSerializerOptions Readable =
        new() { Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    public IReadOnlyList<string> Translate(IReadOnlyList<string> texts)
    {
        var translations = new Dictionary<string, string>();
        var almost = new Dictionary<string, string>();  // last wrong answer, just in case
        var names = new Dictionary<string, string>();   // so every batch uses the same names
        var pending = texts.Distinct().ToList();

        for (var tried = 0; tried < BatchSizes.Length && pending.Count > 0; tried++)
        {
            foreach (var batch in pending.Chunk(BatchSizes[tried]))
                Translate(batch, translations, almost, names, isRetry: tried > 0);

            pending = pending.Where(text => !translations.ContainsKey(text)).ToList();
        }

        foreach (var text in pending)
            Repair(text, translations, almost);

        return texts.Select(text => translations.GetValueOrDefault(text, text)).ToList();
    }

    // a small mistake is better than leaving it in Chinese
    private static void Repair(string text, Dictionary<string, string> translations, Dictionary<string, string> almost)
    {
        if (!almost.TryGetValue(text, out var translation))
        {
            Console.WriteLine($"[WARN] Not translated, the AI gave no answer: {text}");
            return;
        }

        translations[text] = TranslationCheck.Repair(text, translation);
        Console.WriteLine($"[WARN] A number was missing. Check this one: {translations[text]}");
    }

    // sometimes it just returns the original
    private bool IsUntranslated(string original, string translation) =>
        original.Trim() == translation.Trim()
        && Regex.IsMatch(original, @"[\p{IsCJKUnifiedIdeographs}\p{IsHiragana}\p{IsKatakana}\p{IsHangulSyllables}]")
        && !Regex.IsMatch(language, "^(zh|ja|ko)", RegexOptions.IgnoreCase);

    private void Translate(
        string[] texts, Dictionary<string, string> translations, Dictionary<string, string> almost,
        Dictionary<string, string> names, bool isRetry)
    {
        var answer = JsonNode.Parse(ai.Ask(AiPrompt.For(language), Message(texts, names, isRetry), Schema()));

        foreach (var name in answer?["names"]?.AsArray() ?? [])
            names.TryAdd((string?)name?["original"] ?? "", (string?)name?["translation"] ?? "");

        foreach (var item in answer?["translations"]?.AsArray() ?? [])
        {
            var id = (int?)item?["id"] ?? 0;
            var text = (string?)item?["text"] ?? "";

            if (id < 1 || id > texts.Length || IsUntranslated(texts[id - 1], text)) continue;
            if (TranslationCheck.IsValid(texts[id - 1], text)) translations[texts[id - 1]] = text;
            else if (text.Trim() != "") almost[texts[id - 1]] = text;
        }
    }

    private static string Message(string[] texts, Dictionary<string, string> names, bool isRetry)
    {
        var message = new JsonObject
        {
            ["names"] = new JsonArray(names
                .Select(name => (JsonNode)new JsonObject { ["original"] = name.Key, ["translation"] = name.Value })
                .ToArray()),
            ["texts"] = new JsonArray(texts
                .Select((text, i) => (JsonNode)new JsonObject { ["id"] = i + 1, ["text"] = text })
                .ToArray())
        };

        if (isRetry)
            message["reminder"] = "These were missing or wrong. Copy every number, write seconds as \"20 s\".";

        return message.ToJsonString(Readable);
    }

    private static JsonObject Schema() => JsonNode.Parse("""
        {
          "type": "object",
          "properties": {
            "names": {
              "type": "array",
              "items": {
                "type": "object",
                "properties": { "original": { "type": "string" }, "translation": { "type": "string" } },
                "required": ["original", "translation"],
                "additionalProperties": false
              }
            },
            "translations": {
              "type": "array",
              "items": {
                "type": "object",
                "properties": { "id": { "type": "integer" }, "text": { "type": "string" } },
                "required": ["id", "text"],
                "additionalProperties": false
              }
            }
          },
          "required": ["names", "translations"],
          "additionalProperties": false
        }
        """)!.AsObject();
}
