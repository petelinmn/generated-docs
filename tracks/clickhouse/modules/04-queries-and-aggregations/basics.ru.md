---
title: "Запросы и агрегации: базовая теория"
lang: ru
track: clickhouse
kind: module
doc: basics
slug: 04-queries-and-aggregations
part: 1
tags: [clickhouse, aggregations, combinators, window-functions, arrays, funnel, approximate-algorithms]
versions: "ClickHouse 26.8 LTS"
status: draft
updated: 2026-12-24
---

# Запросы и агрегации: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** SQL: `SELECT`, `GROUP BY`; [основы ClickHouse](../01-clickhouse-basics/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Таблицы из [модуля 03](../03-mergetree-and-primary-key/basics.ru.md) читаются запросами SQL, но в ClickHouse они богаче привычного: есть функции, которых нет в других базах. К концу модуля читатель умеет:

- группировать и считать агрегаты, в том числе условные (`sumIf`) и приближённые (`uniq`, `quantile`);
- брать значение «из лучшей строки» через `argMax` и топ-N на группу через `LIMIT BY`;
- строить интервалы с заполнением пропусков и накопительные итоги.

## Модель: агрегат с суффиксом

**Агрегатная функция** сворачивает много значений группы в одно (`sum`, `count`). Аналогия — подсчёт голосов: бюллетени сортируются по участкам, и каждый участок выдаёт одно число. В ClickHouse поведение функции меняет **комбинатор** — суффикс: `If` добавляет условие, `Distinct` убирает повторы, `OrNull` возвращает `NULL` для пустого набора. Для больших данных точный ответ часто дорог, поэтому есть **приближённые** функции (`uniq`, `quantile`): они используют фиксированную память и ошибаются на доли процента.

```mermaid
flowchart LR
  R["rows"] --> G["GROUP BY keys"]
  G --> A["aggregate function + combinator"]
  A --> T["one row per group"]
  T --> L["LIMIT n BY / WITH FILL / window"]
```

## Подготовка

Нужен сервер ClickHouse 26.8 и `clickhouse-client` из [обзора трека](../../overview.ru.md). Примеры выполняются в отдельной базе, блоки одного документа идут по порядку и используют ранее созданные таблицы.

## Группировка

Данные модуля — маленькая таблица продаж:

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

SELECT city, count() AS sales, sum(qty) AS items, sum(qty * price) AS revenue
FROM sales
GROUP BY city
ORDER BY city;
```

```text
┌─city─┬─sales─┬─items─┬─revenue─┐
│ Oslo │     4 │    15 │   133.5 │
│ Riga │     2 │     2 │      51 │
└──────┴───────┴───────┴─────────┘
```

`GROUP BY ALL` группирует по всем неагрегированным колонкам — не нужно повторять список:

```sql
SELECT city, product, sum(qty) AS items
FROM sales
GROUP BY ALL
ORDER BY city, product;
```

```text
┌─city─┬─product─┬─items─┐
│ Oslo │ bag     │     2 │
│ Oslo │ mug     │     3 │
│ Oslo │ pen     │    10 │
│ Riga │ bag     │     1 │
│ Riga │ mug     │     1 │
└──────┴─────────┴───────┘
```

## Комбинаторы

Суффикс меняет поведение любой агрегатной функции:

| Суффикс | Что делает | Пример |
|---|---|---|
| `If` | учитывает строки по условию | `sumIf(qty, city = 'Oslo')` |
| `Distinct` | только различные значения | `sumDistinct(qty)` |
| `Array` | агрегирует элементы массивов | `sumArray(sizes)` |
| `OrNull` | `NULL` для пустого набора | `avgOrNull(qty)` |
| `State`, `Merge` | сохранить и досчитать промежуточное состояние | `uniqState`, `uniqMerge` |

```sql
SELECT sumIf(qty, city = 'Oslo') AS oslo_items,
       countIf(price > 10) AS expensive_sales,
       uniqExact(product) AS products,
       sumDistinct(qty) AS distinct_quantities,
       maxIfOrNull(qty, city = 'Bern') AS bern_max
