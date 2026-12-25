---
title: "MergeTree и первичный ключ: базовая теория"
lang: ru
track: clickhouse
kind: module
doc: basics
slug: 03-mergetree-and-primary-key
part: 1
tags: [clickhouse, mergetree, primary-key, sparse-index, partitioning, lsm-tree]
versions: "ClickHouse 26.8 LTS"
status: draft
updated: 2026-12-24
---

# MergeTree и первичный ключ: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [основы ClickHouse](../01-clickhouse-basics/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

В [модуле 01](../01-clickhouse-basics/basics.ru.md) таблица создавалась с `MergeTree` и `ORDER BY`, а в [модуле 02](../02-data-types-and-schema/basics.ru.md) выбирались типы столбцов. Теперь разбирается, что происходит с данными на диске и как ключ ускоряет запросы. К концу модуля читатель умеет:

- объяснить, что такое часть (part) и слияние;
- выбирать `ORDER BY` под условия запросов;
- проверять использование индекса через `EXPLAIN`.

## Модель: неизменяемые части и разрежённый индекс

**Часть** (part) — каталог с файлами столбцов, который создаётся при каждой вставке и больше не меняется; фоновое **слияние** (merge) читает несколько частей и пишет одну новую. Аналогия — стопки отсортированных карточек: новые стопки добавляются, а библиотекарь иногда сливает несколько в одну. Внутри части строки отсортированы по ключу `ORDER BY` и разбиты на **гранулы** по 8192 строки. **Разрежённый индекс** (sparse index) хранит значение ключа только для первой строки гранулы — **засечки** (marks): индекс мал и целиком лежит в памяти. Запрос находит нужные гранулы двоичным поиском по засечкам и читает их целиком.

```mermaid
flowchart LR
  I1["insert 1"] --> P1["part 1"]
  I2["insert 2"] --> P2["part 2"]
  P1 --> M["background merge"]
  P2 --> M
  M --> P3["part 3: sorted, split into granules of 8192 rows"]
```

## Подготовка

Нужен сервер ClickHouse 26.8 и `clickhouse-client` из [обзора трека](../../overview.ru.md). Примеры выполняются в отдельной базе, блоки одного документа идут по порядку и используют ранее созданные таблицы.

## Части

Вставленный пакет записывается на диск отдельной **частью** (part). Часть не изменяется: фоновое слияние читает несколько частей и пишет одну новую. Список частей — в `system.parts`.

Чтобы увидеть это наглядно, на время остановим слияния:

```sql
CREATE TABLE hits (id UInt32, url String) ENGINE = MergeTree ORDER BY id;
SYSTEM STOP MERGES hits;

INSERT INTO hits VALUES (3, '/c'), (1, '/a');
INSERT INTO hits VALUES (2, '/b');

SELECT name, rows, level
FROM system.parts
WHERE database = currentDatabase() AND table = 'hits' AND active
ORDER BY name;
```

```text
┌─name──────┬─rows─┬─level─┐
│ all_1_1_0 │    2 │     0 │
│ all_2_2_0 │    1 │     0 │
└───────────┴──────┴───────┘
```

Имя `all_1_1_0` читается так: партиция `all` (партиционирования нет), номера первого и последнего блока вставки, уровень слияния. После слияния получается одна часть, покрывающая оба блока:

```sql
SYSTEM START MERGES hits;
OPTIMIZE TABLE hits FINAL;

SELECT name, rows, level
FROM system.parts
WHERE database = currentDatabase() AND table = 'hits' AND active
ORDER BY name;
```

```text
┌─name──────┬─rows─┬─level─┐
│ all_1_2_1 │    3 │     1 │
└───────────┴──────┴───────┘
```

## ORDER BY и разреженный индекс

`ORDER BY` определяет порядок строк внутри части. Если отдельный `PRIMARY KEY` не задан, он равен этому ключу. Строки делятся на **гранулы** по 8192; индекс хранит значения ключа только для начала каждой гранулы. Найти нужные гранулы можно двоичным поиском, а внутри гранулы читается всё.

```sql
CREATE TABLE numbers_table (k UInt32, v UInt32) ENGINE = MergeTree ORDER BY k;
INSERT INTO numbers_table SELECT number, 1 FROM numbers(1000000);
OPTIMIZE TABLE numbers_table FINAL;

SELECT table, parts, rows, marks
FROM (EXPLAIN ESTIMATE SELECT sum(v) FROM numbers_table WHERE k = 500000);

SELECT table, parts, rows, marks
FROM (EXPLAIN ESTIMATE SELECT sum(v) FROM numbers_table WHERE v = 1);
```

```text
┌─table─────────┬─parts─┬─rows─┬─marks─┐
│ numbers_table │     1 │ 8192 │     1 │
└───────────────┴───────┴──────┴───────┘
┌─table─────────┬─parts─┬────rows─┬─marks─┐
│ numbers_table │     1 │ 1000000 │   122 │
└───────────────┴───────┴─────────┴───────┘
```

