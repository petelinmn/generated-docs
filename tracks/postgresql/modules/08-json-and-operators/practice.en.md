---
title: "Practicum: JSON and operators"
lang: en
track: postgresql
kind: module
doc: practice
slug: 08-json-and-operators
part: 2
tags: [jsonb, json, jsonpath, gin, operators]
versions: "PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# Practicum: JSON and operators

🌐 [Русский](practice.ru.md) · **English**

`jsonb`: storage, extraction and search. Theory is in the [basic](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, tasks in the [exercises](exercises.en.md).

> Run the blocks top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments. Output is trimmed; identifiers, times and addresses will differ on another computer.

## Part 0. Preparation

Docker is needed. The server runs in its own `pg-practice` container with no published ports, and `psql` inside it runs the commands. The `q` function passes SQL from the terminal to `psql`.

```bash
export MSYS_NO_PATHCONV=1      # Git Bash on Windows: do not rewrite paths inside containers
docker run -d --name pg-practice -e POSTGRES_PASSWORD=learn -e POSTGRES_DB=learn postgres:17-alpine > /dev/null
until docker exec pg-practice pg_isready -q -h 127.0.0.1 -U postgres -d learn; do sleep 1; done; echo "server is ready"
q() { docker exec -i pg-practice sh -c 'exec psql -U postgres -X "$@" 2>&1' psql "$@"; }
```

```text
server is ready
```

## Part 1. Data for the examples

```bash
q -d learn <<'SQL'
CREATE TABLE docs (id int PRIMARY KEY, body jsonb NOT NULL);
INSERT INTO docs VALUES
 (1, '{"name":"Pen","price":2,"tags":["office","cheap"],"stock":{"msk":5,"spb":0}}'),
 (2, '{"name":"Book","price":15,"tags":["read"],"stock":{"msk":0}}'),
 (3, '{"name":"Lamp","price":"30","tags":[],"discount":null}');
SQL
```

```text
CREATE TABLE
INSERT 0 3
```

**Check:** Three documents.

## Part 2. json or jsonb

```bash
q -d learn <<'SQL'
SELECT '{"b":1,  "a":2, "b":3}'::json  AS j,    -- {"b":1,  "a":2, "b":3}
       '{"b":1,  "a":2, "b":3}'::jsonb AS jb;   -- {"a": 2, "b": 3}
SQL
```

```text
           j            |        jb
------------------------+------------------
 {"b":1,  "a":2, "b":3} | {"a": 2, "b": 3}
(1 row)
```

**Check:** `json` keeps the text as is, `jsonb` parses it and drops duplicate keys.

## Part 3. Getting values out

```bash
q -d learn <<'SQL'
SELECT body -> 'name'          AS j,       -- "Pen"    (jsonb)
       body ->> 'name'         AS t,       -- Pen      (text)
       body #>> '{tags,0}'     AS first,   -- office
       body -> 'tags' -> -1    AS last,    -- "cheap"
       body['stock']['msk']    AS msk,     -- 5
       body -> 'nope'          AS missing  -- NULL
FROM docs WHERE id = 1;
SQL
```

```text
   j   |  t  | first  |  last   | msk | missing
-------+-----+--------+---------+-----+---------
 "Pen" | Pen | office | "cheap" | 5   |
(1 row)
```

**Check:** `->` gives jsonb, `->>` text.

## Part 4. Searching

```bash
q -d learn <<'SQL'
SELECT id FROM docs WHERE body @> '{"tags":["cheap"]}';   -- 1
SELECT id FROM docs WHERE body ? 'discount';              -- 3
SELECT id FROM docs WHERE body -> 'tags' ? 'read';        -- 2
SQL
```

```text
 id
----
  1
(1 row)

 id
----
  3
(1 row)

 id
----
  2
(1 row)
```

**Check:** Searching by document content.

## Cleaning up

```bash
docker rm -f -v pg-practice
```

## Related materials

- [JSON and operators](overview.en.md)
