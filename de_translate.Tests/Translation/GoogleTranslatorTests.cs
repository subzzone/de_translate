using de_translate.Translation;
using Google.Cloud.Translation.V2;

namespace de_translate.Tests;

public class GoogleTranslatorTests
{
    private readonly FakeGoogle _google = new();

    [Fact]
    public void Splits_a_big_map_in_several_requests_and_keeps_the_order()
    {
        var texts = Enumerable.Range(1, 250).Select(i => $"Text {i}").ToArray();

        var result = new GoogleTranslator("es", _google).Translate(texts);

        Assert.Equal(texts.Select(text => $"[es] {text}"), result);
        Assert.Equal([100, 100, 50], _google.Requests);
    }

    private class FakeGoogle : TranslationClient
    {
        public List<int> Requests { get; } = [];

        public override IList<TranslationResult> TranslateText(
            IEnumerable<string> textItems, string targetLanguage, string? sourceLanguage = null, TranslationModel? model = null)
        {
            var results = textItems
                .Select(text => new TranslationResult(text, $"[{targetLanguage}] {text}", null, null, null, null))
                .ToList();

            Requests.Add(results.Count);
            return results;
        }
    }
}