`EXPLAIN ESTIMATE` показывает, сколько будет прочитано: по ключу — одна гранула (8192 строки) из миллиона, по колонке вне ключа — всё.

## Подробный план

`EXPLAIN indexes = 1` показывает, какие индексы применены и сколько частей и гранул они оставили:

```sql
SELECT * FROM (EXPLAIN indexes = 1 SELECT sum(v) FROM numbers_table WHERE k = 500000)
FORMAT TSVRaw;
```

```text
Output: sum(v)

Aggregating
│  Keys:
│  Aggregates: sum(v)
│  Skip merging: 0
└──ReadFromMergeTree (learn.numbers_table)
      Read type: Default
      Parts: 1 | Granules: 1
      Output: v
      Prewhere filter
      Prewhere filter column:  k = 500000
      Indexes:
        PrimaryKey
          Keys:
            k
          Condition: (k in [500000, 500000])
          Parts: 1/1
          Granules: 1/122
          Search Algorithm: binary search
        Ranges: 1
```

## Ошибки новичка

- Считать первичный ключ уникальным.
- Не указать полезный ключ (`ORDER BY tuple()`) у большой таблицы.
- Ждать, что поиск одной строки прочитает одну строку: читается гранула.
- Оставить `SYSTEM STOP MERGES` включённым после опыта.

## Сценарий: порядок столбцов в ключе

Две таблицы с одинаковыми двумя миллионами строк отличаются только порядком в `ORDER BY`: `(country, user_id)` и `(user_id, country)`. `EXPLAIN ESTIMATE` показывает, сколько засечек (marks, по одной на гранулу) прочитает запрос с условием по каждому столбцу.

```sql
CREATE TABLE ta (country LowCardinality(String), user_id UInt32, v UInt8) ENGINE = MergeTree ORDER BY (country, user_id);

CREATE TABLE tb (country LowCardinality(String), user_id UInt32, v UInt8) ENGINE = MergeTree ORDER BY (user_id, country);

INSERT INTO ta SELECT ['DE', 'FR', 'PL', 'ES', 'IT'][number % 5 + 1], intDiv(number, 20), 1 FROM numbers(2000000);

INSERT INTO tb SELECT country, user_id, v FROM ta;

OPTIMIZE TABLE ta FINAL;

OPTIMIZE TABLE tb FINAL;

SELECT 'ta (country, user_id)' AS tbl, marks FROM (EXPLAIN ESTIMATE SELECT sum(v) FROM ta WHERE country = 'PL')
UNION ALL
SELECT 'tb (user_id, country)', marks FROM (EXPLAIN ESTIMATE SELECT sum(v) FROM tb WHERE country = 'PL');

SELECT 'ta (country, user_id)' AS tbl, marks FROM (EXPLAIN ESTIMATE SELECT sum(v) FROM ta WHERE user_id = 777)
UNION ALL
SELECT 'tb (user_id, country)', marks FROM (EXPLAIN ESTIMATE SELECT sum(v) FROM tb WHERE user_id = 777);

SELECT table, rows, marks, formatReadableSize(primary_key_bytes_in_memory) AS index_in_memory
FROM system.parts
WHERE database = 'learn03' AND active AND table IN ('ta', 'tb')
ORDER BY table;
```

```text
CREATE TABLE ta (country LowCardinality(String), user_id UInt32, v UInt8) ENGINE = MergeTree ORDER BY (country, user_id);

CREATE TABLE tb (country LowCardinality(String), user_id UInt32, v UInt8) ENGINE = MergeTree ORDER BY (user_id, country);

INSERT INTO ta SELECT ['DE', 'FR', 'PL', 'ES', 'IT'][number % 5 + 1], intDiv(number, 20), 1 FROM numbers(2000000);

INSERT INTO tb SELECT country, user_id, v FROM ta;

OPTIMIZE TABLE ta FINAL;

OPTIMIZE TABLE tb FINAL;

SELECT 'ta (country, user_id)' AS tbl, marks FROM (EXPLAIN ESTIMATE SELECT sum(v) FROM ta WHERE country = 'PL')
UNION ALL
SELECT 'tb (user_id, country)', marks FROM (EXPLAIN ESTIMATE SELECT sum(v) FROM tb WHERE country = 'PL');
   ┌─tbl───────────────────┬─marks─┐
1. │ ta (country, user_id) │    50 │
2. │ tb (user_id, country) │   245 │
   └───────────────────────┴───────┘

SELECT 'ta (country, user_id)' AS tbl, marks FROM (EXPLAIN ESTIMATE SELECT sum(v) FROM ta WHERE user_id = 777)
UNION ALL
SELECT 'tb (user_id, country)', marks FROM (EXPLAIN ESTIMATE SELECT sum(v) FROM tb WHERE user_id = 777);
   ┌─tbl───────────────────┬─marks─┐
1. │ ta (country, user_id) │     7 │
2. │ tb (user_id, country) │     1 │
   └───────────────────────┴───────┘

SELECT table, rows, marks, formatReadableSize(primary_key_bytes_in_memory) AS index_in_memory
FROM system.parts
WHERE database = 'learn03' AND active AND table IN ('ta', 'tb')
ORDER BY table;
   ┌─table─┬────rows─┬─marks─┬─index_in_memory─┐
1. │ ta    │ 2000000 │   246 │ 1.26 KiB        │
2. │ tb    │ 2000000 │   246 │ 984.00 B        │
   └───────┴─────────┴───────┴─────────────────┘
```

