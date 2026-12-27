using de_translate.Models;
using de_translate.Output;

namespace de_translate.Tests;

public class SignSizeTests
{
    private static readonly SignFont Font = new(Size: 50, UnitsPerPixel: 0.25);

    // 8 Chinese characters are about 14 latin ones, margin included
    private static readonly ScreenText Sign = new("point_worldtext", "大门打开了吗朋友", "大门打开了吗朋友", Font);

    [Fact]
    public void A_translation_that_fits_keeps_its_size()
    {
        Assert.Null(SizeFor(Sign, new string('a', 14)));
    }

    [Fact]
    public void A_translation_that_does_not_fit_gets_smaller_letters()
    {
        Assert.Equal(0.185, SizeFor(Sign, new string('a', 20))!.Value, precision: 3);
    }

    [Fact]
    public void The_letters_never_go_below_60_percent()
    {
        Assert.Equal(0.15, SizeFor(Sign, new string('a', 500))!.Value, precision: 3);
    }

    [Fact]
    public void Only_the_longest_line_counts()
    {
        Assert.Null(SizeFor(Sign, "aaaaaaaaaa\nbbbbbbbbbb\ncccccccccc"));
    }

    [Fact]
    public void The_widest_sign_of_the_map_shows_the_space_there_is()
    {
        var small = Sign with { Original = "门", Text = "门" };
        var sizes = new SignSize([Translated(Sign, "a"), Translated(small, "a")]);

        Assert.Null(sizes.For(small, new string('a', 14)));
    }

    [Fact]
    public void A_hint_has_no_letters_to_change()
    {
        var hint = new ScreenText("env_hudhint", "Hi", "Hi");

        Assert.Null(SizeFor(hint, new string('a', 500)));
    }

    private static double? SizeFor(ScreenText sign, string translation) =>
        new SignSize([Translated(sign, translation)]).For(sign, translation);

    private static TranslatedMessage Translated(ScreenText sign, string translation) =>
        new("default_ents", sign, translation);
}
