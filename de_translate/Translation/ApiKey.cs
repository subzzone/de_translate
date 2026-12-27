using DotNetEnv;

namespace de_translate.Translation;

public static class ApiKey
{
    public static string Read(string name)
    {
        Env.Load();

        var key = Environment.GetEnvironmentVariable(name);
        return !string.IsNullOrWhiteSpace(key)
            ? key.Trim()
            : throw new InvalidOperationException($"The key is missing. Add {name} to your .env file.");
    }
}
