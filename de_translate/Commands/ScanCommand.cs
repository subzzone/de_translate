using System.CommandLine;
using System.CommandLine.Invocation;
using de_translate.Config;
using de_translate.Core;
using de_translate.Maps;

namespace de_translate.Commands;

public class ScanCommand : BaseCommand
{
    public override string CommandName => "scan";

    public override Command BuildCommand(ConfigData config)
    {
        var options = new TranslateOptions(config);

        var cmd = new Command(CommandName, "Shows what each map has, without translating anything.");
        options.AddFoldersTo(cmd);

        cmd.SetHandler((InvocationContext ctx) =>
        {
            var args = ctx.ParseResult;
            var maps = MapFolder.ReadAll(options.MapsFolder(args));

            new MapScanner(options.Writer(args)).Run(maps, options.JsonFolder(args));
        });

        return cmd;
    }
}