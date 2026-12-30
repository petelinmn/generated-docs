---
title: "Errors and debugging: basics"
lang: en
track: powershell
kind: module
doc: basics
slug: 05-errors-and-debugging
part: 2
tags: [powershell, error-handling, try-catch, exit-code, debugging]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Errors and debugging: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 04](../04-scripts-and-functions/overview.en.md) · **Time:** ~3 h

## What this module is about

The Tea Shop nightly backup script did not find a file, printed red text and went on to delete the old copy.

By the end you can stop a script where it must not continue.

## The model

Yellow and red cards: after yellow the game goes on, after red it stops.

```mermaid
flowchart TB
  E["error"] --> K{"terminating?"}
  K -->|no| R["record, message, next line"]
  K -->|yes| C["jump to catch or stop"]
  R -. "-ErrorAction Stop" .-> C
```

## Key concepts

**Non-terminating** is an error after which the command goes on.

**Terminating** interrupts execution and reaches `catch`.

**An ErrorRecord** is the error object, `$_` in `catch`.

**An exit code** is the number from an external program in `$LASTEXITCODE`.

## Setup

PowerShell 7 is needed. Examples are run from a file: `pwsh -NoProfile -File ./name.ps1`; outputs show the examples folder as `C:\shop`.

## Five cases

```powershell
'--- non-terminating:'
try { Get-Item ./nope.txt; 'continued after Get-Item' } catch { 'caught' }
'--- with -ErrorAction Stop:'
try { Get-Item ./nope.txt -ErrorAction Stop; 'continued' }
catch [System.Management.Automation.ItemNotFoundException] { "caught: $($_.Exception.GetType().Name)" }
finally { 'finally' }
'--- native command:'
& pwsh -NoProfile -Command 'exit 3'
"exit code $LASTEXITCODE, success: $?"
$PSNativeCommandUseErrorActionPreference
'--- own error:'
function Test-Stock($qty) { if ($qty -lt 0) { throw "negative stock: $qty" } "ok $qty" }
try { Test-Stock -1 } catch { $_.Exception.Message; $_.FullyQualifiedErrorId; $_.InvocationInfo.ScriptLineNumber }
'--- error records:'
$Error.Clear()
Get-Item ./a, ./b -ErrorVariable problems -ErrorAction SilentlyContinue
"collected: $($problems.Count)"
```

```text
--- non-terminating:
Get-Item: C:\shop\e05.ps1:2
Line |
   2 |  try { Get-Item ./nope.txt; 'continued after Get-Item' } catch { 'caug :
     |        ~~~~~~~~~~~~~~~~~~~
     | Cannot find path 'C:\shop\nope.txt' because it
     | does not exist.
continued after Get-Item
--- with -ErrorAction Stop:
caught: ItemNotFoundException
finally
--- native command:
exit code 3, success: False
False
--- own error:
negative stock: -1
negative stock: -1
12
--- error records:
collected: 2
```

Reading it:

1. Without `-ErrorAction Stop` the error is printed, `catch` does not fire and the next command runs.
2. With `Stop` control moved to the `catch` by exception type and `finally` ran.
3. The external program returned 3: `$?` became `False` but there was no exception. `$PSNativeCommandUseErrorActionPreference` is `False`, so the code is checked by hand.
4. `throw` interrupts; the record has a message, an identifier and a line number.
5. `-ErrorVariable` collected two errors without printing.

The usual start of a reliable script:

```powershell
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
```

## When to use it

| Means | When |
|---|---|
| `-ErrorAction Stop` + `try` | a particular operation may fail |
| `$ErrorActionPreference = 'Stop'` | the whole script must fail at once |
| `-ErrorVariable` | go through all items and report |
| checking `$LASTEXITCODE` | external programs |

## Try it yourself

<details>
<summary>Add <code>$ErrorActionPreference = 'Stop'</code> at the top.</summary>

The first case reaches <code>catch</code>.

</details>

<details>
<summary>Set <code>$PSNativeCommandUseErrorActionPreference = $true</code> with <code>Stop</code>.</summary>

A non-zero exit code of an external program becomes an error.

</details>

<details>
<summary>Catch without a type.</summary>

It fires for any exception.

</details>

## Beginner mistakes

- ❌ `try` around a non-terminating error without `Stop`.
- ❌ An empty `catch`.
- ❌ Not checking `$LASTEXITCODE`.
- ❌ `exit` inside a module function: it closes the session.

## Summary

- `catch` catches only terminating errors.
- External programs by exit code.
- Do not silence errors.

**Next:** reading and writing data — [module 06](../06-files-text-and-data/overview.en.md).

## Related materials

- [CI/CD](../../../cicd/overview.en.md)

## Sources

- [about_Try_Catch_Finally](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_try_catch_finally)
- [about_Preference_Variables](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_preference_variables)
- [about_Error_Handling](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_error_handling)
