---
title: "Exercises: strings and text in .NET"
lang: en
track: csharp
kind: module
doc: exercises
slug: 02a-strings-and-text
part: 1
tags: [string, stringbuilder, unicode, rune, utf-8, span, regex]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Exercises: strings and text in .NET

🌐 [Русский](exercises.ru.md) · **English**

> Solutions and tests: [Solutions.cs](code/Solutions/Solutions.cs), `dotnet test --filter "FullyQualifiedName~Solutions"`.

## 1. 🟢 URL slug

**Task:** `Slug.Make(string title)` turns a title into a URL part: lowercase Latin letters without diacritics and digits, everything else becomes single dashes, no dashes at the edges. `"Crème Brûlée — 2024!"` → `"creme-brulee-2024"`. The result must not depend on the current culture.

<details><summary>Hint</summary>

`Normalize(NormalizationForm.FormD)` splits `é` into `e` and the combining mark U+0301. Skip characters of category `NonSpacingMark`, check letters and digits with `char.IsAsciiLetterOrDigit`, change case with `char.ToLowerInvariant`.

</details>

<details><summary>Solution</summary>

```csharp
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
```

A dash is appended only before the next letter or digit, so there is never one at the edges. A test with the tr-TR culture checks that `"FILE ID"` gives `"file-id"` and not `"fıle-ıd"`.

</details>

## 2. 🟢 Reverse and truncate by graphemes

**Task:** `TextElements.Reverse(string s)` reverses a string by visible characters, and `TextElements.Truncate(string s, int maxElements)` keeps the first `maxElements` of them. `"ae\u0301👍🏽"` reverses to `"👍🏽e\u0301a"`, and truncating to 2 gives `"ae\u0301"`.

<details><summary>Hint</summary>

`StringInfo.GetNextTextElementLength(span)` returns the length of the first grapheme in `char`s. For truncation walk forward and add up the lengths.

</details>

<details><summary>Solution</summary>

```csharp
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
```

The reversal takes graphemes one at a time, starting from the end. To find the start of the last grapheme it has to walk from the beginning of the string, because grapheme boundaries are only defined when reading left to right. That is O(n²) in the number of graphemes, acceptable for short strings. Faster: one forward pass that records the boundaries.

</details>

## 3. 🟡 Truncate to N UTF-8 bytes

**Task:** `Utf8Text.TruncateToBytes(string s, int maxBytes)` returns the longest prefix that takes at most `maxBytes` bytes in UTF-8 and does not cut a code point. `("héllo", 2)` → `"h"`, `("héllo", 3)` → `"hé"`, `("a😀", 4)` → `"a"`.

<details><summary>Hint</summary>

`EnumerateRunes()`: every `Rune` has `Utf8SequenceLength` (bytes in UTF-8) and `Utf16SequenceLength` (`char`s in the string).

</details>

<details><summary>Solution</summary>

```csharp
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
```

The byte and `char` counters run in parallel, and the prefix is taken by the number of `char`s. The string is allocated once. Such truncation is needed for database columns with a byte limit and for protocol headers.

</details>

## 4. 🟡 Allocation-free parsing

**Task:** `KeyValue.TryGetInt(ReadOnlySpan<char> line, ReadOnlySpan<char> key, out int value)` finds the value for a key in a string like `"a=1; B = 22 ;c=3"`, case-insensitively and without allocating memory. Whitespace around the key and the value is ignored. If the key is missing or the value is not a number — `false`.

<details><summary>Hint</summary>

`line.Split(';')` on a span gives ranges. Inside a pair use `IndexOf('=')`, `Trim()`, `Equals(key, StringComparison.OrdinalIgnoreCase)` and `int.TryParse(span, …)`.

</details>

<details><summary>Solution</summary>

```csharp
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
```

The test measures `GC.GetAllocatedBytesForCurrentThread()` before and after the call and expects 0.

</details>

## 5. 🔴 Most frequent words

**Task:** `WordStats.Top(string text, int n)` returns the `n` most frequent words, case-insensitive: `(word, count)` pairs, ties broken alphabetically. A word is a contiguous run of letters. A string is allocated only for each new word. `Top("the cat, The CAT; the... a dog", 3)` → `[("the", 3), ("cat", 2), ("a", 1)]`.

<details><summary>Hint</summary>

A `Dictionary<string, int>` with `StringComparer.OrdinalIgnoreCase` and `GetAlternateLookup<ReadOnlySpan<char>>()`: writing through the alternate lookup creates a string only for a new key.

</details>

<details><summary>Solution</summary>

```csharp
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
```

The first spelling seen stays as the key. The whole dictionary is sorted. For a large dictionary and a small `n`, a `PriorityQueue` of size `n` is more efficient ([collections catalog](../06a-collections-catalog/basics.en.md)).

</details>

## 6. 🔴 Mini template engine

**Task:** `MiniTemplate.Render(string template, IReadOnlyDictionary<string, object?> values, IFormatProvider? provider = null)` substitutes `{name}` and `{name:format}`, and outputs `{{` and `}}` as braces. An unknown key throws `KeyNotFoundException`, a lone `}` or an unclosed `{` throws `FormatException`. The default is the invariant culture. `"{name} pays {price:F2} {{literal}}"` → `"Ann pays 3.50 {literal}"`.

<details><summary>Hint</summary>

One pass over the characters with a `StringBuilder`. On `{` check the next character, find `}` with `IndexOf`, split the name and the format at `:`. Format `IFormattable` values with `ToString(format, provider)`.

</details>

<details><summary>Solution</summary>

```csharp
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
```

`null` is output as an empty string, as in `string.Format`. If the same template is rendered many times, parse it into a list of parts in advance — `CompositeFormat` works the same way.

</details>
