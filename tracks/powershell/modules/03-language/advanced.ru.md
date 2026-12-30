---
title: "Язык: продвинутая теория"
lang: ru
track: powershell
kind: module
doc: advanced
slug: 03-language
part: 1
tags: [powershell, variables, types, collections, strings, operators]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Язык: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Типизированные переменные

`[int]$qty = 5` — присваивание строки «abc» станет ошибкой.

## Списки

```powershell
$list = [System.Collections.Generic.List[string]]::new()
$list.Add('Sencha')
```

## Here-string

`@" … "@` и `@' … '@` для многострочного текста; закрывающая пара — в начале строки.

## Строки

`-split`, `-join`, `-replace`, `-f` для форматирования.

## Частые ошибки

- ❌ Считать `-like` и `-match` одним и тем же: шаблон и регулярное выражение.

## Связанные материалы

- [C#](../../../csharp/overview.ru.md)

## Источники

- [about_Arrays](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_arrays)
- [about_Hash_Tables](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_hash_tables)
