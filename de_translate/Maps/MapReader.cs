using de_translate.Models;
using SteamDatabase.ValvePak;
using ValveResourceFormat;
using ValveResourceFormat.ResourceTypes;
using ValveResourceFormat.Serialization.KeyValues;

namespace de_translate.Maps;

public static class MapReader
{
    // a .vpk can have several maps
    public static List<GameMap> Read(string vpkPath)
    {
        using var package = new Package();
        package.Read(vpkPath);

        return EntriesOf(package, "vpk")
            .Where(entry => entry.DirectoryName.StartsWith("maps", StringComparison.OrdinalIgnoreCase))
            .Select(entry => ReadMap(package, entry))
            .ToList();
    }

    private static GameMap ReadMap(Package package, PackageEntry entry)
    {
        // maps can be hundreds of MB, don't load them whole
        using var stream = package.GetMemoryMappedStreamIfPossible(entry);
        using var map = new Package();
        map.SetFileName(entry.FileName);
        map.Read(stream);

        return new GameMap(FileNames.Check(entry.FileName), ReadLumps(map));
    }

    private static List<MapLump> ReadLumps(Package map)
    {
        var lumps = new List<MapLump>();

        foreach (var entry in EntriesOf(map, "vents_c"))
        {
            using var stream = map.GetMemoryMappedStreamIfPossible(entry);
            using var resource = new Resource();
            resource.Read(stream);

            if (resource.DataBlock is EntityLump lump)
                lumps.Add(new MapLump(FileNames.Check(entry.FileName), ReadEntities(lump)));
        }

        return lumps;
    }

    private static IEnumerable<PackageEntry> EntriesOf(Package package, string extension) =>
        (package.Entries?.GetValueOrDefault(extension) ?? [])
            .Where(entry => entry.Length > 0)
            .Where(entry => !entry.FileName.Contains("skybox", StringComparison.OrdinalIgnoreCase));

    private static List<MapEntity> ReadEntities(EntityLump lump) =>
        lump.GetEntities()
            .Select(entity => new MapEntity(
                entity.GetStringProperty("classname") ?? "",
                entity.TargetName ?? "",
                ReadConnections(entity),
                entity.GetStringProperty("message") ?? "",
                ReadFont(entity)))
            .ToList();

    private static SignFont? ReadFont(EntityLump.Entity entity)
    {
        var size = entity.GetFloatProperty("font_size", 0);
        var unitsPerPixel = entity.GetFloatProperty("world_units_per_pixel", 0);

        return size > 0 && unitsPerPixel > 0 ? new SignFont(size, unitsPerPixel) : null;
    }

    private static List<MapConnection> ReadConnections(EntityLump.Entity entity) =>
        (entity.Connections ?? [])
            .Select(c => new MapConnection(c.TargetName ?? "", c.InputName ?? "", c.OverrideParam ?? ""))
            .ToList();
}
