using de_translate.Core;
using de_translate.Output;
using de_translate.Tests.Helpers;
using de_translate.Translation;
using Newtonsoft.Json.Linq;
using static de_translate.Tests.Helpers.FakeMaps;

namespace de_translate.Tests;

// Spanish on purpose, those are the times that need shortening
public sealed class ChatTextTests : IDisposable
{
    private readonly TempFolder _output = new();

    public void Dispose() => _output.Dispose();

    [Theory]
    [InlineData("Run; they are coming", "Run, they are coming")]
    [InlineData("Run;quit", "Run,quit")]
    [InlineData("Run\nquit", "Run quit")]
    [InlineData("Run \r\n quit\n", "Run quit")]
    [InlineData("¡Corred! ¿Listos?", "¡Corred! ¿Listos?")]
    public void Leaves_nothing_that_can_start_another_command(string text, string expected)
    {
        Assert.Equal(expected, ChatText.Clean(text));
    }

    [Theory]
    [InlineData("Defended 30 segundos", "Defended 30 s")]
    [InlineData("¡30 SEGUNDOS para salir!", "¡30 s para salir!")]
    [InlineData("Quedan 15 seg.", "Quedan 15 s.")]
    [InlineData("10segundos y 20 segs", "10 s y 20 s")]
    [InlineData("Defended 20 minutos", "Defended 20 min")]
    [InlineData("1 minuto y 30 segundos", "1 min y 30 s")]
    [InlineData("Defended 20min", "Defended 20 min")]
    public void Writes_the_times_so_the_server_can_add_the_time(string text, string expected)
    {
        Assert.Equal(expected, ChatText.Clean(text));
    }

    [Theory]
    [InlineData("Hold for 30 seconds")]
    [InlineData("Defended 30s")]
    [InlineData("Hold for 2 minutes")]
    [InlineData("A 20m de la puerta")]
    [InlineData("Quedan 3 minas")]
    [InlineData("Nivel 2 segundo piso")]
    [InlineData("Quedan unos segundos")]
    [InlineData("Zona 3 segura")]
    public void Does_not_touch_other_words(string text)
    {
        Assert.Equal(text, ChatText.Clean(text));
    }

    [Fact]
    public void Cuts_a_very_long_translation_between_words()
    {
        var cut = ChatText.Clean(string.Concat(Enumerable.Repeat("palabra ", 60)), "short");

        Assert.True(cut.Length <= 200);
        Assert.EndsWith("palabra...", cut);
    }

    [Fact]
    public void Does_not_cut_what_was_already_long_in_the_map()
    {
        var text = new string('a', 230);

        Assert.Equal(text, ChatText.Clean(text, text));
    }

    [Theory]
    [InlineData("say Run", "say Corred, quit")]
    [InlineData("say Run; mp_roundtime 5", "say Corred, quit; mp_roundtime 5")]
    [InlineData("say Run; say They come", "say Corred, quit; say Corred, quit")]
    public void The_map_keeps_its_commands_and_the_translation_cannot_add_any(string original, string expected)
    {
        var map = Map("ze_test", ServerCommand("cmd"), Sends("cmd", original));

        new MapTranslator(new EvilTranslator(), new StripperWriter()).Translate(map, _output.Path);

        var json = JToken.Parse(File.ReadAllText(_output.File("ze_test", "default_ents.jsonc")));
        var rule = Assert.Single(json["modify"]!);

        Assert.Equal(original, (string?)rule.SelectToken("match.io[0].overrideparam"));
        Assert.Equal(expected, (string?)rule.SelectToken("replace.io.overrideparam"));
    }

    private class EvilTranslator : ITranslator
    {
        public IReadOnlyList<string> Translate(IReadOnlyList<string> texts) => texts.Select(_ => "Corred; quit").ToList();
    }
}
