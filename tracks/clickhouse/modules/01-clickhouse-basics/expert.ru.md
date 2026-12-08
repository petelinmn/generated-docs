---
title: "Основы ClickHouse: экспертная теория"
lang: ru
track: clickhouse
kind: module
doc: expert
slug: 01-clickhouse-basics
part: 1
tags: [clickhouse, olap, columnar-storage, sql, async-insert, aggregations]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Основы ClickHouse: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Вставленные строки сортируются по ключу, разбиваются по колонкам, сжимаются блоками и записываются неизменяемой частью. Фоновые слияния объединяют части в более крупные. Запрос параллельно читает диапазоны строк, обрабатывает их блоками (по умолчанию до 65 409 строк) векторизованными операциями и объединяет частичные агрегаты потоков.

Фильтр сначала читает только колонки условия, а остальные — лишь для подошедших блоков (оптимизация `PREWHERE`, включена по умолчанию).

## Справочник

### Интерфейсы

| Интерфейс | Порт по умолчанию | Для чего |
|---|---|---|
| Нативный протокол | 9000 | `clickhouse-client`, некоторые драйверы |
| HTTP | 8123 | приложения, `curl`, `clickhouse-connect` |
| `clickhouse-local` | — | SQL над файлами без сервера |

### Основные операторы

| Оператор | Назначение |
|---|---|
| `CREATE TABLE … ENGINE = … ORDER BY …` | таблица |
| `CREATE OR REPLACE TABLE` | атомарно заменить таблицу |
| `INSERT INTO … VALUES / SELECT / FORMAT` | вставка |
| `SELECT … FINAL`, `SAMPLE`, `PREWHERE`, `LIMIT BY` | расширения `SELECT` |
| `ALTER TABLE … UPDATE / DELETE` | мутация: переписывает части в фоне |
| `DELETE FROM` | лёгкое удаление |
| `TRUNCATE`, `DROP` | очистка и удаление |
| `SHOW CREATE TABLE`, `DESCRIBE` | посмотреть схему |
| `EXPLAIN` | план запроса |

### Системные таблицы

| Таблица | Что показывает |
|---|---|
| `system.tables`, `system.columns` | схему и размеры |
| `system.parts` | части таблиц |
| `system.merges`, `system.mutations` | идущие слияния и мутации |
| `system.processes` | выполняющиеся запросы |
| `system.query_log` | историю запросов |
| `system.settings` | настройки сессии |

## Подвохи

### Число молча обрезается

```sql
CREATE TABLE small (x UInt8) ENGINE = MergeTree ORDER BY x;
INSERT INTO small VALUES (256), (-1), (300);
SELECT x FROM small ORDER BY x;
```

```text
┌───x─┐
│   0 │
│  44 │
│ 255 │
└─────┘
```

Значения вне диапазона не вызывают ошибку: они берутся по модулю 256. Выбирай тип с запасом и проверяй вход в приложении или ограничением `CONSTRAINT … CHECK` по более широкой колонке.

### Первичный ключ не уникален

```sql
CREATE TABLE users (id UInt32, name String) ENGINE = MergeTree PRIMARY KEY id;
INSERT INTO users VALUES (1, 'Ann');
INSERT INTO users VALUES (1, 'Bob');
SELECT id, name FROM users ORDER BY name;
```

```text
┌─id─┬─name─┐
│  1 │ Ann  │
│  1 │ Bob  │
└────┴──────┘
```

Обе строки остаются. Замена версий — задача движка `ReplacingMergeTree` или приложения.

### Агрегаты по пустому набору

```sql
SELECT count() AS count, sum(number) AS sum, min(number) AS min,
       max(number) AS max, avg(number) AS avg, minOrNull(number) AS min_or_null
FROM numbers(10)
WHERE number > 100;
```

```text
┌─count─┬─sum─┬─min─┬─max─┬─avg─┬─min_or_null─┐
│     0 │   0 │   0 │   0 │ nan │        ᴺᵁᴸᴸ │
└───────┴─────┴─────┴─────┴─────┴─────────────┘
```

В стандартном SQL `min` по пустому набору — `NULL`. Здесь это значение по умолчанию для типа (`0`), а `avg` даёт `nan`. Когда пустоту нужно отличать, используй суффикс `OrNull`.

### Псевдоним перекрывает колонку

```sql
CREATE TABLE prices (item String, price UInt32) ENGINE = MergeTree ORDER BY item;
INSERT INTO prices VALUES ('pen', 2), ('bag', 40), ('hat', 15);

SELECT item, price * 100 AS price
FROM prices
WHERE price > 1000
ORDER BY price;
```

