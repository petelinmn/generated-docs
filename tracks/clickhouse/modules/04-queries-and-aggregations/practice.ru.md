---
title: "Практикум: Запросы и агрегации"
lang: ru
track: clickhouse
kind: module
doc: practice
slug: 04-queries-and-aggregations
part: 1
tags: [clickhouse, aggregations, combinators, window-functions, arrays, funnel, approximate-algorithms]
versions: "ClickHouse 26.8"
status: draft
updated: 2027-01-02
---

# Практикум: Запросы и агрегации

🌐 **Русский** · [English](practice.en.md)

На одной таблице продаж строятся отчёты, ради которых берут ClickHouse: условные агрегаты, последние значения, пропущенные дни, топ в группе и нарастающий итог.

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужен Docker. Сервер работает в отдельном контейнере `ch-practice` без открытых портов. Функция `q` передаёт SQL из терминала в `clickhouse-client` внутри контейнера.

```bash
docker run -d --name ch-practice --ulimit nofile=262144:262144 clickhouse/clickhouse-server:26.8 >/dev/null
until docker exec ch-practice clickhouse-client -q "SELECT 1" >/dev/null 2>&1; do sleep 1; done
q() { docker exec -i ch-practice clickhouse-client --default_format PrettyCompactMonoBlock "$@"; }
q -q "SELECT version()"
```

```text
   ┌─version()─┐
1. │ 26.8.76.5 │
   └───────────┘
```

```bash
q <<'SQL'
CREATE TABLE sales (day Date, city LowCardinality(String), product LowCardinality(String), qty UInt16, price Decimal(10, 2))
ENGINE = MergeTree ORDER BY (city, day);
INSERT INTO sales VALUES
    ('2026-12-01', 'Oslo', 'mug', 2, 12.50), ('2026-12-01', 'Riga', 'mug', 1, 11.00),
    ('2026-12-02', 'Oslo', 'pen', 10, 1.20), ('2026-12-02', 'Oslo', 'mug', 1, 12.50),
    ('2026-12-04', 'Riga', 'bag', 1, 40.00), ('2026-12-04', 'Oslo', 'bag', 2, 42.00);
SQL
```

## Часть 1. Несколько отчётов за один проход

```bash
q <<'SQL'
SELECT city, count() AS sales, sum(qty * price) AS revenue,
       sumIf(qty * price, product = 'mug') AS mugs, countIf(price > 10) AS expensive, uniqExact(product) AS products
FROM sales GROUP BY city WITH TOTALS ORDER BY city;
SQL
```

```text
   ┌─city─┬─sales─┬─revenue─┬─mugs─┬─expensive─┬─products─┐
1. │ Oslo │     4 │   133.5 │ 37.5 │         3 │        3 │
2. │ Riga │     2 │      51 │   11 │         2 │        2 │
   └──────┴───────┴─────────┴──────┴───────────┴──────────┘

Totals:
   ┌─city─┬─sales─┬─revenue─┬─mugs─┬─expensive─┬─products─┐
1. │      │     6 │   184.5 │ 48.5 │         5 │        3 │
   └──────┴───────┴─────────┴──────┴───────────┴──────────┘
```

**Проверка:** суффикс `If` посчитал несколько условий без отдельных запросов; последняя строка — итог.

## Часть 2. Последнее значение

```bash
q <<'SQL'
SELECT city, max(day) AS last_day, argMax(product, day) AS last_product, groupUniqArray(product) AS seen
FROM sales GROUP BY city ORDER BY city;
SQL
```

```text
   ┌─city─┬───last_day─┬─last_product─┬─seen────────────────┐
1. │ Oslo │ 2026-12-04 │ bag          │ ['bag','mug','pen'] │
2. │ Riga │ 2026-12-04 │ bag          │ ['bag','mug']       │
   └──────┴────────────┴──────────────┴─────────────────────┘
```

## Часть 3. Пропущенные дни

