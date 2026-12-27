using System.Globalization;
using de_translate.Models;
using Newtonsoft.Json;

namespace de_translate.Output;

public class StripperWriter : IOutputWriter
{
    public bool Exists(string outputFolder, string mapName) => SavedAt(outputFolder, mapName) != null;

    public DateTime? SavedAt(string outputFolder, string mapName)
    {
        var folder = Path.Combine(outputFolder, mapName);
        if (!Directory.Exists(folder)) return null;

        return Directory.EnumerateFiles(folder, "*.jsonc")
            .Select(file => (DateTime?)File.GetLastWriteTimeUtc(file))
            .Max();
    }

    public void Write(string outputFolder, string mapName, IReadOnlyList<TranslatedMessage> messages)
    {
        var folder = Path.Combine(outputFolder, mapName);

        var signSize = new SignSize(messages);

        var files = messages
            .GroupBy(m => m.Lump)
            .ToDictionary(lump => Path.Combine(folder, FileName(lump.Key)), lump => ToJson(lump, signSize));

        SafeFiles.WriteAll(files);
    }

    private static string FileName(string lump) =>
        lump.Replace("entitylumpname", "entityLumpName") + ".jsonc";

    private static string ToJson(IEnumerable<TranslatedMessage> messages, SignSize signSize)
    {
        var all = messages.ToList();
        var rules = SayRules(all).Concat(ScreenRules(all, signSize));

        return JsonConvert.SerializeObject(new { modify = rules }, Formatting.Indented);
    }

    private static IEnumerable<object> SayRules(List<TranslatedMessage> messages) =>
        from m in messages
        where m.Message is SayMessage
        let say = (SayMessage)m.Message
        group $"{say.Command} {m.Text}{say.Rest}" by say.Original into command
        select new
        {
            match = new { io = new[] { new { overrideparam = command.Key } } },
            replace = new { io = new { overrideparam = string.Concat(command) } }
        };

    private static IEnumerable<object> ScreenRules(List<TranslatedMessage> messages, SignSize signSize) =>
        from m in messages
        where m.Message is ScreenText
        let screen = (ScreenText)m.Message
        select new
        {
            match = new { classname = screen.ClassName, message = screen.Original },
            replace = ScreenReplace(screen, m.Text, signSize.For(screen, m.Text))
        };

    private static Dictionary<string, string> ScreenReplace(ScreenText screen, string translation, double? size)
    {
        var replace = new Dictionary<string, string>
        {
            // keep the spaces and line breaks around the text
            ["message"] = screen.Original.Replace(screen.Text, translation)
        };

        if (size != null) replace["world_units_per_pixel"] = size.Value.ToString("0.###", CultureInfo.InvariantCulture);

        return replace;
    }
}
