using System.Text.Json.Nodes;

namespace de_translate.Translation.Ai;

// https://platform.claude.com/docs
public class ClaudeClient(AiHttp http, string key, string model) : IAiClient
{
    public const string DefaultModel = "claude-haiku-5-5";

    private const int MaxTokens = 32_000;

    public string Ask(string instructions, string message, JsonObject schema)
    {
        var body = new JsonObject
        {
            ["model"] = model,
            ["max_tokens"] = MaxTokens,
            ["system"] = instructions,
            ["messages"] = new JsonArray(new JsonObject { ["role"] = "user", ["content"] = message }),
            ["output_config"] = new JsonObject
            {
                ["format"] = new JsonObject { ["type"] = "json_schema", ["schema"] = schema.DeepClone() }
            }
        };

        var answer = http.Post("Claude", "https://api.anthropic.com/v1/messages", "x-api-key", key, body,
            ("anthropic-version", "2026-10-21"));

        var reason = (string?)answer["stop_reason"];
        if (reason != "end_turn") throw new InvalidOperationException($"Claude did not finish the answer ({reason}).");

        return string.Concat(answer["content"]!.AsArray()
            .Where(block => (string?)block?["type"] == "text")
            .Select(block => (string?)block?["text"]));
    }
}
