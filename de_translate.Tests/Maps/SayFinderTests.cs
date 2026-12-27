using de_translate.Maps;
using de_translate.Models;
using static de_translate.Tests.Helpers.FakeMaps;

namespace de_translate.Tests;

public class SayFinderTests
{
    [Fact]
    public void Finds_a_message_even_with_a_door_before_it()
    {
        var message = Assert.Single(Find(Door(), ServerCommand("cmd"), Sends("cmd", "say Hello")));

        Assert.Equal(new SayMessage("say Hello", "say", "Hello"), message);
    }

    [Fact]
    public void Finds_messages_sent_to_different_server_commands()
    {
        var messages = Find(
            ServerCommand("cmd1"), ServerCommand("cmd2"),
            Sends("cmd1", "say One"), Sends("cmd2", "say Two"));

        Assert.Equal(["One", "Two"], messages.Select(m => m.Text));
    }

    [Fact]
    public void Finds_a_message_whose_server_command_is_in_another_lump()
    {
        var map = new GameMap("ze_test",
        [
            Lump("default_ents", ServerCommand("cmd")),
            Lump("boss", Sends("cmd", "say Boss is here"))
        ]);

        var lump = Assert.Single(SayFinder.Find(map));

        Assert.Equal("boss", lump.Key);
        Assert.Equal("Boss is here", Assert.Single(lump.Value).Text);
    }

    [Fact]
    public void Removes_exact_duplicates_but_keeps_different_case()
    {
        var messages = Find(
            ServerCommand("cmd"),
            Sends("cmd", "say GO"), Sends("cmd", "say GO"), Sends("cmd", "say go"));

        Assert.Equal(["GO", "go"], messages.Select(m => m.Text));
    }

    [Fact]
    public void Keeps_the_original_exactly_as_it_is_in_the_map()
    {
        var message = Assert.Single(Find(ServerCommand("cmd"), Sends("cmd", "say  ** Hello **  ")));

        Assert.Equal("say  ** Hello **  ", message.Original);
        Assert.Equal("** Hello **", message.Text);
    }

    [Theory]
    [InlineData("say Hello; mp_roundtime 5", "Hello", "; mp_roundtime 5")]
    [InlineData("say Hello ;quit;", "Hello", ";quit;")]
    [InlineData("say \"Hello; friend\"", "\"Hello; friend\"", "")]
    [InlineData("say Hello", "Hello", "")]
    public void Separates_the_message_from_other_commands(string param, string text, string rest)
    {
        var message = Assert.Single(Find(ServerCommand("cmd"), Sends("cmd", param)));

        Assert.Equal(text, message.Text);
        Assert.Equal(rest, message.Rest);
        Assert.Equal(param, message.Original);
    }

    [Theory]
    [InlineData("say One; say Two", "say One", "; say Two")]
    [InlineData("say One;SAY_TEAM Two; quit", "say One", ";say_team Two; quit")]
    [InlineData("say One; mp_roundtime 5; say Two", "say One", "; mp_roundtime 5; say Two")]
    public void Finds_every_say_of_the_same_command(string param, string first, string second)
    {
        var messages = Find(ServerCommand("cmd"), Sends("cmd", param));

        Assert.Equal(["One", "Two"], messages.Select(m => m.Text));
        Assert.Equal([first, second], messages.Select(m => $"{m.Command} {m.Text}{m.Rest}"));
    }

    [Fact]
    public void Finds_a_say_that_goes_after_another_command()
    {
        var message = Assert.Single(Find(ServerCommand("cmd"), Sends("cmd", "mp_roundtime 5; say Hello")));

        Assert.Equal("mp_roundtime 5; say", message.Command);
        Assert.Equal("Hello", message.Text);
    }

    [Theory]
    [InlineData("say_team Hello", "say_team")]
    [InlineData("com say Hello", "com say")]
    [InlineData("SAY Hello", "say")]
    public void Separates_the_command_from_the_text(string param, string command)
    {
        var message = Assert.Single(Find(ServerCommand("cmd"), Sends("cmd", param)));

        Assert.Equal(command, message.Command);
        Assert.Equal("Hello", message.Text);
    }

    [Theory]
    [InlineData("mp_restartgame 1")]
    [InlineData("sayonara")]
    [InlineData("say ")]
    [InlineData("say ; quit")]
    [InlineData("")]
    public void Ignores_what_is_not_a_message(string param)
    {
        Assert.Empty(Find(ServerCommand("cmd"), Sends("cmd", param)));
    }

    [Fact]
    public void Ignores_messages_sent_to_something_that_is_not_a_server_command()
    {
        Assert.Empty(Find(ServerCommand("cmd"), Sends("door", "say Hello")));
    }

    [Fact]
    public void Ignores_an_order_that_is_not_to_run_a_command()
    {
        var trigger = new MapEntity("trigger_once", "", [new MapConnection("cmd", "AddOutput", "say Hello")]);

        Assert.Empty(Find(ServerCommand("cmd"), trigger));
    }

    private static List<SayMessage> Find(params MapEntity[] entities) =>
        SayFinder.Find(Map("ze_test", entities)).SelectMany(lump => lump.Value).ToList();
}
