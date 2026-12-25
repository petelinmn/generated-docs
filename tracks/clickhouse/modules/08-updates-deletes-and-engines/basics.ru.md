---
title: "Изменение данных и движки семейства MergeTree: базовая теория"
lang: ru
track: clickhouse
kind: module
doc: basics
slug: 08-updates-deletes-and-engines
part: 2
tags: [clickhouse, mutations, lightweight-delete, replacingmergetree, collapsingmergetree, final]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-24
---

# Изменение данных и движки семейства MergeTree: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [MergeTree: части и слияния](../03-mergetree-and-primary-key/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Части из [модуля 03](../03-mergetree-and-primary-key/basics.ru.md) неизменяемы, поэтому изменение строки в ClickHouse устроено иначе, чем в [PostgreSQL](../../../postgresql/overview.ru.md). К концу модуля читатель умеет:

- понимать, что делает мутация (`ALTER … UPDATE/DELETE`) и во сколько она обходится;
- применять лёгкое удаление `DELETE FROM`;
- хранить версии строк в `ReplacingMergeTree` и удалять целые периоды через `DROP PARTITION`.

## Модель: изменение — это перепись части

Часть на диске неизменяема, поэтому «изменить строку» значит записать **новую часть** с поправкой. **Мутация** (mutation) — фоновая операция, которая переписывает затронутые части. Аналогия — типографская книга: нельзя исправить опечатку в напечатанном листе, приходится печатать лист заново. Есть три приёма обойтись без дорогих мутаций: **лёгкое удаление** (скрыть строки маской, убрать потом при слиянии), **версионные строки** (вместо изменения вставить новую строку с большей версией, а лишние уберёт слияние) и **удаление партиции** (убрать период целиком, ничего не переписывая).

```mermaid
flowchart LR
  U["UPDATE one row"] --> M["mutation rewrites the whole part"]
  D["DELETE FROM"] --> X["mask: row hidden now, removed on merge"]
  I["INSERT new version"] --> R["ReplacingMergeTree keeps the newest on merge"]
```

## Подготовка

Нужен сервер ClickHouse 26.8 и `clickhouse-client` из [обзора трека](../../overview.ru.md). Примеры выполняются в отдельной базе, блоки одного документа идут по порядку и используют ранее созданные таблицы.

## Мутации

`ALTER TABLE … UPDATE` и `ALTER TABLE … DELETE` называются **мутациями**. Сервер переписывает затронутые части в новые. Команда по умолчанию возвращается сразу, а работа идёт в фоне (`mutations_sync = 0`).

```sql
CREATE TABLE tickets (id UInt32, state String) ENGINE = MergeTree ORDER BY id;
INSERT INTO tickets VALUES (1, 'new'), (2, 'new'), (3, 'new');

SELECT name FROM system.parts
WHERE database = currentDatabase() AND table = 'tickets' AND active;

ALTER TABLE tickets UPDATE state = 'done' WHERE id = 2 SETTINGS mutations_sync = 2;
ALTER TABLE tickets DELETE WHERE id = 3 SETTINGS mutations_sync = 2;

SELECT * FROM tickets ORDER BY id;

SELECT name FROM system.parts
WHERE database = currentDatabase() AND table = 'tickets' AND active;
```

```text
┌─name──────┐
│ all_1_1_0 │
└───────────┘
┌─id─┬─state─┐
│  1 │ new   │
│  2 │ done  │
└────┴───────┘
┌─name────────┐
│ all_1_1_0_3 │
└─────────────┘
```

Имя части изменилось: появилась новая часть с номером мутации в конце. Менять колонки, входящие в ключ сортировки или партиционирования, нельзя.

## Легковесный DELETE

`DELETE FROM … WHERE` помечает строки скрытой колонкой. Запросы их сразу не видят, а физически они исчезают при следующих слияниях.

