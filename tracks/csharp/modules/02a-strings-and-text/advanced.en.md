---
title: "Strings and text in .NET: advanced"
lang: en
track: csharp
kind: module
doc: advanced
slug: 02a-strings-and-text
part: 1
tags: [string, stringbuilder, string-comparison, culture, unicode, rune, encoding, utf-8, formatting, regex, search-values, span]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Strings and text in .NET: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md), [12a · Span and Memory](../12a-span-and-memory/basics.en.md) · **Time:** ~3 h

This level covers what production code gets wrong: which methods depend on the culture by default, how to build and parse text without extra allocations, how `SearchValues`, Unicode normalization, encodings with a BOM and invalid bytes, regular expression engines and protection against catastrophic backtracking work. The examples are in [code/Examples](code/Examples/Ex03_Comparison.cs).

## Default comparison rules

`string` methods without a `StringComparison` parameter compare in different ways. The table was checked on the string `"a\u00ADb"` with a soft hyphen: linguistic comparison ignores it, ordinal comparison does not.

| Method without `StringComparison` | Comparison | `"a\u00ADb"` and `"ab"` |
|---|---|---|
| `==`, `Equals(string)`, `GetHashCode()` | ordinal | not equal |
| `Contains(string)`, `Replace(string, string)`, `Split(string)` | ordinal | not found |
| `IndexOf(char)`, `LastIndexOf(char)`, `IndexOfAny`, `StartsWith(char)` | ordinal | — |
| `IndexOf(string)`, `LastIndexOf(string)` | **current culture** | found at position 0 |
| `StartsWith(string)`, `EndsWith(string)` | **current culture** | `True` |
| `string.Compare(a, b)`, `CompareTo` | **current culture** | `0` (equal) |
| `ToUpper()`, `ToLower()` | **current culture** | — |
| `ReadOnlySpan<char>` methods: `IndexOf`, `StartsWith`, `SequenceEqual` | ordinal | not found |
| `Order()`, `Array.Sort`, `List<string>.Sort`, `SortedSet<string>` | **current culture** (`Comparer<string>.Default`) | `a, A, b, B` |
| `Dictionary<string, T>`, `HashSet<string>`, `Distinct` | ordinal (`EqualityComparer<string>.Default`) | different keys |

