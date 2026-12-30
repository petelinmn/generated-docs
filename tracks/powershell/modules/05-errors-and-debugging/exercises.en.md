---
title: "Exercises: Errors and debugging"
lang: en
track: powershell
kind: module
doc: exercises
slug: 05-errors-and-debugging
part: 2
tags: [powershell, error-handling, try-catch, exit-code, debugging]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Exercises: Errors and debugging

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Report a file

**Task:** print your own message if a file is missing.

**Expected result:** "no file".

<details><summary>Hint</summary>

`-ErrorAction Stop`.

</details>

<details><summary>Solution</summary>

```powershell
try { Get-Item ./nope.txt -ErrorAction Stop }
catch { 'no file' }
```

</details>

## 2. 🟡 Check a program

**Task:** throw on a non-zero code.

**Expected result:** an exception with the code.

<details><summary>Hint</summary>

`$LASTEXITCODE`.

</details>

<details><summary>Solution</summary>

```powershell
pwsh -NoProfile -Command 'exit 3'
if ($LASTEXITCODE -ne 0) { throw "failed with $LASTEXITCODE" }
```

</details>

## 3. 🔴 Three attempts

**Task:** retry a block up to three times.

**Expected result:** an error after the third.

<details><summary>Hint</summary>

A loop and `throw`.

</details>

<details><summary>Solution</summary>

```powershell
function Invoke-WithRetry([scriptblock] $Action, [int] $Times = 3) {
    foreach ($i in 1..$Times) {
        try { return & $Action }
        catch { if ($i -eq $Times) { throw } }
    }
}
```

</details>
