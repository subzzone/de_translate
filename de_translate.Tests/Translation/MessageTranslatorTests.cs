using de_translate.Models;
using de_translate.Tests.Helpers;
using de_translate.Translation;

namespace de_translate.Tests;

public class MessageTranslatorTests
{
    private readonly FakeTranslator _translator = new();

    [Fact]
    public void Translates_the_whole_map_in_a_single_request()
    {
        var result = Translate(new()
        {
            ["default_ents"] = [new SayMessage("say One", "say", "One")],
            ["boss"] = [new SayMessage("say Two", "say", "Two")]
        });

        Assert.Equal([("default_ents", "[es] One"), ("boss", "[es] Two")], result.Select(m => (m.Lump, m.Text)));
        Assert.Equal(1, _translator.Calls);
    }

    [Fact]
    public void A_map_without_texts_makes_no_requests()
    {
        Assert.Empty(Translate([]));
        Assert.Equal(0, _translator.Calls);
    }

    [Fact]
    public void Only_the_chat_is_cleaned_because_a_sign_is_not_a_command()
    {
        const string text = "Run; now\nin 30 segundos";

        var result = Translate(new()
        {
            ["default_ents"] = [new SayMessage($"say {text}", "say", text), new ScreenText("point_worldtext", text, text)]
        });

        Assert.Equal(["[es] Run, now in 30 s", $"[es] {text}"], result.Select(m => m.Text));
    }

    private List<TranslatedMessage> Translate(Dictionary<string, List<MapText>> texts) =>
        MessageTranslator.Translate(texts, _translator);
}
