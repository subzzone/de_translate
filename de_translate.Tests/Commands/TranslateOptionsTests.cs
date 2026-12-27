using System.CommandLine;
using System.CommandLine.Parsing;
using de_translate.Commands;
using de_translate.Config;

namespace de_translate.Tests;

public class TranslateOptionsTests
{
    [Fact]
    public void What_the_user_types_wins_over_the_config_file()
    {
        var (options, args) = Type("--maps-folder typed", new ConfigData { WatchFolder = "from-config" });

        Assert.Equal("typed", options.MapsFolder(args));
    }

    [Fact]
    public void What_the_user_does_not_type_comes_from_the_config_file()
    {
        var (options, args) = Type("", new ConfigData { WatchFolder = "maps", OutputFolder = "translations" });

        Assert.Equal("maps", options.MapsFolder(args));
        Assert.Equal("translations", options.JsonFolder(args));
    }

    [Fact]
    public void Says_what_is_missing_and_where_to_write_it()
    {
        var (options, args) = Type("", new ConfigData());

        var error = Assert.Throws<InvalidOperationException>(() => options.MapsFolder(args));

        Assert.Contains("maps-folder", error.Message);
        Assert.Contains("config.json", error.Message);
    }

    private static (TranslateOptions Options, ParseResult Args) Type(string arguments, ConfigData config)
    {
        var options = new TranslateOptions(config);
        var command = new Command("translate-all");
        options.AddTo(command);

        return (options, command.Parse(arguments));
    }
}
