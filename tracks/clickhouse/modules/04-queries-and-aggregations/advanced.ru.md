---
title: "Запросы и агрегации: продвинутая теория"
lang: ru
track: clickhouse
kind: module
doc: advanced
slug: 04-queries-and-aggregations
part: 1
tags: [clickhouse, aggregations, combinators, window-functions, arrays, funnel, approximate-algorithms]
versions: "ClickHouse 26.8 LTS"
status: draft
updated: 2026-12-08
---

# Запросы и агрегации: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Оконные функции

Окно вычисляет значение по соседним строкам, не схлопывая их. Накопительный итог и изменение к предыдущему дню:

```sql
CREATE TABLE sales
(
    day     Date,
    city    LowCardinality(String),
    product LowCardinality(String),
    qty     UInt16,
    price   Decimal(10, 2)
)
ENGINE = MergeTree
ORDER BY (city, day);

INSERT INTO sales VALUES
    ('2026-12-01', 'Oslo', 'mug', 2, 12.50),
    ('2026-12-01', 'Riga', 'mug', 1, 11.00),
    ('2026-12-02', 'Oslo', 'pen', 10, 1.20),
    ('2026-12-02', 'Oslo', 'mug', 1, 12.50),
    ('2026-12-04', 'Riga', 'bag', 1, 40.00),
    ('2026-12-04', 'Oslo', 'bag', 2, 42.00);

SELECT day,
       sum(qty) AS items,
       sum(items) OVER (ORDER BY day) AS running,
       items - lag(items, 1, items) OVER (ORDER BY day) AS change
FROM sales
GROUP BY day
ORDER BY day;
```

```text
┌────────day─┬─items─┬─running─┬─change─┐
│ 2026-12-01 │     3 │       3 │      0 │
│ 2026-12-02 │    11 │      14 │      8 │
│ 2026-12-04 │     3 │      17 │     -8 │
└────────────┴───────┴─────────┴────────┘
```

`QUALIFY` фильтрует по результату окна без подзапроса:

```sql
SELECT city, product, qty,
       row_number() OVER (PARTITION BY city ORDER BY qty DESC, product) AS place
FROM sales
QUALIFY place = 1
ORDER BY city;
```

```text
┌─city─┬─product─┬─qty─┬─place─┐
│ Oslo │ pen     │  10 │     1 │
│ Riga │ bag     │   1 │     1 │
└──────┴─────────┴─────┴───────┘
```

## Пропуски во времени

В продажах нет 3 декабря, и на графике это выглядело бы как соседние дни. `WITH FILL` добавляет недостающие строки:

```sql
SELECT day, sum(qty) AS items
FROM sales
GROUP BY day
ORDER BY day WITH FILL STEP 1;
```

```text
┌────────day─┬─items─┐
│ 2026-12-01 │     3 │
│ 2026-12-02 │    11 │
│ 2026-12-03 │     0 │
│ 2026-12-04 │     3 │
└────────────┴───────┘
```

## Массивы

`groupArray` собирает значения группы в массив, а функции высшего порядка обрабатывают его: `arrayMap`, `arrayFilter`, `arraySum`, `arraySort`, `arrayDifference`. Порядок элементов `groupArray` не гарантирован — сортируй явно.

```sql
CREATE TABLE steps (user_id UInt32, ts DateTime('UTC'), event LowCardinality(String))
ENGINE = MergeTree ORDER BY (user_id, ts);

INSERT INTO steps VALUES
    (1, '2026-12-01 10:00:00', 'view'), (1, '2026-12-01 10:05:00', 'cart'),
    (1, '2026-12-01 10:09:00', 'buy'),
    (2, '2026-12-01 11:00:00', 'view'), (2, '2026-12-01 15:00:00', 'cart'),
    (3, '2026-12-01 12:00:00', 'cart'),
    (4, '2026-12-02 09:00:00', 'view'), (4, '2026-12-02 09:01:00', 'cart');

SELECT user_id,
       arraySort(groupArray((ts, event))) AS ordered,
       arrayMap(pair -> pair.2, ordered) AS path
FROM steps
WHERE user_id <= 2
GROUP BY user_id
ORDER BY user_id;
```

