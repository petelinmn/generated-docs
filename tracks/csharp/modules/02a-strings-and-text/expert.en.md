---
title: "Strings and text in .NET: expert"
lang: en
track: csharp
kind: module
doc: expert
slug: 02a-strings-and-text
part: 1
tags: [string, stringbuilder, string-comparison, culture, unicode, rune, encoding, utf-8, formatting, regex, search-values, span, string-interning, icu]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Strings and text in .NET: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced level](advanced.en.md), [12 · Memory and GC](../12-memory-and-gc/basics.en.md) · **Time:** ~4 h

How `string`, `StringBuilder`, interpolation handlers, hash codes, globalization and the regular expression engines work; what each operation costs; a full reference of the API and formats; gotchas with verified output; interview questions. All numbers were obtained on .NET 11.0.1, x64, Windows 11, Release build.

## Under the hood

### Layout of `string`

`string` is one of the two variable-size CLR types (the other is the array). The object has two instance fields:

```csharp
private const BindingFlags Instance = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

public static string[] Fields(Type t) =>
    t.GetFields(Instance).Select(f => $"{f.FieldType.Name} {f.Name}").ToArray();
```

For `typeof(string)` the method returns `["Int32 _stringLength", "Char _firstChar"]`. The characters sit right after `_firstChar` in the same object, and the last character is always followed by `'\0'`. The terminator exists for interop with native code: `fixed (char* p = s)` gives a string you can pass to a C function.

| Part of the object (64-bit) | Bytes |
|---|---|
| object header | 8 |
| method table pointer (MethodTable) | 8 |
| `_stringLength` | 4 |
| characters, `2 × Length` | 2n |
| terminator `'\0'` | 2 |
| padding to 8 | 0–6 |

```csharp
// Bytes allocated for one string of n chars on 64-bit.
public static long StringSize(int n)
{
    long before = GC.GetAllocatedBytesForCurrentThread();
    string s = new('a', n);
    long after = GC.GetAllocatedBytesForCurrentThread();
    GC.KeepAlive(s);
    return after - before;
}
```

| `Length` | Bytes allocated |
|---|---|
| 0 | 0 — `new string('a', 0)` returns the `string.Empty` singleton |
| 1 | 24 |
| 3 | 32 |
| 10 | 48 |
| 100 | 224 |

The formula is `22 + 2n`, rounded up to 8. The maximum string length is `0x3FFFFFDF` (1,073,741,791) characters: an attempt to create a longer string makes the runtime throw `OutOfMemoryException`.

### Interning and the frozen heap

Every literal in an assembly enters the **intern pool** on its first load by the `ldstr` instruction: identical literals across the whole process are one object. Strings created at run time do not enter the pool until passed to `string.Intern`:

```csharp
public static (bool Literal, bool Runtime, bool Interned) Interning(string prefix)
{
    string literal = "hello";
    string runtime = prefix + "lo";
    return (ReferenceEquals(literal, "hel" + "lo"),
            ReferenceEquals(literal, runtime),
            ReferenceEquals(literal, string.Intern(runtime)));
}
```

