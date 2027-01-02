---
title: "Practicum: Queries and aggregations"
lang: en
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

# Practicum: Queries and aggregations

🌐 [Русский](practice.ru.md) · **English**

One sales table serves the reports ClickHouse is chosen for: conditional aggregates, latest values, missing days, top in a group and a running total.

> Run the blocks top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments: do not type them. Output is trimmed; identifiers, times and addresses will differ on another computer.

## Part 0. Preparation

Docker is needed. The server runs in its own `ch-practice` container with no published ports. The `q` function passes SQL from the terminal to `clickhouse-client` inside the container.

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

## Part 1. Several reports in one pass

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

**Check:** the `If` suffix counted several conditions without separate queries; the last line is the total.

## Part 2. The latest value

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

## Part 3. Missing days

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

**Check:** `WITH FILL` added days without sales as zero, so a chart has no gap.

## Part 4. The best sale in each city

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

## Part 5. Arrays

A row with a list is unfolded into several rows.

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

**Check:** the post without tags vanished from `ARRAY JOIN`; use `LEFT ARRAY JOIN` if it is needed.

## Part 6. Precision and memory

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

**Check:** the approximate count is off by a fraction of a percent and does not keep all values in memory.

## Cleaning up

```bash
docker rm -f -v ch-practice
```

```text
ch-practice
```

## Related materials

- [Overview](overview.en.md)
- [Basic theory](basics.en.md)
- [Advanced theory](advanced.en.md)
- [Expert theory](expert.en.md)
- [Exercises](exercises.en.md)
