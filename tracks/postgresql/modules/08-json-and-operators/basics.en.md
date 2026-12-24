---
title: "JSON and operators: basics"
lang: en
track: postgresql
kind: module
doc: basics
slug: 08-json-and-operators
part: 2
tags: [jsonb, json, jsonpath, gin, operators]
versions: "PostgreSQL 17+"
status: draft
updated: 2026-11-26
---

# JSON and operators: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** `SELECT`, `WHERE` · **Time:** ~2 h

## What this module is about

In [module 03](../03-data-modeling-ddl/basics.en.md) data is laid out in columns with strict types. Some entities have different sets of properties: a pen has tags and stock by warehouses, a lamp has a discount and a book another set. Keeping such properties in separate columns is inconvenient and PostgreSQL offers the type `jsonb`. By the end of the module the reader can:

- choose between `json` and `jsonb`;
- extract values with the operators `->`, `->>`, `#>>` and access by key;
- search by content with the operators `@>` and `?` and speed up the search with a GIN index;
- know typical traps: comparison with text, numbers as strings, JSON `null`.

## The model: a document inside a column

**JSON** is a text format for nested data: objects, arrays, strings, numbers, `true`/`false`, `null`. The type **`jsonb`** stores a document in a parsed binary form: it does not keep whitespace and key order but does not parse the text at every access and supports indexes. An **operator** is a symbol instead of a function call: `->` gets a value by key or number as `jsonb`, `->>` as text, `@>` checks "does the document contain such a fragment", `?` — "is there such a key". `jsonb` columns suit flexible data; what must be filtered, joined and protected by constraints stays in ordinary columns.

An analogy: a table cell with a folder of papers put into it. The needed paper can be taken out by its label but all content cannot be checked "by eye" nor can table constraints be put on the papers.

```mermaid
flowchart LR
  D[(docs.body jsonb)] -->|"->  key"| J[jsonb value]
  D -->|"->>  key"| T[text value]
  J -->|"->>  or cast"| N[numeric: ::numeric]
  D -->|"@>  fragment / ?  key"| W[WHERE filter]
  W -->|GIN index| FAST[fast search]
```

## Data for the examples

All results were produced on PostgreSQL 17.11. Each example starts from this data. Note that document 3 stores the price as a string.

```sql
CREATE TABLE docs (id int PRIMARY KEY, body jsonb NOT NULL);
INSERT INTO docs VALUES
 (1, '{"name":"Pen","price":2,"tags":["office","cheap"],"stock":{"msk":5,"spb":0}}'),
 (2, '{"name":"Book","price":15,"tags":["read"],"stock":{"msk":0}}'),
 (3, '{"name":"Lamp","price":"30","tags":[],"discount":null}');
```

## json or jsonb

```sql
SELECT '{"b":1,  "a":2, "b":3}'::json  AS j,    -- {"b":1,  "a":2, "b":3}
       '{"b":1,  "a":2, "b":3}'::jsonb AS jb;   -- {"a": 2, "b": 3}
```

| | `json` | `jsonb` |
|---|---|---|
| Stored as | the input text | a binary structure |
| Whitespace, key order, duplicate keys | preserved | not preserved; the last duplicate wins |
| Processing | reparsed every time | no reparsing |
| Indexing inside | no GIN operators | GIN |

Use `jsonb` unless you must keep the text exactly as received.

## Getting values out

```sql
SELECT body -> 'name'          AS j,       -- "Pen"    (jsonb)
       body ->> 'name'         AS t,       -- Pen      (text)
       body #>> '{tags,0}'     AS first,   -- office
       body -> 'tags' -> -1    AS last,    -- "cheap"
       body['stock']['msk']    AS msk,     -- 5
       body -> 'nope'          AS missing  -- NULL
FROM docs WHERE id = 1;
```

`->` keeps the result as `jsonb`, so you can continue descending; `->>` ends with `text`. `#>` and `#>>` take a path.

## Searching