```text
┌─item─┬─price─┐
│ hat  │  1500 │
│ bag  │  4000 │
└──────┴───────┘
```

`price` в `WHERE` — это уже псевдоним (цена в копейках), а не колонка: так разрешаются имена по умолчанию. Давай вычисляемому значению другое имя.

### Деление на ноль не ошибка

```sql
SELECT 1 / 0 AS division, -1 / 0 AS negative, 0 / 0 AS undefined;
```

```text
┌─division─┬─negative─┬─undefined─┐
│      inf │     -inf │       nan │
└──────────┴──────────┴───────────┘
```

Обычное деление идёт в `Float64` и следует IEEE 754 ([представление чисел](../../../computer-architecture/modules/01-data-representation/overview.ru.md)). Защищайся функцией `if` или `nullIf` в знаменателе.

## Компромиссы и альтернативы

- Колоночное хранение ускоряет агрегации ценой дорогих точечных чтений и изменений.
- Асинхронные вставки упрощают жизнь клиентам, но добавляют задержку ответа на время накопления буфера.
- Если нужен поиск по тексту с релевантностью — это [OpenSearch](../../../opensearch/overview.ru.md); если транзакции — [PostgreSQL](../../../postgresql/overview.ru.md).
- Для небольших объёмов обычная реляционная база проще, чем ещё одна система.

## Вопросы с собеседований

**1. Почему колоночная база быстрее на отчётах?**

<details><summary>Ответ</summary>

Читаются только нужные колонки, однотипные данные хорошо сжимаются, а обработка идёт блоками и параллельно.

</details>

**2. Что такое движок таблицы?**

<details><summary>Ответ</summary>

Он определяет, как данные хранятся и читаются: поддержку индексов, слияний, репликации. Основное семейство — `MergeTree`.

</details>

**3. Гарантирует ли первичный ключ уникальность?**

<details><summary>Ответ</summary>

Нет. Он задаёт порядок строк и разреженный индекс для пропуска ненужных диапазонов.

</details>

**4. Почему плохи мелкие вставки?**

<details><summary>Ответ</summary>

Каждый пакет создаёт часть; слияния не успевают, запросы читают много частей, а при превышении порогов вставки сначала замедляются, затем отклоняются.

</details>

**5. Что делают асинхронные вставки?**

<details><summary>Ответ</summary>

Сервер копит мелкие вставки в буфере и пишет их одной частью. Включены по умолчанию с 26.3; `wait_for_async_insert = 1` сохраняет подтверждение после записи.

</details>

**6. Что вернёт `min` по пустой выборке?**

<details><summary>Ответ</summary>

Значение по умолчанию для типа, а не `NULL`; для `NULL` есть `minOrNull`.

</details>

**7. Чем `uniqExact` отличается от `uniq`?**

<details><summary>Ответ</summary>

`uniqExact` считает точно и требует памяти пропорционально числу различных значений; `uniq` приближённый и использует ограниченную память.

</details>

**8. Что такое мутация?**

<details><summary>Ответ</summary>

`ALTER TABLE … UPDATE` или `DELETE`: асинхронное переписывание затронутых частей. Это тяжёлая операция, а не обычное изменение строки.

</details>

**9. Гарантирован ли порядок строк без `ORDER BY`?**

<details><summary>Ответ</summary>

Нет: части читаются несколькими потоками.

</details>

**10. Как посмотреть, сколько места занимает колонка?**

<details><summary>Ответ</summary>

По `system.columns`: `data_compressed_bytes` и `data_uncompressed_bytes`.

</details>

## Шпаргалка

| Хочу | Команда |
|---|---|
| Консоль | `docker exec -it clickhouse clickhouse-client` |
| Схема таблицы | `SHOW CREATE TABLE t` |
| Размеры | `system.columns`, `system.parts` |
| Тестовые строки | `numbers(n)` |
| Условный подсчёт | `countIf(cond)` |
| Формат вывода | `… FORMAT JSONEachRow` |
| Параметр | `{name:Type}` |

## Связанные материалы

- [Сортировка](../../../algorithms/modules/05-sorting/overview.ru.md) — основа слияний
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [ClickHouse: What is ClickHouse?](https://clickhouse.com/docs/intro)
- [ClickHouse: SELECT](https://clickhouse.com/docs/sql-reference/statements/select)
- [ClickHouse: CREATE TABLE](https://clickhouse.com/docs/sql-reference/statements/create/table)
- [ClickHouse: Asynchronous inserts](https://clickhouse.com/docs/optimize/asynchronous-inserts)
- [ClickHouse: HTTP interface](https://clickhouse.com/docs/interfaces/http)