The result for `prefix = "hel"` is `(True, False, True)`: the constant `"hel" + "lo"` was folded by the compiler, run-time concatenation produced a new object, and `string.Intern` returned the literal from the pool. The pool is not cleared until the process ends, so interning user input is dangerous: it is a memory leak. The basic explanation is in [module 02](../02-types-and-variables/expert.en.md#string-interning).

Starting with .NET 8, literals are placed on the **frozen (non-GC) heap**: the garbage collector neither moves nor scans them. `GC.GetGeneration("literal")` returns `int.MaxValue`, while for a string created at run time it returns `0`. This lets the JIT embed the address of a literal directly in machine code.

### `StringBuilder`: a linked list of chunks

`StringBuilder` has no single big array. It is a linked list of chunks, and the object references the **last** chunk:

| Field | Purpose |
|---|---|
| `m_ChunkChars` | characters of the current chunk |
| `m_ChunkPrevious` | the previous chunk |
| `m_ChunkLength` | how many characters of the chunk are used |
| `m_ChunkOffset` | how many characters all previous chunks hold |
| `m_MaxCapacity` | the length limit (`int.MaxValue` by default) |

When a chunk is full, a new one is created, the size of the current length but no larger than 8,000 characters. The old characters are **not copied**: that is the main difference from `List<T>`.

```csharp
public static (int Chunks, int Capacity) Chunks(int appends)
{
    var sb = new StringBuilder();
    for (int i = 0; i < appends; i++) sb.Append('x');
    int n = 0;
    foreach (ReadOnlyMemory<char> _ in sb.GetChunks()) n++;
    return (n, sb.Capacity);
}
```

| Characters appended | Chunks | `Capacity` |
|---|---|---|
| 16 | 1 | 16 |
| 17 | 2 | 32 |
| 100 | 4 | 128 |
| 10,000 | 11 | 16,192 |
| 100,000 | 22 | 104,192 |

Consequences:

- `Append` is amortized O(1) without copying what has accumulated;
- `ToString()` copies all chunks into a new string — once;
- the indexer `sb[i]` and `Insert` walk the list from the last chunk: a loop over all characters becomes O(n × number of chunks). For reading, use `GetChunks()`;
- the initial capacity (`new StringBuilder(capacity)`) sets the size of the first chunk, and with a known length there will be exactly one chunk.

### Interpolated string handlers

C# 10 rewrites interpolation into calls to a **handler**. If all holes are strings, the compiler emits `string.Concat`. Otherwise `$"{user}: {count} items"` becomes roughly this code:

```csharp
var h = new DefaultInterpolatedStringHandler(literalLength: 8, formattedCount: 2);
h.AppendFormatted(user);
h.AppendLiteral(": ");
h.AppendFormatted(count);
h.AppendLiteral(" items");
string s = h.ToStringAndClear();
```

`DefaultInterpolatedStringHandler` is a `ref struct`. It takes its buffer from `ArrayPool<char>.Shared`, and `AppendFormatted<T>` calls `ISpanFormattable.TryFormat` and writes directly into the buffer, so value types are not boxed. A method can declare its own handler with the `[InterpolatedStringHandler]` attribute. This is how the following work:

| Receiver | Handler | Effect |
|---|---|---|
| `string` | `DefaultInterpolatedStringHandler` | one string, no boxing |
| `StringBuilder.Append($"…")` | `AppendInterpolatedStringHandler` | writes into the chunks, no intermediate string |
| `span.TryWrite($"…")` | `TryWriteInterpolatedStringHandler` | writes into someone else's buffer, no allocations |
| `string.Create(provider, $"…")` | `DefaultInterpolatedStringHandler` with a provider | a culture for all holes |
| `Debug.Assert(cond, $"…")` | `AssertInterpolatedStringHandler` | the string is not built if the condition is true |
| `ILogger.LogInformation($"…")` | **none** | the string is always built; for logs use a template and `LoggerMessage` |

A handler can take a flag parameter (`out bool shouldAppend`) and skip formatting entirely: that is how `Debug.Assert` works. A custom handler is worth writing for logging and tracing, where the message is often not needed.

### Hash codes

`string.GetHashCode()` computes a Marvin hash with a **key that is random for each process**: two runs of the same program gave `-257651758` and `-963738300` for `"abc"`. This protects against attacks on hash tables in which an attacker picks keys with the same hash (hash flooding). A string hash must not be saved to a file or a database or passed to another process.

`Dictionary<string, T>` with the default comparer starts with a **non-randomized** fast hash and switches to Marvin if a collision chain grows past 100. For `OrdinalIgnoreCase` the hash is computed with case folding and no allocations:

```csharp
// Randomized per process: never persist string.GetHashCode().
public static bool HashIgnoresCase() =>
    string.GetHashCode("Key", StringComparison.OrdinalIgnoreCase) ==
    StringComparer.OrdinalIgnoreCase.GetHashCode("KEY");
```

The result is `True`: `string.GetHashCode(s, comparison)` and `StringComparer.GetHashCode` agree. The hash for culture-aware comparers goes through a sort key and costs 12 times more (549 ns versus 45 ns for a 43-character string).

### Globalization: ICU and NLS

.NET does not perform linguistic operations (`CompareInfo`, `ToUpper` with a culture, `TextInfo`) itself but delegates them to an OS library:

| Platform | Library |
|---|---|
| Linux, macOS, Android, iOS | ICU (International Components for Unicode) |
| Windows 10 1903+ and Windows 11, .NET 5+ | ICU built into Windows (`icu.dll`) |
| Windows, earlier versions or the switch `System.Globalization.UseNls=true` | NLS (National Language Support) |
| the `InvariantGlobalization=true` mode | nothing: all cultures behave like the invariant one, comparisons are ordinal |

Because of this, the results of linguistic operations **depend on the OS and the ICU version**. Example: with ICU, `"abc".IndexOf("\0")` returns `0`, because `\0` is an ignorable character for ICU. Ordinal operations do not depend on the platform. The `InvariantGlobalization` mode reduces the app size (no ICU needed, handy for containers), but in it `CultureInfo.GetCultureInfo("ru-RU")` throws `CultureNotFoundException` by default. With `PredefinedCulturesOnly=false` the call returns a culture with invariant data: the name is `ru-RU`, and the decimal separator is a dot.

The linguistic results in this module were obtained with ICU on Windows 11. A run of the same code with NLS (the environment variable `DOTNET_SYSTEM_GLOBALIZATION_USENLS=1`) gave different answers: `string.Compare("Straße", "Strasse", de-DE)` returned `0` instead of `1`, and `"abc".IndexOf("\0")` returned `-1` instead of `0`. The soft hyphen and `IgnoreSymbols` behaved the same in both modes.

### Regular expressions: from pattern to code

All engines start the same way: the parser builds a `RegexNode` tree, and the optimizer simplifies it. For example, the optimizer makes quantifiers atomic when backtracking into them cannot change anything (`\d+:` — after the digits comes a colon, so there is no digit to give back), factors out common prefixes of alternatives, and finds the string a match must start with. After that the tree is executed in different ways:

| Engine | What the tree becomes | Finding the start of a match |
|---|---|---|
| interpreter | an array of opcodes for `RegexInterpreter` | a vectorized `IndexOf` for a required prefix or a set of first characters |
| `Compiled` | IL via `DynamicMethod`, then JIT | the same, in generated code |
| `[GeneratedRegex]` | C# source code in a `partial` class, visible in the IDE | the same, often via `SearchValues` |
| `NonBacktracking` | a symbolic automaton built on regex derivatives, DFA states created lazily | if the DFA grows too large it switches to an NFA, time stays linear |

The backtracking engines (the first three) support the full syntax but are exponential in the worst case. `NonBacktracking` guarantees O(input length × pattern size) time but does not support backreferences, lookahead and lookbehind, atomic groups, conditionals or `RightToLeft`. For such a pattern the constructor throws `NotSupportedException`.

### Vectorization and `SearchValues`

`IndexOf(char)`, ordinal `IndexOf(string)`, `SequenceEqual` and transcoding ASCII text to UTF-8 process 16–64 bytes per instruction (`Vector128`, `Vector256`, `Vector512`). That is why an ordinal substring search in 1,100 characters takes 104 ns, while a linguistic one, which calls ICU, takes 2,008 ns.

`SearchValues.Create` picks an implementation for the set:

- one character — `Any1CharPackedSearchValues`, a contiguous range (`"abc"`, `a`–`z`) — `RangeCharSearchValues`: a vectorized comparison;
- a set of ASCII characters — `AsciiCharSearchValues`, a 128-bit bitmap checked 16–32 characters at a time;
- non-ASCII characters — `ProbabilisticCharSearchValues` (with an ASCII fast path, if the set has ASCII), a probabilistic map with an exact check of candidates;
- one string — `SingleStringSearchValuesPackedThreeChars`: a vectorized search by three characters of the needle;
- several ASCII strings of three or more characters — the vectorized Teddy algorithm (`AsciiStringSearchValuesTeddy…`), also for `OrdinalIgnoreCase`; non-ASCII strings, very short strings or hundreds of strings — an Aho–Corasick automaton (`StringSearchValuesAhoCorasick`).

The type names were obtained with `GetType().Name` on .NET 11.0.1. They are internal types of the runtime, and the choice may change between versions.

### Cost

Measurements: a loop of 300 thousand to 10 million calls after warm-up, time and allocated memory per call.

| Operation | Time | Allocated |
|---|---|---|
| `+=` in a loop, 1,000 / 10,000 / 50,000 characters | 0.53 / 5.9 / 234 ms | 1 MB / 100 MB / 2.5 GB |
| `StringBuilder`, 1,000 / 10,000 / 50,000 characters | 11 / 17 / 142 µs | 4.6 / 53 / 214 KB |
| `string.Format(inv, "{0}: {1} items at {2}", …)` | 415 ns | 112 B |
| the same via `CompositeFormat` | 139 ns | 64 B |
| `string.Create(inv, $"…")` | 136 ns | 64 B |
| `Equals`, 43 characters: `Ordinal` / `OrdinalIgnoreCase` / `InvariantCultureIgnoreCase` | 12 / 16 / 328 ns | 0 |
| `a.ToUpperInvariant() == b.ToUpperInvariant()` | 97 ns | 112 B |
| `IndexOf("needle")` in 1,100 characters: culture / `Ordinal` / `OrdinalIgnoreCase` | 2,008 / 104 / 117 ns | 0 |
| `string.Split(',')` + `int.Parse`, 8 fields | 250 ns | 344 B |
| `span.Split(',')` + `int.Parse`, 8 fields | 258 ns | 0 |
| `Substring` + `int.Parse` / span slice + `int.Parse` | 28 / 24 ns | 32 / 0 B |
| `Regex.IsMatch` (a date in 60 characters): interpreter / `Compiled` / generator / `NonBacktracking` | 152 / 65 / 115 / 267 ns | 0 |
| constructing `Regex`: interpreter / `Compiled` / `NonBacktracking` | 8 µs / 2.3 ms / 187 µs | 3.7 / 13.7 / 198 KB |
| `Match` with groups | 144 ns | 208 B |
| `UTF8.GetBytes`: 1,200 ASCII characters / 1,100 Cyrillic | 82 / 942 ns | 0 |
| `GetHashCode`, 43 characters: `Ordinal` / `OrdinalIgnoreCase` / `InvariantCultureIgnoreCase` | 39 / 45 / 549 ns | 0 |

The main takeaways: linguistic operations are 10–20 times more expensive than ordinal ones; constructing a `Regex` costs more than a thousand `IsMatch` calls; quadratic concatenation becomes a disaster already at tens of thousands of characters.

## Reference

### `string` methods by group

| Group | Methods | Allocates a new string |
|---|---|---|
| creation | `new string(char, n)`, `new string(ReadOnlySpan<char>)`, `string.Create`, `string.Concat`, `string.Join`, `string.Format`, `string.Copy` (obsolete) | yes |
| checks | `IsNullOrEmpty`, `IsNullOrWhiteSpace`, `IsNormalized`, `Length` | no |
| comparison | `Equals`, `Compare`, `CompareOrdinal`, `CompareTo`, `==` | no |
| search | `Contains`, `IndexOf`, `IndexOfAny`, `LastIndexOf`, `LastIndexOfAny`, `StartsWith`, `EndsWith` | no |
| extraction | `Substring`, `Split`, the indexer `s[i]`, the range `s[a..b]` | yes, except the indexer |
| modification | `Replace`, `Insert`, `Remove`, `Trim`, `TrimStart`, `TrimEnd`, `PadLeft`, `PadRight`, `ToUpper`, `ToLower`, `Normalize`, `ReplaceLineEndings` | yes; when there is nothing to change they return the same object |
| enumeration | `GetEnumerator` (`char`), `EnumerateRunes`, `AsSpan().EnumerateLines()` | no |
| copying | `CopyTo`, `TryCopyTo`, `ToCharArray`, `AsSpan`, `AsMemory` | `ToCharArray` — an array |
| interning | `string.Intern`, `string.IsInterned` | no |

The range `s[1..3]` on a string calls `Substring` and allocates (except a range over the whole string: `s[0..]` returns the same object); on a span it is an allocation-free slice.

### `CompareOptions`

| Flag | What it ignores or changes |
|---|---|
| `None` | regular linguistic comparison |
| `IgnoreCase` | case |
| `IgnoreNonSpace` | diacritics: `é` = `e` |
| `IgnoreSymbols` | whitespace, punctuation, symbols: `a-b` = `ab` |
| `IgnoreKanaType` | hiragana versus katakana |
| `IgnoreWidth` | full-width versus regular characters |
| `NumericOrdering` (.NET 10) | digits are compared as numbers |
| `StringSort` | the hyphen and apostrophe sort as symbols instead of being ignored |
| `Ordinal`, `OrdinalIgnoreCase` | ordinal comparison; cannot be combined with other flags |

A culture's `CompareInfo` offers the full set of linguistic operations with these flags: `Compare`, `IndexOf`, `IsPrefix`, `IsSuffix`, `GetSortKey`, `GetHashCode`.

### Standard numeric formats

| Specifier | Example for `1234.567` or `42`, invariant culture | Types |
|---|---|---|
| `C` | `¤1,234.57` | all numbers |
| `D5` | `00042` | integers |
| `E2` | `1.23E+003` | all numbers |
| `F2` | `1234.57` | all numbers |
| `G` | `1234.567` | all numbers |
| `N2` | `1,234.57` | all numbers |
| `P1` | `0.256` → `25.6 %` | all numbers |
| `R` | exact round-trip representation | `double`, `float`, `BigInteger` |
| `X4` | `002A` | integers |
| `B8` (.NET 8) | `00101010` | integers |

Besides the standard ones there are custom formats: `0`, `#`, `.`, `,`, `%`, `‰`, `E0`, `;` for separate positive and negative formats. Date formats: `d`, `D`, `f`, `F`, `g`, `G`, `M`, `O`, `R`, `s`, `t`, `T`, `u`, `U`, `Y` and custom ones (`yyyy-MM-dd`) — in detail in [module 09a](../09a-date-and-time/advanced.en.md).

### Exceptions

| Situation | Exception | Message (.NET 11) |
|---|---|---|
| `"abc".Substring(2, 5)` | `ArgumentOutOfRangeException` | Index and length must refer to a location within the string. |
| `string.Format("{1}", "a")` | `FormatException` | Index (zero based) must be greater than or equal to zero and less than the size of the argument list. |
| `string.Format("{", "a")` | `FormatException` | Input string was not in a correct format. Failure to parse near offset 1. Format item ends prematurely. |
| `int.Parse("12a")` | `FormatException` | The input string '12a' was not in a correct format. |
| `int.Parse("99999999999")` | `OverflowException` | Value was either too large or too small for an Int32. |
| `5.ToString("Q")` | `FormatException` | Format specifier was invalid. |
| `new Regex("(")` | `RegexParseException` (derives from `ArgumentException`) | Invalid pattern '(' at offset 1. Not enough )'s. |
| `NonBacktracking` with `\1` or `(?=…)` | `NotSupportedException` | RegexOptions.NonBacktracking is not supported in conjunction with expressions containing: 'backreference (\ number)'. |
| a `Regex` timeout is exceeded | `RegexMatchTimeoutException` | — |
| strict UTF-8, invalid bytes | `DecoderFallbackException` | — |
| strict UTF-8, an unpaired surrogate | `EncoderFallbackException` | Unable to translate Unicode character \\uD83D at index 0 to specified code page. |
| `Convert.FromBase64String("abc")` | `FormatException` | The input is not a valid Base-64 string… |
| `CultureInfo.GetCultureInfo("not a culture!")` | `CultureNotFoundException` | Culture is not supported. |
| `new StringBuilder(4, 4).Append("hello")` | `ArgumentOutOfRangeException` | The length cannot be greater than the capacity. |