```sql
SELECT id FROM docs WHERE body @> '{"tags":["cheap"]}';   -- 1
SELECT id FROM docs WHERE body ? 'discount';              -- 3
SELECT id FROM docs WHERE body -> 'tags' ? 'read';        -- 2
```

## A scenario: product documents

The script stores three product cards in the schema `m08`: the pen has the price as a number, the lamp as the string `"30"` and `null` in the discount field. It shows the difference of `json` and `jsonb`, extraction of values, the traps of comparison and type casting, search and the effect of a GIN index on a table of 100,000 documents. The results were obtained on PostgreSQL 17.12:

`json.sql`:

```sql
SET client_min_messages = warning;
DROP SCHEMA IF EXISTS m08 CASCADE;
CREATE SCHEMA m08;
SET search_path = m08;
CREATE TABLE docs (id int PRIMARY KEY, body jsonb NOT NULL);
INSERT INTO docs VALUES
 (1, '{"name":"Pen","price":2,"tags":["office","cheap"],"stock":{"msk":5,"spb":0}}'),
 (2, '{"name":"Book","price":15,"tags":["read"],"stock":{"msk":0}}'),
 (3, '{"name":"Lamp","price":"30","tags":[],"discount":null}');

-- json keeps the text, jsonb normalizes it
SELECT '{"b":1,  "a":2, "b":3}'::json AS j, '{"b":1,  "a":2, "b":3}'::jsonb AS jb;

-- getting values out: -> keeps jsonb, ->> gives text
SELECT body -> 'name' AS j, body ->> 'name' AS t, body #>> '{tags,0}' AS first_tag,
       body -> 'tags' -> -1 AS last_tag, body['stock']['msk'] AS msk, body -> 'nope' AS missing
FROM docs WHERE id = 1;

-- the comparison trap: jsonb 'Pen' is not the text Pen
SELECT id FROM docs WHERE body -> 'name' = 'Pen';
SELECT id FROM docs WHERE body ->> 'name' = 'Pen';

-- price is a number in documents 1 and 2 and a string in document 3
SELECT id, jsonb_typeof(body -> 'price') AS price_type, (body ->> 'price')::numeric AS price FROM docs ORDER BY id;
SELECT id FROM docs WHERE (body ->> 'price')::numeric > 10 ORDER BY id;

-- JSON null is not SQL NULL
SELECT id, body -> 'discount' IS NULL AS sql_null, body ->> 'discount' IS NULL AS text_null,
       jsonb_typeof(body -> 'discount') AS kind FROM docs ORDER BY id;

-- searching: containment, key existence, array element
SELECT id FROM docs WHERE body @> '{"tags":["cheap"]}';
SELECT id FROM docs WHERE body ? 'discount';
SELECT id FROM docs WHERE body -> 'tags' ? 'read';

-- a GIN index serves the search on a bigger table
CREATE TABLE big (id int PRIMARY KEY, body jsonb NOT NULL);
INSERT INTO big SELECT i, jsonb_build_object('kind', 'k' || (i % 500), 'tags', jsonb_build_array('t' || (i % 7))) FROM generate_series(1, 100000) i;
ANALYZE big;
SET max_parallel_workers_per_gather = 0;
EXPLAIN (COSTS OFF) SELECT id FROM big WHERE body @> '{"kind":"k42"}';
CREATE INDEX big_body_gin ON big USING gin (body);
ANALYZE big;
EXPLAIN (COSTS OFF) SELECT id FROM big WHERE body @> '{"kind":"k42"}';
```

