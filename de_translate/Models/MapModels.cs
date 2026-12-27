namespace de_translate.Models;

public record MapConnection(string Target, string Input, string Param);

public record MapEntity(string ClassName, string TargetName, IReadOnlyList<MapConnection> Connections,
    string Message = "",
    SignFont? Font = null);

// real size = Size * UnitsPerPixel
public record SignFont(double Size, double UnitsPerPixel);

public record MapLump(string Name, IReadOnlyList<MapEntity> Entities);

public record GameMap(string Name, IReadOnlyList<MapLump> Lumps);

public abstract record MapText(string Original, string Text);

// "say Hello; mp_roundtime 5" -> "say", "Hello", "; mp_roundtime 5"
public record SayMessage(string Original, string Command, string Text, string Rest = "")
    : MapText(Original, Text);

public record ScreenText(string ClassName, string Original, string Text, SignFont? Font = null) : MapText(Original, Text);

public record TranslatedMessage(string Lump, MapText Message, string Text);
