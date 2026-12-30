---
title: "Practicum: Full-text search and extensions"
lang: en
track: postgresql
kind: module
doc: practice
slug: 08a-full-text-search-and-extensions
part: 2
tags: [postgresql, full-text-search, pg-trgm, extensions, gin-index]
versions: "PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# Practicum: Full-text search and extensions

🌐 [Русский](practice.ru.md) · **English**

Full-text search. Theory is in the [basic](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, tasks in the [exercises](exercises.en.md).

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

## Part 1. tsvector: what remains of a text

```bash
q -d learn <<'SQL'
SELECT to_tsvector('english','The customers ordered two red teapots');
SELECT to_tsvector('russian','Покупатели заказали два красных чайника');
SQL
```

```text
                   to_tsvector
-------------------------------------------------
 'custom':2 'order':3 'red':5 'teapot':6 'two':4
(1 row)

                  to_tsvector
-----------------------------------------------
 'заказа':2 'красн':4 'покупател':1 'чайник':5
(1 row)
```

**Check:** Words are stemmed and stop words removed.

## Part 2. tsquery: the query

```bash
q -d learn <<'SQL'
SELECT to_tsquery('english','teapot & red'),
       plainto_tsquery('english','red teapots'),
       phraseto_tsquery('english','red teapots'),
       websearch_to_tsquery('english','"red teapot" or mug -glass');
SQL
```

```text
    to_tsquery    | plainto_tsquery  |  phraseto_tsquery  |         websearch_to_tsquery
------------------+------------------+--------------------+---------------------------------------
 'teapot' & 'red' | 'red' & 'teapot' | 'red' <-> 'teapot' | 'red' <-> 'teapot' | 'mug' & !'glass'
(1 row)
```

**Check:** Four ways to build a query.

## Part 3. A table with search

```bash
q -d learn <<'SQL'
CREATE TABLE products (id int PRIMARY KEY, name text NOT NULL, description text NOT NULL,
  search tsvector GENERATED ALWAYS AS (
    setweight(to_tsvector('english', name),'A') ||
    setweight(to_tsvector('english', description),'B')) STORED);
INSERT INTO products (id,name,description) VALUES
 (1,'Red teapot','Ceramic teapot for two cups'),
 (2,'Glass mug','A mug that keeps tea warm'),
 (3,'Tea towel','Cotton towel with a red teapot print'),
 (4,'Coffee grinder','Manual grinder with ceramic burrs');
CREATE INDEX products_search_idx ON products USING gin (search);

SELECT id, name, ts_rank(search, q) AS rank
FROM products, websearch_to_tsquery('english','red teapot') q
WHERE search @@ q ORDER BY rank DESC, id;
SQL
```

```text
CREATE TABLE
INSERT 0 4
CREATE INDEX
 id |    name    |    rank
----+------------+------------
  1 | Red teapot | 0.99655414
  3 | Tea towel  | 0.39641288
(2 rows)
```

**Check:** Results are ordered by relevance.

```bash
q -d learn <<'SQL'
SELECT id, ts_headline('english', description, q)
FROM products, websearch_to_tsquery('english','teapot') q
WHERE search @@ q ORDER BY id;
SQL
```

```text
 id |                 ts_headline
----+---------------------------------------------
  1 | Ceramic <b>teapot</b> for two cups
  3 | Cotton towel with a red <b>teapot</b> print
(2 rows)
```

**Check:** Matches are highlighted.

## Cleaning up

```bash
docker rm -f -v pg-practice
```

## Related materials

- [Full-text search and extensions](overview.en.md)
