---
title: "The language: basics"
lang: en
track: powershell
kind: module
doc: basics
slug: 03-language
part: 1
tags: [powershell, variables, types, collections, strings, operators]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# The language: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 02](../02-pipeline-and-objects/overview.en.md) · **Time:** ~3 h

## What this module is about

The Tea Shop stock script added "5" and 1 and got "51", another time 6. Both results are correct by the language rules.

By the end you can predict such cases.

## The model

A translator who always translates into the language of the speaker on the left.

```mermaid
flowchart LR
  L["left operand"] --> T{"its type"}
  T -->|string| S["right is converted to string: concatenation"]
  T -->|number| N["right is converted to number: addition"]
```

## Key concepts

**Interpolation** substitutes values into a string; expressions go in `$( )`.

**A hashtable** is `@{ key = value }`.

**An array** is `@( )`, fixed in size.

**The ternary operator** `? :` and **null coalescing** `??` exist in 7.

## Setup

PowerShell 7 (`pwsh`) is needed. Examples are run from a file: `pwsh -NoProfile -File ./name.ps1`. The `-NoProfile` switch skips personal settings so the result does not depend on the machine. In the outputs below the examples folder is shown as `C:\shop`.

## Strings, types, collections

```powershell
$name = 'Sencha'
"Item: $name, length $($name.Length)"
'Item: $name'
$n = '5'
$n + 1
1 + $n
$n.GetType().Name
$list = @()
$list.GetType().Name
$one = @('a') | Where-Object { $true }
$one.GetType().Name
@(@('a') | Where-Object { $true }).GetType().Name
$stock = @{ Sencha = 12; Assam = 0 }
foreach ($key in $stock.Keys | Sort-Object) {
    $state = $stock[$key] -gt 0 ? 'in stock' : 'sold out'
    "$key is $state"
}
'abc' -eq 'ABC'
'abc' -ceq 'ABC'
(1, 2, 3, 4) -gt 2
$null -eq $missing
switch -Wildcard ('Sencha') { 'Sen*' { 'japanese' } '*a' { 'ends with a' } default { 'other' } }
$x = $undefined ?? 'fallback'
$x
```

```text
Item: Sencha, length 6
Item: $name
51
6
String
Object[]
String
Object[]
Assam is sold out
Sencha is in stock
True
False
3
4
True
japanese
ends with a
fallback
```

Reading in output order:

- `"…$($name.Length)"` evaluated the expression; in single quotes the text stayed as is.
- `'5' + 1` gave the string `51` and `1 + '5'` the number 6: the left operand decides.
- `@()` is `Object[]`. A pipeline with one result returned a string, not an array; the `@( )` wrapper guarantees an array.
- The ternary operator chose text by stock.
- `-eq` ignores case, `-ceq` does not.
- Comparing an array with a number gives not `True`/`False` but the matching items: 3 and 4.
- `$null` goes on the left.
- `switch -Wildcard` ran all matching branches; `default` did not fire.
- `??` substituted a fallback for a missing value.

## Loops

```powershell
$stock = [ordered]@{ Sencha = 12; Assam = 0; Oolong = 3 }

foreach ($name in $stock.Keys) { "foreach: $name $($stock[$name])" }

for ($i = 1; $i -le 3; $i++) { "for: $i" }

$n = 3
while ($n -gt 0) { "while: $n"; $n-- }

do { "do: runs at least once" } while ($false)

foreach ($name in $stock.Keys) {
    if ($stock[$name] -eq 0) { continue }
    if ($stock[$name] -lt 5) { "first low stock: $name"; break }
}
```

```text
foreach: Sencha 12
foreach: Assam 0
foreach: Oolong 3
for: 1
for: 2
for: 3
while: 3
while: 2
while: 1
do: runs at least once
first low stock: Oolong
```

`foreach` walks a collection, `for` counts, `while` tests before the body, `do … while` after it, so the body runs at least once. `continue` skipped Assam with zero stock, `break` stopped at the first match.

## When to use it

| Collection | When |
|---|---|
| array | a small fixed set |
| `List<T>` | many additions |
| hashtable | lookup by key |
| `[ordered]@{}` | key order matters |
| `[pscustomobject]` | a record with fields |

## Try it yourself

<details>
<summary>What does <code>"$name.Length"</code> give without parentheses?</summary>

<code>Sencha.Length</code>: only the variable is substituted.

</details>

<details>
<summary>Run <code>@(1,2) * 2</code>.</summary>

<code>1 2 1 2</code>: the array is repeated, not multiplied item by item.

</details>

<details>
<summary>Run <code>[int]'2.6'</code> and <code>[int]2.5</code>.</summary>

3 and 2: rounding to nearest, halves to even.

</details>

## Beginner mistakes

- ❌ `=` instead of `-eq` in a condition.
- ❌ `>` as "greater": it redirects to a file.
- ❌ `$x -eq $null` for arrays.
- ❌ Expecting an array from a one-result pipeline.

## Summary

- The left operand sets the type.
- Comparisons are `-eq`, `-gt`, case-insensitive by default.
- `@( )` guards against unrolling.

**Next:** how to shape code into functions — [module 04](../04-scripts-and-functions/overview.en.md).

## Related materials

- [Python](../../../python/overview.en.md)

## Sources

- [about_Quoting_Rules](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_quoting_rules)
- [about_Comparison_Operators](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_comparison_operators)
- [about_Type_Conversion](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_type_conversion)
