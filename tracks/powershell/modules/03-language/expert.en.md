---
title: "The language: expert"
lang: en
track: powershell
kind: module
doc: expert
slug: 03-language
part: 1
tags: [powershell, variables, types, collections, strings, operators]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# The language: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Numbers and money

A fractional literal is a `double`, the `d` suffix a `decimal`. Conversion to `decimal` from a `double` and from a variable holding a string kept the binary tail in the tested version:

```text
$s = '3.9'
[decimal]$s                        -> 3.8999999999999999111821580300
[decimal]::Parse('3.9', [cultureinfo]::InvariantCulture)  -> 3.9
3.9d                               -> 3.9
(0.1 + 0.2) -eq 0.3                -> False
(0.1d + 0.2d) -eq 0.3d             -> True
```

> ⚠️ Check: the reason for the `[decimal]` behaviour was not investigated; observed in PowerShell 7.7.1. For money use `d` or `Parse`.

## Gotchas

- Hashtable key order is not guaranteed.
- `if (@(0))` is false, `if (@(0,0))` true.
- The string `"False"` is true.
- `$matches` is overwritten by every successful `-match`.

## Trade-offs

Convenient conversion against surprises.

## Code review

Bad:

```powershell
if ($items.Count > 0) { $total = $price * 0.9 }
```

Comments: `>` writes to a file named "0"; money is computed in `double`.

Better: `if ($items.Count -gt 0) { $total = $price * 0.9d }`.

## Code review checklist

- `-gt`/`-eq`, not symbols?
- Money as `decimal`?
- Are results wrapped in `@( )` where an array is needed?

## Interview questions

**1. Which quotes interpolate?**

<details><summary>Answer</summary>

Double.

</details>

**2. `'5'+1`?**

<details><summary>Answer</summary>

`51`.

</details>

**3. Case in `-eq`?**

<details><summary>Answer</summary>

Ignored.

</details>

**4. `(1,2,3) -eq 2`?**

<details><summary>Answer</summary>

The item 2.

</details>

**5. Why `$null` on the left?**

<details><summary>Answer</summary>

On the right an array would filter.

</details>

**6. Is `??` in 5.1?**

<details><summary>Answer</summary>

No.

</details>

**7. Can an array be resized?**

<details><summary>Answer</summary>

No, a new one is made.

</details>

**8. What is splatting?**

<details><summary>Answer</summary>

Parameters from a table.

</details>

**9. `-like` versus `-match`?**

<details><summary>Answer</summary>

Wildcard versus regex.

</details>

**10. How to keep money?**

<details><summary>Answer</summary>

`decimal`.

</details>

## Cheat sheet

- `-eq` `-ne` `-gt` `-lt` `-like` `-match` `-contains`.

## Related materials

- [C#](../../../csharp/overview.en.md)

## Sources

- [about_Arrays](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_arrays)
- [about_Hash_Tables](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_hash_tables)