### Versions

| Feature | Version |
|---|---|
| `Rune`, `EnumerateRunes` | .NET Core 3.0 |
| ICU on Windows, `StringInfo` by extended graphemes, `Encoding.Latin1`, `Convert.ToHexString` | .NET 5 |
| interpolation handlers, `string.Create(provider, …)`, `EnumerateLines`, `ReplaceLineEndings`, `TryWrite` | C# 10 / .NET 6 |
| `[GeneratedRegex]`, `NonBacktracking`, `EnumerateMatches`, `Regex.Count`, `char.IsAsciiDigit` | .NET 7 |
| raw literals, `u8` literals | C# 11 |
| `SearchValues<char>`, `CompositeFormat`, `Ascii`, `IUtf8SpanFormattable`, format `B` | .NET 8 |
| `SearchValues<string>`, `Split` and `SplitAny` for spans, `GetAlternateLookup`, `Base64Url`, `ToHexStringLower`, `[GeneratedRegex]` on a property | .NET 9 / C# 13 |
| `CompareOptions.NumericOrdering` | .NET 10 |

## Gotchas

### `IndexOf` finds what `Contains` does not see

```csharp
string s = "a\u00ADb";                // soft hyphen inside
Console.WriteLine(s.IndexOf("ab"));   // 0
Console.WriteLine(s.Contains("ab"));  // False
```

