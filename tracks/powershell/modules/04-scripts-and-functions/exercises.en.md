---
title: "Exercises: Scripts and functions"
lang: en
track: powershell
kind: module
doc: exercises
slug: 04-scripts-and-functions
part: 1
tags: [powershell, functions, parameters, validation, scope]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Exercises: Scripts and functions

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 A discount

**Task:** a function with `-Percent` 0–50.

**Expected result:** an error on 60.

<details><summary>Hint</summary>

`ValidateRange`.

</details>

<details><summary>Solution</summary>

```powershell
function Get-Discounted {
    param(
        [decimal] $Total,
        [ValidateRange(0, 50)][int] $Percent = 0
    )
    $Total * (100 - $Percent) / 100
}
```

</details>

## 2. 🟡 A filter

**Task:** pass only `Paid` through the pipeline.

**Expected result:** two orders.

<details><summary>Hint</summary>

`ValueFromPipeline`.

</details>

<details><summary>Solution</summary>

```powershell
function Select-Paid {
    param([Parameter(ValueFromPipeline)] $Order)
    process { if ($Order.Status -eq 'Paid') { $Order } }
}
$orders | Select-Paid
```

</details>

## 3. 🔴 No leak

**Task:** fix `Get-Leak`.

**Expected result:** only `result`.

<details><summary>Hint</summary>

`[void]`.

</details>

<details><summary>Solution</summary>

```powershell
function Get-Leak {
    'result'
    $a = [System.Collections.ArrayList]::new()
    [void] $a.Add('x')
}
```

</details>
