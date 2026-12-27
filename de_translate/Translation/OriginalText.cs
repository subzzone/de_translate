namespace de_translate.Translation;
public class OriginalText : ITranslator
{
    public IReadOnlyList<string> Translate(IReadOnlyList<string> texts) => texts;
}