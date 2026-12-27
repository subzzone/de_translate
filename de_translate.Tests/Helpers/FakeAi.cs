using System.Text.Json.Nodes;
using de_translate.Translation.Ai;

namespace de_translate.Tests.Helpers;

public class FakeAi : IAiClient
{
    private readonly Dictionary<string, Queue<string?>> _answers = [];

    public List<string[]> Requests { get; } = [];

    public List<string> NamesReceived { get; } = [];

    public Dictionary<string, string> NamesToAnswer { get; } = [];

    // one answer per request, the last one repeats (null = the AI skips the text)
    public void Answers(string text, params string?[] answers) => _answers[text] = new Queue<string?>(answers);

    public string Ask(string instructions, string message, JsonObject schema)
    {
        var request = JsonNode.Parse(message)!;
        var texts = request["texts"]!.AsArray();

        Requests.Add(texts.Select(t => (string)t!["text"]!).ToArray());
        NamesReceived.Add(request["names"]!.ToJsonString(new() { Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping }));

        var translations = texts
            .Select(t => (Id: (int)t!["id"]!, Text: AnswerTo((string)t["text"]!)))
            .Where(answer => answer.Text != null)
            .Reverse()   // out of order on purpose
            .Select(answer => (JsonNode)new JsonObject { ["id"] = answer.Id, ["text"] = answer.Text });

        var names = NamesToAnswer
            .Select(name => (JsonNode)new JsonObject { ["original"] = name.Key, ["translation"] = name.Value });

        return new JsonObject
        {
            ["names"] = new JsonArray(names.ToArray()),
            ["translations"] = new JsonArray(translations.ToArray())
        }.ToJsonString();
    }

    private string? AnswerTo(string text)
    {
        if (!_answers.TryGetValue(text, out var answers)) return $"[en] {text}";

        return answers.Count > 1 ? answers.Dequeue() : answers.Peek();
    }
}
