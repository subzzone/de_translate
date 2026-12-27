using System.CommandLine;
using System.CommandLine.Invocation;
using de_translate.Config;
using de_translate.Core;
using de_translate.Maps;

namespace de_translate.Commands;

public class WatchCommand : BaseCommand
{
    public override string CommandName => "watch";

    public override Command BuildCommand(ConfigData config)
    {
        var intervalOption = new Option<int>("--interval", () => 30, "Seconds between checks.");
        var options = new TranslateOptions(config);

        var cmd = new Command(CommandName, "Waits for new or updated maps and translates them.");
        cmd.AddOption(intervalOption);
        options.AddWithoutForceTo(cmd);

        cmd.SetHandler((InvocationContext ctx) =>
        {
            var args = ctx.ParseResult;
            var interval = args.GetValueForOption(intervalOption);

            if (interval < 1)
                throw new InvalidOperationException("--interval must be at least 1 second.");

            var watcher = new MapWatcher(options.MapTranslator(args), options.Writer(args), MapReader.Read, TimeProvider.System);

            watcher.Run(options.MapsFolder(args), options.JsonFolder(args), TimeSpan.FromSeconds(interval), ctx.GetCancellationToken());
        });

        return cmd;
    }
}