```text
┌─user_id─┬─ordered───────────────────────────────────────────────────────────────────────────────────────┬─path──────────────────┐
│       1 │ [('2026-12-01 10:00:00','view'),('2026-12-01 10:05:00','cart'),('2026-12-01 10:09:00','buy')] │ ['view','cart','buy'] │
│       2 │ [('2026-12-01 11:00:00','view'),('2026-12-01 15:00:00','cart')]                               │ ['view','cart']       │
└─────────┴───────────────────────────────────────────────────────────────────────────────────────────────┴───────────────────────┘
```

Обратная операция — `ARRAY JOIN`, разворачивающий массив в строки:

```sql
SELECT name, position, tag
FROM (SELECT 'mug' AS name, ['kitchen', 'gift'] AS tags)
ARRAY JOIN tags AS tag, arrayEnumerate(tags) AS position
ORDER BY position;
```

```text
┌─name─┬─position─┬─tag─────┐
│ mug  │        1 │ kitchen │
│ mug  │        2 │ gift    │
└──────┴──────────┴─────────┘
```

## Воронка

`windowFunnel(окно_в_секундах)(время, шаг1, шаг2, …)` для каждого пользователя возвращает, до какого шага он дошёл по порядку, уложившись в окно от первого шага.

```sql
SELECT level, count() AS users
FROM
(
    SELECT user_id,
           windowFunnel(3600)(ts, event = 'view', event = 'cart', event = 'buy') AS level
    FROM steps
    GROUP BY user_id
)
GROUP BY level
ORDER BY level;
```

```text
┌─level─┬─users─┐
│     0 │     1 │
│     1 │     1 │
│     2 │     1 │
│     3 │     1 │
└───────┴───────┘
```

Пользователь 2 добавил в корзину через четыре часа — вне окна, поэтому остался на уровне 1. Пользователь 3 не смотрел товар, его уровень 0.

## Точно или приближённо

| Задача | Точно | Приближённо |
|---|---|---|
| Различные значения | `uniqExact` | `uniq`, `uniqCombined`, `uniqHLL12` |
| Квантиль | `quantileExact` | `quantile`, `quantileTDigest` |
| Частые значения | `GROUP BY` и `LIMIT` | `topK` |

```sql
SELECT uniqExact(number) AS exact,
       uniq(number) AS approximate,
       round(100 * abs(approximate - exact) / exact, 2) AS error_percent
FROM numbers(1000000);
```

```text
┌───exact─┬─approximate─┬─error_percent─┐
│ 1000000 │     1001943 │          0.19 │
└─────────┴─────────────┴───────────────┘
```

`quantile` использует случайную выборку фиксированного размера, поэтому его результат может меняться от запуска к запуску; `count(DISTINCT x)` по умолчанию считает точно (`uniqExact`).

## Лучшие практики

- Агрегировать как можно раньше, а оконные функции применять к уже сгруппированному.
- Для расчётов с деньгами брать точные функции и `Decimal`.
- Фильтровать по колонкам ключа, чтобы не читать лишнего.
- Сортировать массивы явно.
- Называть вычисленные колонки именами, не совпадающими с исходными.

## Частые ошибки

- Считать `uniq` точным.
- Собирать `groupArray` по всей большой таблице и исчерпать память.
- Забыть, что `windowFunnel` считает окно от первого шага, а не между соседними.
- Ждать `NULL` от `lag` на первой строке.

## Сравнение с другими треками

| Задача | ClickHouse | PostgreSQL |
|---|---|---|
| Условный агрегат | `sumIf` | `sum(…) FILTER (WHERE …)` |
| Значение из лучшей строки | `argMax` | `DISTINCT ON` или окно |
| Заполнить пропуски | `WITH FILL` | `generate_series` и `LEFT JOIN` |
| N строк на группу | `LIMIT n BY` | окно и подзапрос |

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [Агрегации OpenSearch](../../../opensearch/modules/04-aggregations/advanced.ru.md)

## Источники

- [ClickHouse: Window functions](https://clickhouse.com/docs/sql-reference/window-functions)
- [ClickHouse: ORDER BY and WITH FILL](https://clickhouse.com/docs/sql-reference/statements/select/order-by)
- [ClickHouse: Array functions](https://clickhouse.com/docs/sql-reference/functions/array-functions)
- [ClickHouse: Parametric aggregate functions](https://clickhouse.com/docs/sql-reference/aggregate-functions/parametric-functions)
- [ClickHouse: Aggregate functions](https://clickhouse.com/docs/sql-reference/aggregate-functions)
