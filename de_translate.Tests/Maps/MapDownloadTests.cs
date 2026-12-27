using de_translate.Maps;
using de_translate.Tests.Helpers;

namespace de_translate.Tests;

public sealed class MapDownloadTests : IDisposable
{
    private readonly TempFolder _maps = new();

    public void Dispose() => _maps.Dispose();

    [Fact]
    public void A_whole_map_is_complete()
    {
        Assert.True(MapDownload.IsComplete(FakeVpk.CreateSplit(_maps.Path, "123")));
    }

    [Fact]
    public void A_map_with_a_missing_part_is_not_complete()
    {
        var file = FakeVpk.CreateSplit(_maps.Path, "123");
        File.Delete(FakeVpk.Part(_maps.Path, "123", 1));

        Assert.False(MapDownload.IsComplete(file));
    }

    [Fact]
    public void A_map_with_a_part_cut_short_is_not_complete()
    {
        var file = FakeVpk.CreateSplit(_maps.Path, "123");
        File.WriteAllBytes(FakeVpk.Part(_maps.Path, "123", 1), new byte[FakeVpk.PartSize - 1]);

        Assert.False(MapDownload.IsComplete(file));
    }

    [Fact]
    public void A_map_in_a_single_file_has_no_parts_to_wait_for()
    {
        var file = _maps.File("123.vpk");
        File.WriteAllBytes(file, FakeVpk.Pack(new FakeFile("maps", "ze_test", "vpk", [1, 2, 3])));

        Assert.True(MapDownload.IsComplete(file));
    }

    [Fact]
    public void The_fingerprint_is_the_same_while_nothing_changes()
    {
        var file = FakeVpk.CreateSplit(_maps.Path, "123");

        Assert.Equal(MapDownload.Fingerprint(file), MapDownload.Fingerprint(file));
    }

    [Fact]
    public void The_fingerprint_changes_when_a_part_grows_even_with_the_same_date()
    {
        var file = FakeVpk.CreateSplit(_maps.Path, "123");
        var part = FakeVpk.Part(_maps.Path, "123", 1);
        var date = File.GetLastWriteTimeUtc(part);
        var before = MapDownload.Fingerprint(file);

        File.WriteAllBytes(part, new byte[FakeVpk.PartSize + 1]);
        File.SetLastWriteTimeUtc(part, date);

        Assert.NotEqual(before, MapDownload.Fingerprint(file));
    }

    [Fact]
    public void The_fingerprint_changes_when_a_part_has_a_new_date()
    {
        var file = FakeVpk.CreateSplit(_maps.Path, "123");
        var before = MapDownload.Fingerprint(file);

        File.SetLastWriteTimeUtc(FakeVpk.Part(_maps.Path, "123", 1), new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc));

        Assert.NotEqual(before, MapDownload.Fingerprint(file));
    }
}
