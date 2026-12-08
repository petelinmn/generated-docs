---
title: "Материализованные представления и проекции: экспертная теория"
lang: ru
track: clickhouse
kind: module
doc: expert
slug: 06-materialized-views-and-projections
part: 2
tags: [clickhouse, materialized-view, projections, aggregatingmergetree, pre-aggregation, backfill]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Материализованные представления и проекции: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Инкрементальное представление выполняется в конвейере вставки: блок, записанный в источник, подставляется вместо таблицы в запрос представления, и результат пишется в приёмник. Остальные таблицы в запросе читаются целиком в этот момент. Никакой связи с уже лежащими данными источника нет — отсюда все ограничения.

Запись в источник и в приёмники не является одной транзакцией. Если запрос представления упал, клиент получает ошибку, а источник может уже содержать строки.

Проекция — это вложенный набор частей внутри каждой части таблицы. Оптимизатор выбирает проекцию, если она содержит нужные колонки и требует читать меньше (`optimize_use_projections = 1` по умолчанию).

## Справочник

### Синтаксис

| Конструкция | Смысл |
|---|---|
| `CREATE VIEW v AS …` | сохранённый запрос |
| `CREATE MATERIALIZED VIEW mv TO t AS …` | триггер вставки в таблицу `t` |
| `… ENGINE = … AS …` без `TO` | приёмник создаётся скрыто |
| `POPULATE` | обработать имеющиеся строки при создании |
| `REFRESH EVERY / AFTER интервал` | обновляемое представление |
| `APPEND`, `DEPENDS ON` | дозапись и порядок обновлений |
| `ALTER TABLE mv MODIFY QUERY …` | изменить запрос |
| `ADD / MATERIALIZE / DROP PROJECTION` | управление проекциями |

### Настройки

| Настройка | По умолчанию | Смысл |
|---|---|---|
| `optimize_use_projections` | 1 | использовать проекции |
| `materialized_views_ignore_errors` | 0 | не проваливать вставку из-за ошибки представления |
| `deduplicate_blocks_in_dependent_materialized_views` | 1 | дедуплицировать и в приёмниках |
| `lightweight_mutation_projection_mode` | `throw` | что делает `DELETE` при проекциях |
| `deduplicate_merge_projection_mode` | `throw` | проекции у объединяющих движков |

## Подвохи

### Соединение срабатывает только по левой таблице

```sql
CREATE TABLE o (id UInt8, customer UInt8) ENGINE = MergeTree ORDER BY id;
CREATE TABLE c (customer UInt8, name String) ENGINE = MergeTree ORDER BY customer;
CREATE TABLE named (id UInt8, name String) ENGINE = MergeTree ORDER BY id;

CREATE MATERIALIZED VIEW named_mv TO named AS
SELECT o.id AS id, c.name AS name
FROM o LEFT JOIN c USING (customer);

INSERT INTO o VALUES (1, 7);
INSERT INTO c VALUES (7, 'Ann');
INSERT INTO o VALUES (2, 7);

SELECT id, name FROM named ORDER BY id;
```

```text
┌─id─┬─name─┐
│  1 │      │
│  2 │ Ann  │
└────┴──────┘
```

Вставка в справочник `c` ничего не запускает, и первая строка навсегда осталась без имени. Для таких витрин используют обновляемые представления или словари.

### Удаление в источнике не меняет агрегат

```sql
CREATE TABLE sales (v UInt32) ENGINE = MergeTree ORDER BY v;
CREATE TABLE sales_total (k UInt8, total UInt64) ENGINE = SummingMergeTree ORDER BY k;
CREATE MATERIALIZED VIEW sales_mv TO sales_total AS
SELECT 1 AS k, sum(v) AS total FROM sales;

INSERT INTO sales VALUES (10), (20);
ALTER TABLE sales DELETE WHERE v = 20 SETTINGS mutations_sync = 2;

SELECT (SELECT sum(v) FROM sales) AS source,
       (SELECT sum(total) FROM sales_total) AS aggregate;
```

```text
┌─source─┬─aggregate─┐
│     10 │        30 │
└────────┴───────────┘
```

Исправления нужно вносить и в приёмник, например пересобрать партицию из источника.

### Ошибка представления не отменяет вставку в источник

```python
import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("DROP VIEW IF EXISTS demo_fail_mv")
client.command("CREATE OR REPLACE TABLE demo_in (x UInt8) ENGINE = MergeTree ORDER BY x")
client.command("CREATE OR REPLACE TABLE demo_out (y UInt8) ENGINE = MergeTree ORDER BY y")
client.command("CREATE MATERIALIZED VIEW demo_fail_mv TO demo_out AS "
               "SELECT x + throwIf(x = 2) AS y FROM demo_in")

for value in [1, 2]:
    try:
        client.command(f"INSERT INTO demo_in VALUES ({value})")
        print(value, "ok")
    except Exception:
        print(value, "error")

for table in ["demo_in", "demo_out"]:
    print(table, client.query(f"SELECT count() FROM {table}").result_rows[0][0])
```

