---
title: "06 · Loading strategies: expert"
lang: en
track: sqlalchemy
kind: module
doc: expert
slug: 06-loading-strategies
part: 2
tags: [sqlalchemy, orm, n-plus-one, selectinload, joinedload]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 06 · Loading strategies: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~45 min

## All strategies

| Option | `lazy=` in the model | SQL |
|---|---|---|
| `lazyload` | `select` | a query on access |
| `selectinload` | `selectin` | a second query with `IN` |
| `joinedload` | `joined` | a `JOIN` in the same query |
| `subqueryload` | `subquery` | a second query with a subquery; usually superseded by `selectin` |
| `raiseload` | `raise`, `raise_on_sql` | an error |
| `noload` | `noload` | an empty value; not recommended |

`immediateload` loads a relationship with a separate query per object right after the main one.

Columns can be deferred too: `deferred=True` or the `defer` option — a large text is read only on access.

## Gotchas

- A `joinedload` option takes no part in `where` and `order_by`: the join is anonymous. A filter needs an explicit `join`.
- `joinedload` does a `LEFT OUTER JOIN` by default; `innerjoin=True` makes it `INNER`.
- An already loaded relationship is not re-read by a repeated query; `populate_existing` is needed.
- In `AsyncSession` lazy loading is impossible without `awaitable_attrs` — eager loading is set in advance.
- `raiseload` does not prevent flush from doing its internal loads.

## Interview questions

<details>
<summary>What is N+1?</summary>


A query for a list and a query per item.


</details>

<details>
<summary>`selectinload` and `joinedload`?</summary>


A separate query with `IN` and one with a `JOIN`.


</details>

<details>
<summary>Why not `joinedload` for two collections?</summary>


Rows multiply.


</details>

<details>
<summary>Why `unique()`?</summary>


To remove parent repeats produced by the join.


</details>

<details>
<summary>How to find N+1?</summary>


Count queries, `echo=True`, `raiseload`.


</details>

<details>
<summary>What does `contains_eager` do?</summary>


Fills a relationship from an explicit `JOIN`.


</details>

<details>
<summary>What happens to a lazy relationship after the session closes?</summary>


`DetachedInstanceError`.


</details>

<details>
<summary>Where to set the strategy?</summary>


In the query.


</details>

<details>
<summary>How not to read a large column?</summary>


`defer` or `load_only`.


</details>

<details>
<summary>How do `limit` and `joinedload` combine?</summary>


The query is wrapped in a subquery.


</details>

## Code review checklist

- No lazy accesses in loops.
- Collections are loaded with `selectinload`.
- An API gets the shape of data it needs, not the whole graph.
- There is a test on the number of queries.
- Objects are not loaded just to count them.

## Related materials

- [Relationships](../05-relationships/overview.en.md)
- [QuerySets and N+1 in Django](../../../django/modules/04-querysets/overview.en.md)
- [Loading related data in EF Core](../../../entity-framework-core/modules/07-loading-related-data/overview.en.md)

## Sources

- [Loading API](https://docs.sqlalchemy.org/en/21/orm/queryguide/relationships.html#relationship-loader-api)
- [Populate existing](https://docs.sqlalchemy.org/en/21/orm/queryguide/api.html#populate-existing)
- [Preventing implicit IO when using AsyncSession](https://docs.sqlalchemy.org/en/21/orm/extensions/asyncio.html#preventing-implicit-io-when-using-asyncsession)
