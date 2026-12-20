// Solutions to the exercises of csharp/02a-strings-and-text.
// Tests: dotnet test --filter "FullyQualifiedName~Solutions"
using System.Globalization;
using System.Text;

namespace Solutions;

#region slug
// Exercise 1: URL slug — strip diacritics, lowercase, non-alphanumerics become single dashes.
public static class Slug
{
    public static string Make(string title)
    {
        string decomposed = title.Normalize(NormalizationForm.FormD); // é -> e + U+0301
        var sb = new StringBuilder(decomposed.Length);
        bool dash = false;
        foreach (char c in decomposed)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark) continue;
            if (char.IsAsciiLetterOrDigit(c))
            {
                if (dash && sb.Length > 0) sb.Append('-');
                sb.Append(char.ToLowerInvariant(c));
                dash = false;
            }
            else dash = true;
        }
        return sb.ToString();
    }
}
#endregion

#region graphemes
// Exercise 2: reverse and truncate by user-perceived characters.
public static class TextElements
{
    public static string Reverse(string s)
    {
        var sb = new StringBuilder(s.Length);
        for (int end = s.Length; end > 0;)
        {
            // Walk forward to find the start of the last element before end.
            int start = 0;
            while (true)
            {
                int len = StringInfo.GetNextTextElementLength(s.AsSpan(start, end - start));
                if (start + len >= end) break;
                start += len;
            }
            sb.Append(s, start, end - start);
            end = start;
        }
        return sb.ToString();
    }

    public static string Truncate(string s, int maxElements)
    {
        int pos = 0;
        for (int i = 0; i < maxElements && pos < s.Length; i++)
            pos += StringInfo.GetNextTextElementLength(s.AsSpan(pos));
        return s[..pos];
    }
}
#endregion

#region utf8-truncate
// Exercise 3: the longest prefix whose UTF-8 form fits in maxBytes, never splitting a code point.
public static class Utf8Text
{
    public static string TruncateToBytes(string s, int maxBytes)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(maxBytes);
        int bytes = 0, chars = 0;
        foreach (Rune r in s.EnumerateRunes())
        {
            if (bytes + r.Utf8SequenceLength > maxBytes) break;
            bytes += r.Utf8SequenceLength;
            chars += r.Utf16SequenceLength;
        }
        return s[..chars];
    }
}
#endregion

#region key-value
// Exercise 4: read an int from "a=1;b=22;c=3" without allocating.
public static class KeyValue
{
    public static bool TryGetInt(ReadOnlySpan<char> line, ReadOnlySpan<char> key, out int value)
    {
        foreach (Range r in line.Split(';'))
        {
            ReadOnlySpan<char> pair = line[r];
            int eq = pair.IndexOf('=');
            if (eq < 0) continue;
            if (pair[..eq].Trim().Equals(key, StringComparison.OrdinalIgnoreCase))
                return int.TryParse(pair[(eq + 1)..].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
        }
        value = 0;
        return false;
    }
}
#endregion

#region top-words
// Exercise 5: most frequent words, case-insensitive, one string allocated per distinct word.
public static class WordStats
{
    public static (string Word, int Count)[] Top(string text, int n)
    {
        var counts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        var lookup = counts.GetAlternateLookup<ReadOnlySpan<char>>();
        ReadOnlySpan<char> rest = text;
        while (!rest.IsEmpty)
        {
            int start = IndexOfLetter(rest, wantLetter: true);
            if (start < 0) break;
            rest = rest[start..];
            int end = IndexOfLetter(rest, wantLetter: false);
            ReadOnlySpan<char> word = end < 0 ? rest : rest[..end];
            lookup[word] = lookup.TryGetValue(word, out int c) ? c + 1 : 1; // first spelling becomes the key
            rest = end < 0 ? [] : rest[end..];
        }
        return counts
            .OrderByDescending(kv => kv.Value)
            .ThenBy(kv => kv.Key, StringComparer.OrdinalIgnoreCase)
            .Take(n)
            .Select(kv => (kv.Key, kv.Value))
            .ToArray();
    }

    private static int IndexOfLetter(ReadOnlySpan<char> s, bool wantLetter)
    {
        for (int i = 0; i < s.Length; i++)
            if (char.IsLetter(s[i]) == wantLetter) return i;
        return -1;
    }
}
#endregion

#region template
// Exercise 6: "{name}", "{price:F2}", "{{" and "}}" escapes; unknown key and stray brace are errors.
public static class MiniTemplate
{
    public static string Render(string template, IReadOnlyDictionary<string, object?> values, IFormatProvider? provider = null)
    {
        provider ??= CultureInfo.InvariantCulture;
        var sb = new StringBuilder(template.Length);
        ReadOnlySpan<char> t = template;
        for (int i = 0; i < t.Length; i++)
        {
            char c = t[i];
            if (c == '}')
            {
                if (i + 1 < t.Length && t[i + 1] == '}') { sb.Append('}'); i++; continue; }
                throw new FormatException($"Unexpected '}}' at {i}.");
            }
            if (c != '{') { sb.Append(c); continue; }
            if (i + 1 < t.Length && t[i + 1] == '{') { sb.Append('{'); i++; continue; }

            int close = t[i..].IndexOf('}');
            if (close < 0) throw new FormatException($"Unclosed '{{' at {i}.");
            ReadOnlySpan<char> hole = t.Slice(i + 1, close - 1);
            int colon = hole.IndexOf(':');
            string key = (colon < 0 ? hole : hole[..colon]).ToString();
            string? format = colon < 0 ? null : hole[(colon + 1)..].ToString();
            if (!values.TryGetValue(key, out object? value))
                throw new KeyNotFoundException($"No value for '{key}'.");
            sb.Append(value is IFormattable f ? f.ToString(format, provider) : value?.ToString());
            i += close;
        }
        return sb.ToString();
    }
}
#endregion
