using de_translate.Maps;
using de_translate.Models;
using de_translate.Tests.Helpers;
using static de_translate.Tests.Helpers.FakeMaps;

namespace de_translate.Tests;

public sealed class MapReaderTests : IDisposable
{
    private readonly TempFolder _folder = new();

    public void Dispose() => _folder.Dispose();

    [Fact]
    public void Reads_the_name_and_the_lumps_of_a_map()
    {
        var map = Read(new GameMap("ze_test", [Lump("default_ents", Door()), Lump("554#entitylumpname", Door())]));

        Assert.Equal("ze_test", map.Name);
        Assert.Equal(["default_ents", "554#entitylumpname"], map.Lumps.Select(lump => lump.Name));
    }

    [Fact]
    public void Reads_the_commands_that_an_entity_sends()
    {
        var entity = ReadEntity(Sends("cmd", "say 你好"));

        Assert.Equal("trigger_once", entity.ClassName);
        Assert.Equal(new MapConnection("cmd", "Command", "say 你好"), Assert.Single(entity.Connections));
    }

    [Fact]
    public void Reads_the_text_and_the_letters_of_a_sign()
    {
        var entity = ReadEntity(Sign("Go up\nQuickly", new SignFont(50, 0.25)));

        Assert.Equal("point_worldtext", entity.ClassName);
        Assert.Equal("Go up\nQuickly", entity.Message);
        Assert.Equal(new SignFont(50, 0.25), entity.Font);
    }

    [Fact]
    public void Ignores_the_entities_of_the_skybox()
    {
        var map = Read(new GameMap("ze_test", [Lump("default_ents", Door()), Lump("skybox_ents", Door())]));

        Assert.Equal("default_ents", Assert.Single(map.Lumps).Name);
    }

    [Fact]
    public void Reads_every_map_of_the_file()
    {
        var file = CreatePack(Map("ze_one", Sign("One")), Map("ze_two", Sign("Two")));

        var maps = MapReader.Read(file);

        Assert.Equal(["ze_one", "ze_two"], maps.Select(map => map.Name));
        Assert.Equal(["One", "Two"], maps.Select(map => map.Lumps.Single().Entities.Single().Message));
    }

    [Fact]
    public void Ignores_the_map_of_the_skybox()
    {
        var file = CreatePack(Map("ze_test_skybox", Door()), Map("ze_test", Door()));

        Assert.Equal("ze_test", Assert.Single(MapReader.Read(file)).Name);
    }

    [Fact]
    public void Does_not_open_a_map_inside_another_one()
    {
        var inner = File.ReadAllBytes(CreatePack(Map("ze_inner", Door())));
        var file = _folder.File("outer.vpk");
        File.WriteAllBytes(file, FakeVpk.Pack(new FakeFile("maps", "ze_test", "vpk", inner)));

        Assert.Empty(Assert.Single(MapReader.Read(file)).Lumps);
    }

    [Fact]
    public void A_file_without_a_map_gives_nothing()
    {
        var file = _folder.File("model.vpk");
        File.WriteAllBytes(file, FakeVpk.Pack(new FakeFile("models", "chair", "vmdl_c", [1, 2, 3])));

        Assert.Empty(MapReader.Read(file));
    }

    [Theory]
    [InlineData("../../evil", "default_ents")]
    [InlineData("ze_test", "../../evil")]
    public void Rejects_a_map_whose_names_leave_the_output_folder(string map, string lump)
    {
        var file = FakeMapFile.Create(_folder.File("123.vpk"), new GameMap(map, [Lump(lump, Door())]));

        var error = Assert.Throws<InvalidOperationException>(() => MapReader.Read(file));

        Assert.Contains("../../evil", error.Message);
    }

    private string CreatePack(params GameMap[] maps) => FakeMapFile.Create(_folder.File("123.vpk"), maps);

    private GameMap Read(GameMap map) => Assert.Single(MapReader.Read(CreatePack(map)));

    private MapEntity ReadEntity(MapEntity entity) =>
        Assert.Single(Assert.Single(Read(Map("ze_test", entity)).Lumps).Entities);
}
