---
title: "Strings and text in .NET"
lang: en
track: csharp
kind: module
doc: overview
slug: 02a-strings-and-text
part: 1
levels: [1, 2, 3, 4, 5, 6]
tags: [string, stringbuilder, string-comparison, culture, unicode, rune, encoding, utf-8, formatting, regex, search-values, span, string-interning, icu]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Strings and text in .NET

🌐 [Русский](overview.ru.md) · **English**

## In short

Text in .NET is more than `string`. Around it sit dozens of tools: several kinds of literals, `StringBuilder` and interpolation handlers, ordinal and linguistic comparison, `SearchValues`, `Rune` and graphemes, encodings, number and date formats, `CompositeFormat`, four regular expression engines, escaping for URLs and HTML. This module is a reference for all of these tools: what each one is, when to use it, how it works inside, what it costs and where the gotchas are. The `string` type itself first appears in [module 02](../02-types-and-variables/overview.en.md), and `Span<T>` is covered in detail in [module 12a](../12a-span-and-memory/overview.en.md).

## Key ideas

- `string` is an immutable UTF-16 sequence. `Length` counts `char`s, not visible characters: an emoji takes 2–4 `char`s.
- Comparison is either ordinal (by code) or linguistic (by culture rules). Keys, identifiers and protocols use `Ordinal`; pass `StringComparison` explicitly: `IndexOf(string)` and `StartsWith(string)` depend on the culture by default, while `Contains` and `==` do not.
- Format and parse machine data with `CultureInfo.InvariantCulture`: in tr-TR, `double.TryParse("1.5")` gives 15.
- Build a string in a loop with `StringBuilder`, a string of known length with `string.Create`, and parse on the hot path with spans, `SearchValues` and allocation-free alternate dictionary lookup.
- UTF-8 without a BOM is the default encoding; the `Encoding.UTF8` property writes a BOM.
- Regular expression patterns use `[GeneratedRegex]` with a timeout; untrusted ones use `NonBacktracking`; `\d` accepts digits of any script.
- Linguistic operations are performed by ICU and cost 10–20 times more than ordinal ones.

## Minimal example

```csharp
var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
headers["Content-Type"] = "text/plain";
Console.WriteLine(headers.ContainsKey("content-type"));              // True

double price = double.Parse("1.5", CultureInfo.InvariantCulture);
string line = string.Create(CultureInfo.InvariantCulture, $"price={price:F2}");
Console.WriteLine(line);                                             // price=1.50

var sb = new StringBuilder();
foreach (var word in "a b c".Split(' ')) sb.Append(word).Append(';');
Console.WriteLine(sb.ToString());                                    // a;b;c;
```

## When to use it and when not

- ✅ Parsing and producing text, files and protocols; case-insensitive keys; multilingual UI; pattern search; performance analysis and review of string-heavy code; interview preparation.
- ❌ First encounter with `string` — start with [module 02](../02-types-and-variables/basics.en.md). JSON is in [module 12c](../12c-system-text-json/overview.en.md), dates in [module 09a](../09a-date-and-time/overview.en.md).

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | tools map, literals, building, comparison, search, Unicode, encodings, formatting, regular expressions, how to choose |
| [2. Advanced](advanced.en.md) | default comparison rules, the Turkish I, comparers, allocation-free building, span parsing, `SearchValues`, normalization, BOM, `Regex` engines and ReDoS, escaping |
| [3. Expert](expert.en.md) | layout of `string` and `StringBuilder`, interning, interpolation handlers, hash codes, ICU, `Regex` internals, measurements, reference, gotchas, code review, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md): slug, graphemes, UTF-8 truncation, allocation-free parsing, top words, mini template engine |
| 5. Runnable examples | [code/Examples](code/Examples/Ex01_Basics.cs) |
| 6. Tests | [code/Tests](code/Tests/Tests.cs): `dotnet test` in `code/` |

## Related materials

- [Globalization and localization](../09b-globalization-and-localization/overview.en.md)
- Prerequisites: [02 · Types and variables](../02-types-and-variables/overview.en.md)
- Next: [12a · Span and Memory](../12a-span-and-memory/overview.en.md), [19 · Performance](../19-performance/overview.en.md)
- Nearby: [06a · .NET collections catalog](../06a-collections-catalog/overview.en.md), [09a · Date and time](../09a-date-and-time/overview.en.md), [12b · Files and streams](../12b-files-and-streams/overview.en.md), [12c · System.Text.Json](../12c-system-text-json/overview.en.md)
- Language-agnostic: [String algorithms](../../../algorithms/modules/13-string-algorithms/overview.en.md), [Data representation](../../../computer-architecture/modules/01-data-representation/overview.en.md), [XSS](../../../application-security/modules/03-xss/overview.en.md)
- Counterparts: [JavaScript](../../../javascript/modules/08-strings-numbers-dates-regex/overview.en.md), [Go](../../../golang/modules/02-slices-maps-strings/overview.en.md), [Rust](../../../rust/modules/04-collections-and-strings/overview.en.md), [Python](../../../python/modules/02-types-and-data-structures/overview.en.md)
- Numbers: [02b · .NET numbers and math reference](../02b-numeric-types-and-math/overview.en.md) — overflow, precision, `decimal`, rounding, generic math
