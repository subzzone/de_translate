using de_translate.Translation;

namespace de_translate.Tests.Helpers;

public class FakeTranslator : ITranslator
{
    public int Calls { get; private set; }

    public List<string> Received { get; } = [];

    public IReadOnlyList<string> Translate(IReadOnlyList<string> texts)
    {
        Calls++;
        Received.AddRange(texts);

        if (texts.Contains("FAIL")) throw new InvalidOperationException("Translator is down");

        return texts.Select(text => $"[es] {text}").ToList();
    }
}
