---
title: "Exercises: PowerShell basics"
lang: en
track: powershell
kind: module
doc: exercises
slug: 01-powershell-basics
part: 1
tags: [powershell, cmdlet, help, provider, execution-policy]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Exercises: PowerShell basics

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Finding a command

**Task:** find commands for processes.

**Expected result:** a list with `Get-Process`.

<details><summary>Hint</summary>

`-Noun`.

</details>

<details><summary>Solution</summary>

```powershell
Get-Command -Noun Process
```

</details>

## 2. 🟡 The largest files

**Task:** show the three largest files of a folder.

**Expected result:** name and size.

<details><summary>Hint</summary>

`Sort-Object Length`.

</details>

<details><summary>Solution</summary>

```powershell
Get-ChildItem -File | Sort-Object Length -Descending | Select-Object -First 3 Name, Length
```

</details>

## 3. 🔴 Portable output

**Task:** write UTF-8 the same in 5.1 and 7.

**Expected result:** the same text.

<details><summary>Hint</summary>

`-Encoding`.

</details>

<details><summary>Solution</summary>

```powershell
'чай' | Set-Content tea.txt -Encoding utf8
```

In 5.1 `utf8` adds a BOM, in 7 it does not; if the mark is in the way, 5.1 writes with `[IO.File]::WriteAllText`.

</details>
