using System.CommandLine;
using System.CommandLine.Invocation;
using de_translate.Config;
using de_translate.Maps;

namespace de_translate.Commands;

public class TranslateAllCommand : BaseCommand
{
    public override string CommandName => "translate-all";

    public override Command BuildCommand(ConfigData config)
    {
        var options = new TranslateOptions(config);

        var cmd = new Command(CommandName, "Translates all the maps in a folder.");
        options.AddTo(cmd);

        cmd.SetHandler((InvocationContext ctx) =>
        {
            var args = ctx.ParseResult;
            var maps = MapFolder.ReadAll(options.MapsFolder(args));

            options.Translate(args, maps);
        });

        return cmd;
    }
}