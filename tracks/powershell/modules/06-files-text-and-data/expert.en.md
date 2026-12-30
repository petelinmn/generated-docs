---
title: "Files, text and data: expert"
lang: en
track: powershell
kind: module
doc: expert
slug: 06-files-text-and-data
part: 2
tags: [powershell, csv, json, regex, encoding, rest]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Files, text and data: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Paths

`-Path` understands wildcards, `-LiteralPath` does not: the file `a[1].txt` needs the latter. .NET methods resolve relative paths from the process directory, not from `Get-Location`.

## ConvertFrom-Json

`-AsHashtable`, `-NoEnumerate`, `-Depth`; ISO date strings become `DateTime`.

## Gotchas

- `>` writes UTF-8, but UTF-16 in 5.1.
- `Get-Content` without `-Raw` gives an array of lines.
- A single-item JSON array may lose its wrapper when serialised through a pipeline: `-AsArray`.
- A plain hashtable does not keep key order: `[ordered]`.

## Trade-offs

Cmdlet convenience against .NET speed.

## Code review

Bad:

```powershell
$json = "{ `"item`": `"$item`" }"
Invoke-RestMethod "$url?token=$token" -Body $json -Method Post
```

Comments: a quote in the name breaks the JSON; the token lands in logs.

Better: `ConvertTo-Json` and the token in a header. The fragment was not run.

## Code review checklist

- Are types explicit after reading?
- Is `-Depth` set?
- Where are secrets?
- Do requests have a timeout?

## Interview questions

**1. What does CSV lose?**

<details><summary>Answer</summary>

Types and nesting.

</details>

**2. Default `ConvertTo-Json` depth?**

<details><summary>Answer</summary>

2.

</details>

**3. `-Raw`?**

<details><summary>Answer</summary>

The whole file as one string.

</details>

**4. `-LiteralPath`?**

<details><summary>Answer</summary>

No wildcards.

</details>

**5. Where is a `-match` result?**

<details><summary>Answer</summary>

`$Matches`.

</details>

**6. Default encoding?**

<details><summary>Answer</summary>

UTF-8 without BOM.

</details>

**7. How to pass a token?**

<details><summary>Answer</summary>

In a header.

</details>

**8. How to read a big file?**

<details><summary>Answer</summary>

Streaming.

</details>

**9. What keeps PowerShell object types?**

<details><summary>Answer</summary>

CLIXML.

</details>

**10. Why is a relative path in .NET a surprise?**

<details><summary>Answer</summary>

Resolved from the process directory.

</details>

## Cheat sheet

- Types, depth, encoding — explicitly.

## Related materials

- [Data engineering](../../../data-engineering/overview.en.md)

## Sources

- [Invoke-RestMethod](https://learn.microsoft.com/powershell/module/microsoft.powershell.utility/invoke-restmethod)
- [about_Regular_Expressions](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_regular_expressions)
