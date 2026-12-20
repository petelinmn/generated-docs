// Example: regular expressions — source generator, groups, EnumerateMatches, timeouts, engines.
// Module: csharp/02a-strings-and-text (basics, advanced, expert)
// Tests: dotnet test --filter "FullyQualifiedName~Regex"
using System.Globalization;
using System.Text.RegularExpressions;

namespace Examples;

public static partial class RegexExamples
{
    #region generated
    // [0-9], not \d: \d also matches Arabic-Indic and other Unicode digits.
    [GeneratedRegex(@"^(?<year>[0-9]{4})-(?<month>[0-9]{2})-(?<day>[0-9]{2})$",
        RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex IsoDate { get; }

    public static (int Year, int Month, int Day)? ParseDate(string s)
    {
        Match m = IsoDate.Match(s);
        if (!m.Success) return null;
        return (int.Parse(m.Groups["year"].ValueSpan, CultureInfo.InvariantCulture),
                int.Parse(m.Groups["month"].ValueSpan, CultureInfo.InvariantCulture),
                int.Parse(m.Groups["day"].ValueSpan, CultureInfo.InvariantCulture));
    }
    #endregion

    #region enumerate
    [GeneratedRegex(@"\b\w+\b")]
    private static partial Regex Word { get; }

    // ValueMatch is a struct with Index and Length: no Match objects allocated.
    public static (int Count, int Longest) Words(ReadOnlySpan<char> text)
    {
        int count = 0, longest = 0;
        foreach (ValueMatch m in Word.EnumerateMatches(text))
        {
            count++;
            longest = Math.Max(longest, m.Length);
        }
        return (count, longest);
    }
    #endregion

    #region replace
    [GeneratedRegex(@"\s+")]
    private static partial Regex Spaces { get; }

    [GeneratedRegex(@"\{(?<key>\w+)\}")]
    private static partial Regex Placeholder { get; }

    public static string Collapse(string s) => Spaces.Replace(s.Trim(), " ");

    public static string Fill(string template, IReadOnlyDictionary<string, string> values) =>
        Placeholder.Replace(template, m => values.GetValueOrDefault(m.Groups["key"].Value, m.Value));
    #endregion

    #region digits
    public static (bool Unicode, bool Ascii) Digits(string s) =>
        (Regex.IsMatch(s, @"^\d+$"), Regex.IsMatch(s, @"^[0-9]+$"));
    #endregion

    #region timeout
    private const string Evil = @"^(\w+\s?)*$";

    public static string Backtracking(string input)
    {
        var regex = new Regex(Evil, RegexOptions.None, TimeSpan.FromMilliseconds(200));
        try { return regex.IsMatch(input).ToString(); }
        catch (RegexMatchTimeoutException) { return "timeout"; }
    }

    // Same pattern, linear-time engine: no catastrophic backtracking.
    public static bool NonBacktracking(string input) =>
        new Regex(Evil, RegexOptions.NonBacktracking).IsMatch(input);
    #endregion

    #region escape
    public static bool ContainsLiteral(string text, string userInput) =>
        Regex.IsMatch(text, Regex.Escape(userInput)); // "1+1" would otherwise mean "1, one or more times, 1"
    #endregion
}
