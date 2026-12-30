---
title: "Exercises: Remoting and parallelism"
lang: en
track: powershell
kind: module
doc: exercises
slug: 08-remoting-and-parallelism
part: 3
tags: [powershell, remoting, parallel, jobs, ssh]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Exercises: Remoting and parallelism

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Squares

**Task:** compute squares 1–10 in parallel and sort.

**Expected result:** 1 … 100.

<details><summary>Hint</summary>

`Sort-Object`.

</details>

<details><summary>Solution</summary>

```powershell
1..10 | ForEach-Object -Parallel { $_ * $_ } -ThrottleLimit 4 | Sort-Object
```

</details>

## 2. 🟡 Errors as objects

**Task:** return a success flag per item.

**Expected result:** objects `Item`, `Ok`.

<details><summary>Hint</summary>

`try` inside the block.

</details>

<details><summary>Solution</summary>

```powershell
'a.txt', 'b.txt' | ForEach-Object -Parallel {
    $item = $_
    try { $null = Get-Item $item -ErrorAction Stop; $ok = $true } catch { $ok = $false }
    [pscustomobject]@{ Item = $item; Ok = $ok }
}
```

</details>

## 3. 🔴 A job

**Task:** count files in the background.

**Expected result:** a number.

<details><summary>Hint</summary>

`Start-ThreadJob`, `Receive-Job -Wait`.

</details>

<details><summary>Solution</summary>

```powershell
Start-ThreadJob { (Get-ChildItem -File).Count } | Receive-Job -Wait -AutoRemoveJob
```

</details>
