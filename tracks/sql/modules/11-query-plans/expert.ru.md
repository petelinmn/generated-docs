---
title: "Планы запросов: экспертная теория"
lang: ru
track: sql
kind: module
doc: expert
slug: 11-query-plans
part: 2
tags: [explain, query-plan, statistics, cost-model, hash-join, nested-loop, merge-join, analyze, work-mem, query-optimization]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Планы запросов: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

**Этапы.** Запрос проходит разбор (parse), переписывание (rewrite: представления, правила), планирование (planner/optimizer) и выполнение (executor). Планировщик перебирает варианты способов доступа и порядков/алгоритмов соединения, оценивает стоимость каждого и выбирает самый дешёвый. Для небольшого числа таблиц перебор полный (динамическое программирование); при числе таблиц больше `geqo_threshold` (по умолчанию 12) включается генетический оптимизатор GEQO.

**Модель стоимости.** Стоимость складывается из параметров: `seq_page_cost` (1.0), `random_page_cost` (4.0), `cpu_tuple_cost` (0.01), `cpu_index_tuple_cost`, `cpu_operator_cost`. Единица — стоимость последовательного чтения страницы. На SSD `random_page_cost` часто уменьшают (1.1–1.5). Две цифры в `cost=a..b` — стартовая стоимость и полная.

**Оценки.** Избирательность условий вычисляется по `pg_statistic` (видна через `pg_stats`): доля `NULL`, `n_distinct`, список частых значений (MCV), гистограмма, корреляция. Условия по разным столбцам по умолчанию независимы; зависимости, `n_distinct` по набору столбцов и MCV по набору — через `CREATE STATISTICS`. Оценка соединения опирается на `n_distinct` ключей. Ошибки оценок накапливаются вверх по дереву.

**Выполнение.** Executor — конвейер (модель Volcano): каждый узел по запросу отдаёт следующую строку родителю. Некоторые узлы блокирующие (`Sort`, `Hash` при построении) и должны получить весь вход. `loops` показывает число повторов узла, поэтому `actual rows` и время в `EXPLAIN ANALYZE` — **на один проход**: для `loops=19` общее число строк — произведение.

**Параллельность.** Планировщик может добавить узлы `Gather` и параллельные сканы при больших таблицах (`max_parallel_workers_per_gather`).

**Кэш планов.** Подготовленные выражения (`PREPARE`) используют пользовательские планы для первых пяти выполнений, затем могут перейти на общий план (`plan_cache_mode`).

## Справочник

| Узел | Что делает |
|---|---|
| `Seq Scan` | читает всю таблицу |
| `Index Scan` / `Index Only Scan` | поиск по индексу (+ таблица / без неё) |
| `Bitmap Index Scan` + `Bitmap Heap Scan` | индекс → карта страниц → таблица |
| `Nested Loop` / `Hash Join` / `Merge Join` | алгоритмы соединения |
| `Sort` / `Incremental Sort` | сортировка (`quicksort`, `top-N heapsort`, `external merge`) |
| `HashAggregate` / `GroupAggregate` | агрегация хешем / по отсортированному входу |
| `Limit`, `Unique`, `Append`, `SetOp` | остальные операции |
| `Memoize` | кэш результатов внутренней стороны Nested Loop |
| `Gather` | сбор результатов параллельных рабочих |

| Опция `EXPLAIN` | Назначение |
|---|---|
| `ANALYZE` | выполнить и показать факты |
| `BUFFERS` | страницы кэша и диска |
| `VERBOSE` | столбцы, схемы |
| `COSTS`, `TIMING`, `SUMMARY` | включить/выключить части вывода |
| `FORMAT JSON` | машинный формат |
| `SETTINGS`, `WAL` | изменённые параметры, объём журнала |

## Подвохи

### Подвох 1. `EXPLAIN ANALYZE` выполняет запрос

`EXPLAIN ANALYZE DELETE` нашёл 1800 строк на удаление; без `ROLLBACK` они бы исчезли (проверено: после отката 100 000).

### Подвох 2. Оценка занижена в 100 раз

Независимые `zip` и `city` дали `rows=1` вместо 100 (проверено); `CREATE STATISTICS ... (dependencies)` исправил.

### Подвох 3. `loops` умножает

В `Index Scan ... loops=19` строки и время указаны на один проход: итог — произведение (проверено на `J1`: `rows=1 loops=19`).

### Подвох 4. Сортировка на диске

