using de_translate.Config;
using de_translate.Tests.Helpers;

namespace de_translate.Tests;

public sealed class ConfigLoaderTests : IDisposable
{
    private readonly TempFolder _folder = new();

    public void Dispose() => _folder.Dispose();

    [Fact]
    public void Without_a_file_it_uses_the_defaults()
    {
        var config = ConfigLoader.Load(_folder.File("config.json"));

        Assert.Equal("es", config.Language);
        Assert.Equal("google", config.Translator);
        Assert.Equal("stripper", config.Format);
        Assert.Equal("", config.OutputFolder);
    }

    [Fact]
    public void What_the_file_does_not_say_keeps_its_default()
    {
        var config = Load("""{ "OutputFolder": "out", "Language": "ja" }""");

        Assert.Equal("out", config.OutputFolder);
        Assert.Equal("ja", config.Language);
        Assert.Equal("google", config.Translator);
    }

    [Fact]
    public void A_file_with_errors_fails_with_a_clear_message()
    {
        var error = Assert.Throws<InvalidOperationException>(() => Load("{ not json"));

        Assert.Contains("config.json", error.Message);
    }

    private ConfigData Load(string json)
    {
        var file = _folder.File("config.json");
        File.WriteAllText(file, json);

        return ConfigLoader.Load(file);
    }
}