```sql
CREATE TABLE events (id UInt32) ENGINE = MergeTree ORDER BY id;
INSERT INTO events SELECT number FROM numbers(100000);

DELETE FROM events WHERE id < 10;

SELECT count() AS visible FROM events;
SELECT sum(rows) AS stored FROM system.parts
WHERE database = currentDatabase() AND table = 'events' AND active;
```

```text
┌─visible─┐
│   99990 │
└─────────┘
┌─stored─┐
│ 100000 │
└────────┘
```

## Новые версии вместо изменений

`ReplacingMergeTree(версия)` при слиянии оставляет из строк с одинаковым `ORDER BY` ту, у которой версия больше. Обновление — это обычная вставка.

```sql
CREATE TABLE profiles (id UInt32, city String, updated UInt32)
ENGINE = ReplacingMergeTree(updated) ORDER BY id;

INSERT INTO profiles VALUES (1, 'Oslo', 1);
INSERT INTO profiles VALUES (1, 'Rome', 2);

SELECT * FROM profiles ORDER BY updated;
SELECT * FROM profiles FINAL;
```

```text
┌─id─┬─city─┬─updated─┐
│  1 │ Oslo │       1 │
│  1 │ Rome │       2 │
└────┴──────┴─────────┘
┌─id─┬─city─┬─updated─┐
│  1 │ Rome │       2 │
└────┴──────┴─────────┘
```

Без `FINAL` видны обе версии, пока фоновое слияние их не объединит. `FINAL` объединяет их во время запроса. Тот же результат можно получить агрегацией:

```sql
SELECT id, argMax(city, updated) AS city
FROM profiles
GROUP BY id;
```

```text
┌─id─┬─city─┐
│  1 │ Rome │
└────┴──────┘
```

## Удалить целый период

Если данные уходят целыми месяцами, партиционируй по месяцу: `DROP PARTITION` удаляет части целиком, ничего не переписывая.

```sql
CREATE TABLE metrics (day Date, v UInt32)
ENGINE = MergeTree PARTITION BY toYYYYMM(day) ORDER BY day;
INSERT INTO metrics VALUES ('2026-10-15', 1), ('2026-11-15', 2);

ALTER TABLE metrics DROP PARTITION 202610;
SELECT * FROM metrics;
```

```text
┌────────day─┬─v─┐
│ 2026-11-15 │ 2 │
└────────────┴───┘
```

## Ошибки новичка

- Считать, что `ALTER TABLE UPDATE` уже применён, как только команда вернулась.
- Читать `ReplacingMergeTree` без `FINAL` и получить дубли в отчёте.
- Принимать `ORDER BY` за уникальный первичный ключ.
- Удалять старые данные мутацией вместо `DROP PARTITION` или TTL.

## Сценарий: цена изменения и версионные строки

В таблице `big` миллион строк в одной части. `ALTER … UPDATE` меняет одну строку, `DELETE FROM` удаляет тысячу, а журнал частей `system.part_log` показывает, что при этом делал сервер. Затем `ReplacingMergeTree` с версией и признаком удаления обходится без изменений на месте.

```sql
CREATE TABLE big (id UInt32, state LowCardinality(String), payload String) ENGINE = MergeTree ORDER BY id;

INSERT INTO big SELECT number, 'new', repeat('x', 50) FROM numbers(1000000);

OPTIMIZE TABLE big FINAL;

ALTER TABLE big UPDATE state = 'done' WHERE id = 123456 SETTINGS mutations_sync = 2;

DELETE FROM big WHERE id < 1000;

SYSTEM FLUSH LOGS;

SELECT event_type, part_name, rows AS part_rows, read_rows FROM system.part_log
WHERE database = 'learn08' AND table = 'big' AND event_type IN ('NewPart', 'MutatePart')
ORDER BY event_time_microseconds;

SELECT count() AS visible, countIf(state = 'done') AS done FROM big;

SELECT mutation_id, command, is_done, parts_to_do FROM system.mutations WHERE database = 'learn08' AND table = 'big' ORDER BY mutation_id;

CREATE TABLE profiles (id UInt32, city String, version UInt32, is_deleted UInt8)
ENGINE = ReplacingMergeTree(version, is_deleted) ORDER BY id;

INSERT INTO profiles VALUES (1, 'Oslo', 1, 0), (2, 'Riga', 1, 0), (3, 'Bern', 1, 0);

INSERT INTO profiles VALUES (1, 'Rome', 2, 0), (3, 'Bern', 2, 1);

SELECT * FROM profiles ORDER BY id, version;

SELECT * FROM profiles FINAL ORDER BY id;

SELECT id, argMax(city, version) AS city FROM profiles GROUP BY id HAVING argMax(is_deleted, version) = 0 ORDER BY id;
```