### Разбор

- Два миллиона строк — это 246 засечек в обеих таблицах, индекс в памяти занимает около килобайта: он хранит ключ только на границе гранулы.
- Условие `country = 'PL'`: в таблице `ta` (ключ начинается с `country`) читается 50 засечек из 246, то есть пятая часть — ровно страна PL. В `tb` (ключ начинается с `user_id`) читаются все 245 засечек: значения страны разбросаны по всему порядку, пропустить нечего.
- Условие `user_id = 777`: в `tb` читается одна засечка, потому что `user_id` — первый столбец и работает двоичный поиск. В `ta` читаются 7 засечек: `user_id` идёт вторым, поэтому поиск вынужден проверить каждую из пяти стран по отдельности (поиск «с исключением»), но всё равно читает мало, потому что в стране значения упорядочены.
- Вывод: столбцы с условиями ставят в ключ так, чтобы запросы использовали начало ключа; обычно сначала столбец с малым числом значений, потом остальные.

## Когда что использовать

| Задача | Решение | Не подходит, лучше |
|---|---|---|
| отчёты по стране или по интервалу | страна или дата в начале `ORDER BY` | ключ без нужных столбцов |
| поиск одной записи по идентификатору | идентификатор первым в ключе | таблица без ключа: читается всё |
| уникальность записи | `ReplacingMergeTree` (модуль 08) | считать ключ уникальным |
| вставка по одной строке | пакеты от тысяч строк | много мелких частей |
| условия по разным столбцам | ключ под самый частый запрос, остальное — пропускающие индексы | один ключ на все случаи |

Сравнение с аналогами: В [PostgreSQL](../../../postgresql/overview.ru.md) B-дерево указывает на каждую строку и поддерживает уникальность; индекс ClickHouse указывает на гранулы и неуникален: он меньше и быстрее строится, но точечный поиск читает целую гранулу. Для точечных запросов по многим разным столбцам реляционная база подходит лучше; для сканирования больших диапазонов — ClickHouse. Другие движки семейства (`ReplacingMergeTree` и т. д.) рассмотрены в [модуле 08](../08-updates-deletes-and-engines/basics.ru.md).

## Попробуйте сами

1. Что покажет `EXPLAIN ESTIMATE` для `WHERE country = 'PL'`, если ключ — `(user_id, country)`?
2. Почему после двух отдельных `INSERT` в `system.parts` две части?
3. Сколько строк читает запрос по одному `k` в таблице с ключом `k`?

<details>
<summary>Ответы</summary>

1. Почти все засечки: страна не начало ключа, пропустить нечего (сценарий: 245 из 246).
2. Каждая вставка пишет отдельную неизменяемую часть; слияние объединит их позже (раздел «Части»).
3. Целую гранулу, до 8192 строк (раздел «ORDER BY и разрежённый индекс»).

</details>

## Итоги

- Каждая вставка создаёт неизменяемую часть; фоновое слияние объединяет части.
- `ORDER BY` задаёт порядок строк в части и разрежённый индекс.
- Индекс хранит ключ на границе гранулы в 8192 строки и читается целиком гранулами.
- Столбцы с условиями ставят в начало ключа: порядок определяет, сколько гранул будет прочитано.
- Первичный ключ ClickHouse не обеспечивает уникальность.

**Дальше:** как писать аналитические запросы поверх такой структуры — в [модуле 04](../04-queries-and-aggregations/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Типы данных и схема](../02-data-types-and-schema/basics.ru.md)

## Источники

- [ClickHouse: MergeTree](https://clickhouse.com/docs/engines/table-engines/mergetree-family/mergetree)
- [ClickHouse: Sparse primary indexes](https://clickhouse.com/docs/guides/best-practices/sparse-primary-indexes)
- [ClickHouse: system.parts](https://clickhouse.com/docs/operations/system-tables/parts)
- [ClickHouse: EXPLAIN](https://clickhouse.com/docs/sql-reference/statements/explain)
