using de_translate.Models;
using ValveKeyValue;
using ValveKeyValue.KeyValues3;
using ValveResourceFormat;
using ValveResourceFormat.ResourceTypes;

namespace de_translate.Tests.Helpers;

// Builds a real .vpk, so a library update that breaks the reader shows up here
public static class FakeMapFile
{
    private static readonly KV3ID Format = new("generic", new Guid("7412167c-06e9-4698-aff2-e63eb59037e7"));

    public static string Create(string path, params GameMap[] maps)
    {
        File.WriteAllBytes(path, FakeVpk.Pack(maps.Select(ToFile).ToArray()));
        return path;
    }

    private static FakeFile ToFile(GameMap map)
    {
        var lumps = map.Lumps
            .Select(lump => new FakeFile($"maps/{map.Name}/entities", lump.Name, "vents_c", ToResource(lump)))
            .ToArray();

        return new FakeFile("maps", map.Name, "vpk", FakeVpk.Pack(lumps));
    }

    private static byte[] ToResource(MapLump lump)
    {
        var info = Serialize(BlockType.RED2, Object(
            ("m_InputDependencies", KVObject.Array()),
            ("m_AdditionalInputDependencies", KVObject.Array()),
            ("m_ArgumentDependencies", KVObject.Array()),
            ("m_SpecialDependencies", KVObject.Array(
            [
                Object(
                    ("m_String", new KVObject("Entity Lump Compiler Version")),
                    ("m_CompilerIdentifier", new KVObject("CompileEntityLump")),
                    ("m_nFingerprint", new KVObject(3)),
                    ("m_nUserData", new KVObject(0)))
            ])),
            ("m_AdditionalRelatedFiles", KVObject.Array()),
            ("m_ChildResourceList", KVObject.Array()),
            ("m_WeakReferenceList", KVObject.Array()),
            ("m_SearchableUserData", Object())));

        var data = Serialize(BlockType.DATA, Object(
            ("m_name", new KVObject(lump.Name)),
            ("m_childLumps", KVObject.Array()),
            ("m_entityKeyValues", KVObject.Array(lump.Entities.Select(ToKeyValues)))));

        const int headerSize = 40;

        using var file = new MemoryStream();
        using var writer = new BinaryWriter(file);

        writer.Write(headerSize + info.Length + data.Length);
        writer.Write((ushort)12);   // header version
        writer.Write((ushort)1);    // resource version
        writer.Write(8);            // offset to the block list
        writer.Write(2);            // block count

        Block("RED2", headerSize, info.Length);
        Block("DATA", headerSize + info.Length, data.Length);

        writer.Write(info);
        writer.Write(data);

        return file.ToArray();

        void Block(string name, int start, int length)
        {
            writer.Write(name.ToCharArray());
            writer.Write(start - (int)file.Position);
            writer.Write(length);
        }
    }

    private static KVObject ToKeyValues(MapEntity entity)
    {
        var values = new List<(string, KVObject)>
        {
            ("classname", new KVObject(entity.ClassName)),
            ("targetname", new KVObject(entity.TargetName))
        };

        if (entity.Message != "") values.Add(("message", new KVObject(entity.Message)));

        if (entity.Font != null)
        {
            values.Add(("font_size", new KVObject(entity.Font.Size)));
            values.Add(("world_units_per_pixel", new KVObject(entity.Font.UnitsPerPixel)));
        }

        return Object(
            ("m_connections", KVObject.Array(entity.Connections.Select(ToKeyValues))),
            ("m_keyValuesData", KVObject.Blob([])),
            ("keyValues3Data", Object(
                ("version", new KVObject(1)),
                ("values", Object([.. values])))));
    }

    private static KVObject ToKeyValues(MapConnection connection) => Object(
        ("m_outputName", new KVObject("OnTrigger")),
        ("m_targetType", new KVObject(7)),
        ("m_targetName", new KVObject(connection.Target)),
        ("m_inputName", new KVObject(connection.Input)),
        ("m_overrideParam", new KVObject(connection.Param)),
        ("m_flDelay", new KVObject(0.0)),
        ("m_nTimesToFire", new KVObject(-1)));

    private static KVObject Object(params (string Key, KVObject Value)[] values)
    {
        var result = KVObject.Collection();
        foreach (var (key, value) in values) result.Add(key, value);
        return result;
    }

    private static byte[] Serialize(BlockType type, KVObject content)
    {
        using var resource = new Resource();
        using var stream = new MemoryStream();
        new BinaryKV3(content, Format, type) { Resource = resource }.Serialize(stream);

        // blocks are aligned to 16
        return [.. stream.ToArray(), .. new byte[(16 - (int)stream.Length % 16) % 16]];
    }
}
