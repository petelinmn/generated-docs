---
title: "Advanced queries: advanced"
lang: en
track: sql
kind: module
doc: advanced
slug: 14-advanced-queries
part: 3
tags: [gaps-and-islands, top-n-per-group, pivot, sessionization, deduplication, recursive-cte, window-functions, json-aggregation, percentile, generate-series]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Advanced queries: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Gaps and islands

The task: find continuous series (islands) of login days. The trick: **the difference between a date and the row number is constant within a series**.

```sql
SELECT user_id, day, day - (row_number() OVER (PARTITION BY user_id ORDER BY day))::int AS grp FROM logins ORDER BY user_id, day;
```

```text
 user_id |    day     |    grp
---------+------------+------------
       1 | 2026-03-01 | 2026-02-28
       1 | 2026-03-02 | 2026-02-28
       1 | 2026-03-03 | 2026-02-28
       1 | 2026-03-05 | 2026-03-01
       1 | 2026-03-06 | 2026-03-01
       1 | 2026-03-09 | 2026-03-03
       2 | 2026-03-01 | 2026-02-28
       2 | 2026-03-03 | 2026-03-01
       2 | 2026-03-04 | 2026-03-01
(9 rows)
```

For March 1, 2, 3 `grp` is equal (February 28): the date and the number grow in step. After a gap the value changes. Group by `grp`:

```sql
SELECT user_id, min(day) AS from_day, max(day) AS to_day, count(*) AS days
FROM (SELECT user_id, day, day - (row_number() OVER (PARTITION BY user_id ORDER BY day))::int AS grp FROM logins) s
GROUP BY user_id, grp ORDER BY user_id, from_day;
```

```text
 user_id |  from_day  |   to_day   | days
---------+------------+------------+------
       1 | 2026-03-01 | 2026-03-03 |    3
       1 | 2026-03-05 | 2026-03-06 |    2
       1 | 2026-03-09 | 2026-03-09 |    1
       2 | 2026-03-01 | 2026-03-01 |    1
       2 | 2026-03-03 | 2026-03-04 |    2
(5 rows)
```

An alternative is `lag` and looking for breaks:

```sql
SELECT user_id, day, day - lag(day) OVER (PARTITION BY user_id ORDER BY day) AS gap FROM logins ORDER BY user_id, day;
```

```text
 user_id |    day     | gap
---------+------------+-----
       1 | 2026-03-01 |
       1 | 2026-03-02 |   1
       1 | 2026-03-03 |   1
       1 | 2026-03-05 |   2
       1 | 2026-03-06 |   1
       1 | 2026-03-09 |   3
       2 | 2026-03-01 |
       2 | 2026-03-03 |   2
       2 | 2026-03-04 |   1
(9 rows)
```

A `gap > 1` is a series boundary. For long series and finding the longest streak the first trick is shorter.

## Sessions by inactivity

A new session starts if the pause is over 30 minutes. Step 1: mark the start (`lag` + `CASE`), step 2: turn the marks into numbers with a running sum:

```sql
SELECT user_id, session_no, min(ts) AS start, max(ts) AS finish, count(*) AS events
FROM (SELECT *, sum(new_session) OVER (PARTITION BY user_id ORDER BY ts) AS session_no
      FROM (SELECT *, CASE WHEN ts - lag(ts) OVER (PARTITION BY user_id ORDER BY ts) > interval '30 minutes' THEN 1 ELSE 0 END AS new_session FROM events) a) b
GROUP BY user_id, session_no ORDER BY user_id, session_no;
```

```text
 user_id | session_no |        start        |       finish        | events
---------+------------+---------------------+---------------------+--------
       1 |          0 | 2026-03-01 10:00:00 | 2026-03-01 10:10:00 |      2
       1 |          1 | 2026-03-01 10:50:00 | 2026-03-01 10:50:00 |      1
       1 |          2 | 2026-03-01 15:00:00 | 2026-03-01 15:20:00 |      2
       2 |          0 | 2026-03-01 11:00:00 | 2026-03-01 11:00:00 |      1
(4 rows)
```

User 1: three sessions (10:00–10:10, 10:50 and 15:00–15:20), user 2 — one.

## Filling time gaps

Days without measurements vanish from `temps`. A calendar generator with `LEFT JOIN` returns all days:

```sql
SELECT g::date AS day, t.t FROM generate_series('2026-03-01'::date, '2026-03-07', interval '1 day') g LEFT JOIN temps t ON t.day = g::date ORDER BY g;
```

```text
    day     | t
------------+----
 2026-03-01 | 10
 2026-03-02 | 12
 2026-03-03 |
 2026-03-04 |  9
 2026-03-05 |
 2026-03-06 |
 2026-03-07 | 15
(7 rows)
```

A gap can be replaced with a value:

```sql
SELECT g::date AS day, coalesce(t.t, 0) AS t_or_zero FROM generate_series('2026-03-01'::date, '2026-03-04', interval '1 day') g LEFT JOIN temps t ON t.day = g::date ORDER BY g;
```

```text
    day     | t_or_zero
------------+-----------
 2026-03-01 |        10
 2026-03-02 |        12
 2026-03-03 |         0
 2026-03-04 |         9
(4 rows)
```