FROM sales;
```

```text
┌─oslo_items─┬─expensive_sales─┬─products─┬─distinct_quantities─┬─bern_max─┐
│         15 │               5 │        3 │                  13 │     ᴺᵁᴸᴸ │
└────────────┴─────────────────┴──────────┴─────────────────────┴──────────┘
```

Комбинаторы сочетаются: `maxIfOrNull` — максимум по условию, а если подходящих строк нет, то `NULL`.

## Значение из лучшей строки

`argMax(a, b)` возвращает `a` из строки с наибольшим `b`, `argMin` — с наименьшим. Типичная задача «последнее состояние пользователя» решается без соединения:

```sql
SELECT city,
       argMax(product, day) AS last_product,
       max(day) AS last_day,
       argMin(price, price) AS cheapest
FROM sales
WHERE product != 'bag'
GROUP BY city
ORDER BY city;
```

```text
┌─city─┬─last_product─┬───last_day─┬─cheapest─┐
│ Oslo │ pen          │ 2026-12-02 │      1.2 │
│ Riga │ mug          │ 2026-12-01 │       11 │
└──────┴──────────────┴────────────┴──────────┘
```

## Итоги и топы

`WITH TOTALS` добавляет строку общих итогов, `ROLLUP` — промежуточные итоги по уровням, `LIMIT n BY` — первые `n` строк каждой группы.

```sql
SELECT city, sum(qty) AS items
FROM sales
GROUP BY city WITH TOTALS
ORDER BY city;

SELECT city, product, sum(qty) AS items
FROM sales
GROUP BY ROLLUP(city, product)
ORDER BY city, product;
```

```text
┌─city─┬─items─┐
│ Oslo │    15 │
│ Riga │     2 │
└──────┴───────┘

Totals:
┌─city─┬─items─┐
│      │    17 │
└──────┴───────┘
┌─city─┬─product─┬─items─┐
│      │         │    17 │
│ Oslo │         │    15 │
│ Oslo │ bag     │     2 │
│ Oslo │ mug     │     3 │
│ Oslo │ pen     │    10 │
│ Riga │         │     2 │
│ Riga │ bag     │     1 │
│ Riga │ mug     │     1 │
└──────┴─────────┴───────┘
```

В строках итогов ключи принимают значения по умолчанию (пустая строка), а не `NULL`; настройка `group_by_use_nulls = 1` меняет это.

## Ошибки новичка

- Писать `sum(CASE WHEN … THEN … ELSE 0 END)` вместо `sumIf`.
- Соединять таблицу с собой ради последней записи вместо `argMax`.
- Принять строку итогов за группу с пустым названием.
- Выбирать колонку, которой нет ни в `GROUP BY`, ни под агрегатом.

## Сценарий: отчёты по просмотрам страниц

В таблице `views` 200 000 просмотров за три дня. Отчёты: пользователи за день (точно и приближённо), задержки по страницам с квантилями, две самые популярные страницы каждого дня, интервалы по 6 часов с заполнением пропусков и накопительный итог оконной функцией.

```sql
CREATE TABLE views (ts DateTime, page LowCardinality(String), user_id UInt32, ms UInt32)
ENGINE = MergeTree ORDER BY (toDate(ts), page);

INSERT INTO views
SELECT toDateTime('2026-12-01 00:00:00') + (number * 7) % 259200,
       ['/home', '/price', '/docs', '/blog'][1 + (number % 3 = 0) + (number % 11 = 0) * 2],
       cityHash64(number) % 300000,
       50 + (number * 37) % 400
FROM numbers(200000);

SELECT toDate(ts) AS day, count() AS views, uniqExact(user_id) AS users_exact, uniq(user_id) AS users_approx
FROM views
GROUP BY day
ORDER BY day;

SELECT page, round(avg(ms)) AS avg_ms, quantile(0.5)(ms) AS p50, quantile(0.95)(ms) AS p95
FROM views
GROUP BY page
ORDER BY page;

SELECT toDate(ts) AS day, page, count() AS views
FROM views
GROUP BY day, page
ORDER BY day, views DESC
LIMIT 2 BY day;

