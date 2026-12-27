using de_translate.Tests.Helpers;
using de_translate.Translation;

namespace de_translate.Tests;

public class CachedTranslatorTests
{
    private readonly FakeTranslator _inner = new();
    private readonly CachedTranslator _cached;

    public CachedTranslatorTests() => _cached = new CachedTranslator(_inner);

    [Fact]
    public void Does_not_pay_twice_for_the_same_text()
    {
        _cached.Translate(["Hello"]);
        var result = _cached.Translate(["Hello"]);

        Assert.Equal(["[es] Hello"], result);
        Assert.Equal(1, _inner.Calls);
    }

    [Fact]
    public void Sends_repeated_texts_only_once()
    {
        _cached.Translate(["Go", "Go", "Run"]);

        Assert.Equal(["Go", "Run"], _inner.Received);
    }

    [Fact]
    public void Keeps_the_order_when_only_some_texts_are_new()
    {
        _cached.Translate(["B"]);
        var result = _cached.Translate(["A", "B", "C", "A"]);

        Assert.Equal(["[es] A", "[es] B", "[es] C", "[es] A"], result);
        Assert.Equal(["B", "A", "C"], _inner.Received);
    }
}