Or with the "last known" (carry forward):

```sql
SELECT day, t, (SELECT t FROM temps x WHERE x.day <= d.day AND x.t IS NOT NULL ORDER BY x.day DESC LIMIT 1) AS last_known FROM (SELECT g::date AS day, t.t FROM generate_series('2026-03-01'::date, '2026-03-07', interval '1 day') g LEFT JOIN temps t ON t.day = g::date) d ORDER BY day;
```

```text
    day     | t  | last_known
------------+----+------------
 2026-03-01 | 10 |         10
 2026-03-02 | 12 |         12
 2026-03-03 |    |         12
 2026-03-04 |  9 |          9
 2026-03-05 |    |          9
 2026-03-06 |    |          9
 2026-03-07 | 15 |         15
(7 rows)
```

## Shortest path in a graph

A recursive CTE enumerates all paths from A and accumulates cost; then the minimum is taken:

```sql
WITH RECURSIVE paths AS (
  SELECT dst AS node, w AS cost, ARRAY['A', dst] AS route FROM edges WHERE src = 'A'
  UNION ALL
  SELECT e.dst, p.cost + e.w, p.route || e.dst FROM paths p JOIN edges e ON e.src = p.node
)
SELECT node, min(cost) AS shortest FROM paths GROUP BY node ORDER BY node;
```

```text
 node | shortest
------+----------
 B    |        3
 C    |        1
 D    |        8
 E    |       11
(4 rows)
```

The route itself:

```sql
WITH RECURSIVE paths AS (
  SELECT dst AS node, w AS cost, ARRAY['A', dst] AS route FROM edges WHERE src = 'A'
  UNION ALL
  SELECT e.dst, p.cost + e.w, p.route || e.dst FROM paths p JOIN edges e ON e.src = p.node
)
SELECT DISTINCT ON (node) node, cost, array_to_string(route, '>') AS route FROM paths ORDER BY node, cost;
```

```text
 node | cost |   route
------+------+-----------
 B    |    3 | A>C>B
 C    |    1 | A>C
 D    |    8 | A>C>B>D
 E    |   11 | A>C>B>D>E
(4 rows)
```

> Such enumeration is acceptable only for small acyclic graphs: with a cycle the recursion is infinite (see `CYCLE` in [module 07](../07-subqueries-and-cte/advanced.en.md)), and the number of paths grows exponentially. For big graphs use specialized algorithms outside SQL or extensions (e.g. pgRouting).

## Aggregation into JSON

```sql
SELECT category, json_agg(name ORDER BY price DESC) AS names, string_agg(name, ', ' ORDER BY name) AS list, array_agg(price ORDER BY price) AS prices FROM products GROUP BY category ORDER BY category;
```

```text
 category |       names        |    list    |   prices
----------+--------------------+------------+------------
 a        | ["A2", "A3", "A1"] | A1, A2, A3 | {10,20,30}
 b        | ["B2", "B1"]       | B1, B2     | {5,50}
 c        | ["C1"]             | C1         | {7}
(3 rows)
```

```sql
SELECT jsonb_pretty(jsonb_build_object('category', category, 'items', jsonb_agg(jsonb_build_object('name', name, 'price', price) ORDER BY price))) AS doc FROM products WHERE category = 'b' GROUP BY category;
```

```text
            doc
---------------------------
 {                        +
     "items": [           +
         {                +
             "name": "B1",+
             "price": 5   +
         },               +
         {                +
             "name": "B2",+
             "price": 50  +
         }                +
     ],                   +
     "category": "b"      +
 }
(1 row)
```

Note: `jsonb` does not preserve key order (`items` came before `category`) but preserves array element order.

## Neighbors and pairs

A self-join with the condition `a.id < b.id` gives each pair once. Pairs in one category with the largest price difference:

```sql
SELECT a.name AS a, b.name AS b, abs(a.price - b.price) AS diff FROM products a JOIN products b ON a.id < b.id AND a.category = b.category ORDER BY diff DESC, a, b LIMIT 3;
```

```text
 a  | b  | diff
----+----+------
 B1 | B2 |   45
 A1 | A2 |   20
 A1 | A3 |   10
(3 rows)
```

Neighboring values in order and splitting into halves:

```sql
SELECT name, price, ntile(2) OVER (ORDER BY price) AS half, price - lag(price) OVER (ORDER BY price) AS step FROM products ORDER BY price;
```

```text
 name | price | half | step
------+-------+------+------
 B1   |     5 |    1 |
 C1   |     7 |    1 |    2
 A1   |    10 |    1 |    3
 A3   |    20 |    2 |   10
 A2   |    30 |    2 |   10
 B2   |    50 |    2 |   20
(6 rows)
```

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL: Window Functions](https://www.postgresql.org/docs/17/tutorial-window.html)
- [PostgreSQL: WITH Queries](https://www.postgresql.org/docs/17/queries-with.html)
- [PostgreSQL: Aggregate Functions](https://www.postgresql.org/docs/17/functions-aggregate.html)
- [PostgreSQL: Set Returning Functions (generate_series)](https://www.postgresql.org/docs/17/functions-srf.html)
- [PostgreSQL: JSON Functions](https://www.postgresql.org/docs/17/functions-json.html)
