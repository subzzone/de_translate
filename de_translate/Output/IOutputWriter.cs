using de_translate.Models;

namespace de_translate.Output;

public interface IOutputWriter
{
    bool Exists(string outputFolder, string mapName);

    DateTime? SavedAt(string outputFolder, string mapName);

    void Write(string outputFolder, string mapName, IReadOnlyList<TranslatedMessage> messages);
}
