using System.Text.Json.Nodes;

namespace de_translate.Translation.Ai;

public interface IAiClient
{
    string Ask(string instructions, string message, JsonObject schema);
}
