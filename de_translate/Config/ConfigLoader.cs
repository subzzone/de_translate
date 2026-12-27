using System.Text.Json;

namespace de_translate.Config
{
    public static class ConfigLoader
    {
        public static ConfigData Load(string path = "config.json")
        {
            if (!File.Exists(path)) return new ConfigData();

            try
            {
                var json = File.ReadAllText(path);
                return JsonSerializer.Deserialize<ConfigData>(json)
                    ?? throw new InvalidOperationException("Invalid config.json file.");
            }
            catch (JsonException)
            {
                throw new InvalidOperationException("config.json is not valid. On Windows, write the paths with \\\\.");
            }
        }
    }
}
