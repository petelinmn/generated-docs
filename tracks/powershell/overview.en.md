---
title: "PowerShell"
lang: en
track: powershell
kind: track
doc: overview
slug: powershell
tags: [powershell, shell, scripting, automation]
versions: "PowerShell 7.7; Pester 6.3; PSScriptAnalyzer 1.25"
default_level: 4
status: draft
updated: 2026-12-30
---

# PowerShell

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

PowerShell is a shell and scripting language where objects, not text, travel down the pipeline. It runs on Windows, Linux and macOS. The track teaches writing scripts that can be trusted with administration.

## How to read the track

The modules are read in order: in each, `basics` first, then `advanced`, `expert`, the quiz and exercises as desired. The running example is the Tea Shop online store. PowerShell 7 (`pwsh`) is needed before starting, and module 07 also needs the `Pester` and `PSScriptAnalyzer` modules. The examples were checked with PowerShell 7.7 on Windows; remoting, script signing and execution policy changes were not run and are marked `⚠️ Check`. Unfamiliar concepts are explained in the [track glossary](glossary.en.md).

## Environment

| What | Tool |
|---|---|
| Language and runtime | PowerShell 7; differences of Windows PowerShell 5.1 are noted separately |
| Tools | PSScriptAnalyzer |
| Tests | Pester (from level 6) |
| Module code | levels 1–4 without `code/`; examples inside the documents |

## Roadmap

The default detail level of modules is **4** (theory and self-check, no `code/`), see [detail levels](../../README.en.md#detail-levels).

### Part 1. Fundamentals

- [01 · PowerShell basics](modules/01-powershell-basics/overview.en.md) — cmdlets, help, providers, execution policy
- [02 · Pipeline and objects](modules/02-pipeline-and-objects/overview.en.md) — `Where-Object`, `Select-Object`, `ForEach-Object`, formatting
- [03 · The language](modules/03-language/overview.en.md) — variables, types, collections, strings, branches and loops
- [04 · Scripts and functions](modules/04-scripts-and-functions/overview.en.md) — parameters, validation, scopes, profiles

### Part 2. Advanced topics

- [05 · Errors and debugging](modules/05-errors-and-debugging/overview.en.md) — terminating and non-terminating, `try`, exit codes
- [06 · Files, text and data](modules/06-files-text-and-data/overview.en.md) — encodings, CSV, JSON, regular expressions, REST
- [07 · Modules and testing](modules/07-modules-and-testing/overview.en.md) — modules, the gallery, Pester, PSScriptAnalyzer

### Part 3. Expert topics

- [08 · Remoting and parallelism](modules/08-remoting-and-parallelism/overview.en.md) — sessions, SSH, jobs, `ForEach-Object -Parallel`
- [09 · Security](modules/09-security/overview.en.md) — secrets, script signing, least privilege, logging

## Related tracks

- [Linux](../linux/overview.en.md) — text-based shells
- [C# and .NET](../csharp/overview.en.md) — the objects the shell works with
- [CI/CD](../cicd/overview.en.md) — scripts in pipelines
- [Rust: command-line tools](../rust-cli/overview.en.md)

## Sources

- [PowerShell documentation](https://learn.microsoft.com/powershell/scripting/overview)
- [Pester](https://pester.dev/docs/quick-start)
- [PSScriptAnalyzer](https://learn.microsoft.com/powershell/utility-modules/psscriptanalyzer/overview)
