using de_translate.Models;
using de_translate.Output;
using de_translate.Tests.Helpers;
using Newtonsoft.Json.Linq;

namespace de_translate.Tests;

public sealed class StripperWriterTests : IDisposable
{
    private readonly TempFolder _output = new();
    private readonly StripperWriter _writer = new();

    public void Dispose() => _output.Dispose();

    [Fact]
    public void Writes_a_chat_message_as_StripperCS2_expects()
    {
        AssertRule("""
            {
              "match": { "io": [ { "overrideparam": "com say Hello; quit" } ] },
              "replace": { "io": { "overrideparam": "com say Hola; quit" } }
            }
            """,
            Say("default_ents", new SayMessage("com say Hello; quit", "com say", "Hello", "; quit")));
    }

    [Fact]
    public void Writes_a_sign_as_StripperCS2_expects_and_keeps_the_spaces_around_it()
    {
        AssertRule("""
            {
              "match": { "classname": "point_worldtext", "message": " Hello\t\n" },
              "replace": { "message": " Hola\t\n" }
            }
            """,
            new TranslatedMessage("default_ents", new ScreenText("point_worldtext", " Hello\t\n", "Hello"), "Hola"));
    }

    [Fact]
    public void Writes_the_new_size_when_the_sign_does_not_fit()
    {
        var sign = new ScreenText("point_worldtext", "Hi", "Hi", new SignFont(50, 0.25));

        AssertRule("""
            {
              "match": { "classname": "point_worldtext", "message": "Hi" },
              "replace": { "message": "Hello, my friend", "world_units_per_pixel": "0.15" }
            }
            """,
            new TranslatedMessage("default_ents", sign, "Hello, my friend"));
    }

    [Fact]
    public void Two_messages_of_the_same_command_share_one_rule()
    {
        const string command = "say One; say Two";

        AssertRule("""
            {
              "match": { "io": [ { "overrideparam": "say One; say Two" } ] },
              "replace": { "io": { "overrideparam": "say Hola; say Hola" } }
            }
            """,
            Say("default_ents", new SayMessage(command, "say", "One")),
            Say("default_ents", new SayMessage(command, "; say", "Two")));
    }

    [Fact]
    public void Writes_one_file_per_lump()
    {
        Write(Say("default_ents"), Say("boss"), Say("default_ents"));

        Assert.Equal(["boss.jsonc", "default_ents.jsonc"], FilesOf("ze_test"));
    }

    [Fact]
    public void Writes_entityLumpName_with_the_upper_case_of_the_game()
    {
        Write(Say("554#entitylumpname"));

        Assert.Equal(["554#entityLumpName.jsonc"], FilesOf("ze_test"));
    }

    [Fact]
    public void A_map_exists_only_after_writing_something()
    {
        Write();
        Assert.False(_writer.Exists(_output.Path, "ze_test"));

        Write(Say("default_ents"));
        Assert.True(_writer.Exists(_output.Path, "ze_test"));
    }

    [Fact]
    public void Leaves_nothing_behind_when_one_file_fails()
    {
        // a folder in the way makes the second file fail
        Directory.CreateDirectory(_output.File("ze_test", "boss.jsonc.tmp"));

        Assert.ThrowsAny<Exception>(() => Write(Say("default_ents"), Say("boss")));

        Assert.Empty(FilesOf("ze_test"));
    }

    private void AssertRule(string expected, params TranslatedMessage[] messages)
    {
        Write(messages);

        var json = JToken.Parse(File.ReadAllText(_output.File("ze_test", "default_ents.jsonc")));
        var rule = Assert.Single(json["modify"]!);

        Assert.True(JToken.DeepEquals(JToken.Parse(expected), rule), rule.ToString());
    }

    private void Write(params TranslatedMessage[] messages) => _writer.Write(_output.Path, "ze_test", messages);

    private static TranslatedMessage Say(string lump, SayMessage? message = null) =>
        new(lump, message ?? new SayMessage("say Hello", "say", "Hello"), "Hola");

    private string[] FilesOf(string map) =>
        Directory.GetFiles(_output.File(map)).Select(file => Path.GetFileName(file)).Order(StringComparer.Ordinal).ToArray();
}