`IndexOf(string)` is linguistic and ignores the soft hyphen, `Contains(string)` is ordinal. Code like `if (s.IndexOf(x) >= 0) s.Replace(x, …)` replaces nothing: `Replace` is ordinal too.

### The null character is found everywhere

```csharp
Console.WriteLine("abc".IndexOf("\0"));                            // 0
Console.WriteLine("abc".IndexOf("\0", StringComparison.Ordinal));  // -1
```

For ICU `\0` is an ignorable character, and a string made of one ignorable character matches the empty string at position 0.

### In tr-TR "1.5" is 15

```csharp
CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("tr-TR");
double.TryParse("1.5", out double d);   // true, d = 15
```

In the Turkish culture the dot is the group separator, and `NumberStyles.Float | AllowThousands`, the default, accepts it. In ru-RU the same call returns `false`. Both errors disappear with `CultureInfo.InvariantCulture`.

### `ß` is not `SS`

```csharp
"ß".ToUpperInvariant();                                              // "ß"
string.Equals("Straße", "STRASSE", StringComparison.OrdinalIgnoreCase);         // False
string.Compare("Straße", "Strasse", CultureInfo.GetCultureInfo("de-DE"),
    CompareOptions.None);                                            // 1
```

.NET uses simple case mapping: one character to one character. `ß` → `SS` makes the string longer and is not part of it. With ICU, linguistic comparison also treats `ß` and `ss` as different; with NLS they are equal.

