---
title: "Modules and testing: basics"
lang: en
track: powershell
kind: module
doc: basics
slug: 07-modules-and-testing
part: 2
tags: [powershell, modules, pester, psscriptanalyzer, testing]
versions: "PowerShell 7.7, Pester 6.3, PSScriptAnalyzer 1.25"
status: draft
updated: 2026-12-30
---

# Modules and testing: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 04](../04-scripts-and-functions/overview.en.md) · **Time:** ~4 h

## What this module is about

The Tea Shop discount function was edited and reports silently started computing differently.

By the end you can package code as a module, write tests and check it with the analyzer.

## The model

A device with a passport and inspection: buttons outside, internals hidden, tests before release.

```mermaid
flowchart LR
  M["module"] --> T["Pester tests"]
  M --> A["analyzer"]
  T --> CI["CI"]
  A --> CI
```

## Key concepts

**A module** is a folder with a `.psm1` and usually a `.psd1` manifest.

**Export** is `Export-ModuleMember`.

**Pester** is the test framework.

**PSScriptAnalyzer** is a static analyzer.

**A mock** replaces a command in a test.

## Setup

PowerShell 7 is needed. Examples are run from a file: `pwsh -NoProfile -File ./name.ps1`; outputs show the examples folder as `C:\shop`.

```powershell
Install-Module Pester, PSScriptAnalyzer -Scope CurrentUser
```

> ⚠️ Check: for the examples the modules were downloaded with `Save-Module` into a separate folder; `Install-Module` was not run.

## The module

The file `ShopTools/ShopTools.psm1`:

```powershell
function Get-Discount {
    [CmdletBinding()]
    param([Parameter(Mandatory)][decimal] $Total)

    if ($Total -ge 100) { return [decimal]($Total * 0.9d) }
    $Total
}

Export-ModuleMember -Function Get-Discount
```

## Tests

The file `ShopTools.Tests.ps1`:

```powershell
BeforeAll {
    Import-Module "$PSScriptRoot/ShopTools/ShopTools.psm1" -Force
}

Describe 'Get-Discount' {
    It 'keeps a small total' {
        Get-Discount -Total 50 | Should -Be 50
    }

    It 'takes 10% off from <Total>' -ForEach @(
        @{ Total = 100; Expected = 90 }
        @{ Total = 200; Expected = 180 }
    ) {
        Get-Discount -Total $Total | Should -Be $Expected
    }
}
```

## A problematic script

The file `lint.ps1`:

```powershell
function fetch_data($password) {
    $ErrorActionPreference = 'SilentlyContinue'
    gci | % { Write-Host $_.Name }
    Invoke-Expression "echo $password"
}
```

## Running

```powershell
Import-Module ./ShopTools
Get-Command -Module ShopTools | ForEach-Object Name
Get-Discount -Total 120
Invoke-Pester ./ShopTools.Tests.ps1 -Output Detailed
Invoke-ScriptAnalyzer ./lint.ps1 | Sort-Object Line, RuleName | ForEach-Object { '{0,-2} {1}' -f $_.Line, $_.RuleName }
```

```text
Get-Discount
108.0
Pester v6.3.0

Running tests from 1 files.

Running tests from 'C:\shop\ShopTools.Tests.ps1'
Describing Get-Discount
  [+] keeps a small total 267ms
  [+] takes 10% off from 100 99ms
  [+] takes 10% off from 200 16ms
Tests completed in 2.36s
Tests Passed: 3, Failed: 0, Skipped: 0, Inconclusive: 0, NotRun: 0
--- analyzer:
1  PSAvoidUsingPlainTextForPassword
3  PSAvoidUsingCmdletAliases
3  PSAvoidUsingCmdletAliases
3  PSAvoidUsingWriteHost
4  PSAvoidUsingInvokeExpression
```

Reading it:

- `BeforeAll` loads the module; `-Force` takes a fresh version.
- `-ForEach` expanded one `It` into two tests, `<Total>` went into the names.
- Without running, the analyzer found a plain-text password parameter, aliases, `Write-Host` and `Invoke-Expression`.

## What a test would catch

With `0.9` instead of `0.9d` in the module:

```text
Get-Discount
108.00000000000000266453525910
Pester v6.3.0

Running tests from 1 files.

Running tests from 'C:\shop\ShopTools.Tests.ps1'
Describing Get-Discount
  [+] keeps a small total 267ms
  [-] takes 10% off from 100 176ms
   Expected 90, but got 90.00000000000000222044604925.
   at Get-Discount -Total $Total | Should -Be $Expected, C:\shop\ShopTools.Tests.ps1:14
  [-] takes 10% off from 200 21ms
   Expected 180, but got 180.00000000000000444089209850.
   at Get-Discount -Total $Total | Should -Be $Expected, C:\shop\ShopTools.Tests.ps1:14
Tests completed in 2.73s
Tests Passed: 1, Failed: 2, Skipped: 0, Inconclusive: 0, NotRun: 0
--- analyzer:
1  PSAvoidUsingPlainTextForPassword
3  PSAvoidUsingCmdletAliases
3  PSAvoidUsingCmdletAliases
3  PSAvoidUsingWriteHost
4  PSAvoidUsingInvokeExpression
```

The number `0.9` is a `double` and the result stopped being exact.

## When to use it

| Check | Catches | When |
|---|---|---|
| analyzer | style and risky practices | every commit |
| Pester unit test | function logic | every commit |
| integration | work with a real system | in a separate environment |

## Try it yourself

<details>
<summary>Remove <code>Export-ModuleMember</code> and add a second function.</summary>

Both become visible: without explicit export module functions are exported.

</details>

<details>
<summary>Add a test for <code>-Total 99</code> expecting 99.</summary>

It passes: the discount starts at 100.

</details>

<details>
<summary>Expect <code>Should -Be 100</code> for 100.</summary>

The test fails: 90.0 is received.

</details>

## Beginner mistakes

- ❌ Testing a previously loaded old version.
- ❌ Code outside `BeforeAll` in a test file.
- ❌ Tests changing the real system.
- ❌ Disabling all analyzer rules.

## Summary

- A module sets an interface.
- Pester checks behaviour.
- The analyzer is a cheap first check.

**Next:** how to work in parallel and on other machines — [module 08](../08-remoting-and-parallelism/overview.en.md).

## Related materials

- [CI/CD](../../../cicd/overview.en.md)

## Sources

- [Pester: Quick start](https://pester.dev/docs/quick-start)
- [about_Modules](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_modules)
- [PSScriptAnalyzer](https://learn.microsoft.com/powershell/utility-modules/psscriptanalyzer/overview)
