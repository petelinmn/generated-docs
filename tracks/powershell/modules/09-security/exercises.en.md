---
title: "Exercises: Security"
lang: en
track: powershell
kind: module
doc: exercises
slug: 09-security
part: 3
tags: [powershell, security, secrets, injection, code-signing, logging]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Exercises: Security

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 No iex

**Task:** rewrite the greeting without `Invoke-Expression`.

**Expected result:** input stays text.

<details><summary>Hint</summary>

Ordinary interpolation.

</details>

<details><summary>Solution</summary>

```powershell
Write-Output "hello $userInput"
```

</details>

## 2. 🟡 WhatIf for a function

**Task:** a `*.tmp` cleanup function with `-WhatIf`.

**Expected result:** "What if" messages.

<details><summary>Hint</summary>

`ShouldProcess`.

</details>

<details><summary>Solution</summary>

```powershell
function Clear-Temp {
    [CmdletBinding(SupportsShouldProcess)]
    param([string] $Path = '.')
    Get-ChildItem -LiteralPath $Path -Filter *.tmp -File | ForEach-Object {
        if ($PSCmdlet.ShouldProcess($_.FullName, 'Remove')) { Remove-Item -LiteralPath $_.FullName }
    }
}
```

</details>

## 3. 🔴 Only from a list

**Task:** accept only `sales`, `stock`.

**Expected result:** an error on others.

<details><summary>Hint</summary>

`ValidateSet`.

</details>

<details><summary>Solution</summary>

```powershell
function Get-Report {
    param([ValidateSet('sales', 'stock')][string] $Name)
    Get-Content -LiteralPath (Join-Path reports "$Name.txt")
}
```

</details>