При `work_mem = 64kB` сортировка 100 000 строк ушла на диск (`external merge Disk: 2608kB`), при 64 МБ — в память (проверено).

### Подвох 5. Устаревшая статистика

Новая таблица без `ANALYZE`: оценка 251 строка вместо 5000 (проверено).

### Подвох 6. `enable_*` в production

Принудительный выбор алгоритма (Merge Join, Nested Loop) помогает диагностике, но в production маскирует проблему статистики.

## Чек-лист code review

- [ ] Для каждого медленного запроса есть `EXPLAIN (ANALYZE, BUFFERS)` на реалистичных данных.
- [ ] Расхождения `rows`/`actual rows` на порядок объяснены (статистика, корреляция, `ANALYZE`).
- [ ] `EXPLAIN ANALYZE` изменяющих команд выполняется в транзакции с откатом.
- [ ] Сортировки и хеши помещаются в `work_mem`, либо это осознанно.
- [ ] Параметры `enable_*` и `random_page_cost` не меняются «на глаз» в production.
- [ ] После массовых загрузок запускается `ANALYZE`.

## Вопросы с собеседований

**1. Чем `EXPLAIN` отличается от `EXPLAIN ANALYZE`?**

<details><summary>Ответ</summary>

`EXPLAIN` — только оценка плана; `ANALYZE` выполняет запрос и показывает фактические строки, циклы, время.

</details>

**2. (Подвох) (Подвох) Что произойдёт при `EXPLAIN ANALYZE DELETE ...` без транзакции?**

<details><summary>Ответ</summary>

Строки действительно удалятся: ANALYZE выполняет команду. Нужны `BEGIN ... ROLLBACK`.

</details>

**3. Что значит `cost=0.29..8.31`?**

<details><summary>Ответ</summary>

Стартовая и полная стоимость в условных единицах (не миллисекунды).

</details>

**4. (Подвох) (Подвох) Что значит `actual rows=1 loops=19`?**

<details><summary>Ответ</summary>

Один проход вернул в среднем 1 строку; узел выполнялся 19 раз, всего ≈19 строк.

</details>

**5. Когда планировщик выберет Hash Join?**

<details><summary>Ответ</summary>

Для больших несортированных входов и условия равенства, если хеш-таблица помещается в `work_mem`.

</details>

**6. Зачем `ANALYZE`?**

<details><summary>Ответ</summary>

Собирает статистику столбцов для оценок планировщика.

</details>

**7. (Подвох) (Подвох) Почему оценка `rows=1` при фактическом 100 — не ошибка индекса?**

<details><summary>Ответ</summary>

Планировщик перемножил избирательности зависимых столбцов; нужен `CREATE STATISTICS`.

</details>

**8. Что делает `work_mem`?**

<details><summary>Ответ</summary>

Лимит памяти на узел сортировки/хеша; сверх него — временные файлы на диске.

</details>

**9. Какие три алгоритма соединения в PostgreSQL?**

<details><summary>Ответ</summary>

Nested Loop, Hash Join, Merge Join.

</details>

**10. (Подвох) (Подвох) Можно ли доверять `enable_nestloop = off` в production?**

<details><summary>Ответ</summary>

Нет: это диагностика; она запрещает алгоритм глобально и скрывает истинную причину (обычно статистику).

</details>

**11. Что такое `Memoize`?**

<details><summary>Ответ</summary>

Узел, кэширующий результат внутренней стороны Nested Loop по ключу параметра.

</details>

## Шпаргалка

```text
EXPLAIN (ANALYZE, BUFFERS)   rows vs actual rows
loops × actual rows   DML: BEGIN…ROLLBACK
Nested Loop / Hash / Merge   work_mem → Sort Disk
ANALYZE · CREATE STATISTICS   enable_* только для диагностики
```

## Связанные материалы

- [Базовая теория](basics.ru.md), [продвинутая](advanced.ru.md)

## Источники

- [PostgreSQL: Using EXPLAIN](https://www.postgresql.org/docs/17/using-explain.html)
- [PostgreSQL: EXPLAIN](https://www.postgresql.org/docs/17/sql-explain.html)
- [PostgreSQL: Planner Statistics](https://www.postgresql.org/docs/17/planner-stats.html)
- [PostgreSQL: Planner Method Configuration](https://www.postgresql.org/docs/17/runtime-config-query.html)
- [PostgreSQL: CREATE STATISTICS](https://www.postgresql.org/docs/17/sql-createstatistics.html)
