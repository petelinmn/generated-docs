---
title: "Планы запросов"
lang: ru
track: sql
kind: module
doc: overview
slug: 11-query-plans
part: 2
levels: [1, 2, 3, 4]
tags: [explain, query-plan, statistics, cost-model, hash-join, nested-loop, merge-join, analyze, work-mem, query-optimization]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Планы запросов

🌐 **Русский** · [English](overview.en.md)

## Коротко

План запроса — дерево операций, по которому выполняется SQL. `EXPLAIN` показывает его без выполнения, `EXPLAIN ANALYZE` — с фактическими числами. Ключ к диагностике — сравнение оценки строк с фактом: расхождение значит устаревшую или недостаточную статистику. Дальше нужно понимать способы доступа (scan), алгоритмы соединения и роль `work_mem`.

## Ключевые идеи

- `EXPLAIN` — план без выполнения, `EXPLAIN ANALYZE` — выполняет и показывает факты.
- План читают снизу вверх: листья — сканы, выше — соединения, сортировки, агрегаты.
- Сравнивайте `rows` и `actual rows`: расхождение — главная улика.
- Три соединения: Nested Loop, Hash Join, Merge Join; выбор зависит от размеров и индексов.
- Статистика (`ANALYZE`, `pg_stats`) — основа оценок; коррелированные столбцы требуют `CREATE STATISTICS`.
- `work_mem` определяет, уйдёт ли сортировка на диск.
- `EXPLAIN ANALYZE` на `DELETE`/`UPDATE` выполняет их: используйте `ROLLBACK`.

## Минимальный пример

```sql
EXPLAIN SELECT * FROM orders WHERE id = 500;
```

```text
                                QUERY PLAN
---------------------------------------------------------------------------
 Index Scan using orders_pkey on orders  (cost=0.29..8.31 rows=1 width=16)
   Index Cond: (id = 500)
(2 rows)
```

## Когда применять, а когда нет

- ✅ Любой медленный запрос: сначала план, потом гипотеза.
- ✅ Проверка, что новый индекс действительно используется.
- ❌ Оптимизация «по ощущениям» без `EXPLAIN ANALYZE`.
- ❌ Выводы по маленькой тестовой базе: на большой план другой.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | `EXPLAIN`, `ANALYZE`, `BUFFERS`, чтение дерева |
| [2. Продвинутая](advanced.ru.md) | алгоритмы соединения, статистика, `CREATE STATISTICS` |
| [3. Экспертная](expert.ru.md) | `work_mem`, исправление типичных планов |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: индексы](../10-indexes/overview.ru.md)
- [Следующий модуль: транзакции и изоляция](../12-transactions-and-isolation/overview.ru.md)
- [JOIN](../03-joins/overview.ru.md)
- [Устройство баз данных](../../../databases-internals/overview.ru.md)
- [PostgreSQL](../../../postgresql/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
- [Oracle: секционирование](../../../oracle/modules/08-partitioning/overview.ru.md)
