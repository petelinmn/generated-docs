---
title: "MergeTree и первичный ключ: экспертная теория"
lang: ru
track: clickhouse
kind: module
doc: expert
slug: 03-mergetree-and-primary-key
part: 1
tags: [clickhouse, mergetree, primary-key, sparse-index, partitioning, lsm-tree]
versions: "ClickHouse 26.8 LTS"
status: draft
updated: 2026-12-08
---

# MergeTree и первичный ключ: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Часть — это каталог на диске. В широком (`Wide`) формате у каждой колонки свои файлы данных и меток; в компактном (`Compact`) все колонки лежат вместе — так хранятся маленькие части (меньше `min_bytes_for_wide_part`, по умолчанию 10 МиБ). Метка указывает, где в сжатом файле начинается гранула. Первичный индекс держится в памяти, метки подгружаются и кэшируются.

Гранулярность адаптивная: гранула кончается после `index_granularity` строк (8192) или после `index_granularity_bytes` (10 МиБ), что наступит раньше.

Если фильтр идёт по префиксу ключа, применяется двоичный поиск; если по следующей колонке — «поиск с исключением», эффективный тем больше, чем меньше разных значений у предыдущих колонок. [Сортированные части и слияния](../../../algorithms/modules/05-sorting/expert.ru.md) делают структуру родственной LSM-деревьям.

## Справочник

### Части определения таблицы

| Часть | Назначение | Можно изменить |
|---|---|---|
| `ORDER BY` | сортировка и (по умолчанию) индекс | только дописать колонки, добавленные тем же `ALTER` |
| `PRIMARY KEY` | префикс ключа сортировки для индекса | нет |
| `PARTITION BY` | независимые наборы частей | нет |
| `SAMPLE BY` | выборочное чтение через `SAMPLE` | ограниченно |
| `TTL` | удаление и перемещение по времени | да |
| `SETTINGS` | настройки хранения | большинство |

### Настройки по умолчанию

| Настройка | Значение |
|---|---|
| `index_granularity` | 8192 |
| `index_granularity_bytes` | 10 485 760 |
| `min_bytes_for_wide_part` | 10 485 760 |
| `parts_to_delay_insert` | 1000 |
| `parts_to_throw_insert` | 3000 |
| `max_bytes_to_merge_at_max_space_in_pool` | 150 ГиБ |

### Семейство движков

| Движок | Что делает при слиянии с равными ключами сортировки |
|---|---|
| `MergeTree` | ничего |
| `ReplacingMergeTree` | оставляет одну версию |
| `SummingMergeTree` | суммирует числовые колонки |
| `AggregatingMergeTree` | объединяет состояния агрегатов |
| `CollapsingMergeTree`, `VersionedCollapsingMergeTree` | гасит пары «отмена — строка» |
| `Replicated…` | то же с репликацией |

## Подвохи

### Объединение по ключу случается когда-нибудь

```sql
CREATE TABLE balance (account UInt32, amount Int64)
ENGINE = SummingMergeTree ORDER BY account;
SYSTEM STOP MERGES balance;

INSERT INTO balance VALUES (1, 100);
INSERT INTO balance VALUES (1, -30);

SELECT account, amount FROM balance ORDER BY amount;
SELECT account, sum(amount) AS amount FROM balance GROUP BY account;
```

```text
┌─account─┬─amount─┐
│       1 │    -30 │
│       1 │    100 │
└─────────┴────────┘
┌─account─┬─amount─┐
│       1 │     70 │
└─────────┴────────┘
```

Пока части не слиты, строк две. Слияние не гарантировано ни к какому моменту, поэтому в запросе всегда агрегируют (`sum … GROUP BY`) или используют `FINAL`.

### Много партиций в одной вставке

```python
import re

import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("CREATE OR REPLACE TABLE demo_partitions (id UInt32) "
               "ENGINE = MergeTree PARTITION BY id ORDER BY id")
try:
    client.command("INSERT INTO demo_partitions SELECT number FROM numbers(101)")
except Exception as error:
    print(re.search(r"\(([A-Z_]+)\)", str(error)).group(1))
```

```text
TOO_MANY_PARTS
```

Настройка `max_partitions_per_insert_block` (по умолчанию 100) защищает от неудачного ключа партиционирования. Код ошибки тот же — `TOO_MANY_PARTS`. Увеличивать настройку — почти всегда неверное решение.

### Ключ нельзя переписать

