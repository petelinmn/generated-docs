---
title: "Full-text search and extensions: basics"
lang: en
track: postgresql
kind: module
doc: basics
slug: 08a-full-text-search-and-extensions
part: 2
tags: [postgresql, full-text-search, pg-trgm, extensions, gin-index]
versions: "PostgreSQL 17"
status: draft
updated: 2026-12-29
---

# Full-text search and extensions: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [indexes](../05-indexes/basics.en.md) · **Time:** ~2 h

## What this module is about

In a store catalogue a buyer types "red teapot". You need to find "teapots", put matches in the name first and not read the whole table. By the end you build such search on plain PostgreSQL.

## Preparation

PostgreSQL 17 and `psql`.

## The model: a back-of-book index

A book ends with an index: word → pages. Endings do not matter and function words are absent. Full-text search builds the same kind of index.

```mermaid
flowchart LR
  T["text"] --> P["parser: tokens"] --> D["dictionaries: stems, stop words"] --> V["tsvector"]
  Q["user input"] --> TQ["tsquery"]
  V --> M{"@@"}
  TQ --> M
```

## tsvector: what remains of a text

```sql
SELECT to_tsvector('english','The customers ordered two red teapots');
SELECT to_tsvector('russian','Покупатели заказали два красных чайника');
```

```text
 'custom':2 'order':3 'red':5 'teapot':6 'two':4
 'заказа':2 'красн':4 'покупател':1 'чайник':5
```

The article "The" disappeared (a stop word) and "teapots" became `teapot`. The numbers are word positions. A stem need not be a real word: "custom", "красн".

## tsquery: the query

```sql
SELECT to_tsquery('english','teapot & red'),
       plainto_tsquery('english','red teapots'),
       phraseto_tsquery('english','red teapots'),
       websearch_to_tsquery('english','"red teapot" or mug -glass');
```

```text
 'teapot' & 'red' | 'red' & 'teapot' | 'red' <-> 'teapot' | 'red' <-> 'teapot' | 'mug' & !'glass'
```

`<->` means "followed by". For user input take `websearch_to_tsquery`: search-engine syntax, and it does not fail on garbage. `to_tsquery` on the string `red teapot` reports a `syntax error`.

## A table with search

```sql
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
```

```text
 id |    name    |    rank
----+------------+------------
  1 | Red teapot | 0.99655414
  3 | Tea towel  | 0.39641288
```

Walkthrough: the generated column updates itself; weight `A` on the name puts the teapot above the towel; `@@` tests a match, `ts_rank` scores it.

`ts_headline` highlights what was found:

```sql
SELECT id, ts_headline('english', description, q)
FROM products, websearch_to_tsquery('english','teapot') q
WHERE search @@ q ORDER BY id;
```

```text
  1 | Ceramic <b>teapot</b> for two cups
  3 | Cotton towel with a red <b>teapot</b> print
```

Text from the database is not escaped by this: neutralize it before inserting into HTML.

## When to use

| Task | Solution |
|---|---|
| words in text, word forms | full-text search |
| typos, part of a word | `pg_trgm` |
| exact beginning of a string | B-tree and `LIKE 'abc%'` (with a suitable operator class) |
| relevance and facets at large volume | OpenSearch |

## Try it yourself

<details>
<summary>Search for <code>teapto</code>.</summary>

Nothing: full-text search does not correct typos.

</details>

<details>
<summary>Search for <code>teap</code>, then <code>teap:*</code> with <code>to_tsquery</code>.</summary>

The first query is empty, the second finds products 1 and 3: `:*` is a prefix search.

</details>

## Beginner mistakes

- ❌ `to_tsvector(description)` without a configuration name — it depends on the session setting and cannot be used in an expression index.
- ❌ Different configurations for the document and the query.
- ❌ `to_tsquery` on user input.

## Summary

- A document is a `tsvector`, a query a `tsquery`, a match is `@@`.
- Weights and `ts_rank` set the order.
- A GIN index is a must on large tables.

**Next:** typos and other extensions — in [advanced theory](advanced.en.md).

## Related materials

- [Indexes](../05-indexes/advanced.en.md)

## Sources

- [Full text search](https://www.postgresql.org/docs/17/textsearch.html)
- [Controlling text search](https://www.postgresql.org/docs/17/textsearch-controls.html)