### Concatenation and interpolation use the current culture

```csharp
CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("ru-RU");
Console.WriteLine("x" + 1.5);   // x1,5
Console.WriteLine($"{1.5}");    // 1,5
```

`+` with a number calls `ToString()` without a provider. In JSON, SQL or CSV such text breaks parsing. `FormattableString.Invariant($"…")` or `string.Create(CultureInfo.InvariantCulture, $"…")` solve the problem.

### Half of a surrogate pair

```csharp
string half = "😀".Substring(0, 1);
Console.WriteLine(Encoding.UTF8.GetBytes(half).Length); // 3: EF BF BD, U+FFFD
```

A cut emoji turns into the replacement character when written. A strict encoder throws `EncoderFallbackException`.

### Comparing strings as `object`

```csharp
object a = "ab";
object b = new string("ab");
Console.WriteLine(a == b);       // False: reference comparison
Console.WriteLine(a.Equals(b));  // True
```

`==` for `string` is an overloaded operator chosen by the static type. For `object` the operator compares references. This bites in unconstrained generic code and in `Dictionary<string, object>`. The compiler warns with CS0252/CS0253 only if one side is statically `string`.

### `ToTitleCase` leaves all-caps words alone

```csharp
CultureInfo.GetCultureInfo("en-US").TextInfo.ToTitleCase("hello WORLD von"); // "Hello WORLD Von"
```

Words in capitals are treated as acronyms and left unchanged. Call `ToLower(culture)` first if that is not what you want.

### `Encoding.UTF8` writes a BOM

`File.WriteAllText(path, "hi", Encoding.UTF8)` creates a 5-byte file, and `File.WriteAllText(path, "hi")` a 2-byte one. The `Encoding.UTF8` property returns `UTF8Encoding(true)`. Specify it only where a BOM is needed, for example for a CSV that will be opened in Excel.

### `\d` accepts Arabic digits

`Regex.IsMatch("١٢٣", @"^\d+$")` is `True`, while `int.Parse("١٢٣", CultureInfo.InvariantCulture)` throws `FormatException`. Validation and parsing disagree. Use `[0-9]`.

### `null` in concatenation

`string.Concat(null, "a")` gives `"a"`, `$"{(string?)null}x"` gives `"x"`, while `string.Join(",", (string[])null!)` throws `ArgumentNullException`. A `null` inside a string silently turns into nothing, and the data error stays hidden.

## Code review checklist

