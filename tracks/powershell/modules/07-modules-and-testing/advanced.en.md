---
title: "Modules and testing: advanced"
lang: en
track: powershell
kind: module
doc: advanced
slug: 07-modules-and-testing
part: 2
tags: [powershell, modules, pester, psscriptanalyzer, testing]
versions: "PowerShell 7.7, Pester 6.3, PSScriptAnalyzer 1.25"
status: draft
updated: 2026-12-30
---

# Modules and testing: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Manifest

```powershell
New-ModuleManifest ./ShopTools/ShopTools.psd1 -RootModule ShopTools.psm1 -ModuleVersion 1.0.0 -FunctionsToExport Get-Discount
```

## Mocks

```powershell
Mock Invoke-RestMethod { @{ status = 'Paid' } } -ModuleName ShopTools
Should -Invoke Invoke-RestMethod -ModuleName ShopTools -Times 1
```

> ⚠️ Check: the manifest and mocks were not run here.

## Analyzer settings

The file `PSScriptAnalyzerSettings.psd1`; targeted suppression is `SuppressMessageAttribute` with a justification.

## Common mistakes

- ❌ `FunctionsToExport = '*'` in a manifest.

## Related materials

- [CI/CD](../../../cicd/overview.en.md)

## Sources

- [Pester: Mocking](https://pester.dev/docs/usage/mocking)
- [New-ModuleManifest](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/new-modulemanifest)