Two conclusions follow. First, `s.IndexOf("x")` and `s.Contains("x")` can give contradictory answers. Second, `StartsWith("http")` is tens of times slower than the ordinal version (measurements in the [expert level](expert.en.md#cost)) and depends on the machine. The analyzers CA1307, CA1309 and CA1310 flag such calls; enable them in your project.

### The Turkish I

The Turkish alphabet has two letters "i": dotted (`i` ↔ `İ`) and dotless (`ı` ↔ `I`). Culture-aware comparison takes this into account:

```csharp
public static (string Upper, bool CultureMatch, bool OrdinalMatch) Turkish()
{
    var tr = CultureInfo.GetCultureInfo("tr-TR");
    string upper = "file".ToUpper(tr); // FİLE: dotted capital I
    bool culture = "FILE.TXT".StartsWith("file", ignoreCase: true, tr);
    bool ordinal = "FILE.TXT".StartsWith("file", StringComparison.OrdinalIgnoreCase);
    return (upper, culture, ordinal);
}
```

The result is `("FİLE", False, True)`: in tr-TR, `"FILE.TXT"` does not start with `"file"` ignoring case. Code that normalizes keys with `ToUpper()` or `ToLower()` without a culture breaks on a machine with a Turkish locale. For keys and identifiers use only `Ordinal` and `OrdinalIgnoreCase`, and change case with `ToUpperInvariant()`.

## Sorting and comparers

Ordinal order is the order of UTF-16 codes: digits, then capitals, `_`, lowercase letters. Linguistic order puts punctuation first and a capital letter next to its lowercase one:

```csharp
public static (string[] Ordinal, string[] Culture) Sort(string[] words) => (
    words.Order(StringComparer.Ordinal).ToArray(),
    words.Order(StringComparer.InvariantCulture).ToArray());
```

For `["b", "B", "a", "A", "_x", "10", "9"]`:

| Comparer | Order |
|---|---|
| `StringComparer.Ordinal` | `10, 9, A, B, _x, a, b` |
| `StringComparer.InvariantCulture` | `_x, 10, 9, a, A, b, B` |

Starting with .NET 10, the `CompareOptions.NumericOrdering` flag compares runs of digits as numbers — "natural" sorting of file names:

```csharp
// CompareOptions.NumericOrdering (.NET 10): "file10" after "file9".
public static string[] NaturalSort(string[] names)
{
    var cmp = StringComparer.Create(CultureInfo.InvariantCulture, CompareOptions.NumericOrdering);
    return names.Order(cmp).ToArray();
}
```

`["file10", "file9", "file1", "File2"]` sorts as `file1, File2, file9, file10`. With this flag `"02"` and `"2"` are equal. Search methods (`IndexOf`, `IsPrefix`) do not support the flag.

How to choose a comparer:

| Where | Comparer |
|---|---|
| dictionary keys, identifiers, paths, HTTP headers | `StringComparer.Ordinal` or `OrdinalIgnoreCase` |
| a list shown to a person | `StringComparer.Create(culture, ignoreCase)` with the user's culture |
| a stable, machine-independent order for text | `StringComparer.InvariantCulture` |
| file names with numbers | `StringComparer.Create(culture, CompareOptions.NumericOrdering)` |

## Building a string without extra allocations

**`string.Create`** allocates a string of the required length and lets you fill it through a `Span<char>`. That is exactly one allocation:

```csharp
// Exactly one allocation: the string is filled in place.
public static string Mask(string card) =>
    string.Create(card.Length, card, static (span, src) =>
    {
        span.Fill('*');
        src.AsSpan(^4).CopyTo(span[^4..]);
    });
```

`Mask("1234567812345678")` gives `"************5678"`. The delegate is declared `static`, and the source data is passed as the state parameter, so the lambda captures no variables and creates no closure.

**Interpolated string handlers** (C# 10). The compiler does not create an intermediate string for `$"…"` if the receiving method can write the holes itself. `StringBuilder.Append($"…")` writes each part straight into the buffer:

```csharp
public static string Report(string user, int count)
{
    var sb = new StringBuilder();
    sb.Append($"{user}: {count} items"); // the handler writes straight into sb
    return sb.ToString();
}
```

`string.Create(provider, $"…")` formats the holes with the given culture. Plain interpolation `$"{1.5}"` uses the current culture and gives `"1,5"` in ru-RU:

```csharp
public static string Invariant(double value) =>
    string.Create(CultureInfo.InvariantCulture, $"value={value:F2}");
```

**`CompositeFormat`** (.NET 8) parses a `string.Format` template once. Use it when the template is known only at run time (resources, localization) but is formatted often:

```csharp
// Parsed once; each Format call skips re-parsing the template.
private static readonly CompositeFormat Greeting =
    CompositeFormat.Parse("Hello, {0}! You have {1} new messages.");

public static string Greet(string name, int n) =>
    string.Format(CultureInfo.InvariantCulture, Greeting, name, n);
```

**`TryWrite`** writes an interpolation into an existing buffer, for example on the stack, and returns `false` if there is not enough room:

```csharp
// Formats into a stack buffer: no heap allocation until new string(...).
public static string Pack(int id, double ratio)
{
    Span<char> buf = stackalloc char[64];
    bool ok = buf.TryWrite(CultureInfo.InvariantCulture, $"{id:D6}|{ratio:P1}", out int written);
    return ok ? new string(buf[..written]) : throw new InvalidOperationException("buffer too small");
}
```

`Pack(42, 0.256)` gives `"000042|25.6 %"`. Numbers also implement `IUtf8SpanFormattable` (.NET 8): formatting straight into UTF-8 bytes with no UTF-16 step in between. Serializers and servers work this way:

```csharp
// IUtf8SpanFormattable: numbers straight to UTF-8 bytes, no UTF-16 in between.
public static byte[] Utf8Number(int value)
{
    Span<byte> buf = stackalloc byte[16];
    value.TryFormat(buf, out int written, "D", CultureInfo.InvariantCulture);
    return buf[..written].ToArray();
}
```

| Approach | Cost (`"{0}: {1} items at {2}"`) | When |
|---|---|---|
| `string.Format` | 415 ns, 112 B | rarely, template from resources |
| `CompositeFormat` | 139 ns, 64 B | template from resources, often |
| interpolation `$"…"` | 136 ns, 64 B | template known at compile time |
| `a + ": " + b.ToString() + …` | 151 ns, 160 B | 2–3 parts |
| `TryWrite` into `stackalloc` | no allocation until `new string` | hot path, writing to a buffer |

## Text processing on spans

`ReadOnlySpan<char>` is a window into a string without copying. Slicing a span allocates nothing, while `Substring` creates a new string. Almost all parsing methods accept a span: `int.Parse`, `double.TryParse`, `Guid.Parse`, `Regex.IsMatch`. Spans are covered in detail in [module 12a](../12a-span-and-memory/basics.en.md).

```csharp
// Substring allocates; slicing a span does not.
public static int ParsePort(string endpoint)
{
    ReadOnlySpan<char> s = endpoint;
    int colon = s.LastIndexOf(':');
    return int.Parse(s[(colon + 1)..], CultureInfo.InvariantCulture);
}
```

Splitting a span (.NET 9) returns not strings but `Range` values inside the original text:

```csharp
// No string per field: Range points into the original span.
public static int SumCsv(ReadOnlySpan<char> line)
{
    int sum = 0;
    foreach (Range r in line.Split(','))
        sum += int.Parse(line[r], CultureInfo.InvariantCulture);
    return sum;
}
```

A test checks that `SumCsv("1,22,333")` allocates 0 bytes. In time `string.Split` and the span version are nearly equal (250 and 258 ns for 8 fields), but the former allocates 344 bytes per line — an array and 8 strings. Over a million lines that is 344 MB of garbage.

`EnumerateLines` walks the lines of a text without allocating and understands all Unicode newlines: `\n`, `\r\n`, `\r`, U+2028 and others:

```csharp
public static int CountNonEmptyLines(string text)
{
    int n = 0;
    foreach (ReadOnlySpan<char> line in text.AsSpan().EnumerateLines())
        if (!line.IsWhiteSpace()) n++;
    return n; // \n, \r\n, \r and other Unicode newlines all count
}
```

**Dictionary lookup by a span key** (.NET 9). `GetAlternateLookup<ReadOnlySpan<char>>()` gives access to a `Dictionary<string, T>` by span: a string is allocated only for a new key. The comparer must support the alternate key — the built-in `StringComparer.Ordinal`, `OrdinalIgnoreCase` and the default comparer do:

```csharp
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
```

For `"The cat. the dog! THE end"` there are 4 keys, `the` occurs 3 times, and the stored key is `"The"`, the first spelling. More on alternate lookup is in the [collections catalog](../06a-collections-catalog/advanced.en.md).

**`stackalloc`** gives a buffer on the stack for short strings. Long ones need a fallback to the heap, otherwise a large input overflows the stack:

```csharp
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
```

## `SearchValues`: fast set search

`SearchValues<T>` (.NET 8, for strings .NET 9) is a precomputed set of values to search for. On creation it picks an algorithm for the specific set: a bitmap, vectorized search, the Aho–Corasick algorithm for a set of words. Create it once, in a `static readonly` field:

```csharp
// Built once: picks a vectorized strategy for this exact set.
private static readonly SearchValues<char> Vowels = SearchValues.Create("aeiouAEIOU");
private static readonly SearchValues<string> Banned =
    SearchValues.Create(["spam", "scam"], StringComparison.OrdinalIgnoreCase);

public static int FirstVowel(string s) => s.AsSpan().IndexOfAny(Vowels);
public static bool HasBanned(string s) => s.AsSpan().ContainsAny(Banned);
```

`FirstVowel("rhythm and")` gives `7`, `HasBanned("This is SPAM!")` gives `True`.

| Search | Time on a 1,100-character text |
|---|---|
| `IndexOfAny(['x','y','z','q'])` | 138 ns and 85 B: an array is created on every call |
| `IndexOfAny(SearchValues<char>)` | 59 ns, 0 B |
| three calls to `IndexOf(word, Ordinal)` | 285 ns |
| `IndexOfAny(SearchValues<string>)` with three words | 178 ns |

The methods `ContainsAny`, `IndexOfAnyExcept`, `ContainsAnyExcept` and `LastIndexOfAny` accept `SearchValues` too. For example, `IndexOfAnyExcept(validChars)` finds the first invalid character.

## Unicode in depth

### Surrogate pairs

Characters outside the Basic Multilingual Plane (emoji, rare ideographs) take two `char`s: a high and a low surrogate. Code that handles `char`s one at a time cuts the pairs:

```csharp
public static string ReverseNaive(string s)
{
    char[] a = s.ToCharArray();
    Array.Reverse(a); // swaps the two halves of every surrogate pair
    return new string(a);
}
```

For `"a👍"` the result starts with a low surrogate — an invalid UTF-16 string. When written as UTF-8, an unpaired surrogate turns into `U+FFFD` (3 bytes). `s[..n]` or `Substring` do the same if the boundary falls inside a pair.

### `Rune`

A `Rune` is a Unicode scalar value: a code point other than a surrogate. `EnumerateRunes()` walks a string by them:

```csharp
public static string[] Describe(string s) =>
    s.EnumerateRunes()
     .Select(r => $"U+{r.Value:X4} {Rune.GetUnicodeCategory(r)} utf16={r.Utf16SequenceLength} utf8={r.Utf8SequenceLength}")
     .ToArray();
```

| Character | `Rune` | Category | UTF-16 | UTF-8 |
|---|---|---|---|---|
| `a` | U+0061 | `LowercaseLetter` | 1 | 1 |
| `€` | U+20AC | `CurrencySymbol` | 1 | 3 |
| `😀` | U+1F600 | `OtherSymbol` | 2 | 4 |

`Rune` has its own `IsLetter`, `IsDigit`, `ToUpperInvariant` — unlike the `char` methods, they work correctly for characters outside the Basic Multilingual Plane too.

### Graphemes

A grapheme (grapheme cluster, a text element in the .NET API) is what the user sees as one character: an `e` with a combining accent, a flag made of two regional indicators, an emoji with a skin tone. Since .NET 5, `StringInfo` follows the Unicode extended grapheme cluster rules. Truncate text for display and reverse strings by graphemes — this is [exercise 2](exercises.en.md).

### Normalization

The same visible text can be written with different code points: `é` is U+00E9 or `e` + U+0301. Ordinal comparison treats them as different:

```csharp
public static bool[] Normalization()
{
    string composed = "\u00E9";     // é as one code point
    string decomposed = "e\u0301";  // e + combining acute accent
    return [
        composed == decomposed,                                          // ordinal: different
        composed.Normalize() == decomposed.Normalize(),                  // NFC by default
        string.Equals(composed, decomposed, StringComparison.InvariantCulture)];
}
```

The result is `[False, True, True]`. `Normalize()` converts to form NFC (composed characters) by default, `NormalizationForm.FormD` to NFD (decomposed). The compatibility forms NFKC and NFKD also simplify characters: the ligature `ﬁ` becomes `fi`. Normalize text when it enters the system (user names, search keys), not on every comparison.

### Character categories

```csharp
public static (bool Letter, bool Digit, bool AsciiDigit) Categories(char c) =>
    (char.IsLetter(c), char.IsDigit(c), char.IsAsciiDigit(c));
```

For `'٣'` (Arabic-Indic three) the result is `(False, True, False)`: `char.IsDigit` accepts any Unicode decimal digit. To validate a format (phone number, code), use `char.IsAsciiDigit`, `IsAsciiLetter`, `IsAsciiLetterOrDigit` (.NET 7).

## BOM, invalid bytes, binary data

### Byte order mark

A **BOM** (byte order mark) is the bytes `EF BB BF` at the start of a UTF-8 file. `File` methods without an encoding parameter write UTF-8 without a BOM, while the `Encoding.UTF8` property is configured to write one:

```csharp
public static (int Default, int Utf8Property, int NoBom) Bom(string path)
{
    File.WriteAllText(path, "hi");                      // UTF-8 without BOM
    int a = File.ReadAllBytes(path).Length;
    File.WriteAllText(path, "hi", Encoding.UTF8);       // Encoding.UTF8 emits a BOM
    int b = File.ReadAllBytes(path).Length;
    File.WriteAllText(path, "hi", new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
    int c = File.ReadAllBytes(path).Length;
    return (a, b, c);
}
```

The result is `(2, 5, 2)`: with `Encoding.UTF8` a two-letter file takes 5 bytes. Many Unix tools, CSV parsers and `#!` scripts break on the extra bytes. If you must specify the encoding explicitly, use `new UTF8Encoding(false)`. When reading, `StreamReader` detects and strips a BOM by default.

### Invalid bytes

```csharp
public static (string Lenient, string Strict) Decode(byte[] bytes)
{
    string lenient = Encoding.UTF8.GetString(bytes); // bad bytes become U+FFFD
    try
    {
        var strict = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);
        return (lenient, strict.GetString(bytes));
    }
    catch (DecoderFallbackException e)
    {
        return (lenient, e.GetType().Name);
    }
}
```

For the bytes `68 FF 69` the lenient decoder returns `"h\uFFFDi"`: the invalid byte is replaced with the replacement character U+FFFD, and data is lost silently. The strict one (`throwOnInvalidBytes: true`) throws `DecoderFallbackException`. At a system boundary where input can be corrupted, the strict decoder is better.

| Encoding | Property | Notes |
|---|---|---|
| UTF-8 | `Encoding.UTF8` | 1–4 bytes per character; the property writes a BOM |
| UTF-16 LE | `Encoding.Unicode` | 2 or 4 bytes; the in-memory representation of `string` |
| UTF-16 BE | `Encoding.BigEndianUnicode` | reversed byte order |
| UTF-32 | `Encoding.UTF32` | 4 bytes per character |
| Latin-1 | `Encoding.Latin1` (.NET 5) | 1 byte, only U+0000–U+00FF |
| ASCII | `Encoding.ASCII` | 7 bits, everything else becomes `?` |
| Windows-1251 and other code pages | `CodePagesEncodingProvider.Instance` | must be registered via `Encoding.RegisterProvider` |

### ASCII only

The `Ascii` class (.NET 8) handles text known to be ASCII (headers, protocols) faster than the general-purpose methods:

```csharp
public static (bool IsAscii, string Lower, bool EqualsIgnoreCase) AsciiHelpers(string s)
{
    Span<char> lower = stackalloc char[s.Length];
    Ascii.ToLower(s, lower, out int written);
    return (Ascii.IsValid(s), new string(lower[..written]), Ascii.EqualsIgnoreCase(s, "HELLO"));
}
```

### Binary data as text

```csharp
public static string[] BinaryAsText(byte[] data) => [
    Convert.ToBase64String(data),
    Base64Url.EncodeToString(data),   // URL-safe: - and _, no padding
    Convert.ToHexString(data),
    Convert.ToHexStringLower(data)];
```

For the bytes `FB FF 01` the result is `["+/8B", "-_8B", "FBFF01", "fbff01"]`. Standard Base64 contains `+` and `/`, which must be escaped in URLs. `Base64Url` (.NET 9) replaces them with `-` and `_` and writes no trailing `=`. `Convert.ToHexStringLower` appeared in .NET 9.

## Formatting: dates and culture

```csharp
public static string[] Dates(DateTime at) => [
    at.ToString("O", CultureInfo.InvariantCulture),                  // round-trip ISO 8601
    at.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
    at.ToString("d", CultureInfo.GetCultureInfo("en-US")),
    at.ToString("d", CultureInfo.GetCultureInfo("ru-RU"))];
```

For March 7, 2026, 14:05:09 UTC:

| Format | Result |
|---|---|
| `O`, invariant culture | `2026-03-07T14:05:09.0000000Z` |
| `yyyy-MM-dd HH:mm` | `2026-03-07 14:05` |
| `d`, en-US | `3/7/2026` |
| `d`, ru-RU | `07.03.2026` |

The `O` (round-trip) format preserves everything and parses back unambiguously — use it for logs and data exchange. Dates are covered in detail in [module 09a](../09a-date-and-time/basics.en.md).

**Culture breaks parsing.** In tr-TR the dot is the digit group separator, so `double.TryParse("1.5", out d)` without a provider returns `true` and `d = 15`. That is worse than an exception: the error is invisible. The test `Turkish_culture_breaks_dot_parsing` checks this case.

## Regular expressions: engines and safety

### Four engines

| Engine | How to enable | Construction | `IsMatch` (date search) | When |
|---|---|---|---|---|
| interpreter | `new Regex(p)` | 8 µs | 152 ns | pattern known only at run time, called rarely |
| compiled | `RegexOptions.Compiled` | 2.3 ms | 65 ns | pattern from configuration, called very often |
| source generator | `[GeneratedRegex]` | at build time | 115 ns | pattern known at compile time: the default choice |
| non-backtracking | `RegexOptions.NonBacktracking` (.NET 7) | 187 µs | 267 ns | untrusted patterns and input, linear time guaranteed |

The source generator emits readable C# that you can open in the IDE and debug. It needs no JIT and works under Native AOT. In this measurement `Compiled` is faster than the generator, but it takes 300 times longer to construct than the interpreter. The static methods `Regex.IsMatch(input, pattern)` cache the 15 most recent patterns (`Regex.CacheSize`), so a repeated call costs as much as the interpreter.

### Enumerating without allocations

`EnumerateMatches` (.NET 7) returns `ValueMatch` structs with a position and a length — no `Match` objects are created:

```csharp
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
```

`Words("Hello, wonderful world!")` gives `(3, 9)`. On a 60-character string `Matches().Count` allocated 3,088 bytes and `EnumerateMatches` 0. If you only need the number of matches, use `Regex.Count` (.NET 7).

### `\d` is not just 0–9

```csharp
public static (bool Unicode, bool Ascii) Digits(string s) =>
    (Regex.IsMatch(s, @"^\d+$"), Regex.IsMatch(s, @"^[0-9]+$"));
```

For `"١٢٣"` (Arabic-Indic digits) the result is `(True, False)`. A pattern with `\d` lets such digits through, and then `int.Parse` with the invariant culture fails on them. For formats use `[0-9]` or `RegexOptions.ECMAScript`. The same applies to `\w`: it accepts letters of any script.

### Catastrophic backtracking

Backtracking engines (interpreter, `Compiled`, source generator) try exponentially many alternatives on some patterns. An attack with such input is called ReDoS. The classic sign is nested quantifiers `(x+)*`:

```csharp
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
```

On a string of 26 `a` letters followed by `!`, the call with a 200 ms timeout throws `RegexMatchTimeoutException`, while `NonBacktracking` answers `False` in 45 ms, construction included. Protection:

- a **timeout** on every regular expression over external input: the constructor parameter, `matchTimeoutMilliseconds` of `[GeneratedRegex]`, or globally via `AppContext.SetData("REGEX_DEFAULT_MATCH_TIMEOUT", TimeSpan)`. By default there is no timeout (`Regex.InfiniteMatchTimeout`);
- **`NonBacktracking`** if the pattern or the input is untrusted. Limitations: no backreferences (`\1`), atomic groups, or lookahead and lookbehind (lookarounds);
- an **unambiguous pattern**: `^\w+(\s\w+)*$` instead of `^(\w+\s?)*$`.

### Escaping user input

```csharp
public static bool ContainsLiteral(string text, string userInput) =>
    Regex.IsMatch(text, Regex.Escape(userInput)); // "1+1" would otherwise mean "1, one or more times, 1"
```

`ContainsLiteral("1+1=2", "1+1")` gives `True`, while without `Regex.Escape` the pattern `1+1` means "one or more 1s, then 1" and does not find `1+1`. If you just need a substring search, you do not need `Regex` at all: `text.Contains(userInput, StringComparison.Ordinal)`.

### Important options

| Option | What it does |
|---|---|
| `IgnoreCase` | ignore case; together with `CultureInvariant` independent of the current culture |
| `CultureInvariant` | ignore the culture for `IgnoreCase` |
| `Multiline` | `^` and `$` match at the start and end of each line |
| `Singleline` | `.` matches `\n` too |
| `ExplicitCapture` | unnamed groups `(…)` do not capture: less work |
| `IgnorePatternWhitespace` | whitespace and `#` comments in the pattern are ignored |
| `RightToLeft` | search from right to left |
| `ECMAScript` | JavaScript semantics: `\d` is ASCII only |
| `Compiled`, `NonBacktracking` | engine choice |

## Escaping for URLs, HTML and JavaScript

A string that goes into another language (URL, HTML, JavaScript, SQL) must be escaped by that language's rules, otherwise user input changes the meaning of the document:

```csharp
public static string[] Escape(string s) => [
    Uri.EscapeDataString(s),               // one URL component: space -> %20
    WebUtility.UrlEncode(s),               // form encoding: space -> +
    WebUtility.HtmlEncode(s),
    HtmlEncoder.Default.Encode(s),         // stricter: encodes non-ASCII too
    JavaScriptEncoder.Default.Encode(s)];
```

For `a b&<c>"é'`:

| Method | Result |
|---|---|
| `Uri.EscapeDataString` | `a%20b%26%3Cc%3E%22%C3%A9%27` |
| `WebUtility.UrlEncode` | `a+b%26%3Cc%3E%22%C3%A9%27` |
| `WebUtility.HtmlEncode` | `a b&amp;&lt;c&gt;&quot;&#233;&#39;` |
| `HtmlEncoder.Default.Encode` | `a b&amp;&lt;c&gt;&quot;&#xE9;&#x27;` |
| `JavaScriptEncoder.Default.Encode` | `a b\u0026\u003Cc\u003E\u0022\u00E9\u0027` |

`Uri.EscapeDataString` is for one part of a URL (a parameter, a path segment), `WebUtility.UrlEncode` for forms (`application/x-www-form-urlencoded`, space as `+`). SQL strings are not escaped but passed as parameters. XSS protection is covered in detail in the [application security track](../../../application-security/modules/03-xss/overview.en.md).

## Best practices

- Pass `StringComparison` and `IFormatProvider` to every call that has them. Enable the analyzers CA1305, CA1307, CA1309, CA1310 and CA1311.
- Keys, identifiers, paths, protocols — ordinal comparison; text for people — the user's culture.
- Data for machines — `CultureInfo.InvariantCulture` and the `O` format for dates.
- Regular expression patterns — `[GeneratedRegex]` with a timeout; untrusted ones — `NonBacktracking`.
- Hot-path parsing — spans, `SearchValues`, alternate dictionary lookup; create a string only when it must be stored.
- Normalize Unicode when it enters the system, truncate display text by graphemes.
- UTF-8 without a BOM for everything you write; a strict decoder at the system boundary.

## Common mistakes

| Mistake | Consequence | Fix |
|---|---|---|
| `s.IndexOf("x")` without `StringComparison` | linguistic search: slow, ignores `\0` and the soft hyphen | `IndexOf("x", StringComparison.Ordinal)` |
| `a.ToLower() == b.ToLower()` | 2 extra strings, the Turkish I | `string.Equals(a, b, OrdinalIgnoreCase)` |
| `double.Parse(s)` | an exception in ru-RU, a wrong number in tr-TR | `double.Parse(s, CultureInfo.InvariantCulture)` |
| `new Regex(p)` in a loop | 8 µs of construction every time | `[GeneratedRegex]` or a `static readonly` field |
| `\d` for format validation | lets digits of other scripts through | `[0-9]` |
| `new StreamWriter(path, false, Encoding.UTF8)` | a BOM at the start of the file | no parameter or `new UTF8Encoding(false)` |
| `s.Substring(0, n)` for display | a cut surrogate pair or grapheme | `StringInfo.GetNextTextElementLength` |
| `string.GetHashCode()` in a file or database | a different value on the next run | a stable hash (`XxHash64`, SHA-256) |

## Comparison with other tracks

| Question | C# / .NET | Python | JavaScript | Go | Rust |
|---|---|---|---|---|---|
| Internal representation | UTF-16 | Unicode (PEP 393: 1, 2 or 4 bytes per character) | UTF-16 | bytes, usually UTF-8 | UTF-8, guaranteed valid |
| `len` / `Length` counts | `char`s | code points | UTF-16 code units | bytes | bytes |
| Mutability | immutable | immutable | immutable | immutable | `String` mutable, `&str` not |
| Building | `StringBuilder` | `"".join(list)` | an array and `join` | `strings.Builder` | `String::push_str` |
| Regular expressions | backtracking + `NonBacktracking` | backtracking (`re`) | backtracking | RE2, linear | linear (`regex`) |

More: [JavaScript](../../../javascript/modules/08-strings-numbers-dates-regex/overview.en.md), [Go](../../../golang/modules/02-slices-maps-strings/overview.en.md), [Rust](../../../rust/modules/04-collections-and-strings/overview.en.md), [Python](../../../python/modules/02-types-and-data-structures/overview.en.md).

## Related materials

- Back: [basics](basics.en.md)
- Next: [expert level](expert.en.md)
- Nearby: [12a · Span and Memory](../12a-span-and-memory/advanced.en.md), [06a · Collections catalog](../06a-collections-catalog/advanced.en.md), [19 · Performance](../19-performance/overview.en.md)
- Language-agnostic: [String algorithms](../../../algorithms/modules/13-string-algorithms/overview.en.md), [Data representation](../../../computer-architecture/modules/01-data-representation/overview.en.md)

## Sources

- [Behavior changes when comparing strings on .NET 5+](https://learn.microsoft.com/dotnet/standard/base-types/string-comparison-net-5-plus)
- [CompareOptions enum](https://learn.microsoft.com/dotnet/api/system.globalization.compareoptions)
- [String interpolation handlers](https://learn.microsoft.com/dotnet/csharp/advanced-topics/performance/interpolated-string-handler)
- [SearchValues class](https://learn.microsoft.com/dotnet/api/system.buffers.searchvalues)
- [Introduction to character encoding: Rune, grapheme clusters](https://learn.microsoft.com/dotnet/standard/base-types/character-encoding-introduction)
- [Backtracking in regular expressions](https://learn.microsoft.com/dotnet/standard/base-types/backtracking-in-regular-expressions)
- [Best practices for regular expressions](https://learn.microsoft.com/dotnet/standard/base-types/best-practices-regex)
- [Regular expression options](https://learn.microsoft.com/dotnet/standard/base-types/regular-expression-options)
