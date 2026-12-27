using de_translate.Core;
using de_translate.Models;
using de_translate.Output;
using de_translate.Tests.Helpers;
using static de_translate.Tests.Helpers.FakeMaps;

namespace de_translate.Tests;

[Collection("Exit code")]
public sealed class MapTranslatorTests : IDisposable
{
    private readonly TempFolder _output = new();
    private readonly FakeTranslator _translator = new();
    private readonly StripperWriter _writer = new();

    public void Dispose()
    {
        _output.Dispose();
        Environment.ExitCode = 0;
    }

    [Fact]
    public void Translates_and_saves_a_map()
    {
        Run(force: false, MapSaying("ze_one", "Hello"));

        var json = File.ReadAllText(_output.File("ze_one", "default_ents.jsonc"));

        Assert.Contains("say Hello", json);
        Assert.Contains("say [es] Hello", json);
    }

    [Fact]
    public void Skips_maps_already_translated_without_paying()
    {
        Run(force: false, MapSaying("ze_one", "Hello"));
        Run(force: false, MapSaying("ze_one", "Hello"));

        Assert.Equal(1, _translator.Calls);
    }

    [Fact]
    public void Force_translates_them_again()
    {
        Run(force: false, MapSaying("ze_one", "Hello"));
        Run(force: true, MapSaying("ze_one", "Bye"));

        Assert.Contains("say [es] Bye", File.ReadAllText(_output.File("ze_one", "default_ents.jsonc")));
    }

    [Fact]
    public void One_broken_map_does_not_stop_the_others()
    {
        Run(force: false, MapSaying("ze_one", "FAIL"), MapSaying("ze_two", "Hello"));

        Assert.False(_writer.Exists(_output.Path, "ze_one"));
        Assert.True(_writer.Exists(_output.Path, "ze_two"));
        Assert.Equal(1, Environment.ExitCode);
    }

    [Fact]
    public void Does_not_pay_when_the_result_cannot_be_saved()
    {
        // a file where the folder should be
        var notAFolder = _output.File("file.txt");
        File.WriteAllText(notAFolder, "");

        new MapTranslator(_translator, _writer).Run([MapSaying("ze_one", "Hello")], notAFolder, force: false);

        Assert.Equal(0, _translator.Calls);
        Assert.Equal(1, Environment.ExitCode);
    }

    [Fact]
    public void Does_not_leave_the_write_test_behind()
    {
        Run(force: false, MapSaying("ze_one", "Hello"));

        Assert.Empty(Directory.GetFiles(_output.Path));
    }

    private void Run(bool force, params GameMap[] maps) =>
        new MapTranslator(_translator, _writer).Run(maps, _output.Path, force);

    private static GameMap MapSaying(string name, string text) =>
        Map(name, ServerCommand("cmd"), Sends("cmd", $"say {text}"));
}
