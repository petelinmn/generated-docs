// Example: allocation-free text processing — spans, alternate lookup, stackalloc.
// Module: csharp/02a-strings-and-text (advanced, expert)
// Tests: dotnet test --filter "FullyQualifiedName~ZeroAlloc"
using System.Globalization;

namespace Examples;

public static class ZeroAlloc
{
    #region slice
    // Substring allocates; slicing a span does not.
    public static int ParsePort(string endpoint)
    {
        ReadOnlySpan<char> s = endpoint;
        int colon = s.LastIndexOf(':');
        return int.Parse(s[(colon + 1)..], CultureInfo.InvariantCulture);
    }
    #endregion

    #region alternate-lookup
    // .NET 9: look up string keys by ReadOnlySpan<char>; a string is allocated only for a new word.
    public static Dictionary<string, int> WordFrequency(ReadOnlySpan<char> text)
    {
        var counts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        var lookup = counts.GetAlternateLookup<ReadOnlySpan<char>>();
        foreach (Range r in text.SplitAny(" ,.!?\n"))
        {
            ReadOnlySpan<char> word = text[r];
            if (word.IsEmpty) continue;
            lookup[word] = lookup.TryGetValue(word, out int c) ? c + 1 : 1;
        }
        return counts;
    }
    #endregion

    #region stackalloc
    public static bool IsPalindrome(string s)
    {
        // Small inputs on the stack, large ones on the heap.
        Span<char> buf = s.Length <= 256 ? stackalloc char[s.Length] : new char[s.Length];
        int n = 0;
        foreach (char c in s)
            if (char.IsLetterOrDigit(c)) buf[n++] = char.ToLowerInvariant(c);
        Span<char> letters = buf[..n];
        for (int i = 0, j = n - 1; i < j; i++, j--)
            if (letters[i] != letters[j]) return false;
        return true;
    }
    #endregion
}
