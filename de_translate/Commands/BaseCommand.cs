using System.CommandLine;
using System.CommandLine.Invocation;
using de_translate.Config;

namespace de_translate.Commands
{
    public abstract class BaseCommand
    {
        public abstract string CommandName { get; }
        public virtual bool IsStandalone => false;

        public abstract Command BuildCommand(ConfigData config);

        public void HandleStandaloneEnforcement(InvocationContext context)
        {
            if (!IsStandalone) return;

            var args = context.ParseResult.Tokens.Select(t => t.Value).ToArray();
            if (args.Length > 1)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[ERROR] '{args[0]}' must be used alone.");
                Console.WriteLine($"   Example: de_translate {args[0]}");
                Console.ResetColor();
                context.ExitCode = 1;
                throw new InvalidOperationException("Standalone command used with extra arguments.");
            }
        }
    }
}
