---
title: "PowerShell basics: basics"
lang: en
track: powershell
kind: module
doc: basics
slug: 01-powershell-basics
part: 1
tags: [powershell, cmdlet, help, provider, execution-policy]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# PowerShell basics: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** the command line · **Time:** ~3 h

## What this module is about

The Tea Shop administrator repeats the same actions by hand: looking for files, checking environment variables. In `cmd` every program has its own switches and its own text output.

By the end you can find the right command, read help and understand what a typed name stands for.

## The model

A toolkit with uniform labels: each says what it does and to what.

```mermaid
flowchart LR
  V["verb: Get, Set, New, Remove"] --- N["noun: ChildItem, Content, Process"]
  N --> C["cmdlet: Get-ChildItem"]
  C --> O["objects"]
```

## Key concepts

**A cmdlet** is a PowerShell command of the form `Verb-Noun`.

**A parameter** is `-Recurse`, `-Path`.

**An alias** is a short second name.

**A provider** presents a store as a drive: files, environment variables.

**A module** is a package of commands.

**PowerShell** and **Windows PowerShell** are different products: 7.x is cross-platform, 5.1 ships with Windows.

## Setup

PowerShell 7 (`pwsh`) is needed. Examples are run from a file: `pwsh -NoProfile -File ./name.ps1`. The `-NoProfile` switch skips personal settings so the result does not depend on the machine. In the outputs below the examples folder is shown as `C:\shop`.

## The first commands

```powershell
$PSVersionTable.PSEdition
Get-Command -Verb Get -Noun Child*, Content | Select-Object Name, CommandType | Format-Table -AutoSize
(Get-Alias ls, cd, cat -ErrorAction SilentlyContinue | ForEach-Object { "$($_.Name) -> $($_.Definition)" })
(Get-Command Get-ChildItem).Parameters.Keys | Where-Object { $_ -in 'Path', 'Recurse', 'Filter', 'File' }
Get-PSDrive | Where-Object Name -in 'Env', 'Variable', 'Function', 'Alias' | Select-Object Name, @{ n = 'Provider'; e = { $_.Provider.Name } } | Sort-Object Name | Format-Table -AutoSize
$env:SHOP = 'tea'
Get-Item Env:SHOP | ForEach-Object { "$($_.Name)=$($_.Value)" }
```

```text
Core

Name          CommandType
----          -----------
Get-ChildItem      Cmdlet
Get-Content        Cmdlet

ls -> Get-ChildItem
cd -> Set-Location
cat -> Get-Content
Path
Filter
Recurse
File

Name     Provider
----     --------
Alias    Alias
Env      Environment
Function Function
Variable Variable

SHOP=tea
```

Reading it:

- `Core` is PowerShell 7; 5.1 would say `Desktop`.
- `Get-Command` finds commands by verb and noun. That is how the forgotten is found: `Get-Command *Process*`.
- `ls`, `cd`, `cat` are aliases on Windows. They take cmdlet parameters, not those of Linux utilities: `ls -la` will not work.
- A command can be asked for its parameters; help with examples is `Get-Help Get-ChildItem -Examples`.
- `Env:`, `Variable:`, `Function:`, `Alias:` are drives. The same `Get-ChildItem` and `Get-Item` apply as to files.

## Differences from Windows PowerShell 5.1

One and the same file:

```powershell
$PSVersionTable.PSEdition
$PSVersionTable.PSVersion.Major
[string][char]0x0447 | Set-Content tea51.txt
([IO.File]::ReadAllBytes("$PWD\tea51.txt") | ForEach-Object { $_.ToString('X2') }) -join ' '
[string][char]0x0447 | Out-File tea51b.txt
([IO.File]::ReadAllBytes("$PWD\tea51b.txt") | ForEach-Object { $_.ToString('X2') }) -join ' '
try { [scriptblock]::Create('$x ?? 1') | Out-Null; 'parsed' } catch { 'parse error' }
(Get-Command ConvertFrom-Json).Parameters.ContainsKey('AsHashtable')
(Get-Command ForEach-Object).Parameters.ContainsKey('Parallel')
(Get-Alias curl -ErrorAction SilentlyContinue).Definition
```

5.1:

```text
Desktop
5
F7 0D 0A
FF FE 47 04 0D 00 0A 00
parse error
False
False
Invoke-WebRequest
```

7.7:

```text
Core
7
D1 87 0D 0A
D1 87 0D 0A
parsed
True
True
```

Line by line: edition, version, the bytes of the letter "ч" after `Set-Content` and after `Out-File`, parsing of the `??` operator, presence of `ConvertFrom-Json -AsHashtable` and `ForEach-Object -Parallel`. The `curl` alias exists only in 5.1 and points to `Invoke-WebRequest`.

The main trap is encoding: 5.1 writes `Set-Content` in ANSI (a single byte `F7`) and `Out-File` in UTF-16 with a mark. PowerShell 7 writes UTF-8 without a mark in both.

## When to use it

| Shell | Pipeline data | Where it fits |
|---|---|---|
| PowerShell | objects | Windows, Azure, .NET, cross-platform scripts |
| [bash](../../../linux/overview.en.md) | text | Linux servers and containers |
| `cmd` | text | old `.bat` files |
| Python | objects | complex logic and libraries |

## Try it yourself

<details>
<summary>Run <code>Get-Command -Verb Stop</code>.</summary>

A list of commands with the verb Stop: <code>Stop-Process</code> and others.

</details>

<details>
<summary>Run <code>Get-ChildItem Env: | Select-Object -First 3</code>.</summary>

Three environment variables as objects with <code>Name</code> and <code>Value</code>.

</details>

<details>
<summary>Set <code>$env:SHOP</code> and open a new window.</summary>

The variable is not there: the change lives in the current process and its children.

</details>

## Beginner mistakes

- ❌ Using aliases in scripts.
- ❌ Taking `ls` for the Linux utility.
- ❌ Testing a script only in 5.1 or only in 7.
- ❌ Treating the execution policy as protection against attackers.

## Summary

- Commands are named "Verb-Noun".
- `Get-Command`, `Get-Help`, `Get-Member` replace memorising.
- 5.1 and 7 differ, encodings above all.

**Next:** what exactly flows down the pipeline — [module 02](../02-pipeline-and-objects/overview.en.md).

## Related materials

- [Linux](../../../linux/overview.en.md), [C#](../../../csharp/overview.en.md)

## Sources

- [Discover PowerShell](https://learn.microsoft.com/powershell/scripting/discover-powershell)
- [about_Providers](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_providers)
- [Differences from Windows PowerShell 5.1](https://learn.microsoft.com/powershell/scripting/whats-new/differences-from-windows-powershell)
