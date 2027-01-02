---
title: "Секционирование"
lang: ru
track: mssql
kind: module
doc: overview
slug: 10-partitioning
part: 3
levels: [1, 2, 3, 4]
tags: [mssql,partitioning,partition-switch,sliding-window]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2027-01-02
---

# Секционирование

🌐 **Русский** · [English](overview.en.md)

## Коротко

Большая таблица делится на секции по ключу, чтобы управлять периодами целиком.

## Ключевые идеи

- Функция, схема, таблица.
- `SWITCH` — перенос метаданными.
- Уникальный индекс включает ключ секционирования.
- Это в первую очередь управление, а не ускорение.

## Минимальный пример

```sql
CREATE PARTITION FUNCTION pf (date) AS RANGE RIGHT FOR VALUES ('2026-01-01');
CREATE PARTITION SCHEME ps AS PARTITION pf ALL TO ([PRIMARY]);
```

## Когда применять, а когда нет

- ✅ Большие таблицы с удалением по периодам.
- ❌ Небольшие таблицы.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | объекты и границы |
| [2. Продвинутая теория](advanced.ru.md) | `SWITCH`, `SPLIT`, скользящее окно |
| [3. Экспертная теория](expert.ru.md) | подвохи, выравнивание |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5–6. Код и тесты | `/learn mssql 10 level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- Пререквизиты: [индексы](../05-indexes/overview.ru.md)
- Дальше: [высокая доступность](../11-high-availability/overview.ru.md)
- Аналог: [PostgreSQL: секционирование](../../../postgresql/modules/10-partitioning/overview.ru.md)
