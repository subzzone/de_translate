using de_translate.Translation;

namespace de_translate.Tests;

public class TranslatorFactoryTests
{
    [Fact]
    public void An_unknown_translator_says_which_ones_are_available()
    {
        var error = Assert.Throws<InvalidOperationException>(
            () => TranslatorFactory.Create("nope", "es", translate: true, maxCharactersPerDay: 0));

        Assert.Contains("'nope'", error.Message);
        Assert.Contains("google, libre, gemini, claude", error.Message);
    }

    [Fact]
    public void The_name_can_be_written_in_upper_or_lower_case()
    {
        Assert.IsType<CachedTranslator>(
            TranslatorFactory.Create("GOOGLE", "es", translate: true, maxCharactersPerDay: 0));
    }

    [Fact]
    public void A_paid_translator_respects_the_daily_limit()
    {
        var google = TranslatorFactory.Create("google", "es", translate: true, maxCharactersPerDay: 3);

        var error = Assert.Throws<InvalidOperationException>(() => google.Translate(["Hello"]));

        Assert.Contains("MaxCharactersPerDay", error.Message);
    }

    [Fact]
    public void Without_translating_the_texts_stay_the_same()
    {
        var translator = TranslatorFactory.Create("google", "es", translate: false, maxCharactersPerDay: 0);

        Assert.Equal(["Hello", "Bye"], translator.Translate(["Hello", "Bye"]));
    }
}
