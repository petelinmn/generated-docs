---
title: "07 · Collections: advanced"
lang: en
track: rest
kind: module
doc: advanced
slug: 07-collections
part: 2
tags: [rest, pagination, filtering, sorting, cursor]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 07 · Collections: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [Exercises](exercises.en.md)

## A cursor in the database

A cursor turns into a condition on the sort key. The technique is called **keyset pagination**:

```sql
SELECT id, name, price
FROM products
WHERE (price, id) > (700, 1)
ORDER BY price, id
LIMIT 21;
```

With an index on `(price, id)` the database jumps straight to the right place. `OFFSET 100000` makes it read and discard a hundred thousand rows. One row more than the page size is requested: if it arrives, there is a next page.

Not every DBMS supports the row comparison `(price, id) > (700, 1)`; then `price > 700 OR (price = 700 AND id > 1)` is written. When sort directions differ (`price DESC, id ASC`), tuple comparison does not fit and the expanded form is required.

## Total count

`total` is handy for a user interface, but it is a separate `COUNT(*)` query, expensive on large filtered tables.

| Option | When |
|---|---|
| Do not return it | feeds, infinite scroll |
| On request `?count=true` | needed now and then |
| An approximate value | "about 12,000 found" |
| Always exact | small tables |

## Filters beyond equality

| Notation | Example |
|---|---|
| a suffix in the name | `price_min=500&price_max=900` |
| an operator in brackets | `price[lte]=900` |
| a list of values | `kind=green,black` or `kind=green&kind=black` |

There is no standard. One notation is chosen for the whole API. An expression language in a `filter=` parameter is flexible, but it has to be parsed, limited and protected against [injection](../../../application-security/modules/02-injection/overview.en.md).

When a query does not fit into the address, `POST /products/search` is used, or the `QUERY` method (RFC 10008) if the client, intermediaries and server support it.

## What to promise about a cursor

- The format is opaque and may change.
- Whether it expires has to be stated; an expired cursor gets `400` with its own `type`.
- A cursor is valid only with the same filters and sorting.

A cursor does not guarantee a snapshot of the data: if the price of an already shown product grows, it can appear again further down the list.

## Best practices

- The default sorting is defined and documented.
- There is an index for every allowed sorting.
- Field selection comes from a whitelist so that internal fields stay closed.
- The server builds `next` links and keeps all parameters.

## Common mistakes

- ❌ The field name from `sort` goes into SQL → ✅ pick from a closed set.
- ❌ Permissions are checked after the page is cut → ✅ filter by permissions first, otherwise pages have holes.
- ❌ The end of the list is detected by a short page → ✅ by the absence of `next`.

## Related materials

- [Performance and EXPLAIN](../../../postgresql/modules/09-performance-explain/overview.en.md)

## Sources

- [RFC 8288](https://www.rfc-editor.org/rfc/rfc8288.html)
- [RFC 10008: The HTTP QUERY Method](https://www.rfc-editor.org/rfc/rfc10008.html)
- [PostgreSQL: LIMIT and OFFSET](https://www.postgresql.org/docs/current/queries-limit.html)
