// Solutions to the exercises of module csharp/12a-span-and-memory.
// Tests: dotnet test --filter "FullyQualifiedName~SolutionsTests"
namespace Solutions;

public static class Exercises
{
    // Exercise 1: count words without allocating.
    public static int CountWords(ReadOnlySpan<char> text)
    {
        int count = 0;
        bool inWord = false;
        foreach (char c in text)
        {
            bool isSpace = char.IsWhiteSpace(c);
            if (!isSpace && !inWord) count++;
            inWord = !isSpace;
        }
        return count;
    }

    // Exercise 2: parse a CSV line with spans only.
    public static int SumCsv(ReadOnlySpan<char> csv)
    {
        int sum = 0;
        foreach (var range in csv.Split(','))
        {
            var part = csv[range].Trim();
            if (!part.IsEmpty) sum += int.Parse(part);
        }
        return sum;
    }

    // Exercise 3: two-pointer palindrome check over a span.
    public static bool IsPalindrome(ReadOnlySpan<char> s)
    {
        int i = 0, j = s.Length - 1;
        while (i < j)
        {
            while (i < j && !char.IsLetterOrDigit(s[i])) i++;
            while (i < j && !char.IsLetterOrDigit(s[j])) j--;
            if (char.ToLowerInvariant(s[i++]) != char.ToLowerInvariant(s[j--])) return false;
        }
        return true;
    }

    // Exercise 4: hex string with a stack buffer for small inputs.
    public static string ToHex(ReadOnlySpan<byte> bytes)
    {
        Span<char> buf = bytes.Length <= 64 ? stackalloc char[bytes.Length * 2] : new char[bytes.Length * 2];
        for (int i = 0; i < bytes.Length; i++)
            bytes[i].TryFormat(buf.Slice(i * 2, 2), out _, "x2");
        return new string(buf);
    }

    public static bool TryParseKv(ReadOnlySpan<char> s, out ReadOnlySpan<char> key, out ReadOnlySpan<char> value)
    {
        int i = s.IndexOf('=');
        if (i < 0) { key = value = default; return false; }
        key = s[..i].Trim(); value = s[(i + 1)..].Trim();
        return true;
    }
}

// Exercise 5: a ref struct enumerator over lines and a span-returning parser.
public ref struct LineReader
{
    private ReadOnlySpan<char> _rest;
    private ReadOnlySpan<char> _current;
    public LineReader(ReadOnlySpan<char> text) { _rest = text; _current = default; }
    public readonly ReadOnlySpan<char> Current => _current;
    public LineReader GetEnumerator() => this;
    public bool MoveNext()
    {
        if (_rest.IsEmpty) return false;
        int i = _rest.IndexOf('\n');
        ReadOnlySpan<char> line;
        if (i < 0) { line = _rest; _rest = default; }
        else { line = _rest[..i]; _rest = _rest[(i + 1)..]; }
        _current = line.TrimEnd('\r');
        return true;
    }
}
