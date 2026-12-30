---
title: "Файлы, текст и данные"
lang: ru
track: powershell
kind: module
doc: overview
slug: 06-files-text-and-data
part: 2
levels: [1, 2, 3, 4]
tags: [powershell, csv, json, regex, encoding, rest]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Файлы, текст и данные

🌐 **Русский** · [English](overview.en.md)

## Коротко

`Import-Csv`, `ConvertFrom-Json` и `Invoke-RestMethod` превращают форматы в объекты; у каждого есть свои ловушки.

## Ключевые идеи

- CSV теряет типы.
- У `ConvertTo-Json` есть глубина.
- PowerShell 7 пишет UTF-8 без BOM.
- Массив из REST может прийти одним объектом.

## Минимальный пример

```powershell
Import-Csv orders.csv | ConvertTo-Json -Depth 5
```

## Когда это нужно

- ✅ Отчёты, конфигурации, вызовы API.
- ❌ Гигабайтные файлы через `Get-Content` без потока.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | CSV, JSON, regex, кодировки, REST |
| [2. Продвинутая теория](advanced.ru.md) | потоковое чтение, XML |
| [3. Экспертная теория](expert.ru.md) | большие файлы, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn powershell 06-files-text-and-data level 5` |
| 6. Тесты | ещё не создан — `/learn powershell 06-files-text-and-data level 6` |

## Связанные материалы

- Раньше: [05](../05-errors-and-debugging/overview.ru.md)
- Дальше: [07 · Модули и тесты](../07-modules-and-testing/overview.ru.md)
