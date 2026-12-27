using de_translate.Maps;
using de_translate.Models;
using de_translate.Output;
using de_translate.Translation;

namespace de_translate.Core;

public class MapWatcher(
    MapTranslator translator,
    IOutputWriter writer,
    Func<string, IReadOnlyList<GameMap>> readMaps,
    TimeProvider clock)
{
    private const int QuickRetries = 3;
    private static readonly TimeSpan SlowRetry = TimeSpan.FromHours(1);

    private readonly Dictionary<string, WatchedMap> _maps = [];
    private DateTimeOffset _pausedUntil;
    private string? _lastProblem;

    public void Run(string mapsFolder, string outputFolder, TimeSpan interval, CancellationToken stop)
    {
        Console.WriteLine($"Watching {mapsFolder} every {interval.TotalSeconds} seconds. Press Ctrl+C to stop.");

        while (!stop.IsCancellationRequested)
        {
            CheckAll(mapsFolder, outputFolder, stop);
            stop.WaitHandle.WaitOne(interval);
        }
    }

    public void CheckAll(string mapsFolder, string outputFolder, CancellationToken stop = default)
    {
        try
        {
            foreach (var file in MapFolder.FindFiles(mapsFolder))
            {
                if (stop.IsCancellationRequested) return;
                Check(file, outputFolder);
            }

            _lastProblem = null;
        }
        catch (Exception ex)
        {
            // a network drive that is down, for example
            if (ex.Message != _lastProblem) Console.WriteLine($"[ERROR] {ex.Message}");
            _lastProblem = ex.Message;
        }
    }

    private void Check(string file, string outputFolder)
    {
        if (!_maps.TryGetValue(file, out var map))
            _maps[file] = map = new WatchedMap();

        var name = Path.GetFileName(file);

        try
        {
            if (map.HasChanged(MapDownload.Fingerprint(file))) return;
            if (map.Done || clock.GetUtcNow() < map.NextTry || clock.GetUtcNow() < _pausedUntil) return;

            if (!MapDownload.IsComplete(file))
            {
                if (!map.Waiting) Console.WriteLine($"[WAIT] {name}: still downloading");
                map.Waiting = true;
                return;
            }

            Translate(file, map, outputFolder);
            map.Done = true;
            map.Waiting = false;
        }
        catch (DailyLimitException ex)
        {
            _pausedUntil = Tomorrow();
            Console.WriteLine($"[PAUSE] {ex.Message} It will continue tomorrow.");
        }
        catch (Exception ex)
        {
            map.Failures++;
            map.NextTry = map.Failures < QuickRetries ? default : clock.GetUtcNow() + SlowRetry;

            var next = map.Failures < QuickRetries ? "will try again" : "will try again in 1 hour";
            Console.WriteLine($"[ERROR] {name}: {ex.Message} ({next})");
        }
    }

    private void Translate(string file, WatchedMap watched, string outputFolder)
    {
        var maps = readMaps(file);
        if (maps.Count == 0) Console.WriteLine($"[SKIP] {Path.GetFileName(file)}: no map found inside");

        foreach (var map in maps)
        {
            var isUpToDate = !watched.WasUpdated
                             && writer.SavedAt(outputFolder, map.Name) >= MapDownload.LastChange(file);

            if (!isUpToDate) translator.Translate(map, outputFolder);
        }
    }

    private DateTimeOffset Tomorrow()
    {
        var now = clock.GetLocalNow();
        return now - now.TimeOfDay + TimeSpan.FromDays(1);
    }

    private class WatchedMap
    {
        private string? _fingerprint;

        public bool Done { get; set; }
        public bool Waiting { get; set; }
        public bool WasUpdated { get; private set; }
        public int Failures { get; set; }
        public DateTimeOffset NextTry { get; set; }

        public bool HasChanged(string fingerprint)
        {
            if (fingerprint == _fingerprint) return false;

            _fingerprint = fingerprint;
            WasUpdated |= Done;
            Done = false;
            Failures = 0;
            NextTry = default;

            return true;
        }
    }
}
