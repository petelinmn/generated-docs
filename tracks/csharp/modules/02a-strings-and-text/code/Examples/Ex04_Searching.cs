// Example: searching and splitting — IndexOf, Split, SearchValues, span splitting, lines.
// Module: csharp/02a-strings-and-text (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Searching"
using System.Buffers;
using System.Globalization;

namespace Examples;

public static class Searching
{
    #region search
    public static object[] Search(string line) => [
        line.Contains("error", StringComparison.OrdinalIgnoreCase),
        line.IndexOf(':'),
        line.StartsWith("WARN", StringComparison.Ordinal),
        line.LastIndexOf(' ')];
    #endregion

    #region split
    public static string[] SplitClean(string csv) =>
        csv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    #endregion

    #region search-values
    // Built once: picks a vectorized strategy for this exact set.
    private static readonly SearchValues<char> Vowels = SearchValues.Create("aeiouAEIOU");
    private static readonly SearchValues<string> Banned =
        SearchValues.Create(["spam", "scam"], StringComparison.OrdinalIgnoreCase);

    public static int FirstVowel(string s) => s.AsSpan().IndexOfAny(Vowels);
    public static bool HasBanned(string s) => s.AsSpan().ContainsAny(Banned);
    #endregion

    #region span-split
    // No string per field: Range points into the original span.
    public static int SumCsv(ReadOnlySpan<char> line)
    {
        int sum = 0;
        foreach (Range r in line.Split(','))
            sum += int.Parse(line[r], CultureInfo.InvariantCulture);
        return sum;
    }
    #endregion

    #region lines
    public static int CountNonEmptyLines(string text)
    {
        int n = 0;
        foreach (ReadOnlySpan<char> line in text.AsSpan().EnumerateLines())
            if (!line.IsWhiteSpace()) n++;
        return n; // \n, \r\n, \r and other Unicode newlines all count
    }
    #endregion
}
