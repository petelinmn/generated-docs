---
title: "Конвейер и объекты"
lang: ru
track: powershell
kind: module
doc: overview
slug: 02-pipeline-and-objects
part: 1
levels: [1, 2, 3, 4]
tags: [powershell, pipeline, objects, where-object, select-object]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Конвейер и объекты

🌐 **Русский** · [English](overview.en.md)

## Коротко

По конвейеру идут объекты со свойствами: текст разбирать не нужно.

## Ключевые идеи

- `Where-Object` отбирает, `Select-Object` формирует.
- Объекты проходят по одному.
- `Format-*` — только в самом конце.
- `Get-Member` показывает, что внутри.

## Минимальный пример

```powershell
$orders | Where-Object Status -eq 'Paid' | Sort-Object Qty
```

## Когда это нужно

- ✅ Отбор и преобразование данных команд.
- ❌ Миллионы строк: медленно, лучше база или специальный инструмент.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | отбор, выбор, сортировка, группировка, потоковость |
| [2. Продвинутая теория](advanced.ru.md) | вычисляемые свойства, форматирование |
| [3. Экспертная теория](expert.ru.md) | перечисление, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn powershell 02-pipeline-and-objects level 5` |
| 6. Тесты | ещё не создан — `/learn powershell 02-pipeline-and-objects level 6` |

## Связанные материалы

- Раньше: [01](../01-powershell-basics/overview.ru.md)
- Дальше: [03 · Язык](../03-language/overview.ru.md)
- [LINQ в C#](../../../csharp/overview.ru.md), [SQL](../../../sql/overview.ru.md)
