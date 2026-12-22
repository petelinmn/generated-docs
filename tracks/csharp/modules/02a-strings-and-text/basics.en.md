---
title: "Strings and text in .NET: basics"
lang: en
track: csharp
kind: module
doc: basics
slug: 02a-strings-and-text
part: 1
tags: [string, stringbuilder, string-comparison, culture, unicode, rune, encoding, utf-8, formatting, regex, search-values, span]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Strings and text in .NET: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [02 · Types and variables](../02-types-and-variables/basics.en.md) — value and reference types, `string` · **Time:** ~2 h

[Module 02](../02-types-and-variables/basics.en.md) introduces `string` as a type. This module collects **all** the .NET 11 tools for working with text: creating and building strings, comparison, search, Unicode, encodings, formatting, parsing and regular expressions. For each tool: what it is, when to use it and a minimal example. Allocation-free scenarios are in the [advanced level](advanced.en.md), internals and measurements in the [expert level](expert.en.md). The examples live in [code/Examples](code/Examples/Ex01_Basics.cs) and are checked by tests (`dotnet test` in `code/`).

## Tools map

| Task | Tools |
|---|---|
| Create a string | literals `"…"`, `@"…"`, `"""…"""`, interpolation `$"…"`, `"…"u8` for UTF-8 |
| Build from parts | `StringBuilder`, `string.Join`, `string.Concat`, `string.Create` |
| Compare | `string.Equals` and `StringComparison`, `StringComparer`, `CompareInfo` |
| Search, split | `IndexOf`, `Contains`, `StartsWith`, `Split`, `SearchValues<T>`, `EnumerateLines` |
| Work with Unicode | `char`, `Rune`, `StringInfo`, `Normalize` |
| Convert to bytes and back | `Encoding.UTF8`, `Encoding.Unicode`, `Encoding.Latin1`, `Ascii`, `Convert.ToBase64String`, `Convert.ToHexString` |
| Format and parse | `ToString(format, provider)`, `string.Format`, `CompositeFormat`, `int.Parse`, `TryParse`, `CultureInfo` |
| Match a pattern | `Regex`, `[GeneratedRegex]` |
| Escape | `Uri.EscapeDataString`, `WebUtility`, `HtmlEncoder`, `JavaScriptEncoder` |

## A string: an immutable UTF-16 sequence

`string` is a reference type: a sequence of 16-bit `char`s in UTF-16. A string is **immutable**: every method that "changes" a string returns a new one, and the original stays the same.

```csharp
public static (string Original, string Upper) Immutability()
{
    string s = "hello";
    string upper = s.ToUpperInvariant(); // a new string; s is unchanged
    return (s, upper);
}
```

The result is `("hello", "HELLO")`. That is why strings are safe to share between threads and to use as dictionary keys, but every "change" costs an allocation.

### Kinds of literals

```csharp
public static string[] Literals()
{
    string path = @"C:\temp\new";             // verbatim: \ is not an escape
    string json = """
        {"name": "Ann", "tags": ["a", "b"]}
        """;                                  // raw: no escaping, indentation trimmed
    int id = 7;
    string interp = $$"""{"id": {{id}}}""";    // $$: holes are {{ }}, single { is text
    return [path, json, interp];
}
```

