using de_translate.Core;
using de_translate.Maps;
using de_translate.Models;
using de_translate.Output;
using de_translate.Tests.Helpers;
using Newtonsoft.Json.Linq;
using static de_translate.Tests.Helpers.FakeMaps;

namespace de_translate.Tests;

public sealed class EndToEndTests : IDisposable
{
    private readonly TempFolder _maps = new();
    private readonly TempFolder _output = new();

    public void Dispose()
    {
        _maps.Dispose();
        _output.Dispose();
    }

    [Fact]
    public void Translates_a_vpk_into_the_rules_of_StripperCS2()
    {
        FakeMapFile.Create(_maps.File("123.vpk"), new GameMap("ze_test",
        [
            Lump("default_ents", ServerCommand("cmd"), Door(), Sends("cmd", "say Run; mp_roundtime 5"), Sign("Go up")),
            Lump("554#entitylumpname", Hint("Press E"))
        ]));

        new MapTranslator(new FakeTranslator(), new StripperWriter())
            .Run(MapFolder.ReadAll(_maps.Path), _output.Path, force: false);

        AssertRules("default_ents.jsonc", """
            {
              "modify": [
                {
                  "match": { "io": [ { "overrideparam": "say Run; mp_roundtime 5" } ] },
                  "replace": { "io": { "overrideparam": "say [es] Run; mp_roundtime 5" } }
                },
                {
                  "match": { "classname": "point_worldtext", "message": "Go up" },
                  "replace": { "message": "[es] Go up" }
                }
              ]
            }
            """);

        AssertRules("554#entityLumpName.jsonc", """
            {
              "modify": [
                {
                  "match": { "classname": "env_hudhint", "message": "Press E" },
                  "replace": { "message": "[es] Press E" }
                }
              ]
            }
            """);
    }

    private void AssertRules(string file, string expected)
    {
        var written = JToken.Parse(File.ReadAllText(_output.File("ze_test", file)));

        Assert.True(JToken.DeepEquals(JToken.Parse(expected), written), written.ToString());
    }
}
