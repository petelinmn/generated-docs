---
title: "Full-text search and extensions: advanced"
lang: en
track: postgresql
kind: module
doc: advanced
slug: 08a-full-text-search-and-extensions
part: 2
tags: [postgresql, full-text-search, pg-trgm, extensions, gin-index]
versions: "PostgreSQL 17"
status: draft
updated: 2026-12-29
---

# Full-text search and extensions: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Extensions

An extension is a set of objects (functions, types, operators, index classes) installed with one command.

```sql
SELECT name, default_version FROM pg_available_extensions ORDER BY name;
CREATE EXTENSION pg_trgm;
CREATE EXTENSION unaccent;
CREATE EXTENSION citext;
CREATE EXTENSION btree_gist;
```

| Extension | What for |
|---|---|
| `pg_trgm` | string similarity, an index for `ILIKE '%x%'` |
| `unaccent` | removes diacritics |
| `citext` | case-insensitive text |
| `pgcrypto` | password hashes, encryption |
| `btree_gist`, `btree_gin` | ordinary types in GiST/GIN indexes |
| `pg_stat_statements` | query statistics, see [operations](../14-operations/advanced.en.md) |
| `postgres_fdw` | tables on another server |
| `ltree`, `hstore` | hierarchies, key-value pairs |

`CREATE EXTENSION` acts in one database. Some extensions (trusted) can be installed by the database owner, others need a superuser; in cloud services the list is limited by the provider.

## Trigrams

```sql
SELECT show_trgm('tea');
SELECT name, round(similarity(name,'teapto')::numeric,3) AS s,
             round(word_similarity('teapto',name)::numeric,3) AS ws
FROM products ORDER BY ws DESC, id;
```

```text
 {"  t"," te","ea ",tea}
      name      |   s   |  ws
----------------+-------+-------
 Red teapot     | 0.286 | 0.571
 Tea towel      | 0.231 | 0.429
 Glass mug      | 0.000 | 0.000
 Coffee grinder | 0.000 | 0.000
```

`similarity` compares whole strings, `word_similarity` the query with the best fragment. The `%` and `<%` operators cut by thresholds: 0.3 and 0.6 by default. Here both filters with the typo are empty (0.286 < 0.3 and 0.571 < 0.6), so tune the threshold on your data:

```sql
SET pg_trgm.word_similarity_threshold = 0.5;
SELECT name FROM products WHERE 'teapto' <% name;   -- Red teapot
SELECT name FROM products ORDER BY 'teapto' <<-> name LIMIT 2;  -- Red teapot, Tea towel
```

The index also speeds up substring search:

```sql
CREATE INDEX products_name_trgm ON products USING gin (name gin_trgm_ops);
SET enable_seqscan = off;  -- the table is tiny
EXPLAIN (COSTS OFF) SELECT id FROM products WHERE name ILIKE '%eapo%';
```

```text
 Bitmap Heap Scan on products
   Recheck Cond: (name ~~* '%eapo%'::text)
   ->  Bitmap Index Scan on products_name_trgm
         Index Cond: (name ~~* '%eapo%'::text)
```

If no trigram can be extracted from the pattern (for example `%ea%`), the whole index is read.

## unaccent and citext

```sql
SELECT unaccent('Crème brûlée café');              -- Creme brulee cafe
CREATE TEXT SEARCH CONFIGURATION en_unaccent (COPY = english);
ALTER TEXT SEARCH CONFIGURATION en_unaccent
  ALTER MAPPING FOR hword, hword_part, word WITH unaccent, english_stem;
SELECT to_tsvector('english','Crèmes'), to_tsvector('en_unaccent','Crèmes');  -- 'crèmes':1 | 'creme':1

CREATE TABLE users (email citext PRIMARY KEY);
INSERT INTO users VALUES ('Ann@Example.com');
SELECT * FROM users WHERE email = 'ann@example.com';  -- Ann@Example.com
INSERT INTO users VALUES ('ANN@example.com');          -- ERROR: duplicate key value
```

## Exclusion constraint

`btree_gist` lets you forbid overlapping bookings:

```sql
CREATE TABLE booking (room int, during tsrange,
  EXCLUDE USING gist (room WITH =, during WITH &&));
INSERT INTO booking VALUES (1,'[2026-12-01 10:00, 2026-12-01 11:00)');
INSERT INTO booking VALUES (1,'[2026-12-01 10:30, 2026-12-01 12:00)');
```

```text
ERROR:  conflicting key value violates exclusion constraint "booking_room_during_excl"
```

## Best practices

- Install extensions through migrations.
- Name the search configuration explicitly.
- Combine: full-text first, trigrams when the result is empty.
- Before a server upgrade check that the extensions exist for the new version.

## Common mistakes

- ❌ GIN on a frequently updated table without counting the write cost.
- ❌ Expecting `ts_headline` to return safe HTML.
- ❌ Ranking millions of matches: `ts_rank` reads each one.

## Comparison with other tracks

[OpenSearch](../../../opensearch/modules/06-relevance-tuning/overview.en.md) takes into account how rare a word is in the whole corpus (BM25); `ts_rank` looks only at the document itself.

## Related materials

- [Functions](../07-views-functions/overview.en.md)

## Sources

- [pg_trgm](https://www.postgresql.org/docs/17/pgtrgm.html)
- [unaccent](https://www.postgresql.org/docs/17/unaccent.html)
- [citext](https://www.postgresql.org/docs/17/citext.html)
- [btree_gist](https://www.postgresql.org/docs/17/btree-gist.html)