```python
import re

import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("CREATE OR REPLACE TABLE demo_alter (a UInt8, b UInt8) "
               "ENGINE = MergeTree ORDER BY (a, b)")
try:
    client.command("ALTER TABLE demo_alter MODIFY ORDER BY (b, a)")
except Exception as error:
    print(re.search(r"\(([A-Z_]+)\)", str(error)).group(1))
```

```text
BAD_ARGUMENTS
```

Чтобы изменить порядок, создают новую таблицу, переносят данные `INSERT … SELECT` и меняют имена через `EXCHANGE TABLES`. Для второго порядка доступа есть проекции.

### Ключ используется не только для префикса

Утверждение «индекс работает только по первой колонке» неверно: в опыте из [продвинутой теории](advanced.ru.md) фильтр по второй колонке прочитал 4 гранулы из 123. Но при высокой кардинальности первой колонки выигрыш для второй почти исчезает.

## Компромиссы и альтернативы

- Меньшая гранула — точнее поиск, но больше индекс и меток.
- Партиции упрощают удаление старых данных, но увеличивают число частей.
- Длинный ключ помогает большему числу запросов и улучшает сжатие, но замедляет вставки и занимает память.
- Для второго способа поиска выбирают между проекцией, индексом пропуска и копией таблицы через материализованное представление.

## Вопросы с собеседований

**1. Почему индекс называют разреженным?**

<details><summary>Ответ</summary>

Он хранит ключ не каждой строки, а начала каждой гранулы, и потому помещается в память даже для миллиардов строк.

</details>

**2. Что такое гранула?**

<details><summary>Ответ</summary>

Минимальный блок строк, который читается: по умолчанию 8192 строки или 10 МиБ.

</details>

**3. Что означает имя части `202611_2_5_1`?**

<details><summary>Ответ</summary>

Партиция 202611, блоки вставки с 2 по 5, уровень слияния 1.

</details>

**4. Как выбирать порядок колонок в ключе?**

<details><summary>Ответ</summary>

Брать колонки из частых фильтров и ставить сначала те, у которых меньше различных значений.

</details>

**5. Чем `PRIMARY KEY` отличается от `ORDER BY`?**

<details><summary>Ответ</summary>

`ORDER BY` задаёт сортировку, `PRIMARY KEY` — что попадает в индекс; он обязан быть префиксом сортировки и по умолчанию совпадает с ней.

</details>

**6. Зачем нужны партиции?**

<details><summary>Ответ</summary>

Для управления данными: удаление, перенос, TTL целыми частями. Ускорение запросов — побочный эффект.

</details>

**7. Что будет при ошибке `TOO_MANY_PARTS`?**

<details><summary>Ответ</summary>

Вставки отклоняются, потому что слияния не успевают; нужно укрупнить пакеты и пересмотреть партиционирование.

</details>

**8. Когда сливаются строки в `ReplacingMergeTree`?**

<details><summary>Ответ</summary>

В неопределённый момент фонового слияния и только внутри одной партиции. Гарантированный результат даёт `FINAL` или агрегация.

</details>

**9. Можно ли изменить `ORDER BY`?**

<details><summary>Ответ</summary>

Только дописать в конец колонки, добавленные тем же `ALTER`. Иначе — новая таблица и перенос данных.

</details>

**10. Что показывает `EXPLAIN ESTIMATE`?**

<details><summary>Ответ</summary>

Сколько частей, строк и меток будет прочитано из таблиц, без выполнения запроса.

</details>

## Шпаргалка

| Хочу | Как |
|---|---|
| Что прочитает запрос | `EXPLAIN ESTIMATE …` |
| Какие индексы сработали | `EXPLAIN indexes = 1 …` |
| Активные части | `system.parts WHERE active` |
| Удалить месяц | `ALTER TABLE t DROP PARTITION 202610` |
| Поменять ключ | новая таблица, `INSERT … SELECT`, `EXCHANGE TABLES` |

## Связанные материалы

- [Иерархия памяти](../../../computer-architecture/modules/05-memory-hierarchy/expert.ru.md)
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [ClickHouse: MergeTree](https://clickhouse.com/docs/engines/table-engines/mergetree-family/mergetree)
- [ClickHouse: Sparse primary indexes](https://clickhouse.com/docs/guides/best-practices/sparse-primary-indexes)
- [ClickHouse: Custom partitioning key](https://clickhouse.com/docs/engines/table-engines/mergetree-family/custom-partitioning-key)
- [ClickHouse: EXPLAIN](https://clickhouse.com/docs/sql-reference/statements/explain)
