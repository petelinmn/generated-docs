---
title: "Modules and testing: expert"
lang: en
track: powershell
kind: module
doc: expert
slug: 07-modules-and-testing
part: 2
tags: [powershell, modules, pester, psscriptanalyzer, testing]
versions: "PowerShell 7.7, Pester 6.3, PSScriptAnalyzer 1.25"
status: draft
updated: 2026-12-30
---

# Modules and testing: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Two phases of Pester

Discovery first collects blocks, then Run executes tests. So setup goes into `BeforeAll`, and data for `-ForEach` must be available at discovery.

## Module layout

`Public/` and `Private/`, the `.psm1` includes the files; only `Public` is exported.

## CI

```powershell
$cfg = New-PesterConfiguration
$cfg.Run.Exit = $true
$cfg.TestResult.Enabled = $true
Invoke-Pester -Configuration $cfg
```

## Gotchas

- Variables from Discovery are not visible in Run.
- Syntax differs between Pester versions; Windows ships an old 3.4.
- A mock applies in the scope where declared.
- Classes in a module are not refreshed by `-Force`.

## Trade-offs

Mocks are fast but check assumptions, not the system.

## Code review

Bad:

```powershell
Import-Module ./ShopTools
Describe 'x' { It 'works' { Get-Discount -Total 1 } }
```

Comments: no assertion, loading outside `BeforeAll`, the test name says nothing.

Better: `BeforeAll`, a specific name and `Should`.

## Code review checklist

- Is export explicit?
- Does every test assert?
- Are tests isolated from the system?
- Does the analyzer pass?

## Interview questions

**1. `.psm1` versus `.psd1`?**

<details><summary>Answer</summary>

Code and manifest.

</details>

**2. What does `Export-ModuleMember` do?**

<details><summary>Answer</summary>

Sets the public part.

</details>

**3. `BeforeAll`?**

<details><summary>Answer</summary>

Setup before a block's tests.

</details>

**4. What is a mock?**

<details><summary>Answer</summary>

A command replacement.

</details>

**5. Pester phases?**

<details><summary>Answer</summary>

Discovery and Run.

</details>

**6. What does the analyzer catch?**

<details><summary>Answer</summary>

Style and risks without running.

</details>

**7. Why `-Force` on import?**

<details><summary>Answer</summary>

To reload the module.

</details>

**8. How to give data sets to a test?**

<details><summary>Answer</summary>

`-ForEach`.

</details>

**9. How to fail a build?**

<details><summary>Answer</summary>

`Run.Exit`.

</details>

**10. Where do modules come from?**

<details><summary>Answer</summary>

PowerShell Gallery and own repositories.

</details>

## Cheat sheet

- `Describe` → `It` → `Should`; `Invoke-ScriptAnalyzer`.

## Related materials

- [CI/CD](../../../cicd/overview.en.md)

## Sources

- [Pester: Mocking](https://pester.dev/docs/usage/mocking)
- [New-ModuleManifest](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/new-modulemanifest)
