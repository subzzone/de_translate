namespace de_translate.Translation;

public interface ITranslator
{
    IReadOnlyList<string> Translate(IReadOnlyList<string> texts);
}