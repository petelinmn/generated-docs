---
title: "Modules and testing"
lang: en
track: powershell
kind: module
doc: overview
slug: 07-modules-and-testing
part: 2
levels: [1, 2, 3, 4]
tags: [powershell, modules, pester, psscriptanalyzer, testing]
versions: "PowerShell 7.7, Pester 6.3, PSScriptAnalyzer 1.25"
status: draft
updated: 2026-12-30
---

# Modules and testing

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A module groups functions and declares what is visible outside. Pester checks behaviour, PSScriptAnalyzer style and risks.

## Key ideas

- `.psm1` is code, `.psd1` the manifest.
- Export only the public part.
- `Describe`, `It`, `Should`.
- The analyzer catches typical mistakes without running.

## Minimal example

```powershell
Describe 'Get-Discount' {
    It 'keeps a small total' { Get-Discount -Total 50 | Should -Be 50 }
}
```

## When you need it

- ✅ Code used by several scripts or people.
- ❌ A throwaway script.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | a module, export, Pester, the analyzer |
| [2. Advanced](advanced.en.md) | manifest, mocks, the gallery |
| [3. Expert](expert.en.md) | layout and CI, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn powershell 07-modules-and-testing level 5` |
| 6. Tests | not generated yet — `/learn powershell 07-modules-and-testing level 6` |

## Related materials

- Before: [04](../04-scripts-and-functions/overview.en.md)
- Next: [08 · Remoting](../08-remoting-and-parallelism/overview.en.md)
- [CI/CD](../../../cicd/overview.en.md)