| Literal | Example | When to use |
|---|---|---|
| regular | `"a\tb\n"` | short text; `\` starts an escape sequence |
| verbatim | `@"C:\temp"` | Windows paths; a quote inside is written as `""` |
| raw (C# 11) | `"""…"""` | JSON, SQL, XML: quotes and `\` need no escaping, the indentation of the closing `"""` is removed |
| interpolated | `$"x={x}"` | inserting values |
| raw interpolated | `$$"""{"id": {{id}}}"""` | templates with braces: the number of `$` sets how many braces open a hole |
| UTF-8 (C# 11) | `"Привет"u8` | ready UTF-8 bytes of type `ReadOnlySpan<byte>` with no transcoding |

```csharp
public static int Utf8Literal()
{
    ReadOnlySpan<byte> bytes = "Привет"u8; // UTF-8 bytes baked into the assembly
    return bytes.Length;                     // 12: a Cyrillic letter is 2 bytes
}
```

### Empty string and `null`

```csharp
public static bool[] EmptyChecks(string? s) =>
    [string.IsNullOrEmpty(s), string.IsNullOrWhiteSpace(s)];
```

| `s` | `IsNullOrEmpty` | `IsNullOrWhiteSpace` |
|---|---|---|
| `null` | True | True |
| `""` | True | True |
| `"  "` | False | True |
| `"a"` | False | False |

The empty string is also available as `string.Empty`, which is the same as `""`.

## Building strings

Do not concatenate strings in a loop with `+=`: each iteration copies everything accumulated so far, so n iterations copy on the order of n² characters.

```csharp
// Each += copies the whole accumulated string: O(n^2) characters copied.
public static string ConcatLoop(int n)
{
    string s = "";
    for (int i = 0; i < n; i++) s += 'x';
    return s;
}
```

For 50,000 characters this loop allocated 2.5 GB and ran for 234 ms, while `StringBuilder` used 0.2 MB and 0.14 ms ([measurements](expert.en.md#cost)).

**`StringBuilder`** is a mutable character buffer. `Append` methods write into it without intermediate strings, and `ToString()` creates the string once at the end.

```csharp
public static string Csv(IEnumerable<(string Name, int Qty)> rows)
{
    var sb = new StringBuilder(capacity: 256);
    sb.Append("name,qty\n");
    foreach (var (name, qty) in rows)
        sb.Append(name).Append(',').Append(qty).Append('\n'); // no temporary strings
    return sb.ToString();
}
```

For a collection with a separator, use the ready-made `string.Join`:

```csharp
public static string JoinTags(IEnumerable<string> tags) => string.Join(", ", tags);
```

When there are few parts and their number is known, `+` and interpolation `$"…"` are fine: the compiler turns them into a single `string.Concat` call or an interpolation handler and creates one string.

## Comparing strings

There are two kinds of comparison:

- **ordinal** — by the numeric codes of `char`s. Fast and predictable. Use it for identifiers, keys, paths and protocols;
- **linguistic** — by the rules of a language: the culture defines letter order and what counts as equal. Use it for text sorted for a human.

The kind of comparison is set by the `StringComparison` enum:

| Value | What it does |
|---|---|
| `Ordinal` | `char` codes, one to one |
| `OrdinalIgnoreCase` | codes ignoring case (simple case mapping, no culture) |
| `CurrentCulture`, `CurrentCultureIgnoreCase` | rules of the thread's current culture |
| `InvariantCulture`, `InvariantCultureIgnoreCase` | rules of the invariant culture (independent of machine settings) |

```csharp
public static bool[] Equality()
{
    string a = "Straße", b = "STRASSE";
    return [
        a == b,                                                           // ordinal
        string.Equals(a, b, StringComparison.OrdinalIgnoreCase),          // ß is not SS
        string.Equals(a, b, StringComparison.InvariantCultureIgnoreCase)  // linguistic
    ];
}
```

All three comparisons return `False`: `==` and `string.Equals` without a parameter are ordinal and case-sensitive, and in .NET `ß` is not equal to `SS` in either ordinal or linguistic comparison (details in the [expert level](expert.en.md#ß-is-not-ss)).

**Rule:** always pass `StringComparison` explicitly. Some methods compare with the current culture by default, and the result depends on the machine settings. Which ones is covered in the [advanced level](advanced.en.md#default-comparison-rules).

For dictionaries and sets, pass a `StringComparer`:

```csharp
public static int CountDistinctIgnoreCase(IEnumerable<string> words) =>
    new HashSet<string>(words, StringComparer.OrdinalIgnoreCase).Count;
```

`["a", "A", "b", "ß", "SS", "ss"]` contains 4 distinct words: `a`, `b`, `ß`, `SS`.

## Search and split

```csharp
public static object[] Search(string line) => [
    line.Contains("error", StringComparison.OrdinalIgnoreCase),
    line.IndexOf(':'),
    line.StartsWith("WARN", StringComparison.Ordinal),
    line.LastIndexOf(' ')];
```

For the string `"WARN disk: error on sda"` the result is `[True, 9, True, 19]`. `IndexOf` returns the position of the first occurrence or `-1`.

`Split` breaks a string at a separator. `StringSplitOptions` flags remove empty parts and trim whitespace:

```csharp
public static string[] SplitClean(string csv) =>
    csv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
```

`" a, ,b ,, c "` becomes `["a", "b", "c"]`. Without the flags, `"a,,b".Split(',')` gives three parts, the middle one empty: `["a", "", "b"]`.

For frequent searches for one of several characters or words there is **`SearchValues<T>`**: the set is built once, and the search over it is vectorized ([advanced level](advanced.en.md#searchvalues-fast-set-search)).

## Unicode: `char`, `Rune` and graphemes

A `char` is a UTF-16 **code unit**, not a "character". One visible character can take several `char`s:

| Unit | What it is | How to count |
|---|---|---|
| `char` | 16-bit UTF-16 code unit | `s.Length` |
| `Rune` | Unicode scalar value (a code point other than a surrogate), 1 or 2 `char`s | `s.EnumerateRunes().Count()` |
| grapheme | what a person sees as one character: a letter with a diacritic, an emoji with a skin tone | `new StringInfo(s).LengthInTextElements` |
| UTF-8 byte | 1–4 bytes per `Rune` | `Encoding.UTF8.GetByteCount(s)` |

```csharp
public static (int Chars, int Runes, int Graphemes, int Utf8Bytes) Lengths(string s) => (
    s.Length,                                // UTF-16 code units
    s.EnumerateRunes().Count(),              // Unicode scalar values
    new StringInfo(s).LengthInTextElements,  // what a user sees as characters
    Encoding.UTF8.GetByteCount(s));
```

For the string `"e\u0301👍🏽"` (the letter "e" with a separate acute accent and an emoji with a skin tone) the result is `(6, 4, 2, 11)`: 6 `char`s, 4 code points, 2 visible characters, 11 UTF-8 bytes. An emoji outside the Basic Multilingual Plane takes two `char`s — a **surrogate pair**.

## Encodings

In memory a string is UTF-16. Files, the network and databases receive bytes, and the way characters turn into bytes is defined by an **encoding** (`Encoding`):

```csharp
public static (int Utf8, int Utf16, int Latin1, string Ascii) Encode(string s) => (
    Encoding.UTF8.GetByteCount(s),
    Encoding.Unicode.GetByteCount(s),                    // UTF-16 LE
    Encoding.Latin1.GetByteCount(s),
    Encoding.ASCII.GetString(Encoding.ASCII.GetBytes(s))); // non-ASCII becomes ?
```

For `"naïve"` the result is `(6, 10, 5, "na?ve")`: in UTF-8 the letter `ï` takes 2 bytes, in UTF-16 every character takes 2 bytes, in Latin-1 one byte. ASCII cannot represent `ï` and silently replaces it with `?`.

Use **UTF-8** by default: `File.WriteAllText`, `StreamWriter` and `File.ReadAllText` without an encoding parameter already work in UTF-8 without a byte order mark (BOM). The gotcha with the `Encoding.UTF8` property, which writes the mark, is in the [advanced level](advanced.en.md#bom-invalid-bytes-binary-data).

## Formatting and parsing

`ToString(format, provider)` turns a number or a date into text. The format string defines the shape, and the `IFormatProvider` (usually a `CultureInfo`) defines the culture rules: separators, currency, month names.

```csharp
public static string[] Formats(decimal price, int id)
{
    var inv = CultureInfo.InvariantCulture;
    var ru = CultureInfo.GetCultureInfo("ru-RU");
    return [
        price.ToString("N2", inv),                           // group separators
        price.ToString("N2", ru),
        price.ToString("C", ru),                             // currency
        id.ToString("D5", inv),                              // zero padding
        id.ToString("X4", inv),                              // hex
        string.Format(inv, "|{0,-6}|{1,6}|", "ab", id),      // alignment
        string.Create(inv, $"{price:F1};{0.256:P1}")];       // fixed point, percent
}
```

For `1234.5m` and `42`:

| Format | Result |
|---|---|
| `N2`, invariant culture | `1,234.50` |
| `N2`, ru-RU | `1 234,50` (the group separator is a no-break space, U+00A0) |
| `C`, ru-RU | `1 234,50 ₽` |
| `D5` | `00042` |
| `X4` | `002A` |
| `{0,-6}` and `{1,6}` | `\|ab    \|    42\|` |
| `F1` and `P1` | `1234.5;25.6 %` |

Parsing is the reverse operation. `Parse` throws `FormatException` on bad input, `TryParse` returns `false`:

```csharp
public static (double Invariant, double Russian, bool BadInt, bool Hex) Parse()
{
    double a = double.Parse("1.5", CultureInfo.InvariantCulture);
    double b = double.Parse("1,5", CultureInfo.GetCultureInfo("ru-RU"));
    bool bad = int.TryParse("12a", out _);
    bool hex = int.TryParse("ff", NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int h) && h == 255;
    return (a, b, bad, hex);
}
```

The result is `(1.5, 1.5, False, True)`. **Rule:** format and parse data for machines (files, protocols, logs, JSON) with `CultureInfo.InvariantCulture`, and text for people with their culture. Without a provider the thread's current culture is used, and on a ru-RU machine `double.Parse("1.5")` throws.

## Regular expressions

`Regex` searches by pattern. In modern code a pattern is declared with the **source generator** `[GeneratedRegex]`: the compiler builds the matcher in advance, and the pattern is checked at build time.

```csharp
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
```

`ParseDate("2026-03-07")` returns `(2026, 3, 7)`, and `ParseDate("2026-3-7")` returns `null`. The class with such a property is declared `partial`.

Replacement is `Replace`; instead of a replacement string you can pass a function:

```csharp
[GeneratedRegex(@"\s+")]
private static partial Regex Spaces { get; }

[GeneratedRegex(@"\{(?<key>\w+)\}")]
private static partial Regex Placeholder { get; }

public static string Collapse(string s) => Spaces.Replace(s.Trim(), " ");

public static string Fill(string template, IReadOnlyDictionary<string, string> values) =>
    Placeholder.Replace(template, m => values.GetValueOrDefault(m.Groups["key"].Value, m.Value));
```

`Collapse("  a   b \t c  ")` gives `"a b c"`, and `Fill("Hi {name}, {missing}!", { name: "Ann" })` gives `"Hi Ann, {missing}!"`.

You do not need a regular expression if `IndexOf`, `Split` or `StartsWith` is enough: these methods are faster and clearer.

## Which tool to choose

| Need | Use | Avoid |
|---|---|---|
| build a string in a loop | `StringBuilder` | `+=` |
| join a collection | `string.Join` | a loop with `+` |
| compare identifiers, keys, paths | `StringComparison.Ordinal` or `OrdinalIgnoreCase` | `ToLower()` with `==` |
| sort text for a human | `StringComparer.Create(culture, …)` | ordinal comparison |
| case-insensitive dictionary | `new Dictionary<string, T>(StringComparer.OrdinalIgnoreCase)` | keys via `ToLower()` |
| number or date in a file or protocol | `CultureInfo.InvariantCulture`, format `O` for dates | format without a provider |
| bytes of text | `Encoding.UTF8`, files without an explicit encoding | `Encoding.ASCII` for arbitrary text |
| length "as a person sees it" | `StringInfo.LengthInTextElements` | `Length` |
| pattern known at build time | `[GeneratedRegex]` | `new Regex(…)` on every call |
| simple substring | `Contains`, `IndexOf` with `StringComparison` | `Regex` |

## Beginner mistakes

- **`+=` in a loop.** Quadratic copying. Use `StringBuilder` or `string.Join`.
- **Comparing via `ToLower()`.** Creates two extra strings and depends on the culture: in the Turkish culture `"I".ToLower()` gives `"ı"`. Use `string.Equals(a, b, StringComparison.OrdinalIgnoreCase)`.
- **Formatting and parsing without a culture.** `double.Parse("1.5")` on a ru-RU machine throws `FormatException`. Pass `CultureInfo.InvariantCulture`.
- **`Length` as the number of characters.** Emoji and letters with diacritics take several `char`s. Truncating with `s[..n]` can cut a surrogate pair.
- **`Encoding.ASCII` for any text.** Every non-ASCII character silently becomes `?`.
- **`Split` without flags.** Empty parts stay in the result.

## Related materials

- Prerequisites: [02 · Types and variables](../02-types-and-variables/basics.en.md)
- Next: [advanced level](advanced.en.md), [12a · Span and Memory](../12a-span-and-memory/basics.en.md)
- Nearby: [09a · Date and time](../09a-date-and-time/basics.en.md) — date formats, [12b · Files and streams](../12b-files-and-streams/basics.en.md) — encodings when reading and writing
- Counterparts: [JavaScript: strings and regular expressions](../../../javascript/modules/08-strings-numbers-dates-regex/overview.en.md), [Go: strings](../../../golang/modules/02-slices-maps-strings/overview.en.md), [Rust: strings](../../../rust/modules/04-collections-and-strings/overview.en.md)

## Sources

- [Best practices for comparing strings in .NET](https://learn.microsoft.com/dotnet/standard/base-types/best-practices-strings)
- [Character encoding in .NET](https://learn.microsoft.com/dotnet/standard/base-types/character-encoding-introduction)
- [Standard numeric format strings](https://learn.microsoft.com/dotnet/standard/base-types/standard-numeric-format-strings)
- [Raw string literals](https://learn.microsoft.com/dotnet/csharp/language-reference/tokens/raw-string)
- [.NET regular expression source generators](https://learn.microsoft.com/dotnet/standard/base-types/regular-expression-source-generators)
- [StringBuilder class](https://learn.microsoft.com/dotnet/api/system.text.stringbuilder)
