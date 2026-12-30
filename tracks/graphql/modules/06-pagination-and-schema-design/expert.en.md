---
title: "Pagination and schema design: expert"
lang: en
track: graphql
kind: module
doc: expert
slug: 06-pagination-and-schema-design
part: 2
tags: [graphql, pagination, cursor, connections, schema-design]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Pagination and schema design: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Global identifiers

An interface `Node { id: ID! }` and a query `node(id:)` let a client reload any object and cache by id.

## Cursors and security

Base64 is not encryption: a client can forge a cursor, so its values are validated and grant no rights.

## Gotchas

- `hasPreviousPage` when paging forward is often inexact by convention.
- Changing the sort field moves a row between pages.
- `first: 0` and negative values must be rejected.

## Trade-offs

Uniform connections against verbosity.

## Code review

Bad:

```graphql
type Query { products(page: Int, size: Int): [ProductRow] }
```

Comments: no limit and no continuation mark, page numbers are unstable, the name mirrors a table.

Better: `products(first: Int!, after: String): ProductConnection!` with a bound on `first`.

## Code review checklist

- Is there a page limit?
- Is the ordering stable?
- Is the cursor opaque?
- Do tables not leak into the schema?

## Interview questions

**1. Offset versus cursor?**

<details><summary>Answer</summary>

Skipping rows versus a position.

</details>

**2. What is a connection?**

<details><summary>Answer</summary>

A page shape convention.

</details>

**3. Why `first + 1`?**

<details><summary>Answer</summary>

To learn about more.

</details>

**4. Why is a cursor opaque?**

<details><summary>Answer</summary>

Freedom to change internals.

</details>

**5. A composite cursor?**

<details><summary>Answer</summary>

Sort field and id.

</details>

**6. Is `totalCount` expensive?**

<details><summary>Answer</summary>

Often yes.

</details>

**7. Why `edges`?**

<details><summary>Answer</summary>

Relation data and a cursor.

</details>

**8. Can pagination be added later?**

<details><summary>Answer</summary>

Only as a breaking change or a new field.

</details>

**9. What is `Node`?**

<details><summary>Answer</summary>

An interface with a global id.

</details>

**10. Does base64 protect?**

<details><summary>Answer</summary>

No.

</details>

## Cheat sheet

- `first` with a bound, `after`, a unique ordering.

## Related materials

- [SQL](../../../sql/overview.en.md)

## Sources

- [Relay: Global Object Identification](https://relay.dev/graphql/objectidentification.htm)
- [PostgreSQL: LIMIT and OFFSET](https://www.postgresql.org/docs/current/queries-limit.html)
