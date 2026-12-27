using de_translate.Output;

namespace de_translate.Tests;

public class WriterFactoryTests
{
    [Fact]
    public void An_unknown_format_says_which_ones_are_available()
    {
        var error = Assert.Throws<InvalidOperationException>(() => WriterFactory.Create("nope"));

        Assert.Contains("'nope'", error.Message);
        Assert.Contains("stripper", error.Message);
    }

    [Fact]
    public void The_name_can_be_written_in_upper_or_lower_case()
    {
        Assert.IsType<StripperWriter>(WriterFactory.Create("Stripper"));
    }
}
