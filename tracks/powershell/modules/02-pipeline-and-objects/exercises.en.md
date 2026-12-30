---
title: "Exercises: Pipeline and objects"
lang: en
track: powershell
kind: module
doc: exercises
slug: 02-pipeline-and-objects
part: 1
tags: [powershell, pipeline, objects, where-object, select-object]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Exercises: Pipeline and objects

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Paid total

**Task:** compute the total of paid orders.

**Expected result:** 31.5.

<details><summary>Hint</summary>

`ForEach-Object` and `Measure-Object`.

</details>

<details><summary>Solution</summary>

```powershell
($orders | Where-Object Status -eq 'Paid' |
    ForEach-Object { $_.Qty * $_.Price } |
    Measure-Object -Sum).Sum
```

</details>

## 2. 🟡 Names only

**Task:** get unique names as strings.

**Expected result:** Assam, Sencha.

<details><summary>Hint</summary>

`-ExpandProperty` and `-Unique`.

</details>

<details><summary>Solution</summary>

```powershell
$orders | Select-Object -ExpandProperty Item | Sort-Object -Unique
```

</details>

## 3. 🔴 A report

**Task:** per item: quantity and total.

**Expected result:** two object rows.

<details><summary>Hint</summary>

`Group-Object` and `[pscustomobject]`.

</details>

<details><summary>Solution</summary>

```powershell
$orders | Group-Object Item | ForEach-Object {
    [pscustomobject]@{
        Item  = $_.Name
        Qty   = ($_.Group | Measure-Object Qty -Sum).Sum
        Total = ($_.Group | ForEach-Object { $_.Qty * $_.Price } | Measure-Object -Sum).Sum
    }
}
```

</details>