```text
CREATE TABLE big (id UInt32, state LowCardinality(String), payload String) ENGINE = MergeTree ORDER BY id;

INSERT INTO big SELECT number, 'new', repeat('x', 50) FROM numbers(1000000);

OPTIMIZE TABLE big FINAL;

ALTER TABLE big UPDATE state = 'done' WHERE id = 123456 SETTINGS mutations_sync = 2;

DELETE FROM big WHERE id < 1000;

SYSTEM FLUSH LOGS;

SELECT event_type, part_name, rows AS part_rows, read_rows FROM system.part_log
WHERE database = 'learn08' AND table = 'big' AND event_type IN ('NewPart', 'MutatePart')
ORDER BY event_time_microseconds;
   ┌─event_type─┬─part_name───┬─part_rows─┬─read_rows─┐
1. │ NewPart    │ all_1_1_0   │   1000000 │         0 │
2. │ MutatePart │ all_1_1_1_2 │   1000000 │   1000000 │
3. │ MutatePart │ all_1_1_1_3 │   1000000 │   1000000 │
4. │ NewPart    │ all_1_1_0   │   1000000 │         0 │
5. │ MutatePart │ all_1_1_1_2 │   1000000 │   1000000 │
6. │ MutatePart │ all_1_1_1_3 │   1000000 │   1000000 │
   └────────────┴─────────────┴───────────┴───────────┘

SELECT count() AS visible, countIf(state = 'done') AS done FROM big;
   ┌─visible─┬─done─┐
1. │  999000 │    1 │
   └─────────┴──────┘

SELECT mutation_id, command, is_done, parts_to_do FROM system.mutations WHERE database = 'learn08' AND table = 'big' ORDER BY mutation_id;
   ┌─mutation_id────┬─command───────────────────────────────────┬─is_done─┬─parts_to_do─┐
1. │ mutation_2.txt │ (UPDATE state = 'done' WHERE id = 123456) │       1 │           0 │
2. │ mutation_3.txt │ (UPDATE _row_exists = 0 WHERE id < 1000)  │       1 │           0 │
   └────────────────┴───────────────────────────────────────────┴─────────┴─────────────┘

CREATE TABLE profiles (id UInt32, city String, version UInt32, is_deleted UInt8)
ENGINE = ReplacingMergeTree(version, is_deleted) ORDER BY id;

INSERT INTO profiles VALUES (1, 'Oslo', 1, 0), (2, 'Riga', 1, 0), (3, 'Bern', 1, 0);

INSERT INTO profiles VALUES (1, 'Rome', 2, 0), (3, 'Bern', 2, 1);

SELECT * FROM profiles ORDER BY id, version;
   ┌─id─┬─city─┬─version─┬─is_deleted─┐
1. │  1 │ Oslo │       1 │          0 │
2. │  1 │ Rome │       2 │          0 │
3. │  2 │ Riga │       1 │          0 │
4. │  3 │ Bern │       1 │          0 │
5. │  3 │ Bern │       2 │          1 │
   └────┴──────┴─────────┴────────────┘

SELECT * FROM profiles FINAL ORDER BY id;
   ┌─id─┬─city─┬─version─┬─is_deleted─┐
1. │  1 │ Rome │       2 │          0 │
2. │  2 │ Riga │       1 │          0 │
   └────┴──────┴─────────┴────────────┘

SELECT id, argMax(city, version) AS city FROM profiles GROUP BY id HAVING argMax(is_deleted, version) = 0 ORDER BY id;
   ┌─id─┬─city─┐
1. │  1 │ Rome │
2. │  2 │ Riga │
   └────┴──────┘
```

