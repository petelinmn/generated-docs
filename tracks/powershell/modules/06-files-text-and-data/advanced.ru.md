---
title: "Файлы, текст и данные: продвинутая теория"
lang: ru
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

# Файлы, текст и данные: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Большие файлы

`Get-Content` построчно в конвейер, `-ReadCount`, `switch -File`, `[IO.File]::ReadLines()`.

## Поиск

`Select-String -Path *.log -Pattern 'ERROR'`.

## REST

```powershell
$headers = @{ Authorization = "Bearer $env:SHOP_TOKEN" }
Invoke-RestMethod $url -Headers $headers -Method Post -Body ($order | ConvertTo-Json -Depth 5) -ContentType 'application/json' -TimeoutSec 30 -MaximumRetryCount 3 -RetryIntervalSec 2
```

## Частые ошибки

- ❌ `$content = $content + $line` при чтении большого файла.

## Связанные материалы

- [Data engineering](../../../data-engineering/overview.ru.md)

## Источники

- [Invoke-RestMethod](https://learn.microsoft.com/powershell/module/microsoft.powershell.utility/invoke-restmethod)
- [about_Regular_Expressions](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_regular_expressions)
