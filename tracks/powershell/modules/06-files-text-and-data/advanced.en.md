---
title: "Files, text and data: advanced"
lang: en
track: powershell
kind: module
doc: advanced
slug: 06-files-text-and-data
part: 2
tags: [powershell, csv, json, regex, encoding, rest]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Files, text and data: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Large files

`Get-Content` line by line into a pipeline, `-ReadCount`, `switch -File`, `[IO.File]::ReadLines()`.

## Searching

`Select-String -Path *.log -Pattern 'ERROR'`.

## REST

```powershell
$headers = @{ Authorization = "Bearer $env:SHOP_TOKEN" }
Invoke-RestMethod $url -Headers $headers -Method Post -Body ($order | ConvertTo-Json -Depth 5) -ContentType 'application/json' -TimeoutSec 30 -MaximumRetryCount 3 -RetryIntervalSec 2
```

## Common mistakes

- ❌ `$content = $content + $line` while reading a large file.

## Related materials

- [Data engineering](../../../data-engineering/overview.en.md)

## Sources

- [Invoke-RestMethod](https://learn.microsoft.com/powershell/module/microsoft.powershell.utility/invoke-restmethod)
- [about_Regular_Expressions](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_regular_expressions)
