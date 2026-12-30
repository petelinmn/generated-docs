---
title: "Scripts and functions: basics"
lang: en
track: powershell
kind: module
doc: basics
slug: 04-scripts-and-functions
part: 1
tags: [powershell, functions, parameters, validation, scope]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Scripts and functions: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 03](../03-language/overview.en.md) · **Time:** ~4 h

## What this module is about

The order total calculation is copied between scripts, and somewhere a quantity of 0 passes silently.

By the end you can write a validating function that works in a pipeline.

## The model

A machine on a line: set up once, process each part, total at the end.

```mermaid
flowchart LR
  B["begin: once"] --> P["process: per object"] --> E["end: once"]
```

## Key concepts

**`param`** declares parameters.

**An attribute** is a mark such as `[Parameter()]`, `[ValidateRange()]`.

**`CmdletBinding`** makes a function "advanced": `-Verbose`, `-ErrorAction`.

**Scope** is where a variable is visible.

## Setup

PowerShell 7 is needed. Examples are run from a file: `pwsh -NoProfile -File ./name.ps1`; outputs show the examples folder as `C:\shop`.

The order data is the file `data.ps1`:

```powershell
$orders = @(
    [pscustomobject]@{ Id = 1; Item = 'Sencha'; Qty = 2; Price = 4.5d; Status = 'Paid' }
    [pscustomobject]@{ Id = 2; Item = 'Assam'; Qty = 1; Price = 3.9d; Status = 'New' }
    [pscustomobject]@{ Id = 3; Item = 'Sencha'; Qty = 5; Price = 4.5d; Status = 'Paid' }
)
```

## A validating function

```powershell
function Get-OrderTotal {
    [CmdletBinding()]
    param(
        [Parameter(Mandatory, ValueFromPipelineByPropertyName)]
        [ValidateRange(1, 100)]
        [int] $Qty,

        [Parameter(Mandatory, ValueFromPipelineByPropertyName)]
        [decimal] $Price,

        [ValidateSet('EUR', 'USD')]
        [string] $Currency = 'EUR'
    )
    begin { $sum = 0 }
    process {
        Write-Verbose "line $Qty x $Price"
        $sum += $Qty * $Price
    }
    end { "$sum $Currency" }
}

. ./data.ps1
$orders | Get-OrderTotal
$orders | Get-OrderTotal -Currency USD -Verbose
try { Get-OrderTotal -Qty 0 -Price 1 } catch { $_.Exception.Message }
try { Get-OrderTotal -Qty 1 -Price 1 -Currency GBP } catch { $_.Exception.Message }

function Get-Leak { 'result'; [System.Collections.Generic.List[int]]::new().Add(1); $a = [System.Collections.ArrayList]::new(); $a.Add('x') }
'--- everything not captured is output:'
Get-Leak

$count = 1
function Set-Count { $count = 2; "inside: $count" }
Set-Count
"outside: $count"
```

```text
35.4 EUR
VERBOSE: line 2 x 4.5
VERBOSE: line 1 x 3.9
VERBOSE: line 5 x 4.5
35.4 USD
Cannot validate argument on parameter 'Qty'. The 0 argument is less than the minimum allowed range of 1. Supply an argument that is greater than or equal to 1 and then try the command again.
Cannot validate argument on parameter 'Currency'. The argument "GBP" does not belong to the set "EUR,USD" specified by the ValidateSet attribute. Supply an argument that is in the set and then try the command again.
--- everything not captured is output:
result
0
inside: 2
outside: 1
```

Reading it:

- Pipeline objects gave parameters their values by property names: `Qty` and `Price`.
- `process` ran three times, `end` once; the total is 35.4.
- `-Verbose` turned on `Write-Verbose` messages; without the switch there are none.
- `ValidateRange` and `ValidateSet` rejected calls before the body ran.

## Function output

`Get-Leak` returned not only `result` but `0` too, the index returned by `ArrayList.Add`. Everything not assigned or discarded becomes output. Extras are silenced with `$null = $a.Add('x')` or `[void]`. `List<T>.Add` returns nothing.

## Scopes

Inside `Set-Count` the variable became 2, outside it stayed 1: the assignment created a local copy.

## When to use it

| Form | When |
|---|---|
| a `.ps1` script with `param` | a standalone task |
| a function | part of a script |
| [a module](../07-modules-and-testing/overview.en.md) | code shared by several scripts |
| a C# cmdlet | speed and fine control |

## Try it yourself

<details>
<summary>Remove the <code>process</code> block, leaving code in the body.</summary>

Only the last pipeline object is processed.

</details>

<details>
<summary>Call without <code>-Price</code>.</summary>

PowerShell prompts for the value, or errors when non-interactive.

</details>

<details>
<summary>Write <code>$script:count = 2</code> in <code>Set-Count</code>.</summary>

Outside it becomes 2.

</details>

## Beginner mistakes

- ❌ Expecting `return` to be the only output.
- ❌ `Write-Host` instead of emitting objects.
- ❌ Calling `Get-Total(1, 2)`: that is one array argument.
- ❌ Changing global variables.

## Summary

- Typed, validated parameters.
- The pipeline goes through `process`.
- Watch uncaptured output.

**Next:** what to do when something goes wrong — [module 05](../05-errors-and-debugging/overview.en.md).

## Related materials

- [Python](../../../python/overview.en.md)

## Sources

- [about_Functions_Advanced](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_functions_advanced)
- [about_Functions_Advanced_Parameters](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_functions_advanced_parameters)
- [about_Scopes](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_scopes)
