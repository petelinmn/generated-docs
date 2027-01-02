---
title: "Practicum: Joins and dictionaries"
lang: en
track: clickhouse
kind: module
doc: practice
slug: 07-joins-and-dictionaries
part: 2
tags: [clickhouse, joins, asof-join, dictionaries, denormalization, hash-join]
versions: "ClickHouse 26.8"
status: draft
updated: 2027-01-02
---

# Practicum: Joins and dictionaries

🌐 [Русский](practice.ru.md) · **English**

Orders are joined with customers in different ways: a plain `JOIN`, existence checks and a dictionary. It also shows which table goes to memory.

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
CREATE TABLE customers (id UInt32, name String, city String) ENGINE = MergeTree ORDER BY id;
CREATE TABLE orders (id UInt32, customer_id UInt32, total UInt32) ENGINE = MergeTree ORDER BY id;
INSERT INTO customers VALUES (1, 'Ann', 'Oslo'), (2, 'Bob', 'Riga');
INSERT INTO orders VALUES (10, 1, 5), (11, 1, 7), (12, 3, 9);
SQL
```

## Part 1. Empty values instead of NULL

```bash
q <<'SQL'
SELECT o.id, c.name, c.id AS customer FROM orders AS o LEFT JOIN customers AS c ON c.id = o.customer_id ORDER BY o.id;
SELECT o.id, c.name, c.id AS customer FROM orders AS o LEFT JOIN customers AS c ON c.id = o.customer_id ORDER BY o.id SETTINGS join_use_nulls = 1;
SQL
```

```text
   ┌─id─┬─name─┬─customer─┐
1. │ 10 │ Ann  │        1 │
2. │ 11 │ Ann  │        1 │
3. │ 12 │      │        0 │
   └────┴──────┴──────────┘
   ┌─id─┬─name─┬─customer─┐
1. │ 10 │ Ann  │        1 │
2. │ 11 │ Ann  │        1 │
3. │ 12 │ ᴺᵁᴸᴸ │     ᴺᵁᴸᴸ │
   └────┴──────┴──────────┘
```

**Check:** order 12 has no customer: by default there are an empty string and 0, with `join_use_nulls` NULL.

## Part 2. Does a match exist

```bash
q <<'SQL'
SELECT 'with orders' AS who, name FROM customers AS c LEFT SEMI JOIN orders AS o ON o.customer_id = c.id
UNION ALL SELECT 'without orders', name FROM customers AS c LEFT ANTI JOIN orders AS o ON o.customer_id = c.id;
SELECT count() AS all_pairs FROM customers AS c INNER JOIN orders AS o ON o.customer_id = c.id;
SELECT count() AS any_pair FROM customers AS c ANY INNER JOIN orders AS o ON o.customer_id = c.id;
SQL
```

```text
   ┌─who────────────┬─name─┐
1. │ with orders    │ Ann  │
2. │ without orders │ Bob  │
   └────────────────┴──────┘
   ┌─all_pairs─┐
1. │         2 │
   └───────────┘
   ┌─any_pair─┐
1. │        1 │
   └──────────┘
```

## Part 3. Which table is in memory

By default the planner itself puts the smaller table on the right. Swapping is off here to show the price of a mistake.

```bash
q <<'SQL'
CREATE TABLE big (k UInt32, v UInt64) ENGINE = MergeTree ORDER BY k AS SELECT number, cityHash64(number) FROM numbers(3000000);
CREATE TABLE small (k UInt32, name String) ENGINE = MergeTree ORDER BY k AS SELECT number, toString(number) FROM numbers(1000);
SELECT count() FROM big JOIN small USING (k) FORMAT Null SETTINGS log_comment = 'small on the right', query_plan_join_swap_table = 'false';
SELECT count() FROM small JOIN big USING (k) FORMAT Null SETTINGS log_comment = 'big on the right', query_plan_join_swap_table = 'false', enable_join_runtime_filters = 0;
SYSTEM FLUSH LOGS;
SELECT log_comment, formatReadableSize(memory_usage) AS memory FROM system.query_log WHERE type = 'QueryFinish' AND log_comment != '' ORDER BY memory_usage;
SQL
```

```text
   ┌─log_comment────────┬─memory─────┐
1. │ small on the right │ 1.65 MiB   │
2. │ big on the right   │ 283.18 MiB │
   └────────────────────┴────────────┘
```

**Check:** a big table on the right needs many times more memory: a hash table is built from it.

## Part 4. A dictionary

```bash
q <<'SQL'
CREATE DICTIONARY customer_dict (id UInt64, name String DEFAULT 'unknown', city String)
PRIMARY KEY id SOURCE(CLICKHOUSE(TABLE 'customers')) LAYOUT(HASHED()) LIFETIME(MIN 60 MAX 120);
SELECT id, dictGet('customer_dict', 'name', customer_id) AS name, total FROM orders ORDER BY id;
SELECT status, element_count, formatReadableSize(bytes_allocated) AS memory FROM system.dictionaries WHERE name = 'customer_dict';
SQL
```

```text
   ┌─id─┬─name────┬─total─┐
1. │ 10 │ Ann     │     5 │
2. │ 11 │ Ann     │     7 │
3. │ 12 │ unknown │     9 │
   └────┴─────────┴───────┘
   ┌─status─┬─element_count─┬─memory────┐
1. │ LOADED │             2 │ 16.45 KiB │
   └────────┴───────────────┴───────────┘
```

## Part 5. The dictionary lags behind the table

```bash
q <<'SQL'
INSERT INTO customers VALUES (3, 'Eve', 'Rome');
SELECT dictGet('customer_dict', 'name', 3) AS from_dictionary, (SELECT name FROM customers WHERE id = 3) AS from_table;
SYSTEM RELOAD DICTIONARY customer_dict;
SELECT dictGet('customer_dict', 'name', 3) AS after_reload;
SQL
```

```text
   ┌─from_dictionary─┬─from_table─┐
1. │ unknown         │ Eve        │
   └─────────────────┴────────────┘
   ┌─after_reload─┐
1. │ Eve          │
   └──────────────┘
```

**Check:** before the reload the dictionary answered `unknown`: it refreshes on the `LIFETIME` schedule, not on insert.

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