SELECT toStartOfInterval(ts, INTERVAL 6 HOUR) AS slot, count() AS views
FROM views
WHERE toDate(ts) = '2026-12-02' AND toHour(ts) NOT BETWEEN 6 AND 11
GROUP BY slot
ORDER BY slot WITH FILL STEP toIntervalHour(6);

SELECT day, views, sum(views) OVER (ORDER BY day) AS running_total
FROM (SELECT toDate(ts) AS day, count() AS views FROM views GROUP BY day)
ORDER BY day;
```

```text
CREATE TABLE views (ts DateTime, page LowCardinality(String), user_id UInt32, ms UInt32)
ENGINE = MergeTree ORDER BY (toDate(ts), page);

INSERT INTO views
SELECT toDateTime('2026-12-01 00:00:00') + (number * 7) % 259200,
       ['/home', '/price', '/docs', '/blog'][1 + (number % 3 = 0) + (number % 11 = 0) * 2],
       cityHash64(number) % 300000,
       50 + (number * 37) % 400
FROM numbers(200000);

SELECT toDate(ts) AS day, count() AS views, uniqExact(user_id) AS users_exact, uniq(user_id) AS users_approx
FROM views
GROUP BY day
ORDER BY day;
   ┌────────day─┬─views─┬─users_exact─┬─users_approx─┐
1. │ 2026-12-01 │ 74057 │       65580 │        65478 │
2. │ 2026-12-02 │ 64228 │       57800 │        57800 │
3. │ 2026-12-03 │ 61715 │       55860 │        55859 │
   └────────────┴───────┴─────────────┴──────────────┘

SELECT page, round(avg(ms)) AS avg_ms, quantile(0.5)(ms) AS p50, quantile(0.95)(ms) AS p95
FROM views
GROUP BY page
ORDER BY page;
   ┌─page───┬─avg_ms─┬─p50─┬───────────────p95─┐
1. │ /blog  │    249 │ 249 │               429 │
2. │ /docs  │    249 │ 250 │               429 │
3. │ /home  │    250 │ 252 │ 428.4499999999998 │
4. │ /price │    250 │ 251 │               430 │
   └────────┴────────┴─────┴───────────────────┘

SELECT toDate(ts) AS day, page, count() AS views
FROM views
GROUP BY day, page
ORDER BY day, views DESC
LIMIT 2 BY day;
   ┌────────day─┬─page───┬─views─┐
1. │ 2026-12-01 │ /home  │ 44882 │
2. │ 2026-12-01 │ /price │ 22441 │
3. │ 2026-12-02 │ /home  │ 38926 │
4. │ 2026-12-02 │ /price │ 19464 │
5. │ 2026-12-03 │ /home  │ 37404 │
6. │ 2026-12-03 │ /price │ 18701 │
   └────────────┴────────┴───────┘

SELECT toStartOfInterval(ts, INTERVAL 6 HOUR) AS slot, count() AS views
FROM views
WHERE toDate(ts) = '2026-12-02' AND toHour(ts) NOT BETWEEN 6 AND 11
GROUP BY slot
ORDER BY slot WITH FILL STEP toIntervalHour(6);
   ┌────────────────slot─┬─views─┐
1. │ 2026-12-02 00:00:00 │ 17943 │
2. │ 2026-12-02 06:00:00 │     0 │
3. │ 2026-12-02 12:00:00 │ 15429 │
4. │ 2026-12-02 18:00:00 │ 15428 │
   └─────────────────────┴───────┘

SELECT day, views, sum(views) OVER (ORDER BY day) AS running_total
FROM (SELECT toDate(ts) AS day, count() AS views FROM views GROUP BY day)
ORDER BY day;
   ┌────────day─┬─views─┬─running_total─┐
1. │ 2026-12-01 │ 74057 │         74057 │
2. │ 2026-12-02 │ 64228 │        138285 │
3. │ 2026-12-03 │ 61715 │        200000 │
   └────────────┴───────┴───────────────┘
