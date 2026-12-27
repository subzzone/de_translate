using System.CommandLine;
using System.CommandLine.Builder;
using System.CommandLine.Parsing;
using de_translate.Commands;
using de_translate.Config;

try
{
    await MainAsync(args);
}
catch (Exception ex)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"[ERROR] {ex.Message}");
    Console.ResetColor();
    Environment.Exit(1);
}

async Task MainAsync(string[] args)
{
    var config = ConfigLoader.Load();
    var rootCommand = new RootCommand("de_translate");

    var commandTypes = typeof(Program).Assembly
        .GetTypes()
        .Where(t => typeof(BaseCommand).IsAssignableFrom(t) && !t.IsAbstract);

    foreach (var type in commandTypes)
    {
        if (Activator.CreateInstance(type) is BaseCommand instance)
        {
            var command = instance.BuildCommand(config);
            rootCommand.AddCommand(command);
        }
    }

    var parser = new CommandLineBuilder(rootCommand)
        .UseDefaults()
        .UseExceptionHandler((ex, context) =>
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[ERROR] {ex.Message}");
            Console.ResetColor();
            context.ExitCode = 1;
        })
        .Build();

    var exitCode = await parser.InvokeAsync(args);
    if (exitCode != 0) Environment.ExitCode = exitCode;
}
