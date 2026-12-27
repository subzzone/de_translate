using de_translate.Maps;
using de_translate.Models;
using static de_translate.Tests.Helpers.FakeMaps;

namespace de_translate.Tests;

public class ScreenTextFinderTests
{
    [Fact]
    public void Finds_signs_and_hints()
    {
        Assert.Equal(["Go up", "Press E"], Find(Sign("Go up"), Door(), Hint("Press E")).Select(t => t.Text));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" \n")]
    [InlineData("200")]
    public void Ignores_signs_without_words(string text)
    {
        Assert.Empty(Find(Sign(text)));
    }

    [Fact]
    public void Ignores_the_message_of_other_entities()
    {
        Assert.Empty(Find(new MapEntity("ambient_generic", "", [], "sounds/door.wav")));
    }

    [Fact]
    public void Two_equal_signs_need_only_one_rule()
    {
        Assert.Single(Find(Sign("Go up"), Sign("Go up")));
    }

    [Fact]
    public void Equal_signs_with_letters_of_different_size_have_no_font()
    {
        var small = Sign("Go up", new SignFont(50, 0.25));
        var big = Sign("Go up", new SignFont(600, 0.25));

        Assert.Null(Assert.Single(Find(small, big)).Font);
    }

    private static List<ScreenText> Find(params MapEntity[] entities) =>
        ScreenTextFinder.Find(Lump("default_ents", entities));
}
