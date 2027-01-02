---
title: "Производительность и планы запросов"
lang: ru
track: mssql
kind: module
doc: overview
slug: 09-performance-plans
part: 2
levels: [1, 2, 3, 4]
tags: [mssql,performance,execution-plan,statistics,parameter-sniffing,query-store]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2027-01-02
---

# Производительность и планы запросов

🌐 **Русский** · [English](overview.en.md)

## Коротко

План и измерения показывают, почему запрос медленный; статистика и кэш планов объясняют, почему он стал медленным.

## Ключевые идеи

- Сначала измерить.
- Оценка против факта.
- Parameter sniffing на перекошенных данных.
- Query Store хранит историю.

## Минимальный пример

```sql
SET STATISTICS IO ON;
SELECT MAX(pad) FROM t WHERE grp = 1;
```

## Когда применять, а когда нет

- ✅ Медленные и часто выполняемые запросы.
- ❌ Оптимизация «на всякий случай» без измерений.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | планы и измерения |
| [2. Продвинутая теория](advanced.ru.md) | sniffing, статистика, Query Store |
| [3. Экспертная теория](expert.ru.md) | операторы, настройки, ожидания |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5–6. Код и тесты | `/learn mssql 09 level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- Пререквизиты: [индексы](../05-indexes/overview.ru.md)
- Дальше: [секционирование](../10-partitioning/overview.ru.md)
- Аналог: [PostgreSQL: EXPLAIN](../../../postgresql/modules/09-performance-explain/overview.ru.md)