```text
1 ok
2 error
demo_in 2
demo_out 1
```

Источник и приёмник разошлись. Повтор вставки с дедупликацией позволяет довести дело до конца; проверяй запросы представлений на неожиданных данных.

### DELETE запрещён при проекциях

```python
import re

import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("CREATE OR REPLACE TABLE demo_proj (a UInt8, b UInt8) ENGINE = MergeTree "
               "ORDER BY a")
client.command("ALTER TABLE demo_proj ADD PROJECTION by_b (SELECT * ORDER BY b)")
try:
    client.command("DELETE FROM demo_proj WHERE a = 1")
except Exception as error:
    print(re.search(r"\(([A-Z_]+)\)", str(error)).group(1))
```

```text
SUPPORT_IS_DISABLED
```

Настройка таблицы `lightweight_mutation_projection_mode` позволяет вместо ошибки удалить или перестроить проекции.

## Компромиссы и альтернативы

- Представление даёт полный контроль над приёмником (движок, ключ, TTL), проекция — прозрачность и согласованность с таблицей.
- Каждое представление и каждая проекция увеличивают работу при вставке и объём хранения.
- Инкрементальный расчёт свеж, но ограничен новым блоком; обновляемый полон, но отстаёт.
- Предагрегат хранит только выбранные разрезы: новый вопрос потребует исходных строк.

## Вопросы с собеседований

**1. Что такое инкрементальное материализованное представление в ClickHouse?**

<details><summary>Ответ</summary>

Триггер на вставку: запрос над новым блоком с записью результата в таблицу-приёмник.

</details>

**2. Попадают ли в него существующие данные?**

<details><summary>Ответ</summary>

Нет, если не использовать `POPULATE` или отдельное заполнение.

</details>

**3. Почему в приёмнике `AggregatingMergeTree`, а не `MergeTree`?**

<details><summary>Ответ</summary>

Он при слияниях объединяет состояния с одинаковым ключом, сокращая объём.

</details>

**4. Зачем `uniqState` и `uniqMerge`?**

<details><summary>Ответ</summary>

Хранить объединяемое состояние: уникальных по разным блокам нельзя складывать числами.

</details>

**5. Что будет, если обновить строку в источнике?**

<details><summary>Ответ</summary>

Приёмник не изменится.

</details>

**6. Как ведёт себя представление с `JOIN`?**

<details><summary>Ответ</summary>

Срабатывает только на вставку в левую таблицу; правую читает в состоянии на этот момент.

</details>

**7. Чем проекция отличается от представления?**

<details><summary>Ответ</summary>

Проекция хранится внутри таблицы, поддерживается и выбирается автоматически; представление пишет в отдельную таблицу, к которой обращаются явно.

</details>

**8. Когда нужно обновляемое представление?**

<details><summary>Ответ</summary>

Когда расчёт требует всей таблицы или соединений, а отставание на интервал приемлемо.

</details>

**9. Как безопасно заполнить историю?**

<details><summary>Ответ</summary>

Разделить по времени: представление берёт строки после границы, отдельный `INSERT SELECT` — до неё.

</details>

**10. Как узнать, использована ли проекция?**

<details><summary>Ответ</summary>

`EXPLAIN` покажет чтение из проекции; `system.query_log` — список использованных в колонке `projections`.

</details>

## Шпаргалка

| Хочу | Как |
|---|---|
| Предагрегат с уникальными | `AggregatingMergeTree` + `uniqState` / `uniqMerge` |
| Только суммы | `SummingMergeTree` |
| Расчёт по расписанию | `REFRESH EVERY 1 HOUR` |
| Обновить сейчас | `SYSTEM REFRESH VIEW v` |
| Другой порядок поиска | `ADD PROJECTION p (SELECT * ORDER BY col)` |
| Применить к старым частям | `MATERIALIZE PROJECTION p` |

## Связанные материалы

- [Загрузка данных](../05-inserting-data/expert.ru.md) — путь блока при вставке
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [ClickHouse: CREATE VIEW](https://clickhouse.com/docs/sql-reference/statements/create/view)
- [ClickHouse: Incremental materialized views](https://clickhouse.com/docs/materialized-view/incremental-materialized-view)
- [ClickHouse: Refreshable materialized views](https://clickhouse.com/docs/materialized-view/refreshable-materialized-view)
- [ClickHouse: Projections](https://clickhouse.com/docs/data-modeling/projections)
- [ClickHouse: AggregatingMergeTree](https://clickhouse.com/docs/engines/table-engines/mergetree-family/aggregatingmergetree)
