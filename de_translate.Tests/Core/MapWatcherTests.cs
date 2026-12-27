using de_translate.Core;
using de_translate.Models;
using de_translate.Output;
using de_translate.Tests.Helpers;
using de_translate.Translation;
using static de_translate.Tests.Helpers.FakeMaps;

namespace de_translate.Tests;

public sealed class MapWatcherTests : IDisposable
{
    private readonly TempFolder _maps = new();
    private readonly TempFolder _output = new();
    private readonly FakeTranslator _translator = new();
    private readonly FakeClock _clock = new();
    private readonly StripperWriter _writer = new();
    private readonly Dictionary<string, string> _texts = [];
    private int _mapsRead;

    public void Dispose()
    {
        _maps.Dispose();
        _output.Dispose();
    }

    [Fact]
    public void Translates_a_map_once_it_stops_changing()
    {
        var watcher = Watcher();
        Download("111");

        Check(watcher);
        Assert.False(IsTranslated("111"));

        Check(watcher);
        Assert.True(IsTranslated("111"));
    }

    [Fact]
    public void Waits_for_a_paused_download_however_long_it_takes()
    {
        var watcher = Watcher();
        Download("111");
        var part = FakeVpk.Part(_maps.File("111"), "111", 1);
        File.WriteAllBytes(part, new byte[10]);

        Check(watcher, times: 50);
        Assert.False(IsTranslated("111"));

        File.WriteAllBytes(part, new byte[FakeVpk.PartSize]);

        Check(watcher, times: 2);
        Assert.True(IsTranslated("111"));
    }

    [Fact]
    public void A_map_still_downloading_does_not_stop_the_others()
    {
        var watcher = Watcher();
        Download("111");
        Download("222");
        Download("333");
        File.Delete(FakeVpk.Part(_maps.File("111"), "111", 0));

        Check(watcher, times: 2);

        Assert.False(IsTranslated("111"));
        Assert.True(IsTranslated("222"));
        Assert.True(IsTranslated("333"));
    }

    [Fact]
    public void Translates_every_map_of_a_file()
    {
        Download("111", "One|Two");

        Check(Watcher(), times: 2);

        Assert.True(IsTranslated("111"));
        Assert.True(IsTranslated("111_2"));
    }

    [Fact]
    public void Translates_each_map_only_once()
    {
        var watcher = Watcher();
        Download("111");

        Check(watcher, times: 10);

        Assert.Equal(1, _translator.Calls);
    }

    [Fact]
    public void Does_not_repeat_what_was_done_before_restarting()
    {
        Download("111");
        Check(Watcher(), times: 2);
        Check(Watcher(), times: 2);

        Assert.Equal(1, _translator.Calls);
    }

    [Fact]
    public void Translates_again_when_the_map_is_updated()
    {
        var watcher = Watcher();
        Download("111", "Old text");
        Check(watcher, times: 2);

        // new content, old date
        Download("111", "New text", parts: 3);
        foreach (var file in Directory.GetFiles(_maps.File("111")))
            File.SetLastWriteTimeUtc(file, new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc));

        Check(watcher, times: 2);

        Assert.Contains("[es] New text", File.ReadAllText(_output.File("111", "default_ents.jsonc")));
    }

    [Fact]
    public void Notices_an_update_that_arrived_while_it_was_closed()
    {
        Download("111", "Old text");
        Check(Watcher(), times: 2);

        Download("111", "New text");
        File.SetLastWriteTimeUtc(FakeVpk.Part(_maps.File("111"), "111", 0), DateTime.UtcNow.AddMinutes(1));
        Check(Watcher(), times: 2);

        Assert.Contains("[es] New text", File.ReadAllText(_output.File("111", "default_ents.jsonc")));
    }

    [Fact]
    public void After_three_failures_it_only_tries_once_per_hour()
    {
        var watcher = Watcher();
        Download("111", "FAIL");

        Check(watcher, times: 20);
        Assert.Equal(3, _translator.Calls);

        _clock.Advance(TimeSpan.FromHours(1));
        Check(watcher, times: 20);
        Assert.Equal(4, _translator.Calls);
    }

    [Fact]
    public void Pauses_at_the_daily_limit_and_continues_the_next_day()
    {
        var limit = new DailyLimit(_translator, 10, _output.File("usage.json"), _clock);
        var watcher = Watcher(limit);
        Download("111", "12345678");
        Download("222", "12345678");

        Check(watcher, times: 20);
        Assert.True(IsTranslated("111"));
        Assert.False(IsTranslated("222"));
        Assert.Equal(2, _mapsRead);   // not opened again while paused

        _clock.Advance(TimeSpan.FromDays(1));
        Check(watcher);
        Assert.True(IsTranslated("222"));
    }

    [Fact]
    public void Keeps_going_when_the_folder_is_not_available()
    {
        var watcher = Watcher();

        watcher.CheckAll(_maps.File("not-connected"), _output.Path);
        Download("111");
        Check(watcher, times: 2);

        Assert.True(IsTranslated("111"));
    }

    private MapWatcher Watcher(ITranslator? translator = null) =>
        new(new MapTranslator(translator ?? _translator, _writer), _writer, Read, _clock);

    private void Check(MapWatcher watcher, int times = 1)
    {
        for (var i = 0; i < times; i++) watcher.CheckAll(_maps.Path, _output.Path);
    }

    private void Download(string id, string text = "Hello", int parts = 2)
    {
        FakeVpk.CreateSplit(_maps.File(id), id, parts);
        _texts[id] = text;
    }

    // a | in the text separates several maps of the same file
    private IReadOnlyList<GameMap> Read(string file)
    {
        _mapsRead++;

        var id = Path.GetFileName(Path.GetDirectoryName(file))!;
        return _texts[id].Split('|')
            .Select((text, i) => Map(i == 0 ? id : $"{id}_{i + 1}", ServerCommand("cmd"), Sends("cmd", $"say {text}")))
            .ToList();
    }

    private bool IsTranslated(string id) => _writer.Exists(_output.Path, id);
}
