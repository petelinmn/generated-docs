// Example: System.Collections.Frozen — FrozenDictionary, FrozenSet.
// Module: csharp/06a-collections-catalog (basics, expert)
// Tests: dotnet test --filter "FullyQualifiedName~Frozen"
using System.Collections.Frozen;

namespace Examples;

public static class Frozen
{
    #region mime
    // Built once at startup, read millions of times: creation is slower, lookups are faster.
    private static readonly FrozenDictionary<string, string> s_mime = new Dictionary<string, string>
    {
        [".html"] = "text/html",
        [".css"] = "text/css",
        [".js"] = "text/javascript",
        [".png"] = "image/png",
        [".svg"] = "image/svg+xml",
    }.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);

    public static string MimeType(string fileName) =>
        s_mime.GetValueOrDefault(Path.GetExtension(fileName), "application/octet-stream");
    #endregion

    #region strategy
    // The concrete type depends on the keys: ToFrozen* analyses them and picks a strategy.
    public static string Strategy<TKey>(IEnumerable<TKey> keys) where TKey : notnull =>
        keys.ToFrozenDictionary(k => k, _ => 0).GetType().Name;
    #endregion
}
