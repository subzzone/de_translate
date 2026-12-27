using de_translate.Models;

namespace de_translate.Tests.Helpers;

public static class FakeMaps
{
    public static GameMap Map(string name, params MapEntity[] entities) =>
        new(name, [Lump("default_ents", entities)]);

    public static MapLump Lump(string name, params MapEntity[] entities) => new(name, entities);

    public static MapEntity ServerCommand(string name) => new("point_servercommand", name, []);

    public static MapEntity Sends(string target, string param) =>
        new("trigger_once", "", [new MapConnection(target, "Command", param)]);

    public static MapEntity Sign(string text, SignFont? font = null) => new("point_worldtext", "", [], text, font);

    public static MapEntity Hint(string text) => new("env_hudhint", "hint", [], text);

    public static MapEntity Door() =>
        new("func_door", "door", [new MapConnection("relay", "Trigger", "")]);
}
