---
title: "Exercises: The language"
lang: en
track: powershell
kind: module
doc: exercises
slug: 03-language
part: 1
tags: [powershell, variables, types, collections, strings, operators]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Exercises: The language

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Counting

**Task:** count letters of a word with a hashtable.

**Expected result:** for "assam": a=2, s=2, m=1.

<details><summary>Hint</summary>

`ToCharArray()`.

</details>

<details><summary>Solution</summary>

```powershell
$count = [ordered]@{}
foreach ($c in 'assam'.ToCharArray()) { $count["$c"] = 1 + $count["$c"] }
$count
```

</details>

## 2. 🟡 Always an array

**Task:** a filter giving `.Count` with both 0 and 1.

**Expected result:** 0 and 1.

<details><summary>Hint</summary>

`@( )`.

</details>

<details><summary>Solution</summary>

```powershell
$found = @('a', 'b' | Where-Object { $_ -eq 'a' })
$found.Count
```

</details>

## 3. 🔴 Formatting

**Task:** print "Sencha   12" aligned.

**Expected result:** rows of equal width.

<details><summary>Hint</summary>

`-f`.

</details>

<details><summary>Solution</summary>

```powershell
$stock = [ordered]@{ Sencha = 12; Assam = 0 }
$stock.GetEnumerator() | ForEach-Object { '{0,-8}{1,3}' -f $_.Key, $_.Value }
```

</details>
