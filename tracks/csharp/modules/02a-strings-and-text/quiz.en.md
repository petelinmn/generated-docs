---
title: "Quiz: strings and text in .NET"
lang: en
track: csharp
kind: module
doc: quiz
slug: 02a-strings-and-text
part: 1
tags: [string, stringbuilder, string-comparison, culture, unicode, encoding, regex]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Quiz: strings and text in .NET

🌐 [Русский](quiz.ru.md) · **English**

> Marks: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 You need to build a report from 100,000 lines in a loop. What do you choose?

- A. `report += line + "\n"`
- B. `StringBuilder` and `Append`
- C. `string.Concat(report, line)` on every iteration
- D. `string.Format("{0}{1}", report, line)` on every iteration

<details><summary>Answer</summary>

**B.** `StringBuilder` appends into chunks without copying the accumulated text, and `ToString()` creates the string once. Options A, C and D copy the whole report on every iteration: O(n²). For 50,000 characters `+=` allocated 2.5 GB and `StringBuilder` 0.2 MB. → [Basics](basics.en.md#building-strings)

</details>

## 2. 🟢 What does the code print?

```csharp
string s = "naïve";
Console.WriteLine($"{s.Length} {Encoding.UTF8.GetByteCount(s)}");
```

<details><summary>Answer</summary>

**`5 6`.** `Length` counts `char`s (UTF-16 code units): `ï` is one `char`. In UTF-8 `ï` takes 2 bytes and the other letters one each. → [Basics](basics.en.md#encodings)

</details>

## 3. 🟢 A dictionary stores HTTP headers, names case-insensitive. Which comparer do you pass?

- A. `StringComparer.CurrentCultureIgnoreCase`
- B. `StringComparer.OrdinalIgnoreCase`
- C. none: bring the keys to one case with `ToLower()`
- D. `StringComparer.InvariantCulture`

<details><summary>Answer</summary>

**B.** Header names are protocol identifiers: they need ordinal comparison, which is fast and machine-independent. A depends on the culture (the Turkish I), C creates extra strings and also depends on the culture, D is case-sensitive. → [Basics](basics.en.md#comparing-strings)

</details>

## 4. 🟢 Find the bug

```csharp
decimal total = 0;
foreach (var line in File.ReadLines("prices.csv"))   // "apple,1.25"
    total += decimal.Parse(line.Split(',')[1]);
```

<details><summary>Answer</summary>

`decimal.Parse` without a provider uses the current culture. On a ru-RU machine (`,` is the decimal separator) the call throws `FormatException`, and in cultures where `.` is the group separator the number silently comes out wrong. Use `decimal.Parse(…, CultureInfo.InvariantCulture)`. → [Basics](basics.en.md#formatting-and-parsing)

</details>

## 5. 🟢 What does `"👍🏽".Length` return?

- A. 1
- B. 2
- C. 4
- D. 8

<details><summary>Answer</summary>

**C.** The 👍 emoji and the skin tone modifier are two code points outside the Basic Multilingual Plane, and each takes a surrogate pair of two `char`s. `EnumerateRunes().Count()` returns 2, and `StringInfo.LengthInTextElements` returns 1. → [Basics](basics.en.md#unicode-char-rune-and-graphemes)

</details>

## 6. 🟡 What does the code print?

```csharp
string s = "a\u00ADb"; // soft hyphen between a and b
Console.WriteLine($"{s.IndexOf("ab")} {s.Contains("ab")}");
```

<details><summary>Answer</summary>

**`0 False`.** `IndexOf(string)` without `StringComparison` compares with the current culture, and linguistic comparison ignores the soft hyphen. `Contains(string)` is ordinal. → [Advanced](advanced.en.md#default-comparison-rules)

</details>

## 7. 🟡 The current culture is tr-TR. What does `"FILE.TXT".StartsWith("file", StringComparison.CurrentCultureIgnoreCase)` return?

- A. `True`
- B. `False`
- C. it throws an exception

<details><summary>Answer</summary>

**B.** In Turkish the uppercase of `i` is `İ`, so case-insensitive `file` is `FİLE`, not `FILE`. With `OrdinalIgnoreCase` the result is `True`. → [Advanced](advanced.en.md#the-turkish-i)

</details>

## 8. 🟡 How many bytes will the file contain after `File.WriteAllText(path, "hi", Encoding.UTF8)`?

- A. 2
- B. 3
- C. 4
- D. 5

<details><summary>Answer</summary>

**D.** The `Encoding.UTF8` property writes a BOM — 3 bytes `EF BB BF` — and the text takes 2 more bytes. Without an encoding parameter or with `new UTF8Encoding(false)` the file takes 2 bytes. → [Advanced](advanced.en.md#bom-invalid-bytes-binary-data)

</details>

## 9. 🟡 Users enter their own search patterns. Which `Regex` engine do you choose?

- A. `RegexOptions.Compiled`
- B. `[GeneratedRegex]`
- C. `RegexOptions.NonBacktracking`
- D. the interpreter without a timeout

<details><summary>Answer</summary>

**C.** Only `NonBacktracking` guarantees linear time and is immune to catastrophic backtracking (ReDoS). `[GeneratedRegex]` is impossible: the pattern is unknown at build time. `Compiled` and the interpreter are backtracking engines. A timeout is still worth setting. → [Advanced](advanced.en.md#catastrophic-backtracking)

</details>

## 10. 🟡 Which calls allocate on the heap? (several answers)

- A. `s.Substring(1)`
- B. `s.AsSpan(1)`
- C. `s.Split(',')`
- D. `foreach (Range r in s.AsSpan().Split(','))`
- E. `int.Parse(s.AsSpan(1), CultureInfo.InvariantCulture)`

<details><summary>Answer</summary>

**A, C.** `Substring` creates a new string, `Split` an array and a string per part. A span is a window into the original string, `Split` on a span returns ranges, and `int.Parse` accepts a span. The module's tests check that span parsing allocates 0 bytes. → [Advanced](advanced.en.md#text-processing-on-spans)

</details>

## 11. 🔴 How many bytes does a 10-character string take in a 64-bit process?

- A. 20
- B. 32
- C. 42
- D. 48

<details><summary>Answer</summary>

**D.** Header 8 + method table 8 + length 4 + characters 20 + terminator `'\0'` 2 = 42, padded to 8 — 48. Measured with `GC.GetAllocatedBytesForCurrentThread`. → [Expert](expert.en.md#layout-of-string)

</details>

## 12. 🔴 Why must you not store `string.GetHashCode()` in a database?

<details><summary>Answer</summary>

The string hash is computed by the Marvin algorithm with a key that is random for each process: two runs give different values. This protects against attacks on hash tables (hash flooding). A stable hash needs `XxHash64` or a cryptographic hash. → [Expert](expert.en.md#hash-codes)

</details>

## 13. 🔴 Why is the loop `for (int i = 0; i < sb.Length; i++) Use(sb[i]);` over a large `StringBuilder` slow?

<details><summary>Answer</summary>

`StringBuilder` is a linked list of chunks, and the object holds a reference to the last one. The indexer finds the chunk containing the position by walking the list from the end, so a full traversal costs O(n × number of chunks). For reading use `GetChunks()` or a single `ToString()`. → [Expert](expert.en.md#stringbuilder-a-linked-list-of-chunks)

</details>