```text
SET client_min_messages = warning;
SET
DROP SCHEMA IF EXISTS m08 CASCADE;
DROP SCHEMA
CREATE SCHEMA m08;
CREATE SCHEMA
SET search_path = m08;
SET
CREATE TABLE docs (id int PRIMARY KEY, body jsonb NOT NULL);
CREATE TABLE
INSERT INTO docs VALUES
 (1, '{"name":"Pen","price":2,"tags":["office","cheap"],"stock":{"msk":5,"spb":0}}'),
 (2, '{"name":"Book","price":15,"tags":["read"],"stock":{"msk":0}}'),
 (3, '{"name":"Lamp","price":"30","tags":[],"discount":null}');
INSERT 0 3
-- json keeps the text, jsonb normalizes it
SELECT '{"b":1,  "a":2, "b":3}'::json AS j, '{"b":1,  "a":2, "b":3}'::jsonb AS jb;
           j            |        jb        
------------------------+------------------
 {"b":1,  "a":2, "b":3} | {"a": 2, "b": 3}
(1 row)

-- getting values out: -> keeps jsonb, ->> gives text
SELECT body -> 'name' AS j, body ->> 'name' AS t, body #>> '{tags,0}' AS first_tag,
       body -> 'tags' -> -1 AS last_tag, body['stock']['msk'] AS msk, body -> 'nope' AS missing
FROM docs WHERE id = 1;
   j   |  t  | first_tag | last_tag | msk | missing 
-------+-----+-----------+----------+-----+---------
 "Pen" | Pen | office    | "cheap"  | 5   | 
(1 row)

-- the comparison trap: jsonb 'Pen' is not the text Pen
SELECT id FROM docs WHERE body -> 'name' = 'Pen';
ERROR:  invalid input syntax for type json
LINE 1: SELECT id FROM docs WHERE body -> 'name' = 'Pen';
                                                   ^
DETAIL:  Token "Pen" is invalid.
CONTEXT:  JSON data, line 1: Pen
SELECT id FROM docs WHERE body ->> 'name' = 'Pen';
 id 
----
  1
(1 row)

-- price is a number in documents 1 and 2 and a string in document 3
SELECT id, jsonb_typeof(body -> 'price') AS price_type, (body ->> 'price')::numeric AS price FROM docs ORDER BY id;
 id | price_type | price 
----+------------+-------
  1 | number     |     2
  2 | number     |    15
  3 | string     |    30
(3 rows)

SELECT id FROM docs WHERE (body ->> 'price')::numeric > 10 ORDER BY id;
 id 
----
  2
  3
(2 rows)

-- JSON null is not SQL NULL
SELECT id, body -> 'discount' IS NULL AS sql_null, body ->> 'discount' IS NULL AS text_null,
       jsonb_typeof(body -> 'discount') AS kind FROM docs ORDER BY id;
 id | sql_null | text_null | kind 
----+----------+-----------+------
  1 | t        | t         | 
  2 | t        | t         | 
  3 | f        | t         | null
(3 rows)

-- searching: containment, key existence, array element
SELECT id FROM docs WHERE body @> '{"tags":["cheap"]}';
 id 
----
  1
(1 row)

SELECT id FROM docs WHERE body ? 'discount';
 id 
----
  3
(1 row)

SELECT id FROM docs WHERE body -> 'tags' ? 'read';
 id 
----
  2
(1 row)

-- a GIN index serves the search on a bigger table
CREATE TABLE big (id int PRIMARY KEY, body jsonb NOT NULL);
CREATE TABLE
INSERT INTO big SELECT i, jsonb_build_object('kind', 'k' || (i % 500), 'tags', jsonb_build_array('t' || (i % 7))) FROM generate_series(1, 100000) i;
INSERT 0 100000
ANALYZE big;
ANALYZE
SET max_parallel_workers_per_gather = 0;
SET
EXPLAIN (COSTS OFF) SELECT id FROM big WHERE body @> '{"kind":"k42"}';
                  QUERY PLAN                  
----------------------------------------------
 Seq Scan on big
   Filter: (body @> '{"kind": "k42"}'::jsonb)
(2 rows)

CREATE INDEX big_body_gin ON big USING gin (body);
CREATE INDEX
ANALYZE big;
ANALYZE
EXPLAIN (COSTS OFF) SELECT id FROM big WHERE body @> '{"kind":"k42"}';
                       QUERY PLAN                       
--------------------------------------------------------
 Bitmap Heap Scan on big
   Recheck Cond: (body @> '{"kind": "k42"}'::jsonb)
   ->  Bitmap Index Scan on big_body_gin
         Index Cond: (body @> '{"kind": "k42"}'::jsonb)
(4 rows)
```

