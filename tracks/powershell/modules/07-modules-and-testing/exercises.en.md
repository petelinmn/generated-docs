---
title: "Exercises: Modules and testing"
lang: en
track: powershell
kind: module
doc: exercises
slug: 07-modules-and-testing
part: 2
tags: [powershell, modules, pester, psscriptanalyzer, testing]
versions: "PowerShell 7.7, Pester 6.3, PSScriptAnalyzer 1.25"
status: draft
updated: 2026-12-30
---

# Exercises: Modules and testing

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Another test

**Task:** check the boundary 100.

**Expected result:** 90.

<details><summary>Hint</summary>

`It` and `Should -Be`.

</details>

<details><summary>Solution</summary>

```powershell
It 'discounts exactly 100' {
    Get-Discount -Total 100 | Should -Be 90
}
```

</details>

## 2. 🟡 A negative total

**Task:** forbid it and test.

**Expected result:** the exception test passes.

<details><summary>Hint</summary>

`ValidateScript` and `Should -Throw`.

</details>

<details><summary>Solution</summary>

```powershell
# in the module:
# param([Parameter(Mandatory)][ValidateScript({ $_ -ge 0 })][decimal] $Total)
It 'rejects a negative total' {
    { Get-Discount -Total -1 } | Should -Throw
}
```

</details>

## 3. 🔴 A clean script

**Task:** remove the findings from `lint.ps1`.

**Expected result:** the analyzer is silent.

<details><summary>Hint</summary>

Full names, no `Write-Host` or `Invoke-Expression`.

</details>

<details><summary>Solution</summary>

```powershell
function Get-DataName {
    Get-ChildItem | ForEach-Object { $_.Name }
}
```

</details>