### Разбор

- Миллион строк записан одной частью `all_1_1_0`. Изменение одной строки породило часть `all_1_1_1_2`: сервер прочитал и записал заново все 1 000 000 строк (`read_rows` = 1000000). Мутация стоит пропорционально размеру части, а не числу изменённых строк.
- Лёгкое удаление `DELETE FROM … WHERE id < 1000` в `system.mutations` записано как `UPDATE _row_exists = 0`: строки скрыты скрытым столбцом, выборка уже показывает 999 000 строк, а физически они уйдут при слияниях.
- `ReplacingMergeTree(version, is_deleted)`: два запроса `INSERT` оставили в таблице пять строк. `FINAL` свернул их до двух: версия 2 победила версию 1 для `id` 1, а строка `id` 3 с `is_deleted = 1` исчезла вовсе.
- Тот же результат даёт агрегация `argMax(city, version)` с фильтром `HAVING argMax(is_deleted, version) = 0` без `FINAL`.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| редкое исправление данных | `ALTER … UPDATE` | частые обновления: перепишут части |
| удаление небольшой доли строк | `DELETE FROM … WHERE` | `ALTER … DELETE` на большой таблице |
| «текущее состояние» записи, часто меняющееся | `ReplacingMergeTree` с версией | мутации по каждому изменению |
| удаление старого периода | `DROP PARTITION` или TTL | `DELETE` по дате |
| точные транзакционные обновления | [PostgreSQL](../../../postgresql/overview.ru.md) | ClickHouse |

Сравнение с аналогами: В [PostgreSQL](../../../postgresql/overview.ru.md) `UPDATE` меняет версию строки дёшево (MVCC) и атомарно; в ClickHouse изменение на месте стоит перезаписи части. Модель «вставить новую версию» ближе к журналу событий и к журналируемым системам ([Kafka](../../../kafka/overview.ru.md)); `FINAL` и `argMax` нужны, чтобы читать актуальное состояние до слияния.

## Попробуйте сами

1. Почему `ALTER … UPDATE` одной строки читает миллион строк?
2. Что делает `FINAL` в запросе к `ReplacingMergeTree`?
3. Как быстрее всего удалить данные за прошлый месяц?

<details>
<summary>Ответы</summary>

1. Часть неизменяема: сервер переписывает всю часть, в которой есть строка (сценарий).
2. Сворачивает версии с одним ключом во время запроса, не дожидаясь слияния (сценарий).
3. `DROP PARTITION` при партиционировании по месяцам: части удаляются целиком, без перезаписи (раздел «Удаление целого периода»).

</details>

## Итоги

- Части неизменяемы: изменение строки переписывает часть.
- Мутации выполняются в фоне; `mutations_sync` заставляет ждать.
- Лёгкое удаление скрывает строки сразу, физически они уходят при слияниях.
- `ReplacingMergeTree` хранит версии; актуальную читают через `FINAL` или `argMax`.
- Период данных удаляют через `DROP PARTITION` или TTL, а не мутацией.

**Дальше:** как разбить таблицу на партиции, задать срок хранения и понять, где лежат данные, — в [модуле 09](../09-partitioning-ttl-and-storage/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Загрузка данных](../05-inserting-data/basics.ru.md) — повторные вставки и дедупликация

## Источники

- [ClickHouse: Mutations](https://clickhouse.com/docs/sql-reference/statements/alter#mutations)
- [ClickHouse: Lightweight DELETE](https://clickhouse.com/docs/sql-reference/statements/delete)
- [ClickHouse: ReplacingMergeTree](https://clickhouse.com/docs/engines/table-engines/mergetree-family/replacingmergetree)