### Walkthrough

- `json` returned the text as it is and `jsonb` a normalized document: spaces are removed and the duplicate key `b` is replaced by the last value.
- `->` returned `"Pen"` as `jsonb` (with quotes) and `->>` the text `Pen`; `#>>` walks a path, the negative index `-1` takes the last array element; an absent key gives `NULL`.
- `body -> 'name' = 'Pen'` is an error: on the right `Pen` is read as `jsonb` and it is not valid JSON (a string in JSON is written in double quotes). For comparison with text `->>` is needed.
- The price of the third document is a string: `jsonb_typeof` shows `string` and the comparison works after the cast `::numeric`. A value that is not a number would cause a cast error for the whole query.
- JSON `null` differs from an absent key: `body -> 'discount' IS NULL` is false only for document 3 whose `jsonb_typeof` is `null`; `->>` returns SQL `NULL` in both cases.
- `@>`, `?` and `-> … ?` found documents 1, 3 and 2 respectively.
- On 100,000 documents a search by `@>` without an index is a `Seq Scan` and after `GIN` a `Bitmap Index Scan`.

## When to use what

| Data | Suits | Does not suit, better |
|---|---|---|
| properties of varying structure read as a whole | `jsonb` | a separate column for each property |
| fields that are filtered, joined and checked with constraints | ordinary columns | `jsonb`: no foreign keys and types |
| a search by document content | `jsonb` + a GIN index | `json`: cannot be indexed |
| the exact text of a document must be kept | `json` or `text` | `jsonb`: it normalizes |
| full-text search and ranking | specialized search ([OpenSearch](../../../opensearch/overview.en.md)) | `jsonb` operators |

Comparison with analogues: document databases (MongoDB and similar) keep documents as the main model while PostgreSQL combines them with strict tables and transactions. For parameters of requests and API replies the same structures are described by [structured outputs of models](../../../llm/modules/04-structured-output/basics.en.md).

## Try it yourself

1. Compare `body -> 'name' = '"Pen"'` (with double quotes inside the string). What is returned?
2. Change the price of the first document with `jsonb_set(body, '{price}', '3')`. Does the row in the table change?
3. What happens with `(body ->> 'price')::numeric` if in one document the price is `"abc"`?

<details>
<summary>Answers</summary>

1. The row with document 1: on the right there is a valid JSON literal `"Pen"` (checked by running).
2. No: `SELECT jsonb_set(…)` returns a new document (in the example `3` against the former `2`); a row can be changed only with `UPDATE docs SET body = jsonb_set(…)`.
3. The whole query ends with the error `invalid input syntax for type numeric: "abc"`: the cast is executed for every checked row. That is why numeric fields that are filtered are better kept as ordinary columns.

</details>

## Beginner mistakes

- ❌ `body -> 'name' = 'Pen'` → ✅ `body ->> 'name' = 'Pen'` to compare text.
- ❌ Comparing numbers as text → ✅ cast: `(body ->> 'price')::numeric`.
- ❌ Putting everything into one `jsonb` column → ✅ columns for the stable, important fields.
- ❌ Expecting key order to survive in `jsonb` → ✅ it does not.

## Summary

- `jsonb` stores a document in parsed form, supports indexes and does not keep whitespace and key order; `json` stores the text as it is.
- `->` returns `jsonb`, `->>` returns text; for comparison with text and casting numbers `->>` is taken.
- JSON `null` is not the same as an absent key; a number as a string requires a type cast.
- `@>` and `?` search by content; a GIN index replaces `Seq Scan` with `Bitmap Index Scan`.
- Stable and important fields stay ordinary columns with types and constraints.

**Next:** queries over any data become slow when load grows. How to find the cause from an execution plan — in [module 09](../09-performance-explain/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)

## Sources

- [PostgreSQL 17: JSON types](https://www.postgresql.org/docs/17/datatype-json.html)
- [PostgreSQL 17: JSON functions and operators](https://www.postgresql.org/docs/17/functions-json.html)
