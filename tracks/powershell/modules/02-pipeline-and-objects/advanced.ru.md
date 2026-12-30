---
title: "Конвейер и объекты: продвинутая теория"
lang: ru
track: powershell
kind: module
doc: advanced
slug: 02-pipeline-and-objects
part: 1
tags: [powershell, pipeline, objects, where-object, select-object]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Конвейер и объекты: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Три способа перебора

| Способ | Особенность |
|---|---|
| `ForEach-Object` | потоковый, `-Begin`/`-Process`/`-End` |
| `foreach` | быстрее, коллекция в памяти |
| `.ForEach()` | метод коллекции |

## ExpandProperty

`Select-Object Name` даёт объект, `-ExpandProperty Name` — само значение.

## Свои объекты

`[pscustomobject]@{ … }` — основной способ вернуть структурированный результат.

## Частые ошибки

- ❌ `$result += $item` в цикле на тысячах элементов: массив каждый раз копируется.

## Связанные материалы

- [C#](../../../csharp/overview.ru.md)

## Источники

- [ForEach-Object](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/foreach-object)
- [Select-Object](https://learn.microsoft.com/powershell/module/microsoft.powershell.utility/select-object)
