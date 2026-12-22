using System.Text.Json;

namespace Examples;

public record Settings(int Port);

public static class Review
{
    #region review-bad
    // The version under review: errors are logged and rethrown wrongly, an unrelated case is swallowed.
    public static Settings LoadBad(string path, List<string> log)
    {
        try
        {
            var text = File.ReadAllText(path);
            return JsonSerializer.Deserialize<Settings>(text)!;
        }
        catch (Exception ex)
        {
            log.Add("error: " + ex.Message);
            if (ex is FileNotFoundException) return new Settings(80);   // silently falls back
#pragma warning disable CA2200
            throw ex;                                                   // the stack restarts here
#pragma warning restore CA2200
        }
    }
    #endregion

    #region review-fixed
    public static Settings LoadFixed(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        string text;
        try { text = File.ReadAllText(path); }
        catch (FileNotFoundException) { return new Settings(80); }      // the one expected case, explicit
        try { return JsonSerializer.Deserialize<Settings>(text) ?? throw new InvalidDataException("Empty settings file."); }
        catch (JsonException e) { throw new InvalidDataException($"Settings file '{path}' is not valid JSON.", e); }
    }
    #endregion

    // Runs both versions against a missing, a broken and a good file.
    public static string[] Compare()
    {
        var dir = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), "learn-08a-" + Guid.NewGuid().ToString("N")));
        try
        {
            var missing = Path.Combine(dir.FullName, "missing.json");
            var broken = Path.Combine(dir.FullName, "broken.json");
            var good = Path.Combine(dir.FullName, "good.json");
            File.WriteAllText(broken, "{ not json");
            File.WriteAllText(good, "{\"Port\": 8080}");

            string Run(Func<Settings> load)
            {
                try { return "ok " + load().Port; }
                catch (Exception e) { return $"{e.GetType().Name}, inner={e.InnerException?.GetType().Name ?? "none"}"; }
            }

            var log = new List<string>();
            return
            [
                "bad missing: " + Run(() => LoadBad(missing, log)),
                "bad broken: " + Run(() => LoadBad(broken, log)),
                "bad good: " + Run(() => LoadBad(good, log)),
                "fixed missing: " + Run(() => LoadFixed(missing)),
                "fixed broken: " + Run(() => LoadFixed(broken)),
                "fixed good: " + Run(() => LoadFixed(good)),
                "fixed null: " + Run(() => LoadFixed(null!)),
            ];
        }
        finally { dir.Delete(true); }
    }
}