```bash
q <<'SQL'
SELECT day, sum(qty) AS items FROM sales GROUP BY day ORDER BY day;
SELECT day, sum(qty) AS items FROM sales GROUP BY day ORDER BY day WITH FILL FROM toDate('2026-12-01') TO toDate('2026-12-06');
SQL
```

```text
   ┌────────day─┬─items─┐
1. │ 2026-12-01 │     3 │
2. │ 2026-12-02 │    11 │
3. │ 2026-12-04 │     3 │
   └────────────┴───────┘
   ┌────────day─┬─items─┐
1. │ 2026-12-01 │     3 │
2. │ 2026-12-02 │    11 │
3. │ 2026-12-03 │     0 │
4. │ 2026-12-04 │     3 │
5. │ 2026-12-05 │     0 │
   └────────────┴───────┘
```

**Проверка:** `WITH FILL` добавил дни без продаж с нулём: на графике не будет разрыва.

## Часть 4. Лучшая продажа в каждом городе

```bash
q <<'SQL'
SELECT city, day, product, qty * price AS total FROM sales ORDER BY city, total DESC LIMIT 1 BY city;
SELECT day, city, qty * price AS total, sum(total) OVER (PARTITION BY city ORDER BY day ROWS UNBOUNDED PRECEDING) AS running
FROM sales ORDER BY city, day, running;
SQL
```

```text
   ┌─city─┬────────day─┬─product─┬─total─┐
1. │ Oslo │ 2026-12-04 │ bag     │    84 │
2. │ Riga │ 2026-12-04 │ bag     │    40 │
   └──────┴────────────┴─────────┴───────┘
   ┌────────day─┬─city─┬─total─┬─running─┐
1. │ 2026-12-01 │ Oslo │    25 │      25 │
2. │ 2026-12-02 │ Oslo │    12 │      37 │
3. │ 2026-12-02 │ Oslo │  12.5 │    49.5 │
4. │ 2026-12-04 │ Oslo │    84 │   133.5 │
5. │ 2026-12-01 │ Riga │    11 │      11 │
6. │ 2026-12-04 │ Riga │    40 │      51 │
   └────────────┴──────┴───────┴─────────┘
```

## Часть 5. Массивы

Строка со списком разворачивается в несколько строк.

```bash
q <<'SQL'
CREATE TABLE posts (id UInt32, tags Array(String)) ENGINE = MergeTree ORDER BY id;
INSERT INTO posts VALUES (1, ['sql', 'olap']), (2, ['sql']), (3, []);
SELECT tag, count() AS posts FROM posts ARRAY JOIN tags AS tag GROUP BY tag ORDER BY posts DESC;
SELECT countIf(empty(tags)) AS without_tags FROM posts;
SQL
```

```text
   ┌─tag──┬─posts─┐
1. │ sql  │     2 │
2. │ olap │     1 │
   └──────┴───────┘
   ┌─without_tags─┐
1. │            1 │
   └──────────────┘
```

**Проверка:** пост без тегов из `ARRAY JOIN` исчез; если он нужен, берут `LEFT ARRAY JOIN`.

## Часть 6. Точность и память

```bash
q <<'SQL'
SELECT uniqExact(x) AS exact, uniq(x) AS approximate, round(100 * abs(approximate - exact) / exact, 2) AS error_percent
FROM (SELECT cityHash64(number) % 800000 AS x FROM numbers(3000000));
SELECT quantileExact(0.95)(number % 1000) AS exact, round(quantile(0.95)(number % 1000)) AS sampled FROM numbers(3000000);
SQL
```

```text
   ┌──exact─┬─approximate─┬─error_percent─┐
1. │ 781238 │      784735 │          0.45 │
   └────────┴─────────────┴───────────────┘
   ┌─exact─┬─sampled─┐
1. │   950 │     953 │
   └───────┴─────────┘
```

**Проверка:** приближённый счёт ошибся на доли процента и не хранит в памяти все значения.

## Убрать за собой

```bash
docker rm -f -v ch-practice
```

```text
ch-practice
```

## Связанные материалы

- [Обзор](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [Экспертная теория](expert.ru.md)
- [Упражнения](exercises.ru.md)
