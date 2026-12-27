using System.Text.Json.Nodes;

namespace de_translate.Translation.Ai;

// https://ai.google.dev/gemini-api/docs
public class GeminiClient(AiHttp http, string key, string model) : IAiClient
{
    public const string DefaultModel = "gemini-3.8-flash";

    public string Ask(string instructions, string message, JsonObject schema)
    {
        var body = new JsonObject
        {
            ["systemInstruction"] = new JsonObject { ["parts"] = Text(instructions) },
            ["contents"] = new JsonArray(new JsonObject { ["role"] = "user", ["parts"] = Text(message) }),
            ["generationConfig"] = new JsonObject
            {
                ["responseFormat"] = new JsonObject
                {
                    ["text"] = new JsonObject { ["mimeType"] = "APPLICATION_JSON", ["schema"] = schema.DeepClone() }
                }
            }
        };

        var url = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent";
        var answer = http.Post("Gemini", url, "x-goog-api-key", key, body);
        var candidate = answer["candidates"]?.AsArray().FirstOrDefault();

        var parts = candidate?["content"]?["parts"]?.AsArray() ?? [];
        var text = string.Concat(parts.Where(p => (bool?)p?["thought"] != true).Select(p => (string?)p?["text"]));

        return text != ""
            ? text
            : throw new InvalidOperationException($"Gemini gave no answer ({candidate?["finishReason"] ?? answer["promptFeedback"]?["blockReason"] ?? "no reason"}).");
    }

    private static JsonArray Text(string text) => new(new JsonObject { ["text"] = text });
}
