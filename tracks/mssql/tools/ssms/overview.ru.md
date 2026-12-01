---
title: "SSMS"
lang: ru
track: mssql
kind: library
doc: overview
slug: ssms
part: 1
levels: [1, 2, 3, 4]
tags: [mssql,ssms,administration,execution-plan]
versions: "SSMS 22"
status: draft
updated: 2026-12-01
---

# SSMS

🌐 **Русский** · [English](overview.en.md)

## Коротко

Графическая среда администрирования и разработки SQL Server.

## Ключевые идеи

- Object Explorer и редактор запросов.
- Планы выполнения.
- Кнопка Script.

## Минимальный пример

```sql
SELECT name FROM sys.databases;
```

## Когда применять, а когда нет

- ✅ Исследование и администрирование.
- ❌ Повторяемые развёртывания мышью.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | подключение |
| [2. Продвинутая теория](advanced.ru.md) | планы и администрирование |
| [3. Экспертная теория](expert.ru.md) | подвохи |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5–6. Код и тесты | `/learn mssql ssms level 6` |

## Связанные материалы

- Рядом: [sqlcmd](../sqlcmd/overview.ru.md)
- Дальше: [планы](../../modules/09-performance-plans/overview.ru.md)
