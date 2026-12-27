using System.CommandLine;
using System.CommandLine.Invocation;
using de_translate.Config;
using de_translate.Maps;

namespace de_translate.Commands;

public class TranslateMapCommand : BaseCommand
{
    public override string CommandName => "translate-map";

    public override Command BuildCommand(ConfigData config)
    {
        var mapArgument = new Argument<string>("map", "Path to the .vpk, or its Workshop ID.");
        var options = new TranslateOptions(config);

        var cmd = new Command(CommandName, "Translates a single map.");
        cmd.AddArgument(mapArgument);
        options.AddTo(cmd);

        cmd.SetHandler((InvocationContext ctx) =>
        {
            var args = ctx.ParseResult;
            var map = args.GetValueForArgument(mapArgument);
            var file = File.Exists(map) ? map : MapFolder.FindById(options.MapsFolder(args), map);

            options.Translate(args, MapFolder.ReadOne(file));
        });

        return cmd;
    }
}