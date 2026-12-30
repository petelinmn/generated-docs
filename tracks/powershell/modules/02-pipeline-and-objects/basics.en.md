---
title: "Pipeline and objects: basics"
lang: en
track: powershell
kind: module
doc: basics
slug: 02-pipeline-and-objects
part: 1
tags: [powershell, pipeline, objects, where-object, select-object]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Pipeline and objects: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 01](../01-powershell-basics/overview.en.md) · **Time:** ~3 h

## What this module is about

From the Tea Shop order list the paid ones must be picked, totals computed and sorted. A text shell would require cutting lines into columns.

By the end you can build such pipelines and understand what passes through them.

## The model

A conveyor belt of boxes, each with labelled fields: stations read the labels, not a photo of the box.

```mermaid
flowchart LR
  A["source: objects"] --> B["Where-Object: filter"] --> C["Select-Object: shape"] --> D["Sort-Object"] --> E["Format-Table: for eyes only"]
```

## Key concepts

**A pipeline** passes one command's output to another's input through `|`.

**A property** is an object field.

**`$_`** is the current object in a block.

**A calculated property** is `@{ Name = …; Expression = { … } }`.

**A script block** is code in `{ }`.

## Setup

PowerShell 7 (`pwsh`) is needed. Examples are run from a file: `pwsh -NoProfile -File ./name.ps1`. The `-NoProfile` switch skips personal settings so the result does not depend on the machine. In the outputs below the examples folder is shown as `C:\shop`.

The Tea Shop order data is the file `data.ps1`:

```powershell
$orders = @(
    [pscustomobject]@{ Id = 1; Item = 'Sencha'; Qty = 2; Price = 4.5d; Status = 'Paid' }
    [pscustomobject]@{ Id = 2; Item = 'Assam'; Qty = 1; Price = 3.9d; Status = 'New' }
    [pscustomobject]@{ Id = 3; Item = 'Sencha'; Qty = 5; Price = 4.5d; Status = 'Paid' }
)
```

The `d` suffix makes a number a `decimal`: money is not kept in a `double`.

## Filtering, computing, sorting, grouping

```powershell
. ./data.ps1
$orders | Where-Object Status -eq 'Paid' |
    Select-Object Id, Item, @{ Name = 'Total'; Expression = { $_.Qty * $_.Price } } |
    Sort-Object Total -Descending | Format-Table -AutoSize
$orders | Group-Object Item | ForEach-Object { '{0}: {1} orders, {2} items' -f $_.Name, $_.Count, ($_.Group | Measure-Object Qty -Sum).Sum }
$orders[0] | Get-Member -MemberType NoteProperty | Select-Object -ExpandProperty Name
'--- Format-Table output is not data:'
($orders | Format-Table | Select-Object -First 1).GetType().Name
'--- streaming:'
1..3 | ForEach-Object { Write-Host "produce $_"; $_ } | ForEach-Object { Write-Host "consume $_" }
```

```text
Id Item   Total
-- ----   -----
 3 Sencha 22.50
 1 Sencha  9.00

Assam: 1 orders, 1 items
Sencha: 2 orders, 7 items
Id
Item
Price
Qty
Status
--- Format-Table output is not data:
FormatStartData
--- streaming:
produce 1
consume 1
produce 2
consume 2
produce 3
consume 3
```

Reading it:

- `Where-Object Status -eq 'Paid'` kept two orders.
- `Select-Object` created new objects with the computed `Total`.
- `Group-Object` returned group objects with `Name`, `Count` and `Group`; sums are computed by `Measure-Object`.
- `Get-Member` lists an object's properties.
- After `Format-Table` the pipeline carries formatting service objects (`FormatStartData`), not orders. So `Format-*` goes last and never before `Export-Csv`.
- In the last example the lines alternate: each object passes the whole pipeline before the next appears.

Not all commands stream: `Sort-Object` and `Group-Object` must receive everything first.

## When to use it

| Technique | When |
|---|---|
| the command's own filter (`-Filter`) | cut at the source: faster |
| `Where-Object` | a condition on properties |
| `.Where()` and `foreach` | large in-memory collections |
| SQL or [LINQ](../../../csharp/overview.en.md) | data in a database or application |

## Try it yourself

<details>
<summary>Add <code>Select-Object -First 1</code> at the end of the selection.</summary>

The order with the largest total, 22.50, remains.

</details>

<details>
<summary>Sort by <code>Item</code> instead of <code>Total</code>.</summary>

Both rows are Sencha: their mutual order is not guaranteed.

</details>

<details>
<summary>Put <code>Format-Table</code> before <code>Where-Object</code>.</summary>

The result is empty: formatting objects have no <code>Status</code> property.

</details>

## Beginner mistakes

- ❌ `Format-*` in the middle of a pipeline.
- ❌ Parsing text where properties exist.
- ❌ Filtering after fetching everything when the command can do it.
- ❌ Assuming one result is always an array.

## Summary

- Objects, not text.
- Filter early, format late.
- Some commands accumulate everything.

**Next:** variables, types and collections — [module 03](../03-language/overview.en.md).

## Related materials

- [SQL](../../../sql/overview.en.md)

## Sources

- [about_Pipelines](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_pipelines)
- [about_Calculated_Properties](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_calculated_properties)
- [about_Format.ps1xml](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_format.ps1xml)