1. Every `Equals`, `IndexOf`, `StartsWith`, `EndsWith`, `Compare`, `ToUpper`, `ToLower` has a `StringComparison` or a culture; keys and identifiers are ordinal.
2. `Parse`, `TryParse`, `ToString`, interpolation and `+` with numbers and dates for machine data use `CultureInfo.InvariantCulture`.
3. No `+=` in a loop; a `StringBuilder` gets a capacity when the length is known.
4. A `Regex` is created once (`[GeneratedRegex]` or `static readonly`), external input has a timeout, user input inside a pattern goes through `Regex.Escape`.
5. Truncating and counting characters for display is done by graphemes, not by `Length`.
6. The encoding is explicit where it matters; no accidental BOM; a strict decoder at the system boundary.
7. `string.GetHashCode()` is not persisted or passed between processes.

### Review example

The task: parse a settings file of `key = number` lines, keys case-insensitive, lines starting with `#` are comments.

```csharp
public static class ConfigParser
{
    public static Dictionary<string, double> Parse(string text)
    {
        var result = new Dictionary<string, double>();
        foreach (var line in text.Split('\n'))
        {
            if (line.Trim() == "" || line.StartsWith("#")) continue;
            var parts = line.Split('=');
            var key = parts[0].Trim().ToLower();
            var value = double.Parse(parts[1].Trim());
            if (new Regex(@"^\w+$").IsMatch(key))
                result[key] = value;
        }
        return result;
    }

    public static string Dump(Dictionary<string, double> settings)
    {
        string s = "";
        foreach (var kv in settings) s += kv.Key + "=" + kv.Value + "\n";
        return s;
    }
}
```

Reviewer comments:

1. **`ToLower()` uses the current culture.** On a tr-TR machine the key `ID` becomes `ıd`, and `settings["id"]` is not found. Use a dictionary with `StringComparer.OrdinalIgnoreCase` and no case change.
2. **`double.Parse` without a culture.** For `ID = 1.5` tr-TR gives `15`, ru-RU throws `FormatException`. Use `CultureInfo.InvariantCulture`.
3. **`\w` accepts any letter**, including `ı`, so the broken key passes validation. Use `[A-Za-z0-9_]`.
4. **`new Regex` on every line** — about 8 µs of construction each time. Use `[GeneratedRegex]`.
5. **A line without `=`** gives `IndexOutOfRangeException` with no hint of the line. `Split('=')` also cuts the value if it contains `=`. Use `IndexOf('=')` and a clear `FormatException`.
6. **`StartsWith("#")` with a string** is a linguistic comparison. Use `StartsWith('#')`.
7. **`Dump`**: `+=` in a loop and `kv.Value` in the current culture — in tr-TR the file is written as `ıd=15`.

A run on `"# limits\r\nID = 1.5\r\nTimeout=30\r\n"`:

| Culture | Original code | Fixed code |
|---|---|---|
| en-US | keys `id, timeout`, `Dump`: `id=1.5;timeout=30;` | `ID=1.5;Timeout=30;` |
| tr-TR | keys `ıd, timeout`, `id` not found, `Dump`: `ıd=15;timeout=30;` | `ID=1.5;Timeout=30;` |
| ru-RU | `FormatException: The input string '1.5' was not in a correct format.` | `ID=1.5;Timeout=30;` |

The fixed code:

```csharp
public static partial class ConfigParser
{
    [GeneratedRegex("^[A-Za-z0-9_]+$")]
    private static partial Regex KeyPattern { get; }

    public static Dictionary<string, double> Parse(string text)
    {
        var result = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
        foreach (ReadOnlySpan<char> raw in text.AsSpan().EnumerateLines())
        {
            ReadOnlySpan<char> line = raw.Trim();
            if (line.IsEmpty || line.StartsWith('#')) continue;
            int eq = line.IndexOf('=');
            if (eq < 0) throw new FormatException($"Missing '=' in '{line}'.");
            ReadOnlySpan<char> key = line[..eq].Trim();
            if (!KeyPattern.IsMatch(key)) throw new FormatException($"Bad key '{key}'.");
            result[key.ToString()] = double.Parse(line[(eq + 1)..].Trim(), CultureInfo.InvariantCulture);
        }
        return result;
    }

    public static string Dump(Dictionary<string, double> settings)
    {
        var sb = new StringBuilder();
        foreach (var (key, value) in settings)
            sb.Append(CultureInfo.InvariantCulture, $"{key}={value}\n");
        return sb.ToString();
    }
}
```

For a line without `=` the fixed code throws `FormatException: Missing '=' in 'novalue'.`, and the original throws `IndexOutOfRangeException`.

## Trade-offs and alternatives

