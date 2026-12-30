---
title: "Pagination and schema design: advanced"
lang: en
track: graphql
kind: module
doc: advanced
slug: 06-pagination-and-schema-design
part: 2
tags: [graphql, pagination, cursor, connections, schema-design]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Pagination and schema design: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## A composite cursor

When sorting by price the cursor holds price and id:

```sql
SELECT * FROM products
WHERE (price, id) > ($1, $2)
ORDER BY price, id
LIMIT $3;
```

## Backwards

`last` and `before` select in reverse order and flip the result.

## totalCount

A separate expensive query: add it as a field computed only when asked.

## Design

Names from the domain; relations as object fields (`author`), not `authorId`; filters in one `input`.

## Common mistakes

- ❌ Repeating database tables with all internal fields in the schema.

## Related materials

- [SQL](../../../sql/overview.en.md)

## Sources

- [Relay: Global Object Identification](https://relay.dev/graphql/objectidentification.htm)
- [PostgreSQL: LIMIT and OFFSET](https://www.postgresql.org/docs/current/queries-limit.html)
