namespace de_translate.Translation;
public class CachedTranslator(ITranslator inner) : ITranslator
{
    private readonly Dictionary<string, string> _cache = [];

    public IReadOnlyList<string> Translate(IReadOnlyList<string> texts)
    {
        var pending = texts.Where(t => !_cache.ContainsKey(t)).Distinct().ToList();

        if (pending.Count > 0)
        {
            var translated = inner.Translate(pending);

            for (var i = 0; i < pending.Count; i++)
                _cache[pending[i]] = translated[i];
        }

        return texts.Select(t => _cache[t]).ToList();
    }
}