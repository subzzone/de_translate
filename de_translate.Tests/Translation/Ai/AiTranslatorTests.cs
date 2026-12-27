using de_translate.Tests.Helpers;
using de_translate.Translation.Ai;

namespace de_translate.Tests;

public class AiTranslatorTests
{
    private readonly FakeAi _ai = new();

    [Fact]
    public void Keeps_the_order_even_if_the_ai_answers_in_another_one()
    {
        Assert.Equal(["[en] One", "[en] Two", "[en] Three"], Translate("One", "Two", "Three"));
    }

    [Fact]
    public void Asks_only_once_for_equal_texts()
    {
        Assert.Equal(["[en] One", "[en] Two", "[en] One"], Translate("One", "Two", "One"));
        Assert.Equal(["One", "Two"], Assert.Single(_ai.Requests));
    }

    [Fact]
    public void Asks_again_only_for_the_texts_with_wrong_numbers()
    {
        _ai.Answers("还有20s", "20 years left", "20 s left");

        Assert.Equal(["[en] Run", "20 s left"], Translate("Run", "还有20s"));
        Assert.Equal(2, _ai.Requests.Count);
        Assert.Equal(["还有20s"], _ai.Requests[1]);
    }

    [Fact]
    public void Adds_the_missing_time_after_three_wrong_answers()
    {
        _ai.Answers("还有20s", "20 years left");

        Assert.Equal(["20 years left (20 s)"], Translate("还有20s"));
        Assert.Equal(3, _ai.Requests.Count);
    }

    [Fact]
    public void Asks_again_when_the_ai_forgets_a_text()
    {
        _ai.Answers("Two", null, "[en] Two");

        Assert.Equal(["[en] One", "[en] Two"], Translate("One", "Two"));
    }

    [Fact]
    public void Asks_again_when_the_ai_returns_the_text_without_translating_it()
    {
        _ai.Answers("大门打开了", "大门打开了", "The gate is open");

        Assert.Equal(["The gate is open"], Translate("大门打开了"));
    }

    [Fact]
    public void Accepts_a_text_that_was_already_in_the_language()
    {
        _ai.Answers("Good luck", "Good luck");

        Assert.Equal(["Good luck"], Translate("Good luck"));
        Assert.Single(_ai.Requests);
    }

    [Fact]
    public void Leaves_the_original_when_the_ai_never_answers()
    {
        _ai.Answers("大门打开了", [null]);

        Assert.Equal(["大门打开了"], Translate("大门打开了"));
    }

    [Fact]
    public void Sends_the_names_of_the_first_group_with_the_next_one()
    {
        _ai.NamesToAnswer["毁灭菇"] = "Doom-shroom";

        Translate(Enumerable.Range(1, 200).Select(i => $"Text {i}").ToArray());

        Assert.Equal([150, 50], _ai.Requests.Select(texts => texts.Length));
        Assert.DoesNotContain("Doom-shroom", _ai.NamesReceived[0]);
        Assert.Contains("Doom-shroom", _ai.NamesReceived[1]);
    }

    private IReadOnlyList<string> Translate(params string[] texts) => new AiTranslator("en", _ai).Translate(texts);
}
