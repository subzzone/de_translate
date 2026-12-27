using System.CommandLine;
using System.CommandLine.Parsing;
using de_translate.Config;
using de_translate.Core;
using de_translate.Models;
using de_translate.Output;
using de_translate.Translation;

namespace de_translate.Commands;

public class TranslateOptions(ConfigData config)
{
    private readonly Option<bool> _force = new("--force", "Overwrites existing translations.");
    private readonly Option<bool> _noTranslate = new("--no-translate", "Keeps the original texts instead of translating them.");
    private readonly Option<string> _language = new("--language", "Target language (e.g.: es, en, fr).");
    private readonly Option<string> _translator = new("--translator", "Translation service to use.");
    private readonly Option<string> _model = new("--model", "Model of the AI, to try another one.");
    private readonly Option<string> _format = new("--format", "Format of the output files.");
    private readonly Option<string> _mapsFolder = new("--maps-folder", "Folder where the maps are located.");
    private readonly Option<string> _jsonFolder = new("--json-folder", "Folder where the translated files are saved.");

    public void AddTo(Command command)
    {
        Add(command, _force);
        AddWithoutForceTo(command);
    }

    public void AddWithoutForceTo(Command command) =>
        Add(command, _noTranslate, _language, _translator, _model, _format, _mapsFolder, _jsonFolder);

    public void AddFoldersTo(Command command) =>
        Add(command, _format, _mapsFolder, _jsonFolder);

    public string MapsFolder(ParseResult args) => Value(args, _mapsFolder, config.WatchFolder);

    public string JsonFolder(ParseResult args) => Value(args, _jsonFolder, config.OutputFolder);

    public IOutputWriter Writer(ParseResult args) => WriterFactory.Create(Value(args, _format, config.Format));

    public MapTranslator MapTranslator(ParseResult args)
    {
        var translator = TranslatorFactory.Create(
            Value(args, _translator, config.Translator),
            Value(args, _language, config.Language),
            translate: !args.GetValueForOption(_noTranslate),
            config.MaxCharactersPerDay,
            args.GetValueForOption(_model) ?? config.Model);

        return new MapTranslator(translator, Writer(args));
    }

    public void Translate(ParseResult args, IEnumerable<GameMap> maps) =>
        MapTranslator(args).Run(maps, JsonFolder(args), args.GetValueForOption(_force));

    private static void Add(Command command, params Option[] options)
    {
        foreach (var option in options)
            command.AddOption(option);
    }

    private static string Value(ParseResult args, Option<string> option, string fromConfig)
    {
        var typed = args.GetValueForOption(option);
        var value = string.IsNullOrWhiteSpace(typed) ? fromConfig : typed;

        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidOperationException($"Missing --{option.Name}. Add it to the command or set it in config.json.");

        return value;
    }
}
