---
title: "Scripts and functions: advanced"
lang: en
track: powershell
kind: module
doc: advanced
slug: 04-scripts-and-functions
part: 1
tags: [powershell, functions, parameters, validation, scope]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Scripts and functions: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Comment-based help

```powershell
<#
.SYNOPSIS
Returns the order total.
.EXAMPLE
Get-OrderTotal -Qty 2 -Price 4.5d
#>
```

## Splatting

`$p = @{ Qty = 2; Price = 4.5d }; Get-OrderTotal @p`.

## Profiles

A function needed in every interactive session goes into the `$PROFILE` file, which runs at start. Scripts must not rely on it: they are run with `-NoProfile`. Code shared by scripts is shaped as [a module](../07-modules-and-testing/overview.en.md).

## Parameter sets

`ParameterSetName` defines mutually exclusive ways to call.

## Switches

`[switch]$Force` is a flag without a value.

## Common mistakes

- ❌ A verb not in the `Get-Verb` list.

## Related materials

- [CI/CD](../../../cicd/overview.en.md)

## Sources

- [about_Comment_Based_Help](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_comment_based_help)
- [about_Splatting](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_splatting)
