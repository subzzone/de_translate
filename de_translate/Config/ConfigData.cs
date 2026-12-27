namespace de_translate.Config
{
    public class ConfigData
    {
        public string WatchFolder { get; set; } = "";
        public string OutputFolder { get; set; } = "";
        public string Language { get; set; } = "es";
        public string Translator { get; set; } = "google";

        // empty = default model of each AI
        public string Model { get; set; } = "";

        public string Format { get; set; } = "stripper";

        // 0 = no limit
        public int MaxCharactersPerDay { get; set; } = 50_000;
    }
}
