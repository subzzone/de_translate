using de_translate.Models;

namespace de_translate.Translation;

public static class MessageTranslator
{
    public static List<TranslatedMessage> Translate(
        Dictionary<string, List<MapText>> messagesByLump,
        ITranslator translator)
    {
        var messages = messagesByLump
            .SelectMany(lump => lump.Value, (lump, message) => (Lump: lump.Key, Message: message))
            .ToList();

        if (messages.Count == 0) return [];

        var texts = translator.Translate(messages.Select(m => m.Message.Text).ToList());

        return messages
            .Zip(texts, (m, text) => new TranslatedMessage(m.Lump, m.Message, Clean(m.Message, text)))
            .ToList();
    }

    // signs and hints don't go through the console, they can keep ; and new lines
    private static string Clean(MapText original, string text) =>
        original is SayMessage ? ChatText.Clean(text, original.Text) : text.Trim();
}
