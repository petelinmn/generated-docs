---
title: "Glossary: PowerShell"
lang: en
track: powershell
kind: track
doc: glossary
slug: powershell
tags: [powershell, glossary]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Glossary: PowerShell

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of concepts. On the site these words are lightly highlighted, a click opens the explanation. The highlighting can be switched off with the "Hints" toggle in the site header.

## Cmdlet

<!-- match: ~cmdlet, ~cmdlets -->

A PowerShell command named Verb-Noun that returns objects. [More](modules/01-powershell-basics/basics.en.md)

## Provider

<!-- match: ~provider, ~providers -->

Presents a store (files, environment variables) as a drive with common commands. [More](modules/01-powershell-basics/basics.en.md)

## Execution policy

<!-- match: ~execution policy -->

A Windows setting for which script files run; a guard against accidents, not a security boundary. [More](modules/01-powershell-basics/basics.en.md)

## Calculated property

<!-- match: ~calculated property, ~calculated properties -->

A property defined in `Select-Object` by a table with a name and an expression. [More](modules/02-pipeline-and-objects/basics.en.md)

## Interpolation

<!-- match: ~interpolation -->

Substituting variables and expressions into a double-quoted string. [More](modules/03-language/basics.en.md)

## Splatting

<!-- match: ~splatting, `splatting` -->

Passing parameters to a command as one table: `@params`. [More](modules/04-scripts-and-functions/basics.en.md)

## Terminating error

<!-- match: ~terminating error, ~terminating errors, ~terminating -->

An error that interrupts execution and is caught by `catch`. [More](modules/05-errors-and-debugging/basics.en.md)

## Pester

<!-- match: =Pester, `Pester` -->

The PowerShell test framework with `Describe`, `It`, `Should` blocks. [More](modules/07-modules-and-testing/basics.en.md)

## PSScriptAnalyzer

<!-- match: =PSScriptAnalyzer, `PSScriptAnalyzer` -->

A static analyzer for PowerShell scripts. [More](modules/07-modules-and-testing/basics.en.md)

## Runspace

<!-- match: ~runspace, ~runspaces -->

A separate PowerShell execution environment inside a process. [More](modules/08-remoting-and-parallelism/basics.en.md)

## Script injection

<!-- match: ~injection -->

External data getting executed as code, for example through `Invoke-Expression`. [More](modules/09-security/basics.en.md)