| Choice | For | Against |
|---|---|---|
| `string` versus `ReadOnlySpan<char>` | a `string` can be stored, passed into `async` code, put into collections | a span has no allocations but lives only on the stack and not across `await` |
| UTF-16 `string` versus UTF-8 bytes | the whole .NET API works with `string` | for network protocols transcoding costs time; `System.Text.Json`, Kestrel and `Utf8Formatter` work with bytes directly |
| `Regex` versus hand-written parsing | the pattern is shorter and readable | span-based hand parsing is faster and immune to ReDoS |
| source generator versus `Compiled` | no JIT, works under Native AOT, instant construction, visible code | `Compiled` can be faster on some patterns but takes milliseconds to construct |
| `InvariantGlobalization` | a smaller image, the same behavior everywhere | no linguistic sorting or culture-aware formatting |
| interning versus your own pool | `string.Intern` is one line of code | the process pool is never cleared; to deduplicate input use your own dictionary or a `HashSet<string>` with `GetAlternateLookup` |

## Interview questions

<details>
<summary>1. Why are strings immutable in .NET, and what does it give?</summary>

Immutability lets a string be shared between threads safely without locks, used as a hash table key (the hash will not change), interned as a literal and passed to APIs without defensive copies. The price: every "change" creates a new string, so building needs a `StringBuilder`.

</details>

<details>
<summary>2. How much memory does a 10-character string take on x64?</summary>

48 bytes: 8 for the header, 8 for the method table, 4 for the length, 20 for the characters, 2 for the `'\0'` terminator, 42 in total, padded to 8 — 48. The empty string is the `string.Empty` singleton, and no new memory is allocated.

</details>

<details>
<summary>3. How does `StringComparison.Ordinal` differ from `InvariantCulture`?</summary>

`Ordinal` compares the numeric codes of `char`s: fast and OS-independent. `InvariantCulture` is a linguistic comparison by the rules of the invariant culture via ICU: it handles ignorable characters, the "a, A, b, B" order, and normalization (`é` = `e` + U+0301). Use `Ordinal` for keys and protocols and a culture for text.

</details>

<details>
<summary>4. Which `string` methods depend on the culture by default? (trick question)</summary>

`IndexOf(string)`, `LastIndexOf(string)`, `StartsWith(string)`, `EndsWith(string)`, `Compare`, `CompareTo`, `ToUpper()`, `ToLower()`, and also default string sorting (`Order`, `Array.Sort`, `SortedSet<string>`). The trick: `Contains(string)`, `Replace`, `Equals` and `==` are ordinal. So `IndexOf` and `Contains` can give contradictory answers.

</details>

<details>
<summary>5. What is the Turkish I problem?</summary>

In the Turkish alphabet the uppercase of `i` is `İ`, and the lowercase of `I` is `ı`. Code that brings keys to one case with `ToUpper()`/`ToLower()` in the current culture gets different keys on a Turkish machine: `"file".ToUpper()` = `"FİLE"`. The fix is ordinal case-insensitive comparison or `ToUpperInvariant()`.

</details>

<details>
<summary>6. Why is `+=` in a loop slow while `a + b + c` is not?</summary>

`+=` in a loop copies the entire accumulated string on every iteration: O(n²) characters, 2.5 GB of allocations for 50,000 characters. `a + b + c` in one expression is turned by the compiler into a single `string.Concat(a, b, c)` call, which allocates a string of the right length at once.

</details>

<details>
<summary>7. How is `StringBuilder` built, and why can `sb[i]` in a loop be slow?</summary>

`StringBuilder` is a linked list of chunks from the last to the first, each chunk up to 8,000 characters. On overflow a new chunk is created and old ones are not copied. The indexer finds the chunk by walking the list from the end, so a full traversal via `sb[i]` is O(n × number of chunks). For reading use `GetChunks()` or `ToString()`.

</details>

<details>
<summary>8. What does the compiler do with `$"{name}: {count}"`?</summary>

Since C# 10 it creates a `DefaultInterpolatedStringHandler` (a ref struct with a buffer from `ArrayPool`), calls `AppendLiteral` and `AppendFormatted<T>` for each part, and `ToStringAndClear()`. Value types are formatted via `ISpanFormattable.TryFormat` without boxing. If all holes are strings, `string.Concat` is emitted. A method can accept its own handler (`[InterpolatedStringHandler]`), like `StringBuilder.Append` or `Debug.Assert`.

</details>

<details>
<summary>9. How do `char`, `Rune` and a grapheme differ? How many "characters" are in 👍🏽?</summary>

A `char` is a UTF-16 code unit, a `Rune` is a Unicode scalar value (1–2 `char`s), a grapheme is a visible character (several `Rune`s). 👍🏽 is 4 `char`s, 2 `Rune`s (the sign and the skin tone modifier) and 1 grapheme.

</details>

<details>
<summary>10. Can you store `string.GetHashCode()` in a database?</summary>

No. The string hash is randomized with a per-process key (Marvin), and it is different on the next run. This protects against hash flooding. For a stable hash use `XxHash64` or `XxHash3` from `System.IO.Hashing`, or a cryptographic hash.

</details>

<details>
<summary>11. Why is `[GeneratedRegex]` better than `RegexOptions.Compiled`?</summary>

The generator creates the code at build time: no run-time construction cost (`Compiled` takes about 2 ms plus JIT), it works under Native AOT and trimming, the code is visible and debuggable, and pattern errors are caught at compile time. Their matching speed is close: in this module's measurement `Compiled` was faster (65 ns versus 115 ns), so measure for a hot pattern.

</details>

