---
title: "Files, text and data: basics"
lang: en
track: powershell
kind: module
doc: basics
slug: 06-files-text-and-data
part: 2
tags: [powershell, csv, json, regex, encoding, rest]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Files, text and data: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 02](../02-pipeline-and-objects/overview.en.md) · **Time:** ~3 h

## What this module is about

The Tea Shop report goes to CSV, settings live in JSON, statuses come from a web API. After export and import "2" + "1" gave "21".

By the end you can move data between formats without loss.

## The model

A parcel: shipped in a "text" box the type labels come off, and on receipt they are glued back.

```mermaid
flowchart LR
  O["objects"] -->|Export-Csv| C["text"] -->|Import-Csv| S["objects with string fields"]
```

## Key concepts

**Serialisation** turns objects into text.

**Depth** (`-Depth`) is how many nesting levels to keep.

**A regular expression** is a search pattern.

**An encoding** maps characters to bytes.

**BOM** is a mark at the start of a file.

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

## CSV, JSON, regex, encoding, REST

```powershell
. ./data.ps1
$orders | Export-Csv orders.csv
Get-Content orders.csv
$back = Import-Csv orders.csv
"Qty type after CSV: $($back[0].Qty.GetType().Name)"
"sum without cast: $($back[0].Qty + $back[1].Qty)"
"sum with cast: $([int]$back[0].Qty + [int]$back[1].Qty)"
'--- json:'
$order = [ordered]@{ id = 1; lines = @(@{ item = 'Sencha'; meta = @{ origin = @{ country = 'JP' } } }) }
$order | ConvertTo-Json -Depth 2 -Compress -WarningAction SilentlyContinue
$order | ConvertTo-Json -Depth 5 -Compress
'--- regex:'
if ('order #125 paid' -match '#(?<id>\d+)\s+(?<status>\w+)') { "$($Matches.id) / $($Matches.status)" }
'a1b22c333' -replace '\d+', '-'
'--- encoding:'
'чай' | Set-Content tea.txt
(Get-Content tea.txt -AsByteStream | ForEach-Object { $_.ToString('X2') }) -join ' '
'--- rest:'
$port = 47123
$server = Start-ThreadJob -ArgumentList $port {
    param($port)
    $listener = [System.Net.HttpListener]::new()
    $listener.Prefixes.Add("http://localhost:$port/")
    $listener.Start()
    'ready' | Write-Verbose
    $context = $listener.GetContext()
    $bytes = [System.Text.Encoding]::UTF8.GetBytes('[{"id":1,"status":"Paid"},{"id":2,"status":"New"}]')
    $context.Response.ContentType = 'application/json'
    $context.Response.OutputStream.Write($bytes, 0, $bytes.Length)
    $context.Response.Close()
    Start-Sleep -Seconds 1
    $listener.Stop()
}
Start-Sleep -Milliseconds 800
$url = "http://localhost:$port/"
$reply = Invoke-RestMethod $url
"items: $($reply.Count)"
$reply | Where-Object status -eq 'Paid' | ForEach-Object { "paid order $($_.id)" }
$server | Wait-Job | Remove-Job
```

```text
"Id","Item","Qty","Price","Status"
"1","Sencha","2","4.5","Paid"
"2","Assam","1","3.9","New"
"3","Sencha","5","4.5","Paid"
Qty type after CSV: String
sum without cast: 21
sum with cast: 3
--- json:
{"id":1,"lines":[{"item":"Sencha","meta":"System.Collections.Hashtable"}]}
{"id":1,"lines":[{"item":"Sencha","meta":{"origin":{"country":"JP"}}}]}
--- regex:
125 / paid
a-b-c-
--- encoding:
D1 87 D0 B0 D0 B9 0D 0A
--- rest:
items: 2
paid order 1
```

Reading it:

- In CSV all values are quoted and after reading they are strings: addition glued them. Cast the types.
- JSON with depth 2 replaced a nested object with `System.Collections.Hashtable`. The warning is suppressed here with `-WarningAction`, so the loss would pass unnoticed. Set `-Depth`.
- `-match` filled `$Matches` with named groups; `-replace` replaced all numbers.
- The word "чай" is written as six UTF-8 bytes without a mark plus a line break.
- The web server runs on a background thread only for the example. The reply is put into a variable first and filtered after.

## When to use it

| Format | When | Trap |
|---|---|---|
| CSV | tables for people and Excel | strings only, flat |
| JSON | configuration and APIs | depth |
| CLIXML (`Export-Clixml`) | getting PowerShell objects back | PowerShell only |
| text and regex | foreign logs | fragility |

## Try it yourself

<details>
<summary>Sort <code>$back</code> by <code>Qty</code> without casting after adding an order of quantity 10.</summary>

10 comes before 2: strings are compared.

</details>

<details>
<summary>Remove <code>-WarningAction</code> at <code>-Depth 2</code>.</summary>

A warning about truncated depth appears.

</details>

<details>
<summary>Change <code>-replace '\d+'</code> to <code>'\d'</code>.</summary>

Every digit becomes its own "-": <code>a-b--c---</code>.

</details>

## Beginner mistakes

- ❌ Treating strings after `Import-Csv` as numbers.
- ❌ `ConvertTo-Json` without `-Depth`.
- ❌ Building JSON by concatenation.
- ❌ A token in the URL and logs.

## Summary

- Objects → text loses information.
- Set depth and encoding explicitly.
- Put an API reply into a variable first.

**Next:** how to package and check shared code — [module 07](../07-modules-and-testing/overview.en.md).

## Related materials

- [Web platform](../../../web-platform/overview.en.md)

## Sources

- [Import-Csv](https://learn.microsoft.com/powershell/module/microsoft.powershell.utility/import-csv)
- [ConvertTo-Json](https://learn.microsoft.com/powershell/module/microsoft.powershell.utility/convertto-json)
- [about_Character_Encoding](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_character_encoding)