```

### Разбор

- `uniqExact` считает точно, `uniq` — приближённо с малой памятью: за первый день 65 580 против 65 478 (расхождение около 0,15 %). Для отчётов, где допустима такая погрешность, `uniq` быстрее и экономнее.
- `quantile(0.5)` и `quantile(0.95)` дают медиану и 95-й процентиль задержки; они тоже приближённые, поэтому в хвосте встречаются значения вида `428.4499…`.
- `LIMIT 2 BY day` оставляет по две строки на каждый день: в сочетании с `ORDER BY day, views DESC` получаются две самые популярные страницы дня (`/home` и `/price`).
- В запросе по интервалам часы 6–11 отброшены условием, но `WITH FILL STEP toIntervalHour(6)` добавил строку `06:00:00` с нулём: график не получает «дыр».
- Оконная функция `sum(views) OVER (ORDER BY day)` считает накопительный итог: после третьего дня он равен 200 000, то есть всем строкам таблицы.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| точное число уникальных значений | `uniqExact` | `uniq`: приближённо |
| число уникальных для дашборда на миллиарды строк | `uniq` | `uniqExact`: дороже по памяти |
| условный подсчёт в одном проходе | `countIf`, `sumIf` | несколько запросов или `CASE` |
| последнее значение на пользователя | `argMax(value, ts)` | самосоединение таблицы |
| топ-N в каждой группе | `LIMIT n BY` | оконная функция с номером строки (дольше) |
| график с пропусками | `WITH FILL` | ручное создание календаря |

Сравнение с аналогами: По сравнению с [PostgreSQL](../../../postgresql/overview.ru.md) в ClickHouse больше агрегатов и приближённых вариантов, нет `FILTER (WHERE …)`: вместо него комбинатор `If`. Оконные функции есть и в обеих базах, но ClickHouse лучше справляется с агрегацией больших объёмов. Приближённый подсчёт уникальных значений знаком и по HyperLogLog в [Redis](../../../redis/overview.ru.md) и [OpenSearch](../../../opensearch/overview.ru.md); у ClickHouse `uniq` использует другой алгоритм (адаптивная выборка хэшей), а HyperLogLog доступен как `uniqHLL12`; [документация](https://clickhouse.com/docs/sql-reference/aggregate-functions) перечисляет остальные функции.

> ⚠️ Проверить: в PostgreSQL синтаксис `FILTER (WHERE …)` существует; точность `uniq` в других версиях ClickHouse не проверялась.

## Попробуйте сами

1. Чем `uniq` отличается от `uniqExact` по результату и по затратам?
2. Что делает `LIMIT 2 BY day` в запросе с `ORDER BY day, views DESC`?
3. Зачем нужен `WITH FILL` в запросе по интервалам?

<details>
<summary>Ответы</summary>

1. `uniq` приближённый и использует мало памяти, `uniqExact` точный и дороже; в сценарии 65 478 против 65 580.
2. Оставляет по две первых строки каждого дня: две самые популярные страницы (сценарий).
3. Добавляет пропущенные интервалы с нулями, чтобы ряд был непрерывным (сценарий: строка `06:00:00`).

</details>

## Итоги

- Агрегаты расширяются комбинаторами: `If`, `Distinct`, `OrNull`, `State`/`Merge`.
- Приближённые функции (`uniq`, `quantile`) быстрее и экономнее точных.
- `argMax`/`argMin` заменяют самосоединение при поиске значения из лучшей строки.
- `LIMIT n BY`, `WITH TOTALS`, `ROLLUP` и `WITH FILL` решают типовые задачи отчётов.
- Столбец вне `GROUP BY` должен быть агрегирован.

**Дальше:** как данные попадают в таблицу быстро и без мелких частей — в [модуле 05](../05-inserting-data/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Основы ClickHouse](../01-clickhouse-basics/basics.ru.md)

## Источники

- [ClickHouse: Aggregate functions](https://clickhouse.com/docs/sql-reference/aggregate-functions)
- [ClickHouse: Aggregate function combinators](https://clickhouse.com/docs/sql-reference/aggregate-functions/combinators)
- [ClickHouse: GROUP BY](https://clickhouse.com/docs/sql-reference/statements/select/group-by)