<details>
<summary>12. What is ReDoS, and how do you protect against it in .NET?</summary>

Denial of service through a regular expression: on a pattern with nested quantifiers (`^(\w+\s?)*$`) a backtracking engine tries exponentially many alternatives. Protection: a timeout (the parameter, `matchTimeoutMilliseconds` or `REGEX_DEFAULT_MATCH_TIMEOUT`), `RegexOptions.NonBacktracking` with linear time, unambiguous patterns, `Regex.Escape` for user input inside a pattern.

</details>

<details>
<summary>13. Why does `Regex.IsMatch("١٢٣", @"^\d+$")` return `true`?</summary>

In .NET `\d` is any Unicode decimal digit (category Nd), including Arabic-Indic ones. For formats use `[0-9]` or `RegexOptions.ECMAScript`. The same goes for `char.IsDigit` versus `char.IsAsciiDigit`.

</details>

<details>
<summary>14. Why use `SearchValues`, and how is it better than `IndexOfAny(char[])`?</summary>

`SearchValues.Create` analyzes the set once and picks an algorithm: an ASCII bitmap with vectorized search, a probabilistic map, Teddy or Aho–Corasick for strings. `IndexOfAny(char[])` analyzes the array on every call. In the measurement: 59 ns versus 138 ns, with no array allocation.

</details>

<details>
<summary>15. Why can the result of `string.Compare(a, b, StringComparison.InvariantCulture)` differ between machines? (trick question)</summary>

Linguistic operations are performed by an OS library: ICU on Linux, macOS and modern Windows, NLS in compatibility mode. ICU versions differ in Unicode data and collation rules. The "invariant" culture does not depend on user settings, but it does depend on the library. Ordinal comparison is the same everywhere.

</details>

<details>
<summary>16. When should you choose `ReadOnlySpan<char>` over `string`?</summary>

In hot-path parsing and search: slices, `Split`, `Parse`, `EnumerateLines`, `Regex.EnumerateMatches` and alternate dictionary lookup work without allocations. A `string` is needed when the value is stored in a field or a collection, survives an `await`, or goes to an API that only accepts `string`.

</details>

## Cheat sheet

| Task | Solution |
|---|---|
| compare keys | `string.Equals(a, b, StringComparison.OrdinalIgnoreCase)` |
| case-insensitive dictionary | `new Dictionary<string, T>(StringComparer.OrdinalIgnoreCase)` |
| number to text for a machine | `x.ToString(CultureInfo.InvariantCulture)`, `string.Create(CultureInfo.InvariantCulture, $"…")` |
| text to number | `double.Parse(s, CultureInfo.InvariantCulture)` |
| building in a loop | `StringBuilder` with a capacity |
| a string of a given length | `string.Create(len, state, static (span, st) => …)` |
| allocation-free parsing | `AsSpan()`, `Split`, `EnumerateLines`, `int.Parse(span, …)` |
| a set of characters or words | `static readonly SearchValues<T>` |
| display length | `StringInfo.LengthInTextElements` |
| writing to a file | `File.WriteAllText(path, text)` — UTF-8 without a BOM |
| a pattern | `[GeneratedRegex(…, matchTimeoutMilliseconds: …)]` |
| an untrusted pattern | `RegexOptions.NonBacktracking` |
| bytes in a URL | `Base64Url.EncodeToString` |

## Related materials

- Back: [advanced level](advanced.en.md)
- Self-check: [quiz](quiz.en.md), [exercises](exercises.en.md)
- Nearby: [02 · Types and variables](../02-types-and-variables/expert.en.md), [12 · Memory and GC](../12-memory-and-gc/expert.en.md), [12a · Span and Memory](../12a-span-and-memory/expert.en.md), [19 · Performance](../19-performance/expert.en.md), [20 · Reflection and source generators](../20-reflection-and-source-generators/overview.en.md)
- Language-agnostic: [String algorithms](../../../algorithms/modules/13-string-algorithms/overview.en.md), [XSS and output encoding](../../../application-security/modules/03-xss/overview.en.md)

## Sources

- [String class: remarks](https://learn.microsoft.com/dotnet/fundamentals/runtime-libraries/system-string)
- [Globalization and ICU](https://learn.microsoft.com/dotnet/core/extensions/globalization-icu)
- [Globalization invariant mode](https://learn.microsoft.com/dotnet/core/runtime-config/globalization)
- [Regular expression behavior: NonBacktracking](https://learn.microsoft.com/dotnet/standard/base-types/regular-expression-options#nonbacktracking-mode)
- [Explore the C# string interpolation handler tutorial](https://learn.microsoft.com/dotnet/csharp/advanced-topics/performance/interpolated-string-handler)
- [Standard numeric format strings](https://learn.microsoft.com/dotnet/standard/base-types/standard-numeric-format-strings)
- [StringBuilder source (dotnet/runtime)](https://github.com/dotnet/runtime/blob/main/src/libraries/System.Private.CoreLib/src/System/Text/StringBuilder.cs)
- [Regular expression improvements in .NET 7](https://devblogs.microsoft.com/dotnet/regular-expression-improvements-in-dotnet-7/)
