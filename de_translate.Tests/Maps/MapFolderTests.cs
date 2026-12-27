using de_translate.Maps;
using de_translate.Tests.Helpers;

namespace de_translate.Tests;

[Collection("Exit code")]
public sealed class MapFolderTests : IDisposable
{
    private readonly TempFolder _maps = new();

    public void Dispose()
    {
        _maps.Dispose();
        Environment.ExitCode = 0;
    }

    [Theory]
    [InlineData("123.vpk")]
    [InlineData("123_dir.vpk")]
    public void Finds_a_map_by_its_workshop_id(string fileName)
    {
        Create("123_000.vpk", "1234_dir.vpk", fileName);

        Assert.Equal(_maps.File(fileName), MapFolder.FindById(_maps.Path, "123"));
    }

    [Fact]
    public void Looks_inside_subfolders()
    {
        Directory.CreateDirectory(_maps.File("123"));
        Create(Path.Combine("123", "123_dir.vpk"), Path.Combine("123", "123_000.vpk"));

        Assert.Equal([_maps.File("123", "123_dir.vpk")], MapFolder.FindFiles(_maps.Path));
    }

    [Fact]
    public void Fails_when_the_id_does_not_exist()
    {
        Create("123_000.vpk");

        var error = Assert.Throws<InvalidOperationException>(() => MapFolder.FindById(_maps.Path, "123"));

        Assert.Contains("123", error.Message);
    }

    [Fact]
    public void Fails_when_the_folder_does_not_exist()
    {
        Assert.Throws<InvalidOperationException>(() => MapFolder.ReadAll(_maps.File("nope")).ToList());
    }

    [Fact]
    public void A_broken_file_is_reported_but_does_not_stop_the_program()
    {
        Create("broken.vpk");

        Assert.Empty(MapFolder.ReadAll(_maps.Path));
        Assert.Equal(1, Environment.ExitCode);
    }

    private void Create(params string[] names)
    {
        foreach (var name in names)
            File.WriteAllText(_maps.File(name), "this is not a real vpk");
    }
}
