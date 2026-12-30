---
title: "Exercises: Files, text and data"
lang: en
track: powershell
kind: module
doc: exercises
slug: 06-files-text-and-data
part: 2
tags: [powershell, csv, json, regex, encoding, rest]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Exercises: Files, text and data

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 JSON round trip

**Task:** save orders and read them.

**Expected result:** three objects.

<details><summary>Hint</summary>

`-Raw`.

</details>

<details><summary>Solution</summary>

```powershell
$orders | ConvertTo-Json -Depth 3 | Set-Content orders.json
(Get-Content orders.json -Raw | ConvertFrom-Json).Count
```

</details>

## 2. 🟡 Parsing a log

**Task:** turn lines `2026-12-30 ERROR text` into objects.

**Expected result:** `Date`, `Level`, `Text`.

<details><summary>Hint</summary>

Named groups.

</details>

<details><summary>Solution</summary>

```powershell
'2026-12-30 ERROR disk full' | ForEach-Object {
    if ($_ -match '^(?<date>\S+)\s+(?<level>\w+)\s+(?<text>.+)$') {
        [pscustomobject]@{ Date = $Matches.date; Level = $Matches.level; Text = $Matches.text }
    }
}
```

</details>

## 3. 🔴 Typed loading

**Task:** read a CSV with numbers.

**Expected result:** quantity sum 8.

<details><summary>Hint</summary>

Calculated properties or `ForEach-Object`.

</details>

<details><summary>Solution</summary>

```powershell
$typed = Import-Csv orders.csv | ForEach-Object {
    [pscustomobject]@{ Id = [int]$_.Id; Item = $_.Item; Qty = [int]$_.Qty }
}
($typed | Measure-Object Qty -Sum).Sum
```

</details>
