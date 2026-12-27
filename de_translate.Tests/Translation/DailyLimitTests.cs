using de_translate.Tests.Helpers;
using de_translate.Translation;

namespace de_translate.Tests;

public sealed class DailyLimitTests : IDisposable
{
    private readonly TempFolder _folder = new();
    private readonly FakeTranslator _inner = new();
    private readonly FakeClock _clock = new();

    public void Dispose() => _folder.Dispose();

    [Fact]
    public void Lets_through_up_to_the_limit()
    {
        var limit = Create(max: 10);

        limit.Translate(["12345"]);
        limit.Translate(["12345"]);

        Assert.Throws<DailyLimitException>(() => limit.Translate(["1"]));
        Assert.Equal(2, _inner.Calls);
    }

    [Fact]
    public void Restarting_the_program_does_not_reset_it()
    {
        Create(max: 10).Translate(["1234567890"]);

        Assert.Throws<DailyLimitException>(() => Create(max: 10).Translate(["1"]));
    }

    [Fact]
    public void Starts_again_the_next_day()
    {
        var limit = Create(max: 10);
        limit.Translate(["1234567890"]);

        _clock.Advance(TimeSpan.FromDays(1));
        limit.Translate(["1234567890"]);

        Assert.Equal(2, _inner.Calls);
    }

    [Fact]
    public void Does_not_count_what_failed()
    {
        var limit = Create(max: 10);

        Assert.Throws<InvalidOperationException>(() => limit.Translate(["FAIL"]));
        limit.Translate(["1234567890"]);

        Assert.Equal(2, _inner.Calls);
    }

    [Fact]
    public void A_text_bigger_than_the_limit_is_an_error_and_not_a_pause()
    {
        Assert.Throws<InvalidOperationException>(() => Create(max: 3).Translate(["1234"]));
        Assert.Equal(0, _inner.Calls);
    }

    private DailyLimit Create(int max) => new(_inner, max, _folder.File("usage.json"), _clock);
}
