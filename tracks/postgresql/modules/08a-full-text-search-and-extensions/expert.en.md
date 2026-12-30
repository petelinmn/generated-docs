---
title: "Full-text search and extensions: expert"
lang: en
track: postgresql
kind: module
doc: expert
slug: 08a-full-text-search-and-extensions
part: 2
tags: [postgresql, full-text-search, pg-trgm, extensions, gin-index]
versions: "PostgreSQL 17"
status: draft
updated: 2026-12-29
---

# Full-text search and extensions: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood: parsing text

`ts_debug` shows what the parser did with each piece:

```sql
SELECT alias, token, lexemes FROM ts_debug('english','The mugs cost $5 at shop.example.com');
```

```text
   alias   |      token       |      lexemes
-----------+------------------+--------------------
 asciiword | The              | {}
 asciiword | mugs             | {mug}
 asciiword | cost             | {cost}
 uint      | 5                | {5}
 asciiword | at               | {}
 host      | shop.example.com | {shop.example.com}
```

(rows with blanks omitted). A configuration maps "token type → dictionaries in order": a filtering dictionary such as `unaccent` changes the word and passes it on, a stemmer ends the chain.

## Ranking

```sql
SELECT ts_rank(to_tsvector('english','teapot'), to_tsquery('english','teapot')) AS one,
       ts_rank(to_tsvector('english','teapot teapot teapot'), to_tsquery('english','teapot')) AS three,
       ts_rank(to_tsvector('english','teapot teapot teapot and a very long description of many other things'),
               to_tsquery('english','teapot'), 2) AS normalized;
```

```text
    one     |    three    | normalized
------------+-------------+-------------
 0.06079271 | 0.082745634 | 0.011820805
```

The third argument is the normalization method; 2 divides by document length. `ts_rank_cd` additionally considers word proximity.

## Indexes

| Index | Properties |
|---|---|
| GIN | fast search, costlier writes; buffers inserts (`fastupdate`) |
| GiST | smaller, rechecks rows; supports ordering by distance `<->` for trigrams |

`ORDER BY ... <<->` needs GiST (`gist_trgm_ops`): GIN does not order by distance.

## Reference

| Object | Purpose |
|---|---|
| `&`, `\|`, `!`, `<->`, `<N>` | `tsquery` operators |
| `:*`, `:A` | prefix, restriction by weight |
| `ts_stat` | lexeme frequencies in a corpus |
| `numnode`, `querytree` | analysing a query |
| `ALTER EXTENSION ... UPDATE` | upgrade an extension |

## Gotchas

- A query of stop words only is empty: `to_tsquery('english','the')` finds nothing and raises a `NOTICE`.
- `websearch_to_tsquery('english','a & (b')` returns `'b'`, while `to_tsquery` errors.
- The `simple` configuration neither removes stop words nor stems.
- Changing a dictionary does not reindex already stored `tsvector`s.

## Code review

Bad:

```sql
SELECT * FROM products
WHERE to_tsvector(name || ' ' || description) @@ to_tsquery($1);
```

Comments: no configuration, the index is not used, `to_tsquery` fails on ordinary input, a NULL `description` would null the whole document.

Better:

```sql
SELECT id, name FROM products, websearch_to_tsquery('english', $1) q
WHERE search @@ q
ORDER BY ts_rank(search, q) DESC, id
LIMIT 20;
```

## Code review checklist

- Is there one configuration, named explicitly?
- Is there an index and does the expression match it?
- Does input go through `websearch_to_tsquery`?
- Is there a `LIMIT` and a stable order?
- Is the `ts_headline` result escaped?
- Is the extension created by a migration?

## Interview questions

**1. How does `tsvector` differ from text?**

<details><summary>Answer</summary>

It is sorted lexemes with positions and weights.

</details>

**2. Why is `LIKE` not a replacement?**

<details><summary>Answer</summary>

No word forms and no ranking; `%x%` without a trigram index reads everything.

</details>

**3. GIN or GiST?**

<details><summary>Answer</summary>

GIN searches faster, GiST is smaller and can order by distance.

</details>

**4. What is a trigram?**

<details><summary>Answer</summary>

Three consecutive characters; similarity is by shared trigrams.

</details>

**5. How do you search with a typo?**

<details><summary>Answer</summary>

`pg_trgm` with a tuned threshold.

</details>

**6. Where does an extension apply?**

<details><summary>Answer</summary>

In the database where `CREATE EXTENSION` ran.

</details>

**7. Why `btree_gist`?**

<details><summary>Answer</summary>

To combine `=` and `&&` in an exclusion constraint.

</details>

**8. Why is `ts_rank` expensive?**

<details><summary>Answer</summary>

It reads the `tsvector` of every found row.

</details>

**9. How do you boost matches in the name?**

<details><summary>Answer</summary>

`setweight` with weight `A`.

</details>

**10. When is a separate search engine needed?**

<details><summary>Answer</summary>

Complex relevance, facets, heavy load, many languages.

</details>

## Cheat sheet

- `to_tsvector` + `websearch_to_tsquery` + `@@`.
- GIN on a generated column.
- Typos — `pg_trgm`.

## Related materials

- [Text analysis in OpenSearch](../../../opensearch/modules/02-mappings-and-analysis/overview.en.md)

## Sources

- [Testing and debugging text search](https://www.postgresql.org/docs/17/textsearch-debugging.html)
- [Preferred index types](https://www.postgresql.org/docs/17/textsearch-indexes.html)
- [Trusted extensions](https://www.postgresql.org/docs/17/sql-createextension.html)
