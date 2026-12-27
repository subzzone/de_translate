using System.Text;

namespace de_translate.Tests.Helpers;

public record FakeFile(string Folder, string Name, string Extension, byte[] Content);

// By hand, because a normal packer won't write broken or malicious files
public static class FakeVpk
{
    public const int PartSize = 100;

    private const ushort InsideIndex = 0x7FFF;

    public static string CreateSplit(string folder, string id, int parts = 2)
    {
        Directory.CreateDirectory(folder);

        for (var i = 0; i < parts; i++)
            File.WriteAllBytes(Part(folder, id, i), new byte[PartSize]);

        var index = Path.Combine(folder, $"{id}_dir.vpk");
        File.WriteAllBytes(index, Index(Enumerable.Range(0, parts).SelectMany(HalvesOf)));

        return index;
    }

    public static string Part(string folder, string id, int number) =>
        Path.Combine(folder, $"{id}_{number:D3}.vpk");

    public static byte[] Pack(params FakeFile[] files)
    {
        var entries = new List<Entry>();
        var offset = 0;

        foreach (var file in files)
        {
            entries.Add(new Entry(file.Folder, file.Name, file.Extension, InsideIndex, offset, file.Content.Length));
            offset += file.Content.Length;
        }

        return [.. Index(entries), .. files.SelectMany(file => file.Content)];
    }

    private static Entry[] HalvesOf(int part) =>
    [
        new("folder", $"first{part}", "txt", (ushort)part, Offset: 0, Length: PartSize / 2),
        new("folder", $"second{part}", "txt", (ushort)part, Offset: PartSize / 2, Length: PartSize / 2)
    ];

    private static byte[] Index(IEnumerable<Entry> entries)
    {
        using var tree = new MemoryStream();
        using var writer = new BinaryWriter(tree);

        foreach (var extension in entries.GroupBy(entry => entry.Extension))
        {
            Text(extension.Key);

            foreach (var folder in extension.GroupBy(entry => entry.Folder))
            {
                Text(folder.Key);

                foreach (var entry in folder)
                {
                    Text(entry.Name);
                    writer.Write(0u);          // CRC
                    writer.Write((ushort)0);   // preload bytes
                    writer.Write(entry.Part);
                    writer.Write(entry.Offset);
                    writer.Write(entry.Length);
                    writer.Write((ushort)0xFFFF);
                }

                Text("");
            }

            Text("");
        }

        Text("");

        return [.. BitConverter.GetBytes(0x55AA1234u), .. BitConverter.GetBytes(1u),
                .. BitConverter.GetBytes((uint)tree.Length), .. tree.ToArray()];

        void Text(string text)
        {
            writer.Write(Encoding.UTF8.GetBytes(text));
            writer.Write((byte)0);
        }
    }

    private record Entry(string Folder, string Name, string Extension, ushort Part, int Offset, int Length);
}
